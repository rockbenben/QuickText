#define AppName "QuickText"
#ifndef AppVersion
  #error AppVersion is required
#endif
[Setup]
#include "setup-x64.isi"
AppId={{E8125AE1-BB4A-441C-8EB6-C098323E0914}
AppName={#AppName}
AppVersion={#AppVersion}
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
PrivilegesRequired=lowest
; Let Inno reuse the previous install mode and its uninstall record on upgrade.
PrivilegesRequiredOverridesAllowed=dialog
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
SetupIconFile=..\..\assets\branding\quicktext.ico
ShowLanguageDialog=no
UninstallDisplayName={#AppName}
UninstallDisplayIcon={app}\{#AppName}.exe
[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional tasks:"
[Files]
Source: "..\..\src\QuickText.App\bin\Release\publish\*"; DestDir: "{app}"; Excludes: "*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "installed.mode"; DestDir: "{app}"; Flags: ignoreversion
[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppName}.exe"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppName}.exe"; Tasks: desktopicon
[Run]
Filename: "{app}\{#AppName}.exe"; Description: "Launch {#AppName}"; Flags: nowait postinstall skipifsilent
[UninstallDelete]
Type: dirifempty; Name: "{app}"

[Code]
#define CleanupExe "QuickText.exe"
#define CleanupArgs "--prepare-uninstall"
#define DispatchCleanupByScope
#include "per-user-uninstall.isi"
#include "UninstallStartup.iss"

procedure CurUninstallStepChanged(Step: TUninstallStep);
begin
  if not IsAdminInstallMode then
    CleanPerUserIntegration(Step)
  else if Step = usUninstall then
    RemoveInstalledStartup(ExpandConstant('{app}\QuickText.exe'));
end;
