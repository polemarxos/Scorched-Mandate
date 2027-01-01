; The Setup for Windows. Built by .github/workflows/setup.yml from the zip of a release:
;   ISCC /DVersion=0.19.48 /DSource=<unzipped game> ScorchedMandate.iss
; Installs for the current user only: the game updates itself by writing into its own folder.
#ifndef Version
  #define Version "0.0.0"
#endif
#ifndef Source
  #define Source "game"
#endif

[Setup]
AppId={{3AEEBF78-FFFB-414E-BF81-7C0BCB75EFC8}
AppName=Scorched Mandate
AppVersion={#Version}
AppVerName=Scorched Mandate
AppPublisher=polemarxos
AppPublisherURL=https://polemarxos.github.io/app/scorched-mandate/
DefaultDirName={localappdata}\Programs\ScorchedMandate
DefaultGroupName=Scorched Mandate
DisableProgramGroupPage=yes
DisableDirPage=no
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
OutputDir=out
OutputBaseFilename=ScorchedMandate-Setup-{#Version}
SetupIconFile=ScorchedMandate.ico
UninstallDisplayIcon={app}\ScorchedMandate.exe
UninstallDisplayName=Scorched Mandate
WizardStyle=modern
WizardImageFile=big.bmp
WizardSmallImageFile=small.bmp
Compression=lzma2/max
SolidCompression=yes
CloseApplications=yes
ShowLanguageDialog=auto

[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "el"; MessagesFile: "Greek.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[InstallDelete]
; no old files left behind when it is installed over an earlier version
Type: filesandordirs; Name: "{app}\ScorchedMandate_Data"
Type: filesandordirs; Name: "{app}\MonoBleedingEdge"

[Files]
Source: "{#Source}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Scorched Mandate"; Filename: "{app}\ScorchedMandate.exe"
Name: "{autodesktop}\Scorched Mandate"; Filename: "{app}\ScorchedMandate.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\ScorchedMandate.exe"; Description: "{cm:LaunchProgram,Scorched Mandate}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; files that the game's own updates brought
Type: filesandordirs; Name: "{app}\ScorchedMandate_Data"
Type: filesandordirs; Name: "{app}\MonoBleedingEdge"
