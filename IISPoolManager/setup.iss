#define MyAppName "IIS Pool Manager"
#define MyAppVersion "1.0"
#define MyAppExeName "IISPoolManager.exe"

[Setup]
AppId={{B8D4A5C1-3E9F-4A7D-8C3B-6F2D1E9A8C7B}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
DefaultDirName={pf}\{#MyAppName}
OutputDir=Output
OutputBaseFilename=IISPoolManager_Setup
; Yêu cầu quyền Admin là bắt buộc vì bạn can thiệp vào IIS
PrivilegesRequired=admin
Compression=lzma
SolidCompression=yes

[Files]
; Gom tất cả file trong bin vào 1 dòng duy nhất
Source: "bin\Release\*"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
; Chỉ giữ lại 1 shortcut trong Start Menu để người dùng tìm thấy app
Name: "{commonprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"

[Run]
; Chạy app ngay sau khi cài xong
Filename: "{app}\{#MyAppExeName}"; Description: "Launch"; Flags: nowait postinstall skipifsilent