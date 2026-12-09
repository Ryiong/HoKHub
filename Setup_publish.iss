[Setup]
AppName=HoKHub
AppVersion=1.0
DefaultDirName={autopf}\HoKHub
DefaultGroupName=HoKHub
OutputBaseFilename=HoKHub-Setup
OutputDir=Output
Compression=lzma2
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=lowest
UninstallDisplayIcon={app}\HoKHub.exe
SetupIconFile=Logo-HEV.ico

[Files]
Source: "E:\Desktop_App_Project\HoKHub\bin\publish\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion

[Icons]
Name: "{group}\HoKHub"; Filename: "{app}\HoKHub.exe"; IconFilename: "{app}\HoKHub.exe"
Name: "{autodesktop}\HoKHub"; Filename: "{app}\HoKHub.exe"; IconFilename: "{app}\HoKHub.exe"

[Run]
Filename: "{app}\HoKHub.exe"; Description: "Mở HoKHub"; Flags: nowait postinstall skipifsilent