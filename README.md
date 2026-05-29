# DualBootTimeFixer

DualBootTimeFixer is a small Windows utility to fix the common dual-boot time issue when Windows and Linux disagree about whether the hardware clock uses UTC.

## What it does

Windows normally expects the hardware clock to use local time. When dual-booting with Linux, many Linux distributions use UTC instead. This app toggles the Windows registry setting that controls whether Windows interprets the hardware clock as UTC.

## Usage

1. Open a Windows command prompt or PowerShell as Administrator.
2. Run the executable or use `dotnet run` from the project folder.

Commands:

- `DualBootTimeFixer show` - display current RTC/UTC registry setting
- `DualBootTimeFixer enable` - configure Windows to treat the hardware clock as UTC
- `DualBootTimeFixer disable` - restore Windows local time hardware clock behavior
- `DualBootTimeFixer toggle` - switch between UTC and local time mode
- `DualBootTimeFixer` (no arguments) - open the GUI

## GUI

Launch the app without command-line arguments to open a window with:

- current UTC/local RTC status
- enable / disable / toggle buttons
- current Windows time zone display
- a selector for available time zones
- an Apply and Fix Time button to update the system timezone and enable UTC hardware clock mode

When selecting a time zone, click `Apply and Fix Time` to set the Windows time zone and automatically enable UTC mode for the hardware clock, which fixes common dual-boot clock issues.

## Build

```powershell
dotnet build
```

## Run

```powershell
dotnet run -- show
```

## Notes

- This tool must be run with Administrator privileges to modify the registry.
- It only supports Windows.
