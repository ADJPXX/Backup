using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Microsoft.Win32;

namespace Backup.Services;

public static class RegeditService
{
    private const string ClipboardRegistryPath = @"Software\Microsoft\Clipboard";
    private const string ClipboardValueName = "EnableClipboardHistory";

    private static readonly (Environment.SpecialFolder Folder, string Name, Guid Id)[] KnownFolders =
    [
        (Environment.SpecialFolder.DesktopDirectory, "Desktop", new("B4BFCC3A-DB2C-424C-B029-7FE99A87C641")),
        (Environment.SpecialFolder.MyDocuments, "Documents", new("FDD39AD0-238F-46AF-ADB4-6C85480369C7")),
        (Environment.SpecialFolder.MyMusic, "Music", new("4BD8D571-6D19-48D3-BE97-422220080E43")),
        (Environment.SpecialFolder.MyPictures, "Pictures", new("33E28130-4E1E-4676-835A-98395C3BC3BB")),
        (Environment.SpecialFolder.MyVideos, "Videos", new("18989B1D-99B5-455B-841C-AB7C74E4DDFC"))
    ];

    private sealed record Redirect(Environment.SpecialFolder Folder, Guid Id, string Source, string Destination);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern int SHSetKnownFolderPath(in Guid folderId, uint flags, IntPtr token, string path);

    public static void EnableClipboardHistory()
    {
        using (var existingKey = Registry.CurrentUser.OpenSubKey(ClipboardRegistryPath))
        {
            if (existingKey?.GetValue(ClipboardValueName) is int value && value == 1)
                return;
        }

        using var key = Registry.CurrentUser.CreateSubKey(ClipboardRegistryPath);
        key?.SetValue(ClipboardValueName, 1, RegistryValueKind.DWord);
    }

    public static async Task<bool> RescueFoldersFromOneDriveAsync()
    {
        var changed = new List<Redirect>();

        try
        {
            var profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if (!Path.IsPathFullyQualified(profile) || !Directory.Exists(profile))
                throw new IOException("O caminho do perfil do usuário não está disponível.");

            var roots = GetOneDriveRoots(profile);
            var currentPaths = KnownFolders
                .Select(folder => (Definition: folder, Path: GetCurrentPath(folder.Folder)))
                .ToArray();

            var activeRoots = roots.Where(root => currentPaths.Any(folder =>
                IsSameOrInside(root, folder.Path))).ToArray();

            if (activeRoots.Length == 0)
                return false;

            if (activeRoots.Length != 1)
                throw new IOException("Há pastas redirecionadas para mais de uma raiz do OneDrive.");

            var root = activeRoots[0];
            if (!Directory.Exists(root) || IsSameOrInside(root, profile))
                throw new IOException($"A raiz do OneDrive está indisponível ou é inválida: {root}");

            var redirects = currentPaths
                .Where(folder => IsSameOrInside(root, folder.Path))
                .Select(folder => new Redirect(
                    folder.Definition.Folder,
                    folder.Definition.Id,
                    folder.Path,
                    Path.Combine(profile, folder.Definition.Name)))
                .ToArray();

            foreach (var redirect in redirects)
            {
                if (!Directory.Exists(redirect.Source) ||
                    SamePath(redirect.Source, root) ||
                    IsSameOrInside(root, redirect.Destination))
                {
                    throw new IOException($"Origem ou destino inválido: {redirect.Source} -> {redirect.Destination}");
                }
            }

            Console.WriteLine($"Copiando e verificando o conteúdo de \"{root}\"...");
            await CopyTreeAsync(root, profile, root);

            // Uma pasta do OneDrive pode ter outro nome ou estar em uma subpasta.
            // Nesse caso, também preenche o destino padrão esperado pelo Backup.
            foreach (var redirect in redirects)
            {
                var copiedPath = Path.Combine(profile, Path.GetRelativePath(root, redirect.Source));
                if (!SamePath(copiedPath, redirect.Destination))
                    await CopyTreeAsync(redirect.Source, redirect.Destination, root);
            }

            foreach (var redirect in redirects)
            {
                SetFolderPath(redirect.Id, redirect.Destination);
                changed.Add(redirect);

                if (!SamePath(GetCurrentPath(redirect.Folder), redirect.Destination))
                    throw new IOException($"O Windows não confirmou o destino: {redirect.Destination}");
            }

            // Program.Main só desinstala o cliente quando recebe true.
            if (roots.Any(otherRoot => !SamePath(otherRoot, root) && Directory.Exists(otherRoot)))
            {
                Console.WriteLine("Migração concluída. O OneDrive foi mantido porque outra raiz foi encontrada.");
                return false;
            }

            Console.WriteLine("OneDrive copiado e pastas do Windows redirecionadas.");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Migração do OneDrive interrompida: {ex.Message}");

            // Se um redirecionamento posterior falhou, tenta restaurar os anteriores.
            for (var index = changed.Count - 1; index >= 0; index--)
            {
                var redirect = changed[index];
                try
                {
                    SetFolderPath(redirect.Id, redirect.Source);
                }
                catch (Exception rollbackError)
                {
                    Console.WriteLine($"Não foi possível restaurar {redirect.Source}: {rollbackError.Message}");
                }
            }

            return false;
        }
    }

    private static HashSet<string> GetOneDriveRoots(string profile)
    {
        var roots = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            Path.Combine(profile, "OneDrive")
        };

        void AddRoot(string path)
        {
            if (!string.IsNullOrWhiteSpace(path) && Path.IsPathFullyQualified(path))
                roots.Add(Path.TrimEndingDirectorySeparator(Path.GetFullPath(path)));
        }

        AddRoot(Environment.GetEnvironmentVariable("OneDrive"));
        AddRoot(Environment.GetEnvironmentVariable("OneDriveConsumer"));
        AddRoot(Environment.GetEnvironmentVariable("OneDriveCommercial"));

        using var accounts = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\OneDrive\Accounts");
        if (accounts is not null)
        {
            foreach (var name in accounts.GetSubKeyNames())
            {
                using var account = accounts.OpenSubKey(name);
                AddRoot(account?.GetValue("UserFolder") as string);
            }
        }

        return roots;
    }

    private static string GetCurrentPath(Environment.SpecialFolder folder) =>
        Environment.GetFolderPath(folder, Environment.SpecialFolderOption.DoNotVerify);

    private static void SetFolderPath(Guid folderId, string path) =>
        Marshal.ThrowExceptionForHR(SHSetKnownFolderPath(in folderId, 0, IntPtr.Zero, path));

    private static bool SamePath(string left, string right) =>
        Path.IsPathFullyQualified(left) &&
        Path.IsPathFullyQualified(right) &&
        string.Equals(
            Path.TrimEndingDirectorySeparator(Path.GetFullPath(left)),
            Path.TrimEndingDirectorySeparator(Path.GetFullPath(right)),
            StringComparison.OrdinalIgnoreCase);

    private static bool IsSameOrInside(string root, string path)
    {
        if (!Path.IsPathFullyQualified(path))
            return false;

        var relative = Path.GetRelativePath(root, path);
        return !Path.IsPathRooted(relative) &&
               relative != ".." &&
               !relative.StartsWith($"..{Path.DirectorySeparatorChar}", StringComparison.Ordinal);
    }

    private static async Task CopyTreeAsync(string source, string destination, string oneDriveRoot)
    {
        var sourceDirectory = new DirectoryInfo(source);
        var destinationDirectory = new DirectoryInfo(destination);
        if (IsSameOrInside(oneDriveRoot, destination) ||
            sourceDirectory.LinkTarget is not null ||
            destinationDirectory.LinkTarget is not null)
        {
            throw new IOException($"Caminho de cópia inválido ou vinculado: {source} -> {destination}");
        }

        Directory.CreateDirectory(destination);

        foreach (var entry in sourceDirectory.EnumerateFileSystemInfos())
        {
            var target = Path.Combine(destination, entry.Name);
            if (entry is DirectoryInfo)
            {
                await CopyTreeAsync(entry.FullName, target, oneDriveRoot);
                continue;
            }

            if (IsSameOrInside(oneDriveRoot, target) ||
                entry.LinkTarget is not null ||
                new FileInfo(target).LinkTarget is not null)
            {
                throw new IOException($"Arquivo vinculado ou destino inválido: {target}");
            }

            await CopyFileAsync(entry.FullName, target);
        }
    }

    private static async Task CopyFileAsync(string source, string destination)
    {
        if (File.Exists(destination))
        {
            using var original = File.OpenRead(source);
            using var existing = File.OpenRead(destination);
            if (!await SameContentsAsync(original, existing))
            {
                throw new IOException($"Já existe um arquivo diferente no destino: {destination}");
            }

            return;
        }

        // Só publica o arquivo no nome definitivo após gravar e conferir todos os bytes.
        var temporary = Path.Combine(Path.GetDirectoryName(destination), $".backup-{Guid.NewGuid():N}.tmp");
        try
        {
            using var original = File.OpenRead(source);
            await using (var copy = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                await original.CopyToAsync(copy);
            }

            original.Position = 0;
            using (var copy = File.OpenRead(temporary))
            {
                if (!await SameContentsAsync(original, copy))
                    throw new IOException($"A verificação da cópia falhou: {destination}");
            }

            File.SetLastWriteTimeUtc(temporary, File.GetLastWriteTimeUtc(source));
            File.Move(temporary, destination, overwrite: false);
        }
        finally
        {
            File.Delete(temporary);
        }
    }
    private static async Task<bool> SameContentsAsync(Stream source, Stream destination)
    {
        if (source.Length != destination.Length)
            return false;

        var sourceHash = await SHA256.HashDataAsync(source);
        var destinationHash = await SHA256.HashDataAsync(destination);
        return sourceHash.AsSpan().SequenceEqual(destinationHash);
    }
}
