# WinSimpleSysBar

[中文](README.md) | English

A compact hardware read-out drawn straight onto the Windows taskbar, left of the notification
area. Two rows stay visible — CPU and GPU temperature/load — and a hover bubble adds memory,
GPU fan speed and GPU power.

No administrator rights, no child processes, no network, no log files. One ~43 KB exe.

![Idle and hover](docs/screenshot.png)

## What it shows

Always visible (two rows):

```
CPU:30°C/33%
GPU:34°C/6%
```

On hover, a bubble above the strip:

```
Mem:26%   GPU Fan:0%   GPU Power:16W
```

## Behaviour

- **Pressure colours** — only the numbers change colour; labels and units stay grey:

  | Metric | normal (white) | elevated (amber) | high (red) |
  | --- | --- | --- | --- |
  | CPU / GPU temperature | < 70 °C | 70–84 °C | ≥ 85 °C |
  | CPU / GPU load | < 50 % | 50–79 % | ≥ 80 % |
  | Memory load | < 60 % | 60–84 % | ≥ 85 % |

- **Quiet units** — the `C` of `°C` is set smaller and dimmer than the number.
- **Frame** — rounded hairline with a barely-there tint; its outer edges line up with the
  taskbar clock's text block.
- **Click-through** — the strip is a layered window with `WS_EX_TRANSPARENT`, so taskbar clicks
  behave normally; hover is detected by polling the cursor.
- **Theme aware** — follows the light/dark taskbar (`SystemUsesLightTheme`).
- **Dodges other widgets** — if something else is docked at the right end of the taskbar, the
  strip moves left of it instead of overlapping.
- **Hides itself** — when the taskbar auto-hides or a fullscreen app covers it.
- **Adapts** — size, font and margins are recomputed from the current taskbar height and DPI.

## Data sources

| Reading | Source | Notes |
| --- | --- | --- |
| CPU load | `GetSystemTimes` deltas | all-core average |
| CPU temperature | PDH counter `\Thermal Zone Information(*)\Temperature` | ACPI thermal zone — the only unelevated temperature source; lags behind core temperature under load |
| GPU temperature / load | NVML (`nvml.dll`) | ships with the NVIDIA driver; no `nvidia-smi` process |
| GPU fan / power | NVML `nvmlDeviceGetFanSpeed` / `nvmlDeviceGetPowerUsage` | `0%` is a real reading on cards that stop their fans at idle |
| Memory load | `GlobalMemoryStatusEx` | same basis as Task Manager |

### Not available (by design, not a bug)

- **Total system power** — desktops expose no power meter device (`\Power Meter(*)\Power` has no
  instances) and have no battery.
- **Chassis / CPU fan speed** — lives behind the motherboard Super I/O chip and needs a kernel
  driver (LibreHardwareMonitor-class tools) plus admin rights.
- **Non-NVIDIA GPUs** — no driver-free temperature/fan API, so both GPU values show `--`.

## Requirements

- Windows 10 / 11
- .NET Framework 4.x (included with Windows)
- No administrator rights

## Use

Run `dist/WinSimpleSysBar.exe`. To install into `%LOCALAPPDATA%` and register autostart:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\install.ps1
```

Tray menu: show/hide the strip, refresh interval (2/5/10 s, default 5 s), autostart, exit.
Settings live in `%APPDATA%\WinSimpleSysBar\settings.txt`.

## Build

Only the compiler that ships with Windows is required:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\build.ps1
# -> dist\WinSimpleSysBar.exe
```

## Layout

```
src/WinSimpleSysBar.cs        everything: WinForms + P/Invoke (PDH, NVML, layered window, taskbar geometry)
src/AssemblyInfo.cs     exe version metadata
scripts/build.ps1       compile with csc
scripts/install.ps1     install + autostart
scripts/make-icon.ps1   regenerate assets/app.ico
scripts/capture.ps1     taskbar screenshot helper used for visual checks
assets/app.ico          exe icon
dist/WinSimpleSysBar.exe      prebuilt binary
docs/screenshot.png     README image
```

## Privacy

Everything is read from local APIs (PDH / NVML / kernel32). No network access, no telemetry, no
log files; the only disk write is the settings file when you change something in the tray menu.

## Known limitations

- Primary taskbar only (`Shell_TrayWnd`); secondary taskbars are ignored.
- Vertical taskbars placed on other screen edges are not specially handled.
- The ACPI thermal zone is not a core-temperature sensor; expect differences from HWiNFO
  readings, especially right after load spikes.

## License

[MIT](LICENSE)
