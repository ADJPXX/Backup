using System.Text;
using Backup.Models;

namespace Backup.Services;

public static class RestoreBackupService
{
    public static async Task<StringBuilder> RestoreBackupAsync()
    {
        var log = new StringBuilder();
        
        try
        {
            LogService.StartExecution("RESTAURAR");
            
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

            log.AppendLine("RESTAURAÇÃO DE BACKUP CONCLUIDA");
            
            LogService.AddLog("RESTAURAÇÃO DE BACKUP CONCLUIDA");
            
            LogService.EndExecution();
            
            return log;
        }
        catch (Exception ex)
        {
            return log.AppendLine($"ERRO NA FUNÇÃO \"RestoreBackupAsync()\": {ex.Message}");
        }
    }


    private static async Task DocumentsBackupAsync(StringBuilder log)
    {
        try
        {
            foreach (var folderName in Config.Configs.BackupFolders)
            {
                var directory = Path.Combine(PathsService.BackupDrive, folderName);

                if (!Directory.Exists(directory))
                {
                    LogService.AddLog($"A PASTA \"{folderName}\" NÃO FOI ENCONTRADA NO CAMINHO: \"{PathsService.BackupDrive}\"");
                    
                    log.AppendLine($"A PASTA \"{folderName}\" NÃO FOI ENCONTRADA NO CAMINHO: \"{PathsService.BackupDrive}\"");
                    
                    continue;
                }

                var backupFoldersStatus = await RobocopyService.CopyAsync($"\"{directory}\" \"{PathsService.Documents}\\{folderName}\" /E /COPY:DAT /R:3 /W:5");
                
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


    public static async Task ScriptsBackupAsync(StringBuilder log=null)
    {
        try
        {
            if (Directory.Exists(PathsService.ScriptsFolderInD))
            {
                var scriptsFolderStatus = await RobocopyService.CopyAsync($"\"{PathsService.ScriptsFolderInD}\" \"{PathsService.ScriptsFolderInC}\" /E /COPY:DAT /R:3 /W:5");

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
                LogService.AddLog($"A PASTA \"SCRIPTS\" NÃO FOI ENCONTRADA NO CAMINHO: \"{PathsService.ScriptsFolderInD}\"");

                log?.AppendLine($"A PASTA \"SCRIPTS\" NÃO FOI ENCONTRADA NO CAMINHO: \"{PathsService.ScriptsFolderInD}\"");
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
            if (File.Exists(Path.Combine(PathsService.CSharpBackup, "publish.txt")))
            {
                var publishStatus = await RobocopyService.CopyAsync($"\"{PathsService.CSharpBackup}\" \"{PathsService.CSharpDevDrive}\" publish.txt /COPY:DAT /R:3 /W:5");
                
                LogService.AddLog($"publish.txt STATUS: {publishStatus.Message}");
                    
                log.AppendLine($"publish.txt STATUS: {publishStatus.Message}");

                if (!string.IsNullOrEmpty(publishStatus.StandardError))
                {
                    LogService.AddLog($"publish.txt ERRO: {publishStatus.StandardError}");
                    
                    log.AppendLine($"publish.txt ERRO: {publishStatus.StandardError}");
                }
            }
            else
            {
                LogService.AddLog($"O ARQUIVO \"publish.txt\" NÃO FOI ENCONTRADO NO CAMINHO: \"{PathsService.CSharpBackup}\"");
                
                log.AppendLine($"O ARQUIVO \"publish.txt\" NÃO FOI ENCONTRADO NO CAMINHO: \"{PathsService.CSharpBackup}\"");
            }

            if (File.Exists(Path.Combine(PathsService.CSharpBackup, ".gitignore")))
            {
                var gitignoreStatus = await RobocopyService.CopyAsync($"\"{PathsService.CSharpBackup}\" \"{PathsService.CSharpDevDrive}\" .gitignore /COPY:DAT /R:3 /W:5");
                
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
                LogService.AddLog($"O ARQUIVO \".gitignore\" NÃO FOI ENCONTRADO NO CAMINHO: \"{PathsService.CSharpBackup}\"");
                
                log.AppendLine($"O ARQUIVO \".gitignore\" NÃO FOI ENCONTRADO NO CAMINHO: \"{PathsService.CSharpBackup}\"");
            }

            if (Directory.Exists(PathsService.DotGithubDestination))
            {
                var dotGitStatus = await RobocopyService.CopyAsync($"\"{PathsService.DotGithubDestination}\" \"{PathsService.DotGithubSource}\" /E /COPY:DAT /R:3 /W:5");
                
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
                LogService.AddLog($"A PASTA \".github\" NÃO FOI ENCONTRADA NO CAMINHO: \"{PathsService.DotGithubDestination}\"");
                
                log.AppendLine($"A PASTA \".github\" NÃO FOI ENCONTRADA NO CAMINHO: \"{PathsService.DotGithubDestination}\"");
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
            if (Directory.Exists(PathsService.DavinciDestination))
            {
                var daVinciStatus = await RobocopyService.CopyAsync($"\"{PathsService.DavinciDestination}\" \"{PathsService.DavinciSource}\" /E /COPY:DAT /R:3 /W:5");
                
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
                LogService.AddLog($"A PASTA \"Blackmagic Design\" NÃO FOI ENCONTRADA NO CAMINHO: \"{PathsService.DavinciDestination}\"");
                
                log.AppendLine($"A PASTA \"Blackmagic Design\" NÃO FOI ENCONTRADA NO CAMINHO: \"{PathsService.DavinciDestination}\"");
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
            if (Directory.Exists(PathsService.ObsDestination))
            {
                var obsStatus = await RobocopyService.CopyAsync($"\"{PathsService.ObsDestination}\" \"{PathsService.ObsSource}\" /E /COPY:DAT /R:3 /W:5");
                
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
                LogService.AddLog($"A PASTA \"obs-studio\" NÃO FOI ENCONTRADA NO CAMINHO: \"{PathsService.ObsDestination}\"");
                
                log.AppendLine($"A PASTA \"obs-studio\" NÃO FOI ENCONTRADA NO CAMINHO: \"{PathsService.ObsDestination}\"");
            }
        }
        catch (Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"ObsBackupAsync()\": {ex.Message}");
        }
    }


    private static async Task DuckStationBackupAsync(StringBuilder log)
    {
        try
        {
            if (Directory.Exists(PathsService.DuckStationDestination))
            {
                var duckStationStatus = await RobocopyService.CopyAsync($"\"{PathsService.DuckStationDestination}\" \"{PathsService.DuckStationSource}\" /E /COPY:DAT /R:3 /W:5");
                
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
                LogService.AddLog($"A PASTA \"DuckStation\" NÃO FOI ENCONTRADA NO CAMINHO: \"{PathsService.DuckStationDestination}\"");
                
                log.AppendLine($"A PASTA \"DuckStation\" NÃO FOI ENCONTRADA NO CAMINHO: \"{PathsService.DuckStationDestination}\"");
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
            if (!Directory.Exists(PathsService.CsInD))
            {
                LogService.AddLog($"A PASTA \"cfg\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.CsInD}");
                
                log.AppendLine($"A PASTA \"cfg\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.CsInD}");

                return;
            }
            
            var csCfgStatus = await RobocopyService.CopyAsync($"\"{PathsService.CsInD}\" \"{PathsService.CsInC}\" *.cfg /COPY:DAT /R:3 /W:5");
            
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
            if (!File.Exists(Path.Combine(PathsService.IracingInD, "_useSteam.txt")))
            {
                LogService.AddLog($"O ARQUIVO \"_useSteam.txt\" NÃO FOI ENCONTRADO NO CAMINHO: {PathsService.IracingInD}");

                log.AppendLine($"O ARQUIVO \"_useSteam.txt\" NÃO FOI ENCONTRADO NO CAMINHO: {PathsService.IracingInD}");

                return;
            }

            var iRacingStatus = await RobocopyService.CopyAsync($"\"{PathsService.IracingInD}\" \"{PathsService.IracingInC}\" _useSteam.txt /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");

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
            if (!Directory.Exists(PathsService.LmuInD))
            {
                LogService.AddLog($"A PASTA \"UserData\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.LmuInD}");

                log.AppendLine($"A PASTA \"UserData\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.LmuInD}");

                return;
            }

            var lmuStatus = await RobocopyService.CopyAsync($"\"{PathsService.LmuInD}\" \"{PathsService.LmuInC}\" /E /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");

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
            if (!Directory.Exists(PathsService.RaceLabInD))
            {
                LogService.AddLog($"A PASTA \"racelabapps\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.RaceLabInD}");

                log.AppendLine($"A PASTA \"racelabapps\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.RaceLabInD}");

                return;
            }

            var raceLabStatus = await RobocopyService.CopyAsync($"\"{PathsService.RaceLabInD}\" \"{PathsService.RaceLabInC}\" *.json /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");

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
            if (!Directory.Exists(PathsService.TarkovInD))
            {
                LogService.AddLog($"A PASTA \"Settings\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.TarkovInD}");
                
                log.AppendLine($"A PASTA \"Settings\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.TarkovInD}");

                return;
            }
            
            var tarkovStatus = await RobocopyService.CopyAsync($"\"{PathsService.TarkovInD}\" \"{PathsService.TarkovInC}\" *.ini /COPY:DAT /R:3 /W:5");
            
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
            if (!Directory.Exists(PathsService.AfterburnerInD))
            {
                LogService.AddLog($"A PASTA \"Profiles\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.AfterburnerInD}");

                log.AppendLine($"A PASTA \"Profiles\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.AfterburnerInD}");

                return;
            }

            var afterburnerStatus = await RobocopyService.CopyAsync($"\"{PathsService.AfterburnerInD}\" \"{PathsService.AfterburnerInC}\" /E /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");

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
            if (!Directory.Exists(PathsService.RivaProfilesInD))
            {
                LogService.AddLog($"A PASTA \"Profiles\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.RivaProfilesInD}");

                log.AppendLine($"A PASTA \"Profiles\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.RivaProfilesInD}");
            }

            else
            {
                var rivaProfilesStatus = await RobocopyService.CopyAsync($"\"{PathsService.RivaProfilesInD}\" \"{PathsService.RivaProfilesInC}\" /E /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");

                LogService.AddLog($"Riva \"Profiles\" STATUS: {rivaProfilesStatus.Message}");

                log.AppendLine($"Riva \"Profiles\" STATUS: {rivaProfilesStatus.Message}");

                if (!string.IsNullOrEmpty(rivaProfilesStatus.StandardError))
                {
                    LogService.AddLog($"Riva \"Profiles\" ERRO: {rivaProfilesStatus.StandardError}");

                    log.AppendLine($"Riva \"Profiles\" ERRO: {rivaProfilesStatus.StandardError}");
                }
            }

            // PLUGINS FOLDER COPY
            if (!Directory.Exists(PathsService.RivaPluginsInD))
            {
                LogService.AddLog($"A PASTA \"Plugins\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.RivaPluginsInD}");

                log.AppendLine($"A PASTA \"Plugins\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.RivaPluginsInD}");
            }

            else
            {
                var rivaPluginsStatus = await RobocopyService.CopyAsync($"\"{PathsService.RivaPluginsInD}\" \"{PathsService.RivaPluginsInC}\" /E /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");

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
            if (!Directory.Exists(PathsService.NzxtCamInD))
            {
                LogService.AddLog($"A PASTA \"NZXT CAM\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.NzxtCamInD}");

                log.AppendLine($"A PASTA \"NZXT CAM\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.NzxtCamInD}");
            }

            else
            {
                var nzxtCamStatus = await RobocopyService.CopyAsync($"\"{PathsService.NzxtCamInD}\" \"{PathsService.NzxtCamInC}\" /E /COPY:DAT /XD {PathsService.ExcludedFolders} /R:3 /W:5");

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
            if (Directory.Exists(PathsService.TudoCut))
            {
                var tudoStatus = await RobocopyService.CopyAsync($"\"{PathsService.TudoCut}\" \"{PathsService.TudoInDownloads}\" /E /MOVE /R:3 /W:5");
                
                LogService.AddLog($"TUDO STATUS: {tudoStatus.Message}");
                    
                log.AppendLine($"TUDO STATUS: {tudoStatus.Message}");

                if (!string.IsNullOrEmpty(tudoStatus.StandardError))
                {
                    LogService.AddLog($"TUDO ERRO: {tudoStatus.StandardError}");
                    
                    log.AppendLine($"TUDO ERRO: {tudoStatus.StandardError}");
                }
            }
            else
            {
                LogService.AddLog($"A PASTA \"TUDO\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.TudoCut}");
                
                log.AppendLine($"A PASTA \"TUDO\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.TudoCut}");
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
            if (Directory.Exists(PathsService.VideosGravadosInDrive))
            {
                var videosStatus = await RobocopyService.CopyAsync($"\"{PathsService.VideosGravadosInDrive}\" \"{PathsService.VideosGravadosInVideos}\" /E /MOVE /R:3 /W:5");
                
                LogService.AddLog($"Vídeos Gravados STATUS: {videosStatus.Message}");
                    
                log.AppendLine($"Vídeos Gravados STATUS: {videosStatus.Message}");

                if (!string.IsNullOrEmpty(videosStatus.StandardError))
                {
                    LogService.AddLog($"Vídeos Gravados ERRO: {videosStatus.StandardError}");
                    
                    log.AppendLine($"Vídeos Gravados ERRO: {videosStatus.StandardError}");
                }
            }
            else
            {
                LogService.AddLog($"A PASTA \"Vídeos gravados\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.VideosGravadosInDrive}");
                
                log.AppendLine($"A PASTA \"Vídeos gravados\" NÃO FOI ENCONTRADA NO CAMINHO: {PathsService.VideosGravadosInDrive}");
            }
        }
        catch (Exception ex)
        {
            log.AppendLine($"ERRO NA FUNÇÃO \"VideosBackupAsync()\": {ex.Message}");
        }
    }
}