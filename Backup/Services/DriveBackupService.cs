using System.Text;
using Backup.Models;

namespace Backup.Services;

public static class DriveBackupService
{
    public static async Task<StringBuilder> MakeDriveBackupAsync()
    {
        var log = new StringBuilder();
        
        try
        {
            LogService.StartExecution("BACKUP");
            
            await DocumentsBackupAsync(log);

            await ScriptsBackupAsync(log);

            await RepositoriesBackupAsync(log);

            await DaVinciBackupAsync(log);

            await ObsBackupAsync(log);

            await DuckStationBackupAsync(log);

            await CsBackupAsync(log);

            await IracingBackupAsync(log);

            await LmuBackupAsync(log);

            await RaceLabBackupAsync(log);

            await TarkovBackupAsync(log);

            await AfterburnerBackupAsync(log);

            await RivaTunerBackupAsync(log);

            await NzxtCamBackupAsync(log);

            await TudoBackupAsync(log);

            await VideosBackupAsync(log);

            log.AppendLine("BACKUP CONCLUIDO");
            
            LogService.AddLog("BACKUP CONCLUIDO");
            
            LogService.EndExecution();
            
            return log;
        }
        catch (Exception ex)
        {
            return log.AppendLine($"ERRO NA FUNÇÃO \"MakeDriveBackupAsync()\": {ex.Message}");
        }
    }


    private static async Task DocumentsBackupAsync(StringBuilder log)
    {
        try
        {
            foreach (var folderName in Config.Configs.BackupFolders)
            {
                var directory = Path.Combine(PathsService.Documents, folderName);

                if (!Directory.Exists(directory))
                {
                    LogService.AddLog($"A PASTA \"{folderName}\" NÃO FOI ENCONTRADA NO CAMINHO \"{PathsService.Documents}\"");
                    
                    log.AppendLine($"A PASTA \"{folderName}\" NÃO FOI ENCONTRADA NO CAMINHO \"{PathsService.Documents}\"");

                    continue;
                }

                if (folderName.Equals("My Games", StringComparison.OrdinalIgnoreCase))
                {
                    var rocketLeagueStatus = await RobocopyService.CopyAsync($"\"{PathsService.RocketLeagueSource}\" \"{PathsService.RocketLeagueDestination}\" /E /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");

                    LogService.AddLog($"Rocket League STATUS: {rocketLeagueStatus.Item1}");
                    
                    log.AppendLine($"Rocket League STATUS: {rocketLeagueStatus.Item1}");

                    if (!string.IsNullOrEmpty(rocketLeagueStatus.Item2))
                    {
                        LogService.AddLog($"Rocket League ERRO: {rocketLeagueStatus.Item2}");
                        
                        log.AppendLine($"Rocket League ERRO: {rocketLeagueStatus.Item2}");
                    }
                    
                    continue;
                }

                var backupFoldersStatus = await RobocopyService.CopyAsync($"\"{directory}\" \"{PathsService.BackupDrive}{folderName}\" /E /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");
                
                LogService.AddLog($"{folderName} STATUS: {backupFoldersStatus.Item1}");
                
                log.AppendLine($"{folderName} STATUS: {backupFoldersStatus.Item1}");

                if (string.IsNullOrEmpty(backupFoldersStatus.Item2))
                {
                    continue;
                }
                
                LogService.AddLog($"{folderName} ERRO: {backupFoldersStatus.Item2}");
                
                log.AppendLine($"{folderName} ERRO: {backupFoldersStatus.Item2}");
            }
        }
        catch (Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"DocumentsBackupAsync()\": {ex.Message}");
        }
    }


    private static async Task ScriptsBackupAsync(StringBuilder? log=null)
    {
        try
        {
            if (Directory.Exists(PathsService.ScriptsFolderInC))
            {
                var scriptsFolderStatus = await RobocopyService.CopyAsync($"\"{PathsService.ScriptsFolderInC}\" \"{PathsService.ScriptsFolderInD}\" /E /COPY:DAT /R:3 /W:5");

                LogService.AddLog($"SCRIPTS STATUS: {scriptsFolderStatus.Item1}");

                log?.AppendLine($"SCRIPTS STATUS: {scriptsFolderStatus.Item1}");

                if (!string.IsNullOrEmpty(scriptsFolderStatus.Item2))
                {
                    LogService.AddLog($"SCRIPTS ERRO: {scriptsFolderStatus.Item2}");

                    log?.AppendLine($"SCRIPTS ERRO: {scriptsFolderStatus.Item2}");
                }
            }
            else
            {
                LogService.AddLog($"A PASTA \"SCRIPTS\" NÃO FOI ENCONTRADA NO CAMINHO: \"{PathsService.ScriptsFolderInC}\"");

                log?.AppendLine($"A PASTA \"SCRIPTS\" NÃO FOI ENCONTRADA NO CAMINHO: \"{PathsService.ScriptsFolderInC}\"");
            }

        }
        catch (Exception ex)
        {
            log?.AppendLine($"ERRO NA FUNÇÃO \"ScriptsBackupAsync()\": {ex.Message}");
        }
    }


    private static async Task RepositoriesBackupAsync(StringBuilder log)
    {
        try
        {
            if (!Directory.Exists(PathsService.RepositoriesPath))
            {
                LogService.AddLog($"A PASTA \"Repositories\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.RepositoriesPath}");
                
                log.AppendLine($"A PASTA \"Repositories\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.RepositoriesPath}");
            }
            else
            {
                foreach (var directory in Directory.GetDirectories(PathsService.RepositoriesPath))
                {
                    var folderName = Path.GetFileName(directory);

                    var repositoriesStatus = await RobocopyService.CopyAsync($"\"{directory}\" \"{PathsService.BackupCodes}{folderName}\" /E /COPY:DAT /R:3 /W:5");
                    
                    LogService.AddLog($"{folderName} STATUS: {repositoriesStatus.Item1}");
                    
                    log.AppendLine($"{folderName} STATUS: {repositoriesStatus.Item1}");

                    if (string.IsNullOrEmpty(repositoriesStatus.Item2))
                    {
                        continue;
                    }
                    
                    LogService.AddLog($"{folderName} ERRO: {repositoriesStatus.Item2}");
                        
                    log.AppendLine($"{folderName} ERRO: {repositoriesStatus.Item2}");
                }

                if (Directory.Exists(PathsService.DotGithubSource))
                {
                    var dotGitStatus = await RobocopyService.CopyAsync($"\"{PathsService.DotGithubSource}\" \"{PathsService.DotGithubDestination}\" /E /COPY:DAT /R:3 /W:5");
                    
                    LogService.AddLog($".github STATUS: {dotGitStatus.Item1}");
                    
                    log.AppendLine($".github STATUS: {dotGitStatus.Item1}");

                    if (!string.IsNullOrEmpty(dotGitStatus.Item2))
                    {
                        LogService.AddLog($".github ERRO: {dotGitStatus.Item2}");
                    
                        log.AppendLine($".github ERRO: {dotGitStatus.Item2}");
                    }
                }
                else
                {
                    LogService.AddLog($"A PASTA \".github\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.DotGithubSource}");
                    
                    log.AppendLine($"A PASTA \".github\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.DotGithubSource}");
                }

                if (File.Exists(Path.Combine(PathsService.CSharpDevDrive, ".gitignore")))
                {
                    var gitignoreStatus = await RobocopyService.CopyAsync($"\"{PathsService.CSharpDevDrive}\" \"{PathsService.CSharpBackup}\" .gitignore /COPY:DAT /R:3 /W:5");
                    
                    LogService.AddLog($".gitignore STATUS: {gitignoreStatus.Item1}");
                    
                    log.AppendLine($".gitignore STATUS: {gitignoreStatus.Item1}");

                    if (!string.IsNullOrEmpty(gitignoreStatus.Item2))
                    {
                        LogService.AddLog($".gitignore ERRO: {gitignoreStatus.Item2}");
                    
                        log.AppendLine($".gitignore ERRO: {gitignoreStatus.Item2}");
                    }
                }
                else
                {
                    LogService.AddLog($"O ARQUIVO \".gitignore\" NÃO FOI ENCONTRADO NO CAMINHO: {PathsService.CSharpDevDrive}");
                    
                    log.AppendLine($"O ARQUIVO \".gitignore\" NÃO FOI ENCONTRADO NO CAMINHO: {PathsService.CSharpDevDrive}");
                }
            }
        }
        catch (Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"RepositoriesBackupAsync()\": {ex.Message}");
        }
    }


    private static async Task DaVinciBackupAsync(StringBuilder log)
    {
        try
        {
            if (Directory.Exists(PathsService.DavinciSource))
            {
                var daVinciStatus = await RobocopyService.CopyAsync($"\"{PathsService.DavinciSource}\" \"{PathsService.DavinciDestination}\" /E /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");
                
                LogService.AddLog($"DaVinci Resolve STATUS: {daVinciStatus.Item1}");
                    
                log.AppendLine($"DaVinci Resolve STATUS: {daVinciStatus.Item1}");

                if (!string.IsNullOrEmpty(daVinciStatus.Item2))
                {
                    LogService.AddLog($"Blackmagic Design ERRO: {daVinciStatus.Item2}");
                    
                    log.AppendLine($"Blackmagic Design ERRO: {daVinciStatus.Item2}");
                }
            }
            else
            {
                LogService.AddLog($"A PASTA \"Blackmagic Design\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.DavinciSource}");
                
                log.AppendLine($"A PASTA \"Blackmagic Design\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.DavinciSource}");
            }
        }
        catch (Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"DaVinciBackupAsync()\": {ex.Message}");
        }
    }


    private static async Task ObsBackupAsync(StringBuilder log)
    {
        try
        { 
            if (Directory.Exists(PathsService.ObsSource))
            {
                var obsStatus = await RobocopyService.CopyAsync($"\"{PathsService.ObsSource}\" \"{PathsService.ObsDestination}\" /E /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");
                
                LogService.AddLog($"obs-studio STATUS: {obsStatus.Item1}");
                    
                log.AppendLine($"obs-studio STATUS: {obsStatus.Item1}");

                if (!string.IsNullOrEmpty(obsStatus.Item2))
                {
                    LogService.AddLog($"obs-studio ERRO: {obsStatus.Item2}");
                    
                    log.AppendLine($"obs-studio ERRO: {obsStatus.Item2}");
                }
            }
            else
            {
                LogService.AddLog($"A PASTA \"obs-studio\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.ObsSource}");
                
                log.AppendLine($"A PASTA \"obs-studio\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.ObsSource}");
            }
        }
        catch(Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"ObsBackupAsync()\": {ex.Message}");
        }
    }


    private static async Task DuckStationBackupAsync(StringBuilder log)
    {
        try
        {
            if (Directory.Exists(PathsService.DuckStationSource))
            {
                var duckStationStatus = await RobocopyService.CopyAsync($"\"{PathsService.DuckStationSource}\" \"{PathsService.DuckStationDestination}\" /E /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");
                
                LogService.AddLog($"DuckStation STATUS: {duckStationStatus.Item1}");
                    
                log.AppendLine($"DuckStation STATUS: {duckStationStatus.Item1}");

                if (!string.IsNullOrEmpty(duckStationStatus.Item2))
                {
                    LogService.AddLog($"DuckStation ERRO: {duckStationStatus.Item2}");
                    
                    log.AppendLine($"DuckStation ERRO: {duckStationStatus.Item2}");
                }
            }
            else
            {
                LogService.AddLog($"A PASTA \"DuckStation\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.DuckStationSource}");
                
                log.AppendLine($"A PASTA \"DuckStation\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.DuckStationSource}");
            }
        }
        catch (Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"DuckStationBackupAsync()\": {ex.Message}");
        }
    }


    private static async Task CsBackupAsync(StringBuilder log)
    {
        try
        {
            if (!Directory.Exists(PathsService.CsInC))
            {
                LogService.AddLog($"A PASTA \"cfg\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.CsInC}");
                
                log.AppendLine($"A PASTA \"cfg\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.CsInC}");

                return;
            }
            
            var csCfgStatus = await RobocopyService.CopyAsync($"\"{PathsService.CsInC}\" \"{PathsService.CsInD}\" *.cfg /COPY:DAT /R:3 /W:5");
            
            LogService.AddLog($"Cs cfg STATUS: {csCfgStatus.Item1}");
                    
            log.AppendLine($"Cs cfg STATUS: {csCfgStatus.Item1}");
            
            if (!string.IsNullOrEmpty(csCfgStatus.Item2))
            {
                LogService.AddLog($"Cs cfg ERRO: {csCfgStatus.Item2}");
                    
                log.AppendLine($"Cs cfg ERRO: {csCfgStatus.Item2}");
            }
        }
        catch (Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"CSBackupAsync()\": {ex.Message}");
        }
    }


    private static async Task IracingBackupAsync(StringBuilder log)
    {
        try
        {
            if (!Directory.Exists(PathsService.IracingInC))
            {
                LogService.AddLog($"O ARQUIVO \"_useSteam.txt\" NÃO FOI ENCONTRADO NO CAMINHO: {PathsService.IracingInC}");

                log.AppendLine($"O ARQUIVO \"_useSteam.txt\" NÃO FOI ENCONTRADO NO CAMINHO: {PathsService.IracingInC}");

                return;
            }

            var lmuStatus = await RobocopyService.CopyAsync($"\"{PathsService.IracingInC}\" \"{PathsService.IracingInD}\" _useSteam.txt /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");

            LogService.AddLog($"iRacing Local STATUS: {lmuStatus.Item1}");

            log.AppendLine($"iRacing Local STATUS: {lmuStatus.Item1}");

            if (!string.IsNullOrEmpty(lmuStatus.Item2))
            {
                LogService.AddLog($"iRacing Local ERRO: {lmuStatus.Item2}");

                log.AppendLine($"iRacing Local ERRO: {lmuStatus.Item2}");
            }
        }
        catch (Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"LmuBackupAsync()\": {ex.Message}");
        }
    }


    private static async Task LmuBackupAsync(StringBuilder log)
    {
        try
        {
            if (!Directory.Exists(PathsService.LmuInC))
            {
                LogService.AddLog($"A PASTA \"UserData\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.LmuInC}");

                log.AppendLine($"A PASTA \"UserData\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.LmuInC}");

                return;
            }

            var lmuStatus = await RobocopyService.CopyAsync($"\"{PathsService.LmuInC}\" \"{PathsService.LmuInD}\" /E /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");

            LogService.AddLog($"LMU STATUS: {lmuStatus.Item1}");

            log.AppendLine($"LMU STATUS: {lmuStatus.Item1}");

            if (!string.IsNullOrEmpty(lmuStatus.Item2))
            {
                LogService.AddLog($"LMU ERRO: {lmuStatus.Item2}");

                log.AppendLine($"LMU ERRO: {lmuStatus.Item2}");
            }
        }
        catch (Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"LmuBackupAsync()\": {ex.Message}");
        }
    }


    private static async Task RaceLabBackupAsync(StringBuilder log)
    {
        try
        {
            if (!Directory.Exists(PathsService.RaceLabInC))
            {
                LogService.AddLog($"A PASTA \"racelabapps\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.RaceLabInC}");

                log.AppendLine($"A PASTA \"racelabapps\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.RaceLabInC}");

                return;
            }

            var raceLabStatus = await RobocopyService.CopyAsync($"\"{PathsService.RaceLabInC}\" \"{PathsService.RaceLabInD}\" *.json /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");

            LogService.AddLog($"RaceLabAppData STATUS: {raceLabStatus.Item1}");

            log.AppendLine($"RaceLabAppData STATUS: {raceLabStatus.Item1}");

            if (!string.IsNullOrEmpty(raceLabStatus.Item2))
            {
                LogService.AddLog($"RaceLabAppData ERRO: {raceLabStatus.Item2}");

                log.AppendLine($"RaceLabAppData ERRO: {raceLabStatus.Item2}");
            }
        }
        catch (Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"RaceLabBackupAsync()\": {ex.Message}");
        }
    }


    private static async Task TarkovBackupAsync(StringBuilder log)
    {
        try
        {
            if (!Directory.Exists(PathsService.TarkovInC))
            {
                LogService.AddLog($"A PASTA \"Settings\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.TarkovInC}");
                
                log.AppendLine($"A PASTA \"Settings\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.TarkovInC}");

                return;
            }
            
            var tarkovStatus = await RobocopyService.CopyAsync($"\"{PathsService.TarkovInC}\" \"{PathsService.TarkovInD}\" *.ini /COPY:DAT /R:3 /W:5");
            
            LogService.AddLog($"Tarkov STATUS: {tarkovStatus.Item1}");
                    
            log.AppendLine($"Tarkov STATUS: {tarkovStatus.Item1}");
            
            if (!string.IsNullOrEmpty(tarkovStatus.Item2))
            {
                LogService.AddLog($"Tarkov ERRO: {tarkovStatus.Item2}");
                    
                log.AppendLine($"Tarkov ERRO: {tarkovStatus.Item2}");
            }
        }
        catch (Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"TarkovBackupAsync()\": {ex.Message}");
        }
    }


    private static async Task AfterburnerBackupAsync(StringBuilder log)
    {
        try
        {
            if (!Directory.Exists(PathsService.AfterburnerInC))
            {
                LogService.AddLog($"A PASTA \"Profiles\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.AfterburnerInC}");

                log.AppendLine($"A PASTA \"Profiles\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.AfterburnerInC}");

                return;
            }

            var afterburnerStatus = await RobocopyService.CopyAsync($"\"{PathsService.AfterburnerInC}\" \"{PathsService.AfterburnerInD}\" /E /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");

            LogService.AddLog($"Afterburner STATUS: {afterburnerStatus.Item1}");

            log.AppendLine($"Afterburner STATUS: {afterburnerStatus.Item1}");

            if (!string.IsNullOrEmpty(afterburnerStatus.Item2))
            {
                LogService.AddLog($"Afterburner ERRO: {afterburnerStatus.Item2}");

                log.AppendLine($"Afterburner ERRO: {afterburnerStatus.Item2}");
            }
        }
        catch (Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"AfterburnerBackupAsync()\": {ex.Message}");
        }
    }


    private static async Task RivaTunerBackupAsync(StringBuilder log)
    {
        try
        {
            // PROFILES FOLDER COPY
            if (!Directory.Exists(PathsService.RivaProfilesInC))
            {
                LogService.AddLog($"A PASTA \"Profiles\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.RivaProfilesInC}");

                log.AppendLine($"A PASTA \"Profiles\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.RivaProfilesInC}");
            }

            else
            {
                var rivaProfilesStatus = await RobocopyService.CopyAsync(
                    $"\"{PathsService.RivaProfilesInC}\" \"{PathsService.RivaProfilesInD}\" /E /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");

                LogService.AddLog($"Riva \"Profiles\" STATUS: {rivaProfilesStatus.Item1}");

                log.AppendLine($"Riva \"Profiles\" STATUS: {rivaProfilesStatus.Item1}");

                if (!string.IsNullOrEmpty(rivaProfilesStatus.Item2))
                {
                    LogService.AddLog($"Riva \"Profiles\" ERRO: {rivaProfilesStatus.Item2}");

                    log.AppendLine($"Riva \"Profiles\" ERRO: {rivaProfilesStatus.Item2}");
                }
            }

            // PLUGINS FOLDER COPY
            if (!Directory.Exists(PathsService.RivaPluginsInC))
            {
                LogService.AddLog($"A PASTA \"Plugins\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.RivaPluginsInC}");

                log.AppendLine($"A PASTA \"Plugins\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.RivaPluginsInC}");
            }

            else
            {
                var rivaPluginsStatus = await RobocopyService.CopyAsync($"\"{PathsService.RivaPluginsInC}\" \"{PathsService.RivaPluginsInD}\" /E /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");

                LogService.AddLog($"Riva \"Plugins\" STATUS: {rivaPluginsStatus.Item1}");

                log.AppendLine($"Riva \"Plugins\" STATUS: {rivaPluginsStatus.Item1}");

                if (!string.IsNullOrEmpty(rivaPluginsStatus.Item2))
                {
                    LogService.AddLog($"Riva \"Plugins\" ERRO: {rivaPluginsStatus.Item2}");

                    log.AppendLine($"Riva \"Plugins\" ERRO: {rivaPluginsStatus.Item2}");
                }
            }
        }
        catch (Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"RivaTunerBackupAsync()\": {ex.Message}");
        }
    }


    private static async Task NzxtCamBackupAsync(StringBuilder log)
    {
        try
        {
            if (!Directory.Exists(PathsService.NzxtCamInC))
            {
                LogService.AddLog($"A PASTA \"NZXT CAM\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.NzxtCamInC}");

                log.AppendLine($"A PASTA \"NZXT CAM\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.NzxtCamInC}");
            }

            else
            {
                var nzxtCamStatus = await RobocopyService.CopyAsync($"\"{PathsService.NzxtCamInC}\" \"{PathsService.NzxtCamInD}\" /E /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");

                LogService.AddLog($"NZXT CAM STATUS: {nzxtCamStatus.Item1}");

                log.AppendLine($"NZXT CAM STATUS: {nzxtCamStatus.Item1}");

                if (!string.IsNullOrEmpty(nzxtCamStatus.Item2))
                {
                    LogService.AddLog($"NZXT CAM ERRO: {nzxtCamStatus.Item2}");

                    log.AppendLine($"NZXT CAM ERRO: {nzxtCamStatus.Item2}");
                }
            }
        }
        catch (Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"NzxtCamBackupAsync()\": {ex.Message}");
        }
    }


    private static async Task TudoBackupAsync(StringBuilder log)
    {
        try
        {
            if (Directory.Exists(PathsService.TudoInDownloads))
            {
                var tudoCopiadoStatus = await RobocopyService.CopyAsync($"\"{PathsService.TudoInDownloads}\" \"{PathsService.TudoCopied}\" /E /COPY:DAT /R:3 /W:5");

                LogService.AddLog($"TUDO copiado STATUS: {tudoCopiadoStatus.Item1}");

                log.AppendLine($"TUDO copiado STATUS: {tudoCopiadoStatus.Item1}");

                if (!string.IsNullOrEmpty(tudoCopiadoStatus.Item2))
                {
                    LogService.AddLog($"TUDO copiado STATUS: {tudoCopiadoStatus.Item2}");

                    log.AppendLine($"TUDO copiado STATUS: {tudoCopiadoStatus.Item2}");
                }

                var tudoRecortadoStatus = await RobocopyService.CopyAsync($"\"{PathsService.TudoInDownloads}\" \"{PathsService.TudoCut}\" /E /MOVE /R:3 /W:5");
                
                LogService.AddLog($"TUDO recortado STATUS: {tudoRecortadoStatus.Item1}");
                    
                log.AppendLine($"TUDO recortado STATUS: {tudoRecortadoStatus.Item1}");

                if (!string.IsNullOrEmpty(tudoRecortadoStatus.Item2))
                {
                    LogService.AddLog($"TUDO recortado ERRO: {tudoRecortadoStatus.Item2}");
                    
                    log.AppendLine($"TUDO recortado ERRO: {tudoRecortadoStatus.Item2}");
                }
            }
            else
            {
                LogService.AddLog($"A PASTA \"TUDO\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.TudoInDownloads}");
                
                log.AppendLine($"A PASTA \"TUDO\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.TudoInDownloads}");
            }
        }
        catch (Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"TudoBackupAsync()\": {ex.Message}");
        }
    }
    
    
    private static async Task VideosBackupAsync(StringBuilder log)
    {
        try
        {
            var (videosExists, yesNo) = DirectoryService.VideosExists();

            if (!videosExists)
            {
                if (yesNo)
                {
                    LogService.AddLog("VÍDEOS ENCONTRADOS MAS O USUÁRIO NÃO QUIS FAZER BACKUP");
                    
                    log.AppendLine("VÍDEOS ENCONTRADOS MAS O USUÁRIO NÃO QUIS FAZER BACKUP");

                    return;
                }
               
                LogService.AddLog("NÃO EXISTEM VÍDEOS PARA FAZER BACKUP");
                
                log.AppendLine("NÃO EXISTEM VÍDEOS PARA FAZER BACKUP");
                
                return;
            }

            var videosStatus = await RobocopyService.CopyAsync($"\"{PathsService.VideosGravadosInVideos}\" \"{PathsService.VideosGravadosInDrive}\" /E /COPY:DAT /R:3 /W:5");
            
            LogService.AddLog($"Vídeos Gravados STATUS: {videosStatus.Item1}");
                    
            log.AppendLine($"Vídeos Gravados STATUS: {videosStatus.Item1}");

            if (!string.IsNullOrEmpty(videosStatus.Item2))
            {
                LogService.AddLog($"Vídeos Gravados ERRO: {videosStatus.Item2}");
                    
                log.AppendLine($"Vídeos Gravados ERRO: {videosStatus.Item2}");
            }
        }
        catch (Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"VideosBackupAsync()\": {ex.Message}");
        }
    }
}