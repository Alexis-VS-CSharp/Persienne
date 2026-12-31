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

[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "fr"; MessagesFile: "compiler:Languages\French.isl"
Name: "de"; MessagesFile: "compiler:Languages\German.isl"
Name: "nl"; MessagesFile: "compiler:Languages\Dutch.isl"
Name: "es"; MessagesFile: "compiler:Languages\Spanish.isl"

[Tasks]
Name: "bureau"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#Dossier}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\Persienne"; Filename: "{app}\Persienne.exe"
Name: "{autodesktop}\Persienne"; Filename: "{app}\Persienne.exe"; Tasks: bureau
