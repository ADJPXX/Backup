using Backup.Models;
using Microsoft.Win32.TaskScheduler; // dotnet add package TaskScheduler

namespace Backup.Services;

public static class SchedulerService
{
    public static bool CheckTasks()
    {
        var allTasksReady = true;

        try
        {
            List<TaskConfig> nonExistentTasks = [];

            foreach (var task in Config.Configs.Tasks)
            {
                if (!TaskExists(task.Name, task.ExecutablePath))
                {
                    nonExistentTasks.Add(task);
                }
            }

            if (nonExistentTasks.Count == 0)
            {
                return true;
            }

            foreach (var task in nonExistentTasks)
            {
                try
                {
                    if (!TaskPathExists(task))
                    {
                        Console.WriteLine($"Executável não encontrado: {task.ExecutablePath}");

                        allTasksReady = false;

                        continue;
                    }

                    if(!CreateTask(task))
                    {
                        allTasksReady = false;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Não foi possivel criar a tarefa {task.Name}. Erro: {ex.Message}");

                    allTasksReady = false;
                }
            }

            return allTasksReady;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO NA FUNÇÃO \"CheckTasks()\": {ex.Message}");

            return false;
        }
    }


    private static bool TaskExists(string taskName, string taskExecutablePath)
    {
        using TaskService taskService = new();

        var task = taskService.GetTask(taskName);

        if (task is null)
        {
            return false;
        }

        var execAction = task.Definition.Actions.OfType<ExecAction>().FirstOrDefault();

        var expectedPath = Path.Combine(PathsService.ScriptsFolderInC, taskExecutablePath);

        return execAction is not null && File.Exists(expectedPath) && string.Equals(execAction.Path, expectedPath, StringComparison.OrdinalIgnoreCase);
    }


    private static bool TaskPathExists(TaskConfig task)
    {
        return File.Exists(Path.Combine(PathsService.ScriptsFolderInC, task.ExecutablePath));
    }


    private static bool CreateTask(TaskConfig task)
    {
        try
        {
            using TaskService taskService = new();

            var td = taskService.NewTask();

            // Informações
            td.RegistrationInfo.Author = Environment.UserName;
            td.RegistrationInfo.Description = task.Name;

            // Executar com privilégios mais altos
            td.Principal.RunLevel = TaskRunLevel.Highest;

            // Configurações
            td.Settings.MultipleInstances = TaskInstancesPolicy.IgnoreNew;
            td.Settings.AllowDemandStart = true;
            td.Settings.Enabled = true;
            td.Settings.Hidden = false;
            td.Settings.StartWhenAvailable = false;
            td.Settings.RunOnlyIfIdle = false;
            td.Settings.RunOnlyIfNetworkAvailable = false;
            td.Settings.DisallowStartIfOnBatteries = false;
            td.Settings.StopIfGoingOnBatteries = false;
            td.Settings.ExecutionTimeLimit = TimeSpan.Zero;

            if (task.Delay < 5)
            {
                task.Delay = 5;
            }

            // Trigger
            var trigger = new LogonTrigger
            {
                Delay = TimeSpan.FromSeconds(task.Delay)
            };

            td.Triggers.Add(trigger);

            // Executável
            td.Actions.Add(new ExecAction(Path.Combine(PathsService.ScriptsFolderInC, task.ExecutablePath)));

            // Registrar tarefa
            taskService.RootFolder.RegisterTaskDefinition(task.Name, td, TaskCreation.CreateOrUpdate, null, null, TaskLogonType.InteractiveToken);

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO NA FUNÇÃO \"CreateTask()\": {ex.Message}");

            return false;
        }
    }
}