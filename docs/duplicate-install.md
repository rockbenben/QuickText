# QuickText v1.5.0 → v1.5.1

## 中文

如果升级后 Windows 的应用列表里同时出现 QuickText **1.5.0** 和 **1.5.1**，可以按以下步骤移除旧版，保留新版和个人数据。只有一个安装条目或使用 ZIP 便携版的用户可以跳过。

1. **辨认两份程序。** 在文件资源管理器中右键单击各自的 `QuickText.exe`，打开「属性 → 详细信息」查看产品版本。默认情况下，要移除的 **1.5.0** 位于 `%LOCALAPPDATA%\Programs\QuickText`，要保留的 **1.5.1** 位于 `%ProgramFiles%\QuickText`。如果自选过目录，以实际路径和版本为准。确认两份程序位于不同目录后再继续。
2. **备份并退出。** 在 QuickText 设置中记下正在使用的数据文件夹，将片段库导出为备份 ZIP，存到两个安装目录之外。从系统托盘退出 QuickText，然后将 `%APPDATA%\QuickText` 复制到备份位置，以保留设置和使用记录。如果旧程序旁有 `QuickText.portable` 标记，也复制同目录的整个 `Data` 文件夹。保留原片段库，包括自定义或同步目录。
3. **只卸载 1.5.0。** 打开 Windows「设置 → 应用」，找到版本为 **1.5.0** 的 QuickText 条目并选择「卸载」。如果条目难以区分，可以直接打开第 1 步确认的 **1.5.0** 目录，运行其中的卸载程序（通常是 `unins000.exe`）。若无法核实版本或目录，请停在这一步。用卸载程序清除旧版的文件和登记，保留备份和数据目录。
4. **核对保留的版本。** 应用列表中应只剩 **1.5.1**。从第 1 步确认的新版目录启动 `QuickText.exe`，检查设置和常用片段。若片段库为空，先在设置中核对原数据文件夹。查看常用快捷方式的「属性 → 目标」，将仍指向旧目录的快捷方式替换为指向新版的快捷方式。

## English

If Windows lists **both QuickText 1.5.0 and 1.5.1** after an upgrade, follow these steps to remove the older installation and keep your data. You can skip this procedure if you have a single installation or use a portable ZIP.

1. **Identify both copies.** In File Explorer, right-click each `QuickText.exe` and check **Properties → Details → Product version**. By default, **1.5.0** is in `%LOCALAPPDATA%\Programs\QuickText` and **1.5.1**, the copy to keep, is in `%ProgramFiles%\QuickText`. If you chose custom directories, use the actual paths and versions. Continue only after confirming that the two executables are in separate directories.
2. **Back up and exit.** In QuickText settings, note the active data folder and export the snippet library to a backup ZIP outside both installation directories. Exit QuickText from the system tray, then copy `%APPDATA%\QuickText` to your backup location to preserve settings and usage history. If the old executable has a `QuickText.portable` marker beside it, also copy its entire `Data` folder. Keep the original library, including any custom or synced folder.
3. **Uninstall 1.5.0 only.** In Windows **Settings → Apps**, select the QuickText entry showing **1.5.0** and choose **Uninstall**. If the entries are hard to distinguish, run the uninstaller (usually `unins000.exe`) in the **1.5.0** directory you verified in step 1. Stop if you cannot confirm the version or directory. Let the uninstaller remove the old program files and registration. Leave your backups and data folders in place.
4. **Verify the remaining copy.** Windows should now list only **1.5.1**. Launch `QuickText.exe` from the newer directory you identified in step 1 and check your settings and a familiar snippet. If the library appears empty, check the configured data folder first. For shortcuts you use, open **Properties → Target** and replace any shortcut that still points to the older directory.
