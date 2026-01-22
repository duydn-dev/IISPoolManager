; Script InnoSetup cho IISPoolManager
; Tạo installer với quyền Administrator

#define MyAppName "IIS Pool Manager"
#define MyAppVersion "1.0"
#define MyAppPublisher "Your Company"
#define MyAppExeName "IISPoolManager.exe"
#define MyAppAssocName "IIS Pool Manager Application"

[Setup]
; Thông tin ứng dụng
AppId={{B8D4A5C1-3E9F-4A7D-8C3B-6F2D1E9A8C7B}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}

; Thông tin cài đặt
DefaultDirName={pf}\{#MyAppName}
DefaultGroupName={#MyAppName}
AllowNoIcons=yes
LicenseFile=license.txt
InfoBeforeFile=info.txt
OutputDir=Output
OutputBaseFilename=IISPoolManagerSetup
SetupIconFile=icon.ico
Compression=lzma
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesInstallIn64BitMode=x64
UninstallDisplayIcon={app}\{#MyAppExeName}

; Hiển thị thông báo yêu cầu quyền admin
PrivilegesRequiredOverridesAllowed=dialog

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "vietnamese"; MessagesFile: "compiler:Languages\Vietnamese.isl"

[Tasks]
; Tạo shortcut
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
Name: "quicklaunchicon"; Description: "{cm:CreateQuickLaunchIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked; OnlyBelowVersion: 0,6.1
Name: "startupicon"; Description: "{cm:AutoStartProgram,{#MyAppName}}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

; Thêm firewall exception
Name: "firewall"; Description: "Thêm exception trong Windows Firewall"; GroupDescription: "Cấu hình bảo mật:"

[Files]
; File ứng dụng
Source: "bin\Release\IISPoolManager.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\IISPoolManager.exe.config"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\*.dll"; DestDir: "{app}"; Flags: ignoreversion

; Các file hỗ trợ (tùy chọn - tạo nếu cần)
Source: "license.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "info.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "icon.ico"; DestDir: "{app}"; Flags: ignoreversion

; NOTE: Don't use "Flags: ignoreversion" on any shared system files

[Icons]
; Shortcuts trong Start Menu
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{group}\Xem Log"; Filename: "{app}\logs"; Flags: foldershortcut

; Shortcut trên Desktop
Name: "{commondesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

; Shortcut trong Quick Launch
Name: "{userappdata}\Microsoft\Internet Explorer\Quick Launch\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: quicklaunchicon

; Shortcut trong Startup
Name: "{commonstartup}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: startupicon

[Registry]
; Luôn chạy với quyền Administrator
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows NT\CurrentVersion\AppCompatFlags\Layers"; \
    ValueType: String; ValueName: "{app}\{#MyAppExeName}"; ValueData: "RUNASADMIN"; \
    Flags: uninsdeletevalue

; Thêm vào Registry để ứng dụng có thể khởi động cùng Windows
Root: HKCU; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Run"; \
    ValueType: String; ValueName: "{#MyAppName}"; ValueData: """{app}\{#MyAppExeName}"" /minimized"; \
    Flags: uninsdeletevalue; Tasks: startupicon

; Ghi lại đường dẫn cài đặt
Root: HKLM; Subkey: "SOFTWARE\{#MyAppPublisher}\{#MyAppName}"; \
    ValueType: String; ValueName: "InstallPath"; ValueData: "{app}"; \
    Flags: uninsdeletekey

[Run]
; Chạy ứng dụng sau khi cài đặt
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent runascurrentuser

; Thêm exception vào Windows Firewall
Filename: "{sys}\netsh.exe"; Parameters: "advfirewall firewall add rule name=""{#MyAppName}"" dir=in action=allow program=""{app}\{#MyAppExeName}"" enable=yes"; StatusMsg: "Đang cấu hình Windows Firewall..."; Tasks: firewall; Flags: runhidden

[UninstallRun]
; Xóa exception khỏi Windows Firewall khi gỡ cài đặt
Filename: "{sys}\netsh.exe"; Parameters: "advfirewall firewall delete rule name=""{#MyAppName}"""; Tasks: firewall; Flags: runhidden

[UninstallDelete]
; Xóa các file log khi gỡ cài đặt
Type: filesandordirs; Name: "{app}\logs"
Type: files; Name: "{app}\*.log"

[Code]
// Code Pascal Script để kiểm tra điều kiện trước khi cài đặt
function InitializeSetup(): Boolean;
begin
  // Kiểm tra .NET Framework 4.7.2 hoặc cao hơn
  if not IsDotNetDetected('4.7.2', 0) then
  begin
    MsgBox('IISPoolManager yêu cầu .NET Framework 4.7.2 hoặc cao hơn.' + #13#13 +
           'Vui lòng tải và cài đặt .NET Framework trước khi tiếp tục.' + #13 +
           'Ứng dụng sẽ thoát ngay bây giờ.', mbError, MB_OK);
    Result := False;
  end
  else
    Result := True;
end;

// Kiểm tra IIS đã được cài đặt chưa
function IsIISInstalled(): Boolean;
var
  ResultCode: Integer;
begin
  Result := FileExists(ExpandConstant('{sys}\inetsrv\appcmd.exe'));
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
  begin
    // Kiểm tra IIS sau khi cài đặt
    if not IsIISInstalled() then
    begin
      MsgBox('Cảnh báo: IIS không được tìm thấy trên hệ thống.' + #13 +
             'Ứng dụng này yêu cầu IIS để hoạt động đúng cách.' + #13 +
             'Vui lòng cài đặt IIS từ "Turn Windows features on or off".',
             mbInformation, MB_OK);
    end;
  end;
end;

// Hàm kiểm tra .NET Framework
function IsDotNetDetected(version: string; service: cardinal): boolean;
var
    key: string;
    install, release, serviceCount: cardinal;
    check45, success: boolean;
begin
    // .NET 4.5 trở lên
    key := 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full';
    check45 := true;
    
    success := RegQueryDWordValue(HKLM, key, 'Release', release);
    
    if success then
    begin
        Result := true;
        exit;
    end;
    
    Result := false;
end;