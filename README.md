# WinSimpleSysBar · 任务栏硬件监控

中文 | [English](README.en.md)

在 Windows 任务栏右下角（通知区域左侧）叠一块两行的紧凑读数，实时显示 CPU / GPU 的温度与利用率；鼠标移上去，上方弹出气泡补上内存、GPU 风扇和 GPU 功率。

不需要管理员权限，不开子进程，不联网，不写日志。单文件 exe，约 43 KB。

![正常 / 悬停](docs/screenshot.png)

## 功能

常显两行，只要这两个指标：

```
CPU:30°C/33%
GPU:34°C/6%
```

- 第一行：CPU 温度 / CPU 利用率
- 第二行：GPU 温度 / GPU 利用率

鼠标悬停时，上方弹出气泡：

```
Mem:26%   GPU Fan:0%   GPU Power:16W
```

- 内存占用、GPU 风扇转速、GPU 整卡功率
- 指针移开即消失，不占任务栏空间
- 指针要在读数上**停留约 0.3 秒**才弹出（沿任务栏扫过去点托盘图标不会误触发）；气泡显隐只改像素、不改窗口大小，所以不会闪

## 细节

- **压力分级配色**：只有数字换色，标签和单位保持灰色，避免整块变花。

  | 指标 | 正常（白） | 中等压力（琥珀） | 高压力（红） |
  | --- | --- | --- | --- |
  | CPU / GPU 温度 | < 70 °C | 70–84 °C | ≥ 85 °C |
  | CPU / GPU 利用率 | < 50 % | 50–79 % | ≥ 80 % |
  | 内存利用率 | < 60 % | 60–84 % | ≥ 85 % |

- **单位弱化**：`°C` 的 C 用更小字号和灰色，只当提示。
- **外框**：圆角细边 + 极淡填充，上下外沿与任务栏时钟的文字块对齐（70 px 任务栏里约 9 px 边距）。
- **点击穿透**：读数用 `WS_EX_TRANSPARENT` 分层窗口绘制，鼠标点击照常落到任务栏上，不挡任何按钮。
- **主题跟随**：按系统浅色/深色任务栏自动换配色（读 `SystemUsesLightTheme`）。
- **避让**：任务栏右侧若有别的挂件，读数会自动排到它左边，不重叠。
- **自动隐身**：任务栏自动隐藏、被全屏程序遮挡时，读数跟着隐藏。系统自己的浮层（托盘“隐藏图标”面板、开始菜单、输入法宿主等）不会被误判成全屏程序，不会因为点开它们就闪没。
- **不被任务栏盖住**：explorer 在托盘浮层开/关时会把任务栏重提到顶层，本程序用 `EVENT_OBJECT_REORDER` 钩子检测到后立即重新置顶，读数不会出现“消失半秒”的闪烁。
- **自适应**：改分辨率、DPI、任务栏高度后重新排版取字，字号按任务栏高度反推。

## 数据来源

| 读数 | 来源 | 说明 |
| --- | --- | --- |
| CPU 利用率 | `GetSystemTimes` 两次采样差值 | 全核平均，与任务管理器口径接近 |
| CPU 温度 | PDH 计数器 `\Thermal Zone Information(*)\Temperature` | ACPI 热区，普通权限下唯一可用的温度源；读的是主板/封装热区，负载上升时反应比核心温度慢，也可能偏低 |
| GPU 温度 / 利用率 | NVML（`nvml.dll`） | NVIDIA 驱动自带；不在 PATH 里找 nvidia-smi，也不开子进程 |
| GPU 风扇 / 功率 | NVML `nvmlDeviceGetFanSpeed` / `nvmlDeviceGetPowerUsage` | 空闲零转的显卡显示 `0%`，这是真实读数 |
| 内存利用率 | `GlobalMemoryStatusEx` | 与任务管理器“内存”百分比同源 |

### 读不到的

- **系统总功率**：台式机没有电源表设备（`\Power Meter(*)\Power` 无实例），也没有电池，普通权限拿不到整机瓦数。
- **机箱 / CPU 风扇转速**：挂在主板 Super I/O 芯片上，只能通过内核驱动读（LibreHardwareMonitor 那类），需要管理员权限。
- **非 NVIDIA 显卡**：没有通用的免驱动温度/风扇接口，GPU 两项显示 `--`。

## 系统要求

- Windows 10 / 11（x64 或 x86，anycpu）
- .NET Framework 4.x（Windows 10/11 自带，无需安装）
- 不需要管理员权限

## 使用

### 直接运行

从 Releases 页面或仓库里的 `dist/WinSimpleSysBar.exe` 下载后双击即可，任务栏上立刻出现读数，托盘出现一个仪表盘图标。

### 安装到本机（推荐）

把 exe 放到固定位置并注册开机自启：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\install.ps1
```

脚本做四件事：结束正在运行的实例 → 复制到 `%LOCALAPPDATA%\WinSimpleSysBar\` → 写 `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` → 启动新实例。

### 托盘菜单

右键托盘图标：

- **显示状态条**：临时隐藏 / 显示读数
- **刷新间隔**：2 秒 / 5 秒 / 10 秒（默认 2 秒）
- **开机自启**：写 / 删注册表启动项
- **退出**

设置保存在 `%APPDATA%\WinSimpleSysBar\settings.txt`（`intervalMs`、`visible`）。

### 卸载

托盘菜单退出，然后删掉：

```
%LOCALAPPDATA%\WinSimpleSysBar\
%APPDATA%\WinSimpleSysBar\
HKCU\Software\Microsoft\Windows\CurrentVersion\Run\WinSimpleSysBar
```

## 从源码构建

只要系统自带的 `csc.exe`（.NET Framework 4.x），没有 NuGet、没有构建系统：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\build.ps1
# -> dist\WinSimpleSysBar.exe
```

可选：重新生成图标（`assets\app.ico`，7 个尺寸，仪表盘造型）

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\make-icon.ps1
```

## 目录结构

```
src/WinSimpleSysBar.cs        全部实现：WinForms + P/Invoke（PDH、NVML、分层窗口、任务栏定位）
src/AssemblyInfo.cs     exe 版本信息
scripts/build.ps1       编译（csc）
scripts/install.ps1     安装 + 开机自启
scripts/make-icon.ps1   生成 assets/app.ico
scripts/capture.ps1     抓任务栏截图，用于自查效果
assets/app.ico          exe 图标
dist/WinSimpleSysBar.exe      已编译的二进制
docs/screenshot.png     README 用的效果图
```

## 隐私

- 不联网：全部数据来自本机 API（PDH / NVML / kernel32）。
- 不落盘：不写日志、不写缓存，唯一的磁盘写入是托盘菜单里的设置项。
- 唯一的外部依赖是 NVIDIA 驱动自带的 `nvml.dll`；没有 N 卡时该项自动降级为 `--`。

## 资源占用

实测（8 核，任务栏读数常显、悬停气泡可用）：

| 项目 | 数值 |
| --- | --- |
| CPU（默认 2 秒刷新） | **0.24% ~ 0.36%** 单核 ≈ 整机 0.03% ~ 0.045% |
| CPU（5 秒刷新） | 0.08% ~ 0.12% 单核 |
| 内存（工作集） | 启动修剪后约 3 MB，稳定在 **~10 MB** |
| 提交内存 | 约 37 MB（.NET Framework + WinForms 基线） |
| 线程 / GDI 对象 | 5 个线程 / 30 个，长时间运行不增长 |

测量方法：180 秒窗口、`TotalProcessorTime` 差值、光标停在屏幕中部（避免触发高频悬停轮询）。该计数器在本机以 15.6 ms 量化，短窗口误差约 ±0.03%。

刷新频率是最大的调节项：菜单里换 2 / 5 / 10 秒，CPU 大致线性变化。
## 已知限制

- 只在主任务栏（`Shell_TrayWnd`）显示，副屏任务栏无。
- 任务栏若贴在其他屏幕边缘（上/左/右），定位按主任务栏顶部处理，未做全方向适配。
- CPU 温度是 ACPI 热区，与 HWiNFO 之类带驱动的核心温度会有差异，尤其负载突变时。
- 渲染为 2 秒一次的重绘，数值变化不渐变；这是刻意的（避免视觉噪声）。

## 贡献

欢迎 issue / PR。改动请保持：

- 只用系统自带编译器和 .NET Framework 4.x 的 API（不引入 NuGet 包）。
- 不请求管理员权限。
- UI 文案走现有中/英文案，不硬编码在渲染代码里。

## 许可

[MIT](LICENSE)
