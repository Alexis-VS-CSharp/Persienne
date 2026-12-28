; Installeur de Caviar pour Windows : pour le compte courant, sans droits d'administrateur.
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
AppName=Caviar
AppVersion={#Version}
VersionInfoVersion={#Numero}
ArchitecturesAllowed={#Architectures}
ArchitecturesInstallIn64BitMode={#Architectures}
PrivilegesRequired=lowest
; %LOCALAPPDATA%\Programs\Caviar, et non %LOCALAPPDATA%\Caviar où l'application range le modèle d'IA,
; que la désinstallation doit conserver. Le dossier n'est pas proposé, pour que les deux restent séparés.
DefaultDirName={autopf}\Caviar
DisableDirPage=yes
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\Caviar.exe
SetupIconFile=..\..\src\Caviar.Gui\Caviar.ico
WizardStyle=modern
SolidCompression=yes

[Languages]
Name: "fr"; MessagesFile: "compiler:Languages\French.isl"

[Tasks]
Name: "bureau"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#Dossier}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\Caviar"; Filename: "{app}\Caviar.exe"
Name: "{autodesktop}\Caviar"; Filename: "{app}\Caviar.exe"; Tasks: bureau
