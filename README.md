# Backup

Aplicativo de console para Windows que copia e restaura configurações, documentos, scripts e projetos. Também copia pastas para uma unidade sincronizada com a nuvem, cria tarefas no Agendador de Tarefas, cria diretórios, instala programas com `winget` e configura a ordenação de pastas de vídeos no Explorador de Arquivos.

O projeto é personalizado para um computador com caminhos fixos em `D:\`, `E:\` e, por padrão, `G:\Meu Drive`. Ele não é um serviço de backup genérico: antes de usá-lo em outra máquina, revise os caminhos, a configuração e os efeitos descritos neste README.

> **Atenção a operações de movimentação.** A opção de backup local tenta copiar `Downloads\TUDO` para `D:\Backups\TUDO`. Só tenta movê-la para `D:\TUDO` se o Robocopy indicar sucesso na cópia. Na restauração, `D:\TUDO` é movida de volta para Downloads e `D:\Vídeos gravados` é movida para a pasta de vídeos do usuário. Confirme os caminhos antes de executar.

## Requisitos e ambiente esperado

- Windows com Explorador de Arquivos e Agendador de Tarefas. O programa usa o Registro, `powercfg` e `robocopy`.
- .NET 10 SDK para compilar. A publicação do workflow é autocontida para `win-x64` e não exige instalar o runtime do .NET na máquina de destino.
- Execução como administrador. Se iniciado sem ele, o programa pede elevação pelo UAC e encerra a instância atual.
- `D:\` para os dados de backup e `E:\` para o Dev Drive e os repositórios. O aplicativo verifica especificamente a existência de `E:\`.
- `winget` para instalar os pacotes da opção 5 e para tentar desinstalar o OneDrive quando a migração na inicialização autorizar a remoção.
- Para o backup em nuvem padrão, uma pasta local acessível em `G:\Meu Drive\BackupCloud\`, normalmente fornecida pelo Google Drive para computador. O aplicativo copia para esse caminho local; a sincronização remota é responsabilidade do cliente instalado.

O programa usa `Environment.SpecialFolder` para localizar o perfil do usuário, `AppData`, `LocalAppData` e Arquivos de Programas (x86). O backup e a restauração usam `%USERPROFILE%\Documents` como caminho local de Documentos. Os destinos locais de backup usam a letra `D:\`, definida em `PathsService.BackupDriveLetter`.

## Compilar e publicar

Na raiz do repositório:

```powershell
dotnet restore .\Backup.sln
dotnet build .\Backup.sln -c Release
dotnet publish .\Backup\Backup.csproj `
  -c Release `
  -r win-x64 `
  --self-contained true `
  /p:PublishSingleFile=true `
  /p:PublishTrimmed=false `
  -o .\publish
```

Execute `publish\Backup.exe` como administrador. O arquivo de configuração e o log são criados ao lado do executável publicado.

O workflow `.github/workflows/release.yml` é iniciado manualmente (`workflow_dispatch`). Ele restaura e publica a versão `win-x64` autocontida em arquivo único e cria uma Release no GitHub com `Backup.exe`.

## Inicialização e menu

Ao iniciar, o programa:

1. Solicita elevação administrativa se necessário.
2. Verifica se há pastas conhecidas do Windows redirecionadas para o OneDrive e tenta migrá-las para o perfil local. A desinstalação pelo `winget` é condicional, conforme o fluxo abaixo.
3. Lê `BackupConfig.json` ao lado do executável. Se o arquivo estiver ausente, grava a configuração padrão.
4. Cria `BackupLog.log` se estiver ausente. Se o log tiver **5 MiB ou mais**, apaga o arquivo e cria um novo vazio.
5. Confere se as tarefas de logon existem, se o executável esperado está disponível e se o caminho da ação registrada corresponde ao configurado. Tenta criar ou atualizar as tarefas pendentes que têm executável disponível. Se a checagem retornar falha, abre a recuperação de `SCRIPTS`.
6. Ajusta os atalhos de idioma e tenta remover o teclado ABNT (`0416:00000416`) se detectar ABNT ou ABNT2. Tenta ativar o esquema de energia `SCHEME_MIN` e desativar os tempos limite de tela e suspensão na alimentação AC. Habilita o histórico da área de transferência, se estiver desativado.
7. Verifica `E:\` e abre o menu interativo.

### Migração do OneDrive

A migração roda antes da leitura do JSON. Ela procura raízes do OneDrive em `%USERPROFILE%\OneDrive`, nas variáveis `OneDrive`, `OneDriveConsumer` e `OneDriveCommercial` e nas contas registradas pelo cliente. Usa o caminho efetivo de Área de Trabalho, Documentos, Música, Imagens e Vídeos para selecionar a raiz ativa. Se nenhuma dessas pastas estiver redirecionada para uma raiz encontrada, a migração é pulada. Redirecionamentos para mais de uma raiz interrompem a tentativa.

- A migração **copia todo o conteúdo da raiz selecionada** para `%USERPROFILE%`, inclusive arquivos na raiz e subpastas vazias. Se uma pasta conhecida tiver outro nome ou estiver em uma subpasta, o programa também preenche o destino local padrão correspondente.
- O programa verifica o conteúdo das cópias com SHA-256. Arquivos idênticos já presentes no destino são aproveitados. Um arquivo diferente com o mesmo nome, um caminho vinculado detectado ou um erro de leitura interrompe a migração. Deixe os arquivos somente online disponíveis localmente antes de executar.
- Depois da cópia, o programa usa `SHSetKnownFolderPath` para atualizar as pastas redirecionadas e consulta o Windows para confirmar os novos caminhos. Se houver falha durante essa etapa, tenta reverter os redirecionamentos já aplicados.
- A tentativa de desinstalar `Microsoft.OneDrive` em modo silencioso só é feita quando a migração e a confirmação dos caminhos terminam com sucesso e o programa não encontra outra raiz existente.

### Recuperação de scripts

Quando a checagem inicial de tarefas falha, o programa pede uma tecla para tentar restaurar `D:\SCRIPTS` para `%USERPROFILE%\Documents\SCRIPTS` e verifica as tarefas novamente. Se ainda houver falha, `S` abre o menu e `N` tenta restaurar e verificar de novo. Uma nova tentativa bem-sucedida feita pela opção `N` libera o menu. Se a primeira restauração já resolver as tarefas, a versão atual volta ao pedido inicial de restauração.

### Opções do menu

| Opção | Ação |
| --- | --- |
| `0` | Encerra o programa. |
| `1` | Copia configurações e dados selecionados para os destinos de backup locais. |
| `2` | Copia as pastas de `D:\` listadas em `CloudBackupFolders` para `CloudBackupPath`. |
| `3` | Restaura os conjuntos de dados implementados no código a partir dos destinos locais. |
| `4` | Cria a pasta de vídeos gravados e as pastas listadas em `FoldersToCreate` sob `E:\Repositories`. |
| `5` | Instala os pacotes listados em `Apps` com `winget` em modo silencioso. Se `winget` estiver ausente, oferece abrir o download do instalador no navegador. |
| `6` | Ordena por data, da mais recente para a mais antiga, a visualização das subpastas de `D:\Vídeos\Vídeos prontos\CS 2` e `D:\Vídeos\Vídeos prontos\Rocket League` no Explorador de Arquivos. |
| `7` | Abre, no navegador padrão, os links listados em `Links`. |

Todas as ações do menu, exceto sair, exigem que a unidade `E:\` esteja presente. Se a letra estiver ausente, o programa oferece abrir a tela **Discos e volumes** nas Configurações do Windows.

A opção 6 percorre as subpastas recursivamente e muda a ordenação no Explorador. Ao aplicar a ordenação, o programa fecha a janela correspondente se ela ainda não estava aberta no início daquela ordenação. As duas pastas base precisam estar acessíveis. Se a enumeração falhar, o programa informa o erro e sai do menu.

## Configuração

O arquivo `BackupConfig.json` é lido do diretório do executável. Na primeira execução, os valores padrão abaixo são gravados automaticamente; edite o JSON e reinicie o programa para aplicar mudanças.

| Campo | Uso |
| --- | --- |
| `Apps` | IDs de pacotes do `winget` que a opção 5 tenta instalar. |
| `Tasks` | Tarefas de logon. Cada item tem `Name`, `ExecutablePath` e `Delay`. |
| `BackupFolders` | Subpastas de Documentos copiadas para `D:\Backups\`. |
| `CloudBackupFolders` | Pastas de primeiro nível em `D:\` copiadas para a pasta de nuvem. |
| `CloudBackupPath` | Raiz local do destino em nuvem. |
| `ExcludedFolders` | Nomes de diretórios excluídos em algumas cópias com `robocopy /XD`. |
| `FoldersToCreate` | Subpastas criadas dentro de `E:\Repositories`. |
| `Links` | URLs abertas pela opção 7. |

Exemplo de uma tarefa:

```json
{
  "Name": "TempCleaner",
  "ExecutablePath": "TempCleaner\\TempCleaner.exe",
  "Delay": 10
}
```

`ExecutablePath` é relativo a `%USERPROFILE%\Documents\SCRIPTS`. No exemplo, o arquivo esperado fica em `%USERPROFILE%\Documents\SCRIPTS\TempCleaner\TempCleaner.exe`. O atraso é em segundos e valores menores que 5 são ajustados para 5 ao registrar a tarefa. As tarefas são registradas para iniciar no logon do usuário com nível mais alto.

### Valores padrão gerados

- `BackupFolders`: `AC Content Manager`, `Assetto Corsa`, `Assetto Corsa Competizione`, `Automobilista 2`, `iRacing`, `My Games`, `PCSX2` e `RaceLabApps`.
- `CloudBackupFolders`: `Backups`, `Book do globis`, `Codigos`, `Contratos apartamentos`, `Fotos Steam`, `Instaladores`, `Jogos e emuladores`, `SCRIPTS`, `Vídeos` e `Wallpapers`.
- `CloudBackupPath`: `G:\Meu Drive\BackupCloud\`.
- `ExcludedFolders`: `log`, `cache`, `replay`, `logs`, `caches` e `replays`.
- `FoldersToCreate`: `C`, `C#` e `Python`, criadas como `E:\Repositories\C`, `E:\Repositories\C#` e `E:\Repositories\Python`.
- `Tasks` inclui `AC_Controller` (5 s), `TempCleaner` (10 s), `CloudBackup` (30 s), `MyCalendar` (5 s), `InstantReplayChecker` (5 s), `PS3DiscordRichPresence` (5 s), `iRacingWheelSync` (5 s) e `WindowsKeyBlocker` (5 s). Em um JSON novo, o executável de `AC_Controller` fica diretamente em `SCRIPTS\AC_Controller.exe`. Um JSON existente conserva o caminho configurado.
- `Apps` segue a ordem `AgileBits.1Password`, `Valve.Steam`, `Discord.Discord`, `Google.GoogleDrive`, `9N0866FS04W8`, `Logitech.GHUB`, `NZXT.CAM`, `Google.Chrome`, `Parsec.Parsec`, `OBSProject.OBSStudio`, `Guru3D.Afterburner`, `Guru3D.RTSS`, `Microsoft.DotNet.SDK.10`, `Git.Git`, `Axosoft.GitKraken` e `JetBrains.Toolbox`.
- `Links` inclui as páginas de suporte do chipset AMD X670E, drivers da NVIDIA, PSNP+, Trading Paints, RaceLab e downloads da UGREEN.

Se `BackupConfig.json` estiver malformado, a leitura registra a exceção no console, mas o programa não interrompe a inicialização nem valida os campos. Nesse caso, as listas podem permanecer vazias e tarefas, cópias ou links podem não funcionar como esperado.

## O que é copiado

`{Documentos}` representa `%USERPROFILE%\Documents`. `{perfil}` representa `%USERPROFILE%`. `{AppData}`, `{LocalAppData}` e `{ProgramFilesX86}` representam as pastas correspondentes do Windows.

### Backup local (`D:\Backups` e outros destinos em `D:\`)

| Origem | Destino | Observações |
| --- | --- | --- |
| `{Documentos}\<nome>` para cada item de `BackupFolders` | `D:\Backups\<nome>` | Cópia recursiva. A entrada `My Games` é especial: o código copia `{Documentos}\My Games\Rocket League` para `D:\Backups\My Games\Rocket League`, não toda a pasta `My Games`. |
| `{Documentos}\SCRIPTS` | `D:\SCRIPTS` | Cópia recursiva; esse destino também é usado para recuperar scripts necessários às tarefas agendadas. |
| Cada subpasta imediata de `E:\Repositories` | `D:\Codigos\<nome>` | Cópia recursiva. O código também copia `.github` e `.gitignore` de `E:\Repositories\C#` para `D:\Codigos\C#`. |
| `{AppData}\Blackmagic Design` | `D:\Backups\DaVinci Resolve\Blackmagic Design` | Preferências do DaVinci Resolve. |
| `{AppData}\obs-studio` | `D:\Backups\obs-studio` | Configurações do OBS. |
| `{LocalAppData}\DuckStation` | `D:\Backups\DuckStation` | Dados do DuckStation. |
| `{ProgramFilesX86}\Steam\steamapps\common\Counter-Strike Global Offensive\game\csgo\cfg` | `D:\Backups\CS\CFGS` | Apenas arquivos `*.cfg`. |
| `{LocalAppData}\iRacing\_useSteam.txt` | `D:\Backups\iRacingLocal` | Verifica se `_useSteam.txt` existe antes de copiar. |
| `{ProgramFilesX86}\Steam\steamapps\common\Le Mans Ultimate\UserData` | `D:\Backups\LMU\UserData` | Cópia recursiva com exclusões configuradas. |
| `{AppData}\racelabapps` | `D:\Backups\RaceLabAppData\racelabapps` | Apenas arquivos `*.json`, com exclusões configuradas. |
| `{AppData}\Battlestate Games\Escape from Tarkov\Settings` | `D:\Backups\Tarkov` | Apenas arquivos `*.ini`. |
| `{ProgramFilesX86}\MSI Afterburner\Profiles` | `D:\Backups\Afterburner\Profiles` | Cópia recursiva com exclusões configuradas. |
| Perfis e plugins do RTSS em `{ProgramFilesX86}\RivaTuner Statistics Server` | `D:\Backups\Riva\Profiles` e `D:\Backups\Riva\Plugins` | Cópias recursivas com exclusões configuradas. |
| `{AppData}\NZXT CAM` | `D:\Backups\NZXT CAM` | Cópia recursiva, incluindo subpastas vazias e respeitando `ExcludedFolders`. |
| `{perfil}\Downloads\TUDO` | Primeiro `D:\Backups\TUDO`, depois `D:\TUDO` | Só tenta mover a origem com `/MOVE` quando o resultado da primeira cópia indica sucesso. |
| `{perfil}\Videos\Vídeos gravados` | `D:\Vídeos gravados` | Pede confirmação se encontrar ao menos uma subpasta imediata e arquivos com tamanho total maior que zero. Soma todos os arquivos recursivamente; não filtra por extensão de vídeo. |

Para a maioria das cópias recursivas, o código usa `/E /COPY:DAT /R:3 /W:5`: inclui subpastas vazias, copia dados, atributos e datas, e tenta novamente até três vezes com espera de cinco segundos. Algumas cópias de pastas aplicam `/XD` com `ExcludedFolders`; a lista não é aplicada uniformemente a todas as operações. A cópia não espelha o destino com `/MIR`, então arquivos extras no destino não são removidos.

### Backup em nuvem

Para cada nome de `CloudBackupFolders`, a origem é `D:\<nome>` e o destino é `<CloudBackupPath>\<nome>`. O aplicativo verifica se a raiz de nuvem existe e pula as pastas de origem inexistentes. O Robocopy copia os arquivos para a pasta local. A sincronização remota fica a cargo do cliente instalado. Se `Backups` estiver na lista, como na configuração padrão, a cópia local do NZXT CAM é incluída em `<CloudBackupPath>\Backups\NZXT CAM` quando existe.

A configuração padrão inclui `D:\Vídeos`. Para incluir também as gravações que a opção 1 salva em `D:\Vídeos gravados`, adicione `Vídeos gravados` a `CloudBackupFolders` no JSON.

## Restauração

A opção 3 copia `D:\Backups\<nome>` de volta para `{Documentos}\<nome>` para as pastas configuradas e inverte a direção para scripts e configurações de aplicativos. Para `My Games`, ela copia todo o conteúdo presente em `D:\Backups\My Games`, embora o backup produza apenas a subpasta `Rocket League`. As cópias de Documentos, DaVinci Resolve, OBS e DuckStation aplicam `ExcludedFolders` no backup e copiam sem `/XD` na restauração.

Para o NZXT CAM, a opção 3 copia `D:\Backups\NZXT CAM` de volta para `{AppData}\NZXT CAM`. Tanto no backup local quanto na restauração, a cópia aplica `ExcludedFolders`. Para o iRacing, a opção 3 verifica se `D:\Backups\iRacingLocal\_useSteam.txt` existe antes de copiar. Se a origem estiver ausente, o programa registra a ausência e segue com os outros itens.

Há duas exceções relevantes:

- Para repositórios, a restauração não copia todas as pastas de `D:\Codigos` para `E:\Repositories`. Ela restaura `publish.txt`, `.gitignore` e `.github` para `E:\Repositories\C#` quando esses itens existem no backup.
- `D:\TUDO` é movida para `{perfil}\Downloads\TUDO`, e `D:\Vídeos gravados` é movida para `{perfil}\Videos\Vídeos gravados`. Como usam `/MOVE`, os arquivos transferidos são removidos da origem quando a movimentação é concluída.

A restauração não apaga arquivos extras dos destinos por meio de espelhamento. Revise o conteúdo de origem e destino antes de restaurar; cópias podem sobrescrever arquivos correspondentes conforme as regras do `robocopy`.

## Registro e dependências

- `BackupLog.log`, ao lado do executável, recebe cabeçalhos com data e hora e mensagens de cada execução de backup ou restauração. A opção de nuvem também registra sua execução.
- `RobocopyService.CopyAsync` devolve a mensagem, a saída de erro e o resultado da execução nos campos `Message`, `StandardError` e `Result`. A movimentação de `TUDO` consulta `Result` antes de prosseguir.
- A saída redirecionada pelo código é `stderr`. A saída padrão do Robocopy fica no console.
- O programa aguarda a tentativa de desinstalação e cada instalação executada por `winget`. Como ele não consulta os códigos de saída desses comandos, a mensagem da opção 5 pode indicar sucesso mesmo após falhas de instalação.
- O projeto contém um único aplicativo de console e não inclui um projeto de testes automatizados.

## Organização do código

```text
Backup.sln
Backup/
  Program.cs                 Inicialização e sequência principal
  Models/
    Config.cs                Configuração carregada em memória
    TaskConfig.cs            Modelo de tarefa agendada
  Services/
    InitializerService.cs    JSON, log e elevação administrativa
    MenuService.cs           Menu interativo
    PathsService.cs          Caminhos locais e letras fixas
    DriveBackupService.cs    Cópias locais para os destinos de backup
    CloudBackupService.cs    Cópia para pasta sincronizada com nuvem
    RestoreBackupService.cs  Cópias e movimentações de restauração
    RobocopyService.cs       Execução do robocopy e interpretação de status
    SchedulerService.cs      Tarefas no Agendador do Windows
    WingetService.cs         Instalação de pacotes e desinstalação do OneDrive
    LogService.cs            Registro de execuções
    DirectoryService.cs      Criação, verificação e ordenação de pastas
    PowerPlanService.cs      Ajustes de energia
    KeyboardService.cs       Atalhos de idioma e ajuste do teclado ABNT
    RegeditService.cs        Migração do OneDrive e histórico da área de transferência
    ExplorerService.cs       Reinício do Explorador de Arquivos
    DriveService.cs          Verificação do Dev Drive
    BrowserService.cs        Abertura dos links configurados
    ConsoleService.cs        Leitura de valores do menu
```

O ponto de entrada está em `Program.Main`. A maior parte dos serviços é estática e usa a configuração e os caminhos globais definidos em `Config` e `PathsService`.

## Limites conhecidos

1. **A migração do OneDrive precede a leitura da configuração.** A tentativa pode ocorrer ao abrir o aplicativo, antes de escolher uma operação de backup.
2. **`TUDO` ainda envolve uma movimentação.** O teste de sucesso usa o resultado do Robocopy. O aplicativo não compara o conteúdo de cada arquivo entre a origem e `D:\Backups\TUDO` antes de tentar `/MOVE`. A restauração também move `TUDO` e as gravações.
3. **O resultado global pode ocultar falhas parciais.** Os serviços registram o status de cada cópia, mas ainda podem exibir “concluído” mesmo com itens que falharam ou foram pulados.
4. **A checagem das tarefas considera o executável.** Se só o atraso mudar no JSON e a ação registrada continuar apontando para o executável esperado, a tarefa existente é mantida.
5. **A configuração não passa por validação centralizada.** Erros de leitura do JSON são registrados e a execução continua. Caminhos e listas inconsistentes podem causar operações parciais ou ausência de tarefas.
6. **As cópias com `/COPY:DAT` preservam dados, atributos e datas.** ACLs, proprietário e auditoria de segurança ficam fora dessa opção. O uso de `/E` mantém arquivos extras no destino.
7. **A restauração de repositórios cobre três itens.** O backup copia as subpastas de `E:\Repositories` para `D:\Codigos`. A restauração devolve `publish.txt`, `.gitignore` e `.github` para `E:\Repositories\C#`.

As operações dependem das unidades, pastas, permissões e aplicativos esperados.
