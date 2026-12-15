using System.Diagnostics;

namespace Backup.Services;

public static class RobocopyService
{
    public static async Task<(string Message, string StandardError, CopyResult Result)> CopyAsync(string arguments)
    {
        try
        {
            using var backup = Process.Start(new ProcessStartInfo
            {
                FileName = "robocopy",
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardError = true
            });

            if (backup is null)
            {
                return ("Robocopy não iniciou", "", new CopyResult(null, "Processo ausente."));
            }

            var error = backup?.StandardError.ReadToEndAsync()!;

            await backup.WaitForExitAsync()!;

            var exitCode = backup.ExitCode;

            return (RobocopyInterpreter(exitCode), await error, new CopyResult(exitCode, null));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERRO NA FUNÇÃO \"CopyAsync()\": {ex.Message}");

            return("Falha ao executar o Robocopy", string.Empty, new CopyResult(null, ex.Message));
        }
    }


    public record CopyResult(int? ExitCode, string StartError)
    {
        public bool RobocopyReportedSucess => StartError is null && ExitCode is >= 0 and < 8;

        public bool RobocopyReportedFailureToCopy => ExitCode is >= 8 and <= 15;

        public bool RobocopyReportedFailureToStart => ExitCode == 16;
    }


    private static string RobocopyInterpreter(int exitCode)
    {
        return exitCode switch
        {
            0 => "Nada para copiar",
            1 => "Copiado",
            2 => "Existem extras",
            3 => "Copiado + existem extras",
            4 => "Existem arquivos incompatíveis",
            5 => "Copiado + incompatíveis",
            6 => "Extras + incompatíveis",
            7 => "Copiado + extras + incompatíveis",
            8 => "Falha de cópia",
            9 => "Copiado algo + houve falha",
            10 => "Extras + falha",
            11 => "Copiado + extras + falha",
            12 => "Incompatíveis + falha",
            13 => "Copiado + incompatíveis + falha",
            14 => "Extras + incompatíveis + falha",
            15 => "Copiado + extras + incompatíveis + falha",
            16 => "Erro fatal",
            _ => "Código de saída desconhecido"
        };
    }
}