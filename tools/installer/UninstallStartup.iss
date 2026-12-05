const
  StartupRunKey = 'Software\Microsoft\Windows\CurrentVersion\Run';
  ShellFoldersKey = 'Software\Microsoft\Windows\CurrentVersion\Explorer\Shell Folders';
  ProfileListKey = 'Software\Microsoft\Windows NT\CurrentVersion\ProfileList';
  TaskPrefix = 'QuickText.Startup.';
  TaskSourcePrefix = 'urn:desktop-startup:QuickText:';
  LegacyTaskDescription = 'QuickText logon autostart (elevated)';
  StartupLinkAccess = $80010000; { GENERIC_READ | DELETE }
  FileFlagOpenReparsePoint = $00200000;
  FileDispositionInfo = 4;

type
  IStartupLink = interface(IUnknown)
    '{000214F9-0000-0000-C000-000000000046}'
    function GetPath(Path: String; Capacity: Integer; FindData: THandle; Flags: DWORD): HResult;
  end;
  IStartupLinkStream = interface(IUnknown)
    '{00000109-0000-0000-C000-000000000046}'
    procedure GetClassID;
    procedure IsDirty;
    function Load(Stream: IUnknown): HResult;
  end;
  IStartupMemoryStream = interface(IUnknown)
    '{0000000C-0000-0000-C000-000000000046}'
    procedure Read;
    function Write(Buffer: AnsiString; Count: DWORD; var BytesWritten: DWORD): HResult;
    function Seek(Offset: Int64; Origin: DWORD; var NewPosition: Int64): HResult;
  end;

function OpenStartupKey(Root: THandle; Key: String; Options, Access: DWORD; var Handle: THandle): Longint;
  external 'RegOpenKeyExW@advapi32.dll stdcall';
function QueryStartupValue(Handle: THandle; Name: String; Reserved: THandle;
  var ValueType: DWORD; Value: String; var ByteCount: DWORD): Longint;
  external 'RegQueryValueExW@advapi32.dll stdcall';
function DeleteStartupValue(Handle: THandle; Name: String): Longint;
  external 'RegDeleteValueW@advapi32.dll stdcall';
function CloseStartupKey(Handle: THandle): Longint;
  external 'RegCloseKey@advapi32.dll stdcall';

function OpenStartupLink(Path: String; Access, Share: DWORD; Security: THandle;
  Creation, Flags: DWORD; Template: THandle): THandle;
  external 'CreateFileW@kernel32.dll stdcall';
function ReadStartupLink(Handle: THandle; Buffer: AnsiString; Count: DWORD;
  var BytesRead: DWORD; Overlapped: THandle): BOOL;
  external 'ReadFile@kernel32.dll stdcall';
function FinalStartupLinkPath(Handle: THandle; Buffer: String; Capacity, Flags: DWORD): DWORD;
  external 'GetFinalPathNameByHandleW@kernel32.dll stdcall';
function SetStartupLinkDisposition(Handle: THandle; InfoClass: Integer; var Disposition: Byte; Size: DWORD): BOOL;
  external 'SetFileInformationByHandle@kernel32.dll stdcall';
function CloseStartupLink(Handle: THandle): BOOL;
  external 'CloseHandle@kernel32.dll stdcall';
function StartupDriveType(Root: String): DWORD;
  external 'GetDriveTypeW@kernel32.dll stdcall';
function CompareStartupText(Left: String; LeftLength: Integer; Right: String;
  RightLength: Integer; IgnoreCase: BOOL): Integer;
  external 'CompareStringOrdinal@kernel32.dll stdcall';
function CreateStartupLinkStream(Memory: THandle; FreeMemory: BOOL; var Stream: IUnknown): HResult;
  external 'CreateStreamOnHGlobal@ole32.dll stdcall';

procedure CheckStartupError(Code: Longint);
begin
  if Code <> 0 then
    RaiseException(SysErrorMessage(Code));
end;

function IsStartupSid(Value: String): Boolean;
var
  I: Integer;
begin
  Result := False;
  if ((Copy(Value, 1, 9) <> 'S-1-5-21-') and (Copy(Value, 1, 9) <> 'S-1-12-1-')) or
     (Length(Value) < 10) then Exit;
  for I := 5 to Length(Value) do
    if Pos(Value[I], '0123456789-') = 0 then Exit;
  Result := True;
end;

function SameStartupText(Left, Right: String): Boolean;
begin
  Result := CompareStartupText(Left, -1, Right, -1, True) = 2; { CSTR_EQUAL }
end;

function PointsToInstalledCopy(Path, Executable: String): Boolean;
begin
  Path := Trim(Path);
  if (Length(Path) >= 2) and (Path[1] = '"') and (Path[Length(Path)] = '"') then
    Path := Copy(Path, 2, Length(Path) - 2);
  Result := SameStartupText(Path, Executable);
end;

procedure RemoveStartupRun(Root: THandle; Key, Executable: String);
var
  Handle: THandle;
  Code: Longint;
  ValueType, ByteCount: DWORD;
  Command, QuotedExecutable: String;
begin
  Code := OpenStartupKey(Root, Key, 0, $0003, Handle); { KEY_QUERY_VALUE | KEY_SET_VALUE }
  if (Code = 2) or (Code = 3) then Exit;
  CheckStartupError(Code);
  try
    SetLength(Command, 261); { Windows Run commands are limited to 260 characters. }
    ByteCount := Length(Command) * 2;
    ValueType := 0;
    Code := QueryStartupValue(Handle, 'QuickText', 0, ValueType, Command, ByteCount);
    if Code = 2 then Exit;
    CheckStartupError(Code);
    if ValueType <> 1 then Exit; { QuickText writes REG_SZ. }
    SetLength(Command, ByteCount div 2);
    if (Length(Command) > 0) and (Command[Length(Command)] = #0) then
      SetLength(Command, Length(Command) - 1);
    Command := Trim(Command);
    QuotedExecutable := '"' + Executable + '"';
    if not SameStartupText(Command, QuotedExecutable) and
       not SameStartupText(Command, QuotedExecutable + ' --autostart') then Exit;
    Code := DeleteStartupValue(Handle, 'QuickText');
    if Code <> 2 then CheckStartupError(Code);
  finally
    CloseStartupKey(Handle);
  end;
end;

procedure RemoveStartupShortcut(Path, Executable: String);
var
  Handle: THandle;
  Code: Longint;
  Capacity, BytesRead, BytesWritten, PathLength: DWORD;
  Position: Int64;
  FilePath, Target: String;
  Bytes: AnsiString;
  Stream, Link: IUnknown;
  MemoryStream: IStartupMemoryStream;
  DeleteOnClose: Byte;
begin
  { Deny replacement or writes between inspecting the link and marking that same handle for deletion. }
  Handle := OpenStartupLink(Path, StartupLinkAccess, 1, 0, 3, FileFlagOpenReparsePoint, 0);
  if Handle = THandle(-1) then
  begin
    Code := DLLGetLastError;
    if (Code = 2) or (Code = 3) then Exit;
    CheckStartupError(Code);
  end;
  try
    SetLength(FilePath, 32768);
    PathLength := FinalStartupLinkPath(Handle, FilePath, Length(FilePath), 0);
    if PathLength = 0 then CheckStartupError(DLLGetLastError);
    if (PathLength >= Length(FilePath)) or not SameStartupText(FilePath, '\\?\' + Path) then
      RaiseException('The Startup shortcut is reached through a redirected file path.');

    Capacity := 1024 * 1024 + 1;
    SetLength(Bytes, Capacity);
    if not ReadStartupLink(Handle, Bytes, Capacity, BytesRead, 0) then CheckStartupError(DLLGetLastError);
    if (BytesRead = 0) or (BytesRead = Capacity) then RaiseException('Unexpected Startup shortcut size.');
    OleCheck(CreateStartupLinkStream(0, True, Stream));
    MemoryStream := IStartupMemoryStream(Stream);
    OleCheck(MemoryStream.Write(Bytes, BytesRead, BytesWritten));
    if BytesWritten <> BytesRead then RaiseException('Could not read the entire Startup shortcut.');
    OleCheck(MemoryStream.Seek(0, 0, Position));
    Link := CreateComObject(StringToGUID('{00021401-0000-0000-C000-000000000046}'));
    OleCheck(IStartupLinkStream(Link).Load(Stream));
    SetLength(Target, 32768);
    OleCheck(IStartupLink(Link).GetPath(Target, Length(Target), 0, 4)); { SLGP_RAWPATH }
    if not SameStartupText(Target, Executable) then Exit;

    DeleteOnClose := 1;
    if not SetStartupLinkDisposition(Handle, FileDispositionInfo, DeleteOnClose, 1) then
      CheckStartupError(DLLGetLastError);
  finally
    CloseStartupLink(Handle);
  end;
end;

function OwnsStartupTask(Name, Source, Description: String): Boolean;
var
  Sid: String;
begin
  if Copy(Name, 1, Length(TaskPrefix)) = TaskPrefix then
  begin
    Sid := Copy(Name, Length(TaskPrefix) + 1, Length(Name));
    Result := IsStartupSid(Sid) and (Source = TaskSourcePrefix + Sid);
    Exit;
  end;
  if Name = 'QuickText' then
    Sid := Copy(Source, Length(TaskSourcePrefix) + 1, Length(Source))
  else
  begin
    Result := False;
    if Copy(Name, 1, Length('QuickText.')) <> 'QuickText.' then Exit;
    Sid := Copy(Name, Length('QuickText.') + 1, Length(Name));
    if not IsStartupSid(Sid) then Exit;
  end;
  Result := (Description = LegacyTaskDescription) or
    (IsStartupSid(Sid) and (Source = TaskSourcePrefix + Sid));
end;

function TaskPointsToInstalledCopy(Definition: Variant; Executable: String): Boolean;
var
  Action: Variant;
begin
  Result := False;
  if Definition.Actions.Count <> 1 then Exit;
  Action := Definition.Actions.Item(1);
  if IDispatchInvoke(Action, False, 'Type', []) <> 0 then Exit; { TASK_ACTION_EXEC }
  Result := PointsToInstalledCopy(Action.Path, Executable);
end;

function RemoveStartupTasks(Executable: String): Boolean;
var
  Service, Folder, Tasks, Task, Definition: Variant;
  TaskObject: IUnknown;
  I: Integer;
  Name: String;
begin
  Result := True;
  TaskObject := CreateComObject(StringToGUID('{0F87369F-A4E5-4CFC-BD3E-73E6154572DD}'));
  Service := IDispatch(TaskObject);
  Service.Connect();
  Folder := Service.GetFolder('\');
  Tasks := Folder.GetTasks(1); { Include hidden tasks. }
  for I := 1 to Tasks.Count do
  begin
    Task := Tasks.Item(I);
    Name := Task.Name;
    if (Name <> 'QuickText') and (Copy(Name, 1, Length('QuickText.')) <> 'QuickText.') then Continue;
    try
      Definition := Task.Definition;
      if not OwnsStartupTask(Name, Definition.RegistrationInfo.Source, Definition.RegistrationInfo.Description) then Continue;
      if TaskPointsToInstalledCopy(Definition, Executable) then Folder.DeleteTask(Name, 0);
    except
      Result := False;
      Log('Could not check or remove startup task ' + Name + ': ' + GetExceptionMessage);
    end;
  end;
end;

procedure RemoveProfileStartup(Root: THandle; Prefix, Profile, Executable: String; var Complete: Boolean);
var
  Startup, ProfileRoot: String;
begin
  try
    RemoveStartupRun(Root, Prefix + StartupRunKey, Executable);
  except
    Complete := False;
    Log('Could not check or remove startup Run value for ' + Profile + ': ' + GetExceptionMessage);
  end;

  try
    if Prefix = '' then
      Startup := GetShellFolderByCSIDL(7, False) { CSIDL_STARTUP }
    else
    begin
      if not RegQueryStringValue(Root, Prefix + ShellFoldersKey, 'Startup', Startup) then Exit;
      { Keep elevated file access within a local user profile. User shell-folder registry data is mutable. }
      if not RegQueryStringValue(HKLM, ProfileListKey + '\' + Profile, 'ProfileImagePath', ProfileRoot) then
        RaiseException('The local profile path could not be determined.');
      ProfileRoot := AddBackslash(ExpandFileName(ProfileRoot));
      if (Copy(ProfileRoot, 2, 2) <> ':\') or
         not SameStartupText(Copy(ExpandFileName(Startup), 1, Length(ProfileRoot)), ProfileRoot) then
        RaiseException('The Startup folder is outside the local profile.');
    end;
    if Startup = '' then Exit;
    if (Copy(Startup, 2, 2) <> ':\') or (StartupDriveType(Copy(Startup, 1, 3)) <> 3) then
      RaiseException('The Startup folder is not on a local fixed drive.');
    RemoveStartupShortcut(AddBackslash(ExpandFileName(Startup)) + 'QuickText.lnk', Executable);
  except
    Complete := False;
    Log('Could not check or remove Startup shortcut for ' + Profile + ': ' + GetExceptionMessage);
  end;
end;

procedure RemoveInstalledStartup(Executable: String);
var
  Complete: Boolean;
  Profiles: TArrayOfString;
  I: Integer;
begin
  Log('Checking startup entries for this QuickText installation.');
  Complete := True;
  try
    if IsAdmin then
    begin
      { UAC may have switched accounts. The original signed-in user's hive is still loaded. }
      if not RegGetSubkeyNames(HKU, '', Profiles) then RaiseException('Could not enumerate loaded user profiles.');
      for I := 0 to GetArrayLength(Profiles) - 1 do
        if IsStartupSid(Profiles[I]) then
          RemoveProfileStartup(HKU, Profiles[I] + '\', Profiles[I], Executable, Complete);
    end
    else
      RemoveProfileStartup(HKCU, '', 'the current user', Executable, Complete);
  except
    Complete := False;
    Log('Could not check user startup entries: ' + GetExceptionMessage);
  end;

  try
    if not RemoveStartupTasks(Executable) then Complete := False;
  except
    Complete := False;
    Log('Could not check scheduled startup tasks: ' + GetExceptionMessage);
  end;

  if not Complete then
  begin
    Log('QuickText startup cleanup did not complete.');
    if not UninstallSilent then
      MsgBox('Some QuickText startup entries could not be checked or removed. Check Windows Startup Apps and Task Scheduler, then retry uninstall.', mbError, MB_OK);
    Abort;
  end;
end;
