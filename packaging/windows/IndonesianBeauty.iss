#define MyAppName "Indonesian Beauty"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Syubadubin Studios (Ariana Mischa Fadhila)"
#define MyAppURL "https://github.com/SyubadubinStudios/Indonesia.Beauty"
#define MyAppExeName "IndonesianBeauty.exe"

[Setup]
AppId={{8D6E7B91-42FA-4D1B-8C92-202612150100}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
DefaultDirName={autopf}\Syubadubin Studios\Indonesian Beauty
DefaultGroupName=Indonesian Beauty
AllowNoIcons=yes
LicenseFile=..\..\LICENSE
OutputDir=..\..\releases
OutputBaseFilename=IndonesianBeauty-v1.0.0-win-x64-Setup
SetupIconFile=..\..\src\IndonesianBeauty.App\app.ico
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "..\..\releases\publish-win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent
