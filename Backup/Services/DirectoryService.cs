using Backup.Models;

namespace Backup.Services;

public static class DirectoryService
{
    public static (bool, bool) VideosExists()
    {
        try
        {
            double totalSize = 0;

            var size = "MB";

            var directories = Directory.GetDirectories(PathsService.VideosGravadosInVideos);

            if (directories.Length <= 0)
            {
                return (false, false);
            }

            var files = Directory.GetFiles(PathsService.VideosGravadosInVideos, "*", SearchOption.AllDirectories);

            foreach (var file in files)
            {
                var infoFile = new FileInfo(file);

                var mb = infoFile.Length / 1024d / 1024d;

                totalSize += mb;
            }

            switch (totalSize)
            {
                case 0d:
                {
                    return (false, false);
                }
                case >= 1024d:
                {
                    totalSize /= 1024d;
                    size = "GB";
                    break;
                }
            }

            while (true)
            {
                Console.WriteLine($"Foram encontrados vídeos e o tamanho total deles é: {totalSize:F2} {size}\nVocê gostaria de fazer backup deles? Digite \"S\" para SIM e \"N\" para NÃO");
                var option = ConsoleService.ReadString("Sua escolha: ").ToUpper();

                switch (option)
                {
                    case "S":
                    {
                        return (true, false);
                    }

                    case "N":
                    {
                        const bool yesNo = true;
                        
                        return (false, yesNo);
                    }

                    default:
                    {
                        Console.Clear();
                        Console.WriteLine("OPÇÃO INVÁLIDA!");
                        break;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO NA FUNÇÃO \"VideosExists()\": {ex.Message}");
            return (false, false);
        }
    }


    public static string CreateDirectories()
    {
        try
        {
            Directory.CreateDirectory(PathsService.VideosGravadosInVideos);

            Directory.CreateDirectory(PathsService.RepositoriesPath);

            foreach (var directory in Config.Configs.FoldersToCreate)
            {
                Directory.CreateDirectory(Path.Combine(PathsService.RepositoriesPath, directory));
            }

            return "TODAS AS PASTAS FORAM CRIADAS";
        }
        catch (Exception ex)
        {
            return $"ERRO NA FUNÇÃO \"CreateDirectories()\": {ex.Message}";
        }
    }


    public static void SetFolderSort(string folderPath)
    {
        try
        {
            if (!Directory.Exists(folderPath))
            {
                return;
            }

            folderPath = Path.TrimEndingDirectorySeparator(Path.GetFullPath(folderPath));

            var shellType = Type.GetTypeFromProgID("Shell.Application");

            if (shellType is null)
            {
                return;
            }

            dynamic shell = Activator.CreateInstance(shellType);

            var existingWindowsHandles = new HashSet<long>();

            foreach (dynamic openWindow in shell.Windows())
            {
                existingWindowsHandles.Add((long)openWindow.HWND);
            }

            shell.Explore(folderPath);

            for (var attempt = 0; attempt < 30; attempt++)
            {
                foreach (dynamic window in shell.Windows())
                {
                    try
                    {
                        var currentPath = window.Document.Folder.Self.Path;

                        if (!string.Equals(currentPath, folderPath, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        window.Document.SortColumns = "prop:-System.ItemDate;";

                        if (!existingWindowsHandles.Contains((long)window.HWND))
                        {
                            window.Quit();
                        }

                        return;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Erro na função \"SetFolderSort()\": {ex.Message}");
                        // Explorer might be loading yet.
                    }
                }

                Thread.Sleep(500);
            }
        }
        catch(Exception ex)
        {
            Console.WriteLine($"ERRO NA FUNÇÃO \"SetFolderSort()\": {ex.Message}");
        }
    }
}