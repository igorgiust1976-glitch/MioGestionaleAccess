; Script Inno Setup per il pacchetto di installazione di MioGestionaleAccess (Gestionale Sagre)
;
; Prerequisiti per generare il setup:
;   1. Pubblicare l'app in modalita self-contained:
;      dotnet publish MioGestionaleAccess.csproj -c Release -r win-x64 --self-contained true -o publish\win-x64
;   2. Compilare questo script con Inno Setup (ISCC.exe GestionaleSagre.iss)
;
; Il programma viene installato in una cartella utente (AppData) scrivibile senza privilegi di
; amministratore, perche il database Access vive accanto all'eseguibile e deve restare scrivibile.
; Al primo avvio viene copiato il database incluso; nei successivi aggiornamenti il file esistente
; NON viene sovrascritto, per non perdere i dati reali dell'utente (flag "onlyifdoesntexist").

#define MyAppName "Gestionale Sagre"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Igor Giust"
#define MyAppExeName "MioGestionaleAccess.exe"
#define MyPublishDir "..\publish\win-x64"

[Setup]
AppId={{8F2B2B0E-8B6B-4C3A-9B8B-2B5B6B8F2B0E}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={localappdata}\Programs\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=..\installer\output
OutputBaseFilename=GestionaleSagre_Setup_x64
SetupIconFile=..\Resources\app.ico
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\{#MyAppExeName}
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

[Languages]
Name: "italian"; MessagesFile: "compiler:Languages\Italian.isl"

[Tasks]
Name: "desktopicon"; Description: "Crea un'icona sul desktop"; GroupDescription: "Icone aggiuntive:"; Flags: unchecked

[Files]
; Eseguibile, librerie e runtime .NET self-contained
Source: "{#MyPublishDir}\*"; Excludes: "Sagre_0.001.accdb"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
; Il database va copiato solo se non esiste gia', per non sovrascrivere i dati reali in un aggiornamento
Source: "{#MyPublishDir}\Sagre_0.001.accdb"; DestDir: "{app}"; Flags: onlyifdoesntexist uninsneveruninstall

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\Disinstalla {#MyAppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Avvia {#MyAppName}"; Flags: nowait postinstall skipifsilent

[Code]
function IsAceOleDbRegistered: Boolean;
begin
  Result := RegKeyExists(HKCR, 'Microsoft.ACE.OLEDB.12.0') or RegKeyExists(HKCR, 'Microsoft.ACE.OLEDB.16.0');
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if (CurStep = ssPostInstall) and (not IsAceOleDbRegistered) then
  begin
    MsgBox(
      'Attenzione: sul PC non risulta installato il provider "Microsoft Access Database Engine" ' + #13#10 +
      '(Microsoft.ACE.OLEDB), necessario per leggere il database Access usato da ' + '{#MyAppName}' + '.' + #13#10#13#10 +
      'Se non hai gia'' Microsoft Access/Office installato, scarica e installa gratuitamente il' + #13#10 +
      '"Microsoft Access Database Engine 2016 Redistributable" (versione a 64 bit) da:' + #13#10 +
      'https://www.microsoft.com/download/details.aspx?id=54920' + #13#10#13#10 +
      'Senza questo componente il programma non riuscira'' a connettersi al database.',
      mbInformation, MB_OK);
  end;
end;
