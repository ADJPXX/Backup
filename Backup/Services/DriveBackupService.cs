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

                    LogService.AddLog($"Rocket League STATUS: {rocketLeagueStatus.Message}");
                    
                    log.AppendLine($"Rocket League STATUS: {rocketLeagueStatus.Message}");

                    if (!string.IsNullOrEmpty(rocketLeagueStatus.StandardError))
                    {
                        LogService.AddLog($"Rocket League ERRO: {rocketLeagueStatus.StandardError}");
                        
                        log.AppendLine($"Rocket League ERRO: {rocketLeagueStatus.StandardError}");
                    }
                    
                    continue;
                }

                var backupFoldersStatus = await RobocopyService.CopyAsync($"\"{directory}\" \"{PathsService.BackupDrive}{folderName}\" /E /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");
                
                LogService.AddLog($"{folderName} STATUS: {backupFoldersStatus.Message}");
                
                log.AppendLine($"{folderName} STATUS: {backupFoldersStatus.Message}");

                if (string.IsNullOrEmpty(backupFoldersStatus.StandardError))
                {
                    continue;
                }
                
                LogService.AddLog($"{folderName} ERRO: {backupFoldersStatus.StandardError}");
                
                log.AppendLine($"{folderName} ERRO: {backupFoldersStatus.StandardError}");
            }
        }
        catch (Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"DocumentsBackupAsync()\": {ex.Message}");
        }
    }


    private static async Task ScriptsBackupAsync(StringBuilder log=null)
    {
        try
        {
            if (Directory.Exists(PathsService.ScriptsFolderInC))
            {
                var scriptsFolderStatus = await RobocopyService.CopyAsync($"\"{PathsService.ScriptsFolderInC}\" \"{PathsService.ScriptsFolderInD}\" /E /COPY:DAT /R:3 /W:5");

                LogService.AddLog($"SCRIPTS STATUS: {scriptsFolderStatus.Message}");

                log?.AppendLine($"SCRIPTS STATUS: {scriptsFolderStatus.Message}");

                if (!string.IsNullOrEmpty(scriptsFolderStatus.StandardError))
                {
                    LogService.AddLog($"SCRIPTS ERRO: {scriptsFolderStatus.StandardError}");

                    log?.AppendLine($"SCRIPTS ERRO: {scriptsFolderStatus.StandardError}");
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
                    
                    LogService.AddLog($"{folderName} STATUS: {repositoriesStatus.Message}");
                    
                    log.AppendLine($"{folderName} STATUS: {repositoriesStatus.Message}");

                    if (string.IsNullOrEmpty(repositoriesStatus.StandardError))
                    {
                        continue;
                    }
                    
                    LogService.AddLog($"{folderName} ERRO: {repositoriesStatus.StandardError}");
                        
                    log.AppendLine($"{folderName} ERRO: {repositoriesStatus.StandardError}");
                }

                if (Directory.Exists(PathsService.DotGithubSource))
                {
                    var dotGitStatus = await RobocopyService.CopyAsync($"\"{PathsService.DotGithubSource}\" \"{PathsService.DotGithubDestination}\" /E /COPY:DAT /R:3 /W:5");
                    
                    LogService.AddLog($".github STATUS: {dotGitStatus.Message}");
                    
                    log.AppendLine($".github STATUS: {dotGitStatus.Message}");

                    if (!string.IsNullOrEmpty(dotGitStatus.StandardError))
                    {
                        LogService.AddLog($".github ERRO: {dotGitStatus.StandardError}");
                    
                        log.AppendLine($".github ERRO: {dotGitStatus.StandardError}");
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
                    
                    LogService.AddLog($".gitignore STATUS: {gitignoreStatus.Message}");
                    
                    log.AppendLine($".gitignore STATUS: {gitignoreStatus.Message}");

                    if (!string.IsNullOrEmpty(gitignoreStatus.StandardError))
                    {
                        LogService.AddLog($".gitignore ERRO: {gitignoreStatus.StandardError}");
                    
                        log.AppendLine($".gitignore ERRO: {gitignoreStatus.StandardError}");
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
                
                LogService.AddLog($"DaVinci Resolve STATUS: {daVinciStatus.Message}");
                    
                log.AppendLine($"DaVinci Resolve STATUS: {daVinciStatus.Message}");

                if (!string.IsNullOrEmpty(daVinciStatus.StandardError))
                {
                    LogService.AddLog($"Blackmagic Design ERRO: {daVinciStatus.StandardError}");
                    
                    log.AppendLine($"Blackmagic Design ERRO: {daVinciStatus.StandardError}");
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
                
                LogService.AddLog($"obs-studio STATUS: {obsStatus.Message}");
                    
                log.AppendLine($"obs-studio STATUS: {obsStatus.Message}");

                if (!string.IsNullOrEmpty(obsStatus.StandardError))
                {
                    LogService.AddLog($"obs-studio ERRO: {obsStatus.StandardError}");
                    
                    log.AppendLine($"obs-studio ERRO: {obsStatus.StandardError}");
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
                
                LogService.AddLog($"DuckStation STATUS: {duckStationStatus.Message}");
                    
                log.AppendLine($"DuckStation STATUS: {duckStationStatus.Message}");

                if (!string.IsNullOrEmpty(duckStationStatus.StandardError))
                {
                    LogService.AddLog($"DuckStation ERRO: {duckStationStatus.StandardError}");
                    
                    log.AppendLine($"DuckStation ERRO: {duckStationStatus.StandardError}");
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
            
            LogService.AddLog($"Cs cfg STATUS: {csCfgStatus.Message}");
                    
            log.AppendLine($"Cs cfg STATUS: {csCfgStatus.Message}");
            
            if (!string.IsNullOrEmpty(csCfgStatus.StandardError))
            {
                LogService.AddLog($"Cs cfg ERRO: {csCfgStatus.StandardError}");
                    
                log.AppendLine($"Cs cfg ERRO: {csCfgStatus.StandardError}");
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
            if (!File.Exists(Path.Combine(PathsService.IracingInC, "_useSteam.txt")))
            {
                LogService.AddLog($"O ARQUIVO \"_useSteam.txt\" NÃO FOI ENCONTRADO NO CAMINHO: {PathsService.IracingInC}");

                log.AppendLine($"O ARQUIVO \"_useSteam.txt\" NÃO FOI ENCONTRADO NO CAMINHO: {PathsService.IracingInC}");

                return;
            }

            var iRacingStatus = await RobocopyService.CopyAsync($"\"{PathsService.IracingInC}\" \"{PathsService.IracingInD}\" _useSteam.txt /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");

            LogService.AddLog($"iRacing Local STATUS: {iRacingStatus.Message}");

            log.AppendLine($"iRacing Local STATUS: {iRacingStatus.Message}");

            if (!string.IsNullOrEmpty(iRacingStatus.StandardError))
            {
                LogService.AddLog($"iRacing Local ERRO: {iRacingStatus.StandardError}");

                log.AppendLine($"iRacing Local ERRO: {iRacingStatus.StandardError}");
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

            LogService.AddLog($"LMU STATUS: {lmuStatus.Message}");

            log.AppendLine($"LMU STATUS: {lmuStatus.Message}");

            if (!string.IsNullOrEmpty(lmuStatus.StandardError))
            {
                LogService.AddLog($"LMU ERRO: {lmuStatus.StandardError}");

                log.AppendLine($"LMU ERRO: {lmuStatus.StandardError}");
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

            LogService.AddLog($"RaceLabAppData STATUS: {raceLabStatus.Message}");

            log.AppendLine($"RaceLabAppData STATUS: {raceLabStatus.Message}");

            if (!string.IsNullOrEmpty(raceLabStatus.StandardError))
            {
                LogService.AddLog($"RaceLabAppData ERRO: {raceLabStatus.StandardError}");

                log.AppendLine($"RaceLabAppData ERRO: {raceLabStatus.StandardError}");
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
            
            LogService.AddLog($"Tarkov STATUS: {tarkovStatus.Message}");
                    
            log.AppendLine($"Tarkov STATUS: {tarkovStatus.Message}");
            
            if (!string.IsNullOrEmpty(tarkovStatus.StandardError))
            {
                LogService.AddLog($"Tarkov ERRO: {tarkovStatus.StandardError}");
                    
                log.AppendLine($"Tarkov ERRO: {tarkovStatus.StandardError}");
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

            LogService.AddLog($"Afterburner STATUS: {afterburnerStatus.Message}");

            log.AppendLine($"Afterburner STATUS: {afterburnerStatus.Message}");

            if (!string.IsNullOrEmpty(afterburnerStatus.StandardError))
            {
                LogService.AddLog($"Afterburner ERRO: {afterburnerStatus.StandardError}");

                log.AppendLine($"Afterburner ERRO: {afterburnerStatus.StandardError}");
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

                LogService.AddLog($"Riva \"Profiles\" STATUS: {rivaProfilesStatus.Message}");

                log.AppendLine($"Riva \"Profiles\" STATUS: {rivaProfilesStatus.Message}");

                if (!string.IsNullOrEmpty(rivaProfilesStatus.StandardError))
                {
                    LogService.AddLog($"Riva \"Profiles\" ERRO: {rivaProfilesStatus.StandardError}");

                    log.AppendLine($"Riva \"Profiles\" ERRO: {rivaProfilesStatus.StandardError}");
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

                LogService.AddLog($"Riva \"Plugins\" STATUS: {rivaPluginsStatus.Message}");

                log.AppendLine($"Riva \"Plugins\" STATUS: {rivaPluginsStatus.Message}");

                if (!string.IsNullOrEmpty(rivaPluginsStatus.StandardError))
                {
                    LogService.AddLog($"Riva \"Plugins\" ERRO: {rivaPluginsStatus.StandardError}");

                    log.AppendLine($"Riva \"Plugins\" ERRO: {rivaPluginsStatus.StandardError}");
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

                LogService.AddLog($"NZXT CAM STATUS: {nzxtCamStatus.Message}");

                log.AppendLine($"NZXT CAM STATUS: {nzxtCamStatus.Message}");

                if (!string.IsNullOrEmpty(nzxtCamStatus.StandardError))
                {
                    LogService.AddLog($"NZXT CAM ERRO: {nzxtCamStatus.StandardError}");

                    log.AppendLine($"NZXT CAM ERRO: {nzxtCamStatus.StandardError}");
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

                LogService.AddLog($"TUDO copiado STATUS: {tudoCopiadoStatus.Message}");

                log.AppendLine($"TUDO copiado STATUS: {tudoCopiadoStatus.Message}");

                if (!string.IsNullOrEmpty(tudoCopiadoStatus.StandardError))
                {
                    LogService.AddLog($"TUDO copiado STATUS: {tudoCopiadoStatus.StandardError}");

                    log.AppendLine($"TUDO copiado STATUS: {tudoCopiadoStatus.StandardError}");
                }

                if (!tudoCopiadoStatus.Result.RobocopyReportedSucess)
                {
                    LogService.AddLog("A CÓPIA DE \"TUDO\" FALHOU, A MOVIMENTAÇÃO FOI CANCELADA.");

                    log.AppendLine("A CÓPIA DE \"TUDO\" FALHOU, A MOVIMENTAÇÃO FOI CANCELADA.");

                    return;
                }

                var tudoRecortadoStatus = await RobocopyService.CopyAsync($"\"{PathsService.TudoInDownloads}\" \"{PathsService.TudoCut}\" /E /MOVE /R:3 /W:5");
                
                LogService.AddLog($"TUDO recortado STATUS: {tudoRecortadoStatus.Message}");
                    
                log.AppendLine($"TUDO recortado STATUS: {tudoRecortadoStatus.Message}");

                if (!string.IsNullOrEmpty(tudoRecortadoStatus.StandardError))
                {
                    LogService.AddLog($"TUDO recortado ERRO: {tudoRecortadoStatus.StandardError}");
                    
                    log.AppendLine($"TUDO recortado ERRO: {tudoRecortadoStatus.StandardError}");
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
            
            LogService.AddLog($"Vídeos Gravados STATUS: {videosStatus.Message}");
                    
            log.AppendLine($"Vídeos Gravados STATUS: {videosStatus.Message}");

            if (!string.IsNullOrEmpty(videosStatus.StandardError))
            {
                LogService.AddLog($"Vídeos Gravados ERRO: {videosStatus.StandardError}");
                    
                log.AppendLine($"Vídeos Gravados ERRO: {videosStatus.StandardError}");
            }
        }
        catch (Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"VideosBackupAsync()\": {ex.Message}");
        }
    }
}