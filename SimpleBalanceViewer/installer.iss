#define AppName "Simple Balance Viewer"
#define AppExe "SimpleBalanceViewer.exe"
#define AppFolder "SimpleBalanceViewer"
#define PublishDir "bin\Release\net10.0-windows\publish\win-x64"
#define PublishExe AddBackslash(SourcePath) + PublishDir + "\" + AppExe

#define AppVersion GetFileVersion(PublishExe)
#if Len(AppVersion) == 0
  #undef AppVersion
  #define AppVersion "1.0.0"
#endif

[Setup]
AppId={{9C4E1A62-3D7B-4F58-A1E9-2B6C8D0F5A73}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher=SimpleBalanceViewer
DefaultDirName={autopf}\{#AppFolder}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
DisableDirPage=auto
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
SetupArchitecture=x64
MinVersion=10.0.14393
OutputDir=installer
OutputBaseFilename={#AppFolder}-{#AppVersion}-setup
SetupIconFile=app.ico
UninstallDisplayIcon={app}\{#AppExe}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
AppMutex=Local\SimpleBalanceViewer.SingleInstance
RestartApplications=no

[Languages]
Name: "chinesesimplified"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"

[Tasks]
Name: "desktopicon"; Description: "创建桌面快捷方式"; GroupDescription: "附加任务:"
Name: "autostart"; Description: "开机自动启动（最小化到托盘）"; GroupDescription: "附加任务:"

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{group}\卸载 {#AppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "SimpleBalanceViewer"; ValueData: """{app}\{#AppExe}"" --startup"; Tasks: autostart; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: none; ValueName: "SimpleBalanceViewer"; Flags: dontcreatekey uninsdeletevalue

[Run]
Filename: "{app}\{#AppExe}"; Description: "立即启动 {#AppName}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: filesandordirs; Name: "{app}"

[Code]
const
  InstalledVersionsKey64 = 'SOFTWARE\dotnet\Setup\InstalledVersions\x64';
  DesktopFxSubKey = '\sharedfx\Microsoft.WindowsDesktop.App';
  RequiredRuntimeVersion = '10.0.0';
  RuntimeDownloadUrl = 'https://dotnet.microsoft.com/download/dotnet/10.0';

function GetVersionPart(const Version: String; Index: Integer): Integer;
var
  I, Part: Integer;
  Token: String;
begin
  Result := 0;
  Part := 0;
  Token := '';

  for I := 1 to Length(Version) + 1 do
  begin
    if (I > Length(Version)) or (Version[I] = '.') then
    begin
      if Part = Index then
      begin
        Result := StrToIntDef(Token, 0);
        Exit;
      end;

      Inc(Part);
      Token := '';
    end
    else
    begin
      Token := Token + Version[I];
    end;
  end;
end;

function CompareVersionStr(const V1, V2: String): Integer;
var
  I, A, B: Integer;
begin
  Result := 0;

  for I := 0 to 3 do
  begin
    A := GetVersionPart(V1, I);
    B := GetVersionPart(V2, I);

    if A > B then
    begin
      Result := 1;
      Exit;
    end;

    if A < B then
    begin
      Result := -1;
      Exit;
    end;
  end;
end;

function RuntimeFoundInRegistry(): Boolean;
var
  Versions: TArrayOfString;
  I: Integer;
begin
  Result := False;

  if not RegGetSubkeyNames(HKLM64, InstalledVersionsKey64 + DesktopFxSubKey, Versions) then
  begin
    Log('注册表项不存在: HKLM64\' + InstalledVersionsKey64 + DesktopFxSubKey);
    Exit;
  end;

  for I := 0 to GetArrayLength(Versions) - 1 do
  begin
    Log('注册表版本: ' + Versions[I]);

    if CompareVersionStr(Versions[I], RequiredRuntimeVersion) >= 0 then
    begin
      Result := True;
    end;
  end;
end;

function RuntimeFoundUnder(const DotnetRoot: String): Boolean;
var
  SharedPath: String;
  FindRec: TFindRec;
begin
  Result := False;

  if (DotnetRoot = '') or not DirExists(DotnetRoot) then
  begin
    Exit;
  end;

  SharedPath := AddBackslash(DotnetRoot) + 'shared\Microsoft.WindowsDesktop.App';

  if not DirExists(SharedPath) then
  begin
    Log('目录不存在: ' + SharedPath);
    Exit;
  end;

  if FindFirst(AddBackslash(SharedPath) + '10*', FindRec) then
  begin
    try
      repeat
        if (FindRec.Attributes and FILE_ATTRIBUTE_DIRECTORY) <> 0 then
        begin
          Log('目录中版本: ' + FindRec.Name);

          if CompareVersionStr(FindRec.Name, RequiredRuntimeVersion) >= 0 then
          begin
            Result := True;
          end;
        end;
      until not FindNext(FindRec);
    finally
      FindClose(FindRec);
    end;
  end;
end;

function GetDotnetRoot(): String;
var
  Value: String;
begin
  Result := '';

  if RegQueryStringValue(HKLM64, InstalledVersionsKey64, 'InstallLocation', Value) then
  begin
    Log('HKLM InstallLocation: ' + Value);

    if DirExists(Value) then
    begin
      Result := Value;
      Exit;
    end;
  end;

  if RegQueryStringValue(HKCU64, InstalledVersionsKey64, 'InstallLocation', Value) then
  begin
    Log('HKCU InstallLocation: ' + Value);

    if DirExists(Value) then
    begin
      Result := Value;
      Exit;
    end;
  end;

  Value := GetEnv('DOTNET_ROOT');
  if (Value <> '') and DirExists(Value) then
  begin
    Log('DOTNET_ROOT: ' + Value);
    Result := Value;
    Exit;
  end;

  Value := ExpandConstant('{commonpf64}\dotnet');
  if DirExists(Value) then
  begin
    Log('默认路径: ' + Value);
    Result := Value;
    Exit;
  end;

  Value := ExpandConstant('{commonpf}\dotnet');
  if DirExists(Value) then
  begin
    Log('默认路径: ' + Value);
    Result := Value;
    Exit;
  end;

  Value := ExpandConstant('{localappdata}\Microsoft\dotnet');
  if DirExists(Value) then
  begin
    Log('用户目录: ' + Value);
    Result := Value;
  end;
end;

function IsDesktopRuntimeInstalled(): Boolean;
begin
  Result := RuntimeFoundInRegistry();

  if not Result then
  begin
    Result := RuntimeFoundUnder(GetDotnetRoot());
  end;
end;

function InitializeSetup(): Boolean;
var
  ErrorCode: Integer;
  Answer: Integer;
begin
  Result := True;

  if IsDesktopRuntimeInstalled() then
  begin
    Log('已检测到 .NET Desktop Runtime 10');
    Exit;
  end;

  Log('未检测到 .NET Desktop Runtime 10');

  Answer := MsgBox(
    '未检测到 .NET Desktop Runtime 10 (x64)。' + #13#10 + #13#10 +
    '是否现在打开下载页面？（下载安装后请重新运行本安装包）',
    mbConfirmation, MB_YESNO);

  if Answer = IDYES then
  begin
    ShellExec('open', RuntimeDownloadUrl, '', '', SW_SHOWNORMAL, ewNoWait, ErrorCode);
  end;

  Result := False;
end;
