"""Run once per clean, disposable Windows VM with 64-bit Python.

    python installer-upgrade.py QuickText-v1.5.0-setup.exe candidate.exe 1.5.2
    python installer-upgrade.py QuickText-v1.5.1-setup.exe candidate.exe 1.5.2

Use a fresh VM for each command. Pass the candidate's actual AppVersion.
Both installers run silently with their normal defaults. The VM retains the
installation for inspection. No QuickText application process is launched.
"""

import argparse
import os
import subprocess
import winreg
from pathlib import Path


UNINSTALL_KEY = (
    r"Software\Microsoft\Windows\CurrentVersion\Uninstall"
    r"\{E8125AE1-BB4A-441C-8EB6-C098323E0914}_is1"
)


def registered_version(hive):
    try:
        key = winreg.OpenKey(hive, UNINSTALL_KEY, 0, winreg.KEY_READ | winreg.KEY_WOW64_64KEY)
    except FileNotFoundError:
        return None
    with key:
        return winreg.QueryValueEx(key, "DisplayVersion")[0]


def install(path):
    subprocess.run(
        [path, "/VERYSILENT", "/SUPPRESSMSGBOXES", "/NORESTART", "/SP-"],
        check=True, timeout=180,
    )


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("baseline", type=Path)
    parser.add_argument("candidate", type=Path)
    parser.add_argument("candidate_version")
    args = parser.parse_args()
    baselines = {"QuickText-v1.5.0-setup.exe": ("user", "1.5.0"),
                 "QuickText-v1.5.1-setup.exe": ("machine", "1.5.1")}
    if args.baseline.name not in baselines or not all(p.is_file() for p in (args.baseline, args.candidate)):
        parser.error("Supply a released baseline installer and an existing candidate installer.")
    scope, baseline_version = baselines[args.baseline.name]
    if baseline_version == args.candidate_version:
        parser.error("The candidate needs a distinct AppVersion.")

    hives = {"user": winreg.HKEY_CURRENT_USER, "machine": winreg.HKEY_LOCAL_MACHINE}
    dirs = {"user": Path(os.environ["LOCALAPPDATA"]) / "Programs/QuickText",
            "machine": Path(os.environ["ProgramFiles"]) / "QuickText"}
    shortcut = Path("Microsoft/Windows/Start Menu/Programs/QuickText/QuickText.lnk")
    links = {"user": Path(os.environ["APPDATA"]) / shortcut,
             "machine": Path(os.environ["ProgramData"]) / shortcut}
    if (any(registered_version(h) for h in hives.values()) or
            any(p.exists() for p in [*dirs.values(), *links.values(), Path(os.environ["APPDATA"]) / "QuickText"])):
        raise RuntimeError("Use a clean VM without an existing QuickText installation or profile.")

    def check_install(version):
        for mode, hive in hives.items():
            expected = mode == scope
            actual = (registered_version(hive), (dirs[mode] / "QuickText.exe").is_file(), links[mode].is_file())
            wanted = (version if expected else None, expected, expected)
            if actual != wanted:
                raise AssertionError(f"{mode} (registered version, executable, shortcut): {actual}, expected {wanted}")

    install(args.baseline.resolve())
    check_install(baseline_version)
    data = Path(os.environ["APPDATA"]) / "QuickText" / "settings.json"
    data.parent.mkdir()
    saved = b'{"CheckUpdates":true}'
    data.write_bytes(saved)

    install(args.candidate.resolve())
    check_install(args.candidate_version)
    if data.read_bytes() != saved:
        raise AssertionError("Upgrade changed the existing settings.")
    print(f"PASS: {baseline_version} -> {args.candidate_version}, one {scope} installation")


if __name__ == "__main__":
    main()
