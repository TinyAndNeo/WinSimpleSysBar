# Changelog

本项目遵循 [语义化版本](https://semver.org/lang/zh-CN/)；日期为本地发布日。

## [1.0.0] - 2026-11-29

首个公开版本。

### 功能

- 任务栏常显两行读数：`CPU:温度/利用率`、`GPU:温度/利用率`。
- 悬停气泡：内存占用、GPU 风扇转速、GPU 整卡功率。
- 压力分级配色（白 / 琥珀 / 红），仅数字变色。
- 圆角外框，外沿与任务栏时钟文字对齐；`°C` 的 C 缩小淡化。
- 点击穿透（`WS_EX_TRANSPARENT`），不遮挡任务栏操作。
- 跟随系统深浅色主题；任务栏高度 / DPI 变化后自动重排。
- 自动避让任务栏右侧的其它挂件；任务栏自动隐藏或被全屏遮挡时隐藏。
- 托盘菜单：显示/隐藏、刷新间隔（1/2/5 秒）、开机自启、退出。
- 安装脚本：复制到 `%LOCALAPPDATA%\WinSimpleSysBar`、写开机自启、启动。
- 单文件 exe，约 43 KB，仅依赖系统自带 .NET Framework 4.x。

### 数据来源

- CPU 利用率：`GetSystemTimes` 差值。
- CPU 温度：PDH `\Thermal Zone Information(*)\Temperature`（ACPI 热区）。
- GPU 温度 / 利用率 / 风扇 / 功率：NVML。
- 内存：`GlobalMemoryStatusEx`。

### 已知限制

- 仅主任务栏；非 NVIDIA 显卡无 GPU 读数；系统总功率与机箱风扇转速不可读（需驱动）。
