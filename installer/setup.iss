#define MyAppName "PUBG Visuals ESP"
#define MyAppVersion "2026.3.1"
#define MyAppExeName "pubg-visuals-esp.exe"

[Setup]
AppId={{B2C3D4E5-PUBG-ESP-0001-000000000001}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
DefaultDirName={autopf}\PUBGVisualsESP
DefaultGroupName=PUBG Visuals ESP
OutputDir=..\publish
OutputBaseFilename=pubg-visuals-esp-setup-2026.3.1
Compression=lzma2
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64compatible

[Files]
Source: "..\publish\pubg-visuals-esp.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\publish\PubgVisuals.*.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\publish\offsets.local.json"; DestDir: "{app}"; Flags: onlyifdoesntexist

[Icons]
Name: "{group}\PUBG Visuals ESP"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\PUBG Visuals ESP"; Filename: "{app}\{#MyAppExeName}"

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch PUBG Visuals ESP"; Flags: nowait postinstall skipifsilent