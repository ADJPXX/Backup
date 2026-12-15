namespace Backup.Services;

public static class MenuService
{
    public static async Task MenuAsync()
    {
        try
        {
            while (true)
            {
                var option = ConsoleService.ReadInt(
                    "\nDIGITE O QUE QUER FAZER\n[ 0 ]SAIR\n[ 1 ]FAZER BACKUP PARA O DRIVE\n[ 2 ]FAZER BACKUP PARA A NUVEM\n[ 3 ]RESTAURAR BACKUP\n[ 4 ]CRIAR DIRETÓRIO\n[ 5 ]INSTALAR PACOTES\n[ 6 ]ORDENAR PASTAS DO HD\n[ 7 ]ABRIR LINKS PARA DOWNLOAD DE DRIVERS\nSua opção: ");

                Console.Clear();

                if (option == 0)
                {
                    break;
                }

                var driveExists = DriveService.DevDriveExists();

                if (!driveExists)
                {
                    continue;
                }

                switch (option)
                {
                    case 1:
                    {
                        var result = await DriveBackupService.MakeDriveBackupAsync();

                        Console.WriteLine(result);
                        break;
                    }

                    case 2:
                    {
                        var result = await CloudBackupService.MakeCloudBackupAsync();

                        Console.WriteLine(result);
                        break;
                    }

                    case 3:
                    {
                        var result = await RestoreBackupService.RestoreBackupAsync();

                        Console.WriteLine(result);
                        break;
                    }

                    case 4:
                    {
                        var result = DirectoryService.CreateDirectories();

                        Console.WriteLine(result);
                        break;
                    }

                    case 5:
                    {
                        var wingetExists = WingetService.WingetExists();

                        if (wingetExists)
                        {
                            var result = WingetService.InstallPackages();

                            Console.WriteLine(result);
                        }
                        else
                        {
                            WingetService.InstallWinget();
                        }

                        break;
                    }

                    case 6:
                    {
                        foreach (var folder in Directory.EnumerateDirectories(PathsService.Cs2Path, "*", SearchOption.AllDirectories))
                        {
                            DirectoryService.SetFolderSort(folder);
                        }

                        foreach (var folder in Directory.EnumerateDirectories(PathsService.RocketLeaguePath, "*", SearchOption.AllDirectories))
                        {
                            DirectoryService.SetFolderSort(folder);
                        }

                        break;
                    }

                    case 7:
                    {
                        BrowserService.OpenLinks();
                        break;
                    }

                    default:
                    {
                        Console.WriteLine("Opção inválida.");
                        break;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO NA FUNÇÃO \"MenuAsync()\": {ex.Message}");
        }
    }


    public static async Task MenuTasksAsync()
    {
        var check = false;

        while (true)
        {
            Console.WriteLine("APERTE ENTER PARA RESTAURAR A PASTA \"SCRIPTS\" DO DISCO DE BACKUP E FAZER UMA NOVA TENTATIVA DE CRIAR A TAREFA.");

            Console.ReadKey();

            await RestoreBackupService.ScriptsBackupAsync();

            Console.Clear();

            var taskPathExists = SchedulerService.CheckTasks();

            if (taskPathExists)
            {
                continue;
            }

            while(true)
            {
                var option = ConsoleService.ReadString("S para seguir ao menu, N para restaurar SCRIPTS: ").ToUpperInvariant();

                if (option == "S")
                {
                    return;
                }

                if (option != "N")
                {
                    Console.WriteLine("Digite \"S\" ou \"N\"");

                    continue;
                }

                await RestoreBackupService.ScriptsBackupAsync();

                if(SchedulerService.CheckTasks())
                {
                    return;
                }
            }
        }
    }
}