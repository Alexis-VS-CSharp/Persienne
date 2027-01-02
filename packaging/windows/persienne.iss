; Installeur de Persienne pour Windows : pour le compte courant, sans droits d'administrateur.
; Compilé par le workflow de publication, qui définit Version, Numero (sans suffixe), Arch (x64 ou arm64)
; et Dossier (le contenu préparé, le même que celui du zip).

#if Arch == "arm64"
  #define Architectures "arm64"
#else
  ; Comme le zip, la version x64 tourne aussi en émulation sur ARM.
  #define Architectures "x64compatible"
#endif

[Setup]
; Ne jamais changer : c'est par lui qu'une nouvelle version remplace l'ancienne.
AppId={{A665E980-D00D-4429-B80E-5BF58CB988E0}
AppName=Persienne
AppVersion={#Version}
VersionInfoVersion={#Numero}
ArchitecturesAllowed={#Architectures}
ArchitecturesInstallIn64BitMode={#Architectures}
PrivilegesRequired=lowest
; %LOCALAPPDATA%\Programs\Persienne, et non %LOCALAPPDATA%\Persienne où l'application range le modèle d'IA,
; que la désinstallation doit conserver. Le dossier n'est pas proposé, pour que les deux restent séparés.
DefaultDirName={autopf}\Persienne
DisableDirPage=yes
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\Persienne.exe
SetupIconFile=..\..\src\Persienne.Gui\Persienne.ico
WizardStyle=modern
SolidCompression=yes
; La langue de Windows, l'anglais (la première déclarée) pour toute autre, sans boîte de choix.
ShowLanguageDialog=no
; Sinon une mise à jour garderait le français des versions qui ne connaissaient que lui.
UsePreviousLanguage=no
; Prévient l'Explorateur des clés de [Registry].
ChangesAssociations=yes

[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "fr"; MessagesFile: "compiler:Languages\French.isl"
Name: "de"; MessagesFile: "compiler:Languages\German.isl"
Name: "nl"; MessagesFile: "compiler:Languages\Dutch.isl"
Name: "es"; MessagesFile: "compiler:Languages\Spanish.isl"

[CustomMessages]
; La description de Persienne dans les « Applications par défaut » de Windows.
en.Description=Redact a PDF document on your own computer.
fr.Description=Censurer un document PDF sur son ordinateur.
de.Description=Ein PDF-Dokument auf dem eigenen Computer schwärzen.
nl.Description=Een PDF-document op uw eigen computer zwartlakken.
es.Description=Censurar un documento PDF en su propio ordenador.

[Tasks]
Name: "bureau"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#Dossier}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\Persienne"; Filename: "{app}\Persienne.exe"
Name: "{autodesktop}\Persienne"; Filename: "{app}\Persienne.exe"; Tasks: bureau

[Registry]
; Windows retient le nom du programme à son premier lancement et le garde après une mise à jour :
; les versions jusqu'à la 1.0.1 s'appelaient « Persienne.Gui ». L'oublier le fait relire dans l'exécutable.
Root: HKA; Subkey: "Software\Classes\Local Settings\Software\Microsoft\Windows\Shell\MuiCache"; ValueType: none; ValueName: "{app}\Persienne.exe.FriendlyAppName"; Flags: deletevalue dontcreatekey
; Persienne se propose dans « Ouvrir avec » et dans les « Applications par défaut », sans jamais s'imposer :
; la valeur par défaut de .pdf n'est pas écrite. HKA : le registre du compte, comme l'installation.
Root: HKA; Subkey: "Software\Classes\Persienne.pdf"; Flags: uninsdeletekey
Root: HKA; Subkey: "Software\Classes\Persienne.pdf\shell\open\command"; ValueType: string; ValueData: """{app}\Persienne.exe"" ""%1"""
Root: HKA; Subkey: "Software\Classes\.pdf\OpenWithProgids"; ValueType: string; ValueName: "Persienne.pdf"; ValueData: ""; Flags: uninsdeletevalue uninsdeletekeyifempty
Root: HKA; Subkey: "Software\Persienne"; Flags: uninsdeletekeyifempty
Root: HKA; Subkey: "Software\Persienne\Capabilities"; ValueType: string; ValueName: "ApplicationName"; ValueData: "Persienne"; Flags: uninsdeletekey
; Obligatoire : sans description, Windows ne liste pas l'application.
Root: HKA; Subkey: "Software\Persienne\Capabilities"; ValueType: string; ValueName: "ApplicationDescription"; ValueData: "{cm:Description}"
Root: HKA; Subkey: "Software\Persienne\Capabilities\FileAssociations"; ValueType: string; ValueName: ".pdf"; ValueData: "Persienne.pdf"
Root: HKA; Subkey: "Software\RegisteredApplications"; ValueType: string; ValueName: "Persienne"; ValueData: "Software\Persienne\Capabilities"; Flags: uninsdeletevalue
