using System.Diagnostics;
using Backup.Models;

namespace Backup.Services;

public static class WingetService
{
    public static bool WingetExists()
    {
        try
        {
            var startInfo = Process.Start(new ProcessStartInfo
            {
                FileName = "where",
                Arguments = "winget",
                RedirectStandardOutput = true,
                UseShellExecute = false
            });

            startInfo?.WaitForExit();

            return startInfo?.ExitCode == 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO NA FUNÇÃO \"WingetExists()\": {ex.Message}");
            return false;
        }
    }


    public static void InstallWinget()
    {
        try
        {
            while (true)
            {
                var option = ConsoleService.ReadString("DIGITE \"S\" PARA SIM E \"N\" PARA NÃO\nO SISTEMA NÃO POSSUI O INSTALADOR, DESEJA INSTALAR PARA QUE SEJA POSSÍVEL INSTALAR OS PACOTES?\nAO ESCOLHER SIM, O DOWNLOAD IRÁ INICIAR PELO SEU NAVEGADOR\nSua escolha: ").ToUpper();

                switch (option)
                {
                    case "S" or "SIM":
                    {
                        try
                        {
                            Process.Start(new ProcessStartInfo
                            {
                                FileName = "https://aka.ms/getwinget",
                                UseShellExecute = true
                            });
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"ERRO AO BAIXAR O INSTALADOR. ERRO {ex.Message}");
                        }

                        return;
                    }

                    case "N" or "NAO":
                    {
                        return;
                    }

                    default:
                    {
                        Console.Clear();
                        Console.WriteLine("Opção inválida, tente novamente.\n");
                        continue;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO NA FUNÇÃO \"InstallWinget()\": {ex.Message}");
        }
    }


    public static string InstallPackages()
    {
        try
        {
            foreach (var app in Config.Configs.Apps)
            {
                var startInfo = Process.Start(new ProcessStartInfo
                {
                    FileName = "winget",
                    Arguments = $"install {app} --silent --accept-package-agreements --accept-source-agreements"
                });

                startInfo?.WaitForExit();
            }

            return "APLICATIVOS INSTALADOS COM SUCESSO.";
        }
        catch (Exception ex)
        {
            return $"ERRO NA FUNÇÃO \"InstallPackages()\": {ex.Message}";
        }
    }


    public static void UninstallOneDrive()
    {
        try
        {
            var uninstall = Process.Start(new ProcessStartInfo
            {
                FileName = "winget",
                Arguments = "uninstall --id Microsoft.OneDrive --exact --source winget --silent --accept-source-agreements"
            });

            uninstall?.WaitForExit();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO NA FUNÇÃO \"UninstallOneDrive()\": {ex.Message}\n\nAPERTE ENTER PARA CONTINUAR");
            Console.ReadKey();
        }
    }
}