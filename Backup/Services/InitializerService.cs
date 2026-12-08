using System.Diagnostics;
using System.Security.Principal;
using System.Text.Encodings.Web;
using System.Text.Json;
using Backup.Models;

namespace Backup.Services;

public static class InitializerService
{
    public static void ReadJson()
    {
        try
        {
            if (!File.Exists(PathsService.JsonPath))
            {
                CreateDefaultSettings(PathsService.JsonPath);
            }

            var json = File.ReadAllText(PathsService.JsonPath);

            var config = JsonSerializer.Deserialize<ConfigDto>(json);

            if (config == null)
            {
                throw new Exception("ARQUIVO DE CONFIGURAÇÃO INVÁLIDO");
            }

            Config.Initialize(config);

        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO NA FUNÇÃO \"ReadJson()\": {ex.Message}");
        }
    }


    public static void CheckLogFile()
    {
        if (!File.Exists(PathsService.LogPath))
        {
            File.Create(PathsService.LogPath).Dispose();
        }

        var fileInfo = new FileInfo(PathsService.LogPath);

        var bytes = fileInfo.Length;

        var mb = bytes / Math.Pow(1024, 2);

        if (mb < 5)
        {
            return;
        }

        File.Delete(PathsService.LogPath);

        File.Create(PathsService.LogPath).Dispose();
    }
    

    private static void CreateDefaultSettings(string jsonPath)
    {
        try
        {
            var configs = new ConfigDto
            {
                Apps =
                [
                    "AgileBits.1Password",
                    "Valve.Steam",
                    "Discord.Discord",
                    "Google.GoogleDrive",
                    "9N0866FS04W8",
                    "Logitech.GHUB",
                    "NZXT.CAM",
                    "Google.Chrome",
                    "Parsec.Parsec",
                    "OBSProject.OBSStudio",
                    "Guru3D.Afterburner",
                    "Guru3D.RTSS",
                    "Microsoft.DotNet.SDK.10",
                    "Git.Git",
                    "Axosoft.GitKraken",
                    "JetBrains.Toolbox"
                ],

                Tasks =
                [
                    new TaskConfig
                    {
                        Name = "AC_Controller",
                        ExecutablePath = @"AC_Controller\AC_Controller.exe",
                        Delay = 5
                    },
                    new TaskConfig
                    {
                        Name = "TempCleaner",
                        ExecutablePath = @"TempCleaner\TempCleaner.exe",
                        Delay = 10
                    },
                    new TaskConfig
                    {
                        Name = "CloudBackup",
                        ExecutablePath = @"CloudBackup\CloudBackup.exe",
                        Delay = 30
                    },
                    new TaskConfig
                    {
                        Name = "MyCalendar",
                        ExecutablePath = @"MyCalendar\MyCalendar.exe",
                        Delay = 5
                    },
                    new TaskConfig
                    {
                        Name = "InstantReplayChecker",
                        ExecutablePath = @"InstantReplayChecker\InstantReplayChecker.exe",
                        Delay = 5
                    },
                    new TaskConfig
                    {
                        Name = "PS3DiscordRichPresence",
                        ExecutablePath = @"PS3DISCORD\PS3DiscordRichPresence.exe",
                        Delay = 5
                    },
                    new TaskConfig
                    {
                        Name = "iRacingWheelSync",
                        ExecutablePath = @"iRacingWheelSync\iRacingWheelSync.exe",
                        Delay = 5
                    },
                    new TaskConfig
                    {
                        Name = "WindowsKeyBlocker",
                        ExecutablePath = @"WindowsKeyBlocker\WindowsKeyBlocker.exe",
                        Delay = 5
                    }
                ],

                BackupFolders =
                [
                    "AC Content Manager",
                    "Assetto Corsa",
                    "Assetto Corsa Competizione",
                    "Automobilista 2",
                    "iRacing",
                    "My Games",
                    "PCSX2",
                    "RaceLabApps"
                ],

                CloudBackupFolders =
                [
                    "Backups",
                    "Book do globis",
                    "Codigos",
                    "Contratos apartamentos",
                    "Fotos Steam",
                    "Instaladores",
                    "Jogos e emuladores",
                    "SCRIPTS",
                    "Vídeos",
                    "Wallpapers"
                ],

                CloudBackupPath = @"G:\Meu Drive\BackupCloud\",

                ExcludedFolders =
                [
                    "log",
                    "cache",
                    "replay",
                    "logs",
                    "caches",
                    "replays"
                ],

                FoldersToCreate =
                [
                    "C",
                    "C#",
                    "Python"
                ],

                Links =
                [
                    "https://www.amd.com/en/support/downloads/drivers.html/chipsets/am5/x670e.html",
                    "https://www.nvidia.com/pt-br/drivers/",
                    "https://psnp-plus.huskycode.dev/",
                    "https://www.tradingpaints.com/page/Install",
                    "https://racelab.app/",
                    "https://us.ugreen.com/pages/download"
                ]
            };

            var jsonWrite = JsonSerializer.Serialize(configs, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

            File.WriteAllText(jsonPath, jsonWrite);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO NA FUNÇÃO \"CreateDefaultSettings()\": {ex.Message}");
        }
    }


    public static bool IsAdmin()
    {
        try
        {
            var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO NA FUNÇÃO \"IsAdmin()\": {ex.Message}");
            return false;
        }
    }


    public static void ElevateToAdmin()
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = Process.GetCurrentProcess().MainModule!.FileName,
                UseShellExecute = true,
                Verb = "runas"
            };

            try
            {
                Process.Start(startInfo);
            }
            catch
            {
                Console.WriteLine("Permissão de administrador negada.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO NA FUNÇÃO \"ElevateToAdmin()\": {ex.Message}");
        }
    }
}