using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace WinSimpleSysBar
{
    // ---------------------------------------------------------------- native
    internal static class Native
    {
        public const int WS_EX_LAYERED = 0x80000;
        public const int WS_EX_TRANSPARENT = 0x20;
        public const int WS_EX_NOACTIVATE = 0x08000000;
        public const int WS_EX_TOOLWINDOW = 0x80;

        public const uint ULW_ALPHA = 2;
        public const byte AC_SRC_OVER = 0;
        public const byte AC_SRC_ALPHA = 1;

        public const uint PDH_FMT_DOUBLE = 0x00000200;

        public const int DIB_RGB_COLORS = 0;
        public const int BI_RGB = 0;

        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_SHOWWINDOW = 0x0040;
        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT { public int X, Y; public POINT(int x, int y) { X = x; Y = y; } }

        [StructLayout(LayoutKind.Sequential)]
        public struct SIZE { public int Width, Height; public SIZE(int w, int h) { Width = w; Height = h; } }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct BLENDFUNCTION
        {
            public byte BlendOp; public byte BlendFlags; public byte SourceConstantAlpha; public byte AlphaFormat;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFOHEADER
        {
            public uint biSize; public int biWidth; public int biHeight;
            public ushort biPlanes; public ushort biBitCount; public uint biCompression;
            public uint biSizeImage; public int biXPelsPerMeter; public int biYPelsPerMeter;
            public uint biClrUsed; public uint biClrImportant;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFO
        {
            public BITMAPINFOHEADER bmiHeader;
            public uint bmiColors;
        }

        public delegate bool EnumChildProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr FindWindow(string className, string windowName);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr FindWindowEx(IntPtr parent, IntPtr childAfter, string className, string windowName);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool EnumChildWindows(IntPtr parent, EnumChildProc callback, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder text, int count);

        /// <summary>DWMWA_CLOAKED: non-zero for shell-owned windows that are not on screen.</summary>
        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hWnd, int attribute, out int value, int size);

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out POINT point);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr insertAfter, int x, int y, int cx, int cy, uint flags);

        public const uint GW_HWNDPREV = 3;
        public const uint EVENT_OBJECT_REORDER = 0x8004;
        public const uint EVENT_SYSTEM_FOREGROUND = 0x0003;
        public const uint WINEVENT_OUTOFCONTEXT = 0x0000;
        public const uint WINEVENT_SKIPOWNPROCESS = 0x0002;

        public delegate void WinEventDelegate(IntPtr hook, uint eventType, IntPtr hWnd,
            int idObject, int idChild, uint eventThread, uint eventTime);

        [DllImport("user32.dll")]
        public static extern IntPtr GetWindow(IntPtr hWnd, uint cmd);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetWinEventHook(uint eventMin, uint eventMax, IntPtr module,
            WinEventDelegate callback, uint processId, uint threadId, uint flags);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnhookWinEvent(IntPtr hook);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UpdateLayeredWindow(IntPtr hWnd, IntPtr dstDC, ref POINT dstPos, ref SIZE size,
            IntPtr srcDC, ref POINT srcPos, int colorKey, ref BLENDFUNCTION blend, uint flags);

        [DllImport("user32.dll")]
        public static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern int ReleaseDC(IntPtr hWnd, IntPtr hdc);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr context);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateCompatibleDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateDIBSection(IntPtr hdc, ref BITMAPINFO info, uint usage,
            out IntPtr bits, IntPtr section, uint offset);

        [DllImport("gdi32.dll")]
        public static extern IntPtr SelectObject(IntPtr hdc, IntPtr obj);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr obj);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteDC(IntPtr hdc);

        [DllImport("kernel32.dll")]
        public static extern bool GetSystemTimes(out long idle, out long kernel, out long user);

        /// <summary>Trim the working set; the runtime keeps far more resident than this app touches.</summary>
        [DllImport("psapi.dll")]
        public static extern bool EmptyWorkingSet(IntPtr process);

        [StructLayout(LayoutKind.Sequential)]
        public struct MEMORYSTATUSEX
        {
            public uint Length; public uint MemoryLoad;
            public ulong TotalPhys; public ulong AvailPhys;
            public ulong TotalPageFile; public ulong AvailPageFile;
            public ulong TotalVirtual; public ulong AvailVirtual;
            public ulong AvailExtendedVirtual;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX status);

        // PDH ---------------------------------------------------------------
        [StructLayout(LayoutKind.Sequential)]
        public struct PDH_FMT_COUNTERVALUE_ITEM
        {
            public IntPtr szName;
            public uint CStatus;
            public double doubleValue;
        }

        [DllImport("pdh.dll", EntryPoint = "PdhOpenQueryW", CharSet = CharSet.Unicode)]
        public static extern uint PdhOpenQuery(string dataSource, IntPtr userData, out IntPtr query);

        [DllImport("pdh.dll", EntryPoint = "PdhAddCounterW", CharSet = CharSet.Unicode)]
        public static extern uint PdhAddCounter(IntPtr query, string path, IntPtr userData, out IntPtr counter);

        [DllImport("pdh.dll")]
        public static extern uint PdhCollectQueryData(IntPtr query);

        [DllImport("pdh.dll", EntryPoint = "PdhGetFormattedCounterArrayW", CharSet = CharSet.Unicode)]
        public static extern uint PdhGetFormattedCounterArray(IntPtr counter, uint format,
            ref uint bufferSize, ref uint itemCount, IntPtr buffer);

        [DllImport("pdh.dll")]
        public static extern uint PdhCloseQuery(IntPtr query);

        // NVML --------------------------------------------------------------
        [StructLayout(LayoutKind.Sequential)]
        public struct NVML_UTILIZATION
        {
            public uint Gpu;
            public uint Memory;
        }

        [DllImport("nvml.dll", EntryPoint = "nvmlInit_v2")]
        public static extern int NvmlInit();

        [DllImport("nvml.dll", EntryPoint = "nvmlShutdown")]
        public static extern int NvmlShutdown();

        [DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetHandleByIndex_v2")]
        public static extern int NvmlHandle(uint index, out IntPtr device);

        [DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetTemperature")]
        public static extern int NvmlTemperature(IntPtr device, int sensor, out uint celsius);

        [DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetUtilizationRates")]
        public static extern int NvmlUtilization(IntPtr device, out NVML_UTILIZATION utilization);

        [DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetFanSpeed")]
        public static extern int NvmlFanSpeed(IntPtr device, out uint percent);

        [DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetPowerUsage")]
        public static extern int NvmlPowerUsage(IntPtr device, out uint milliwatts);

        public static void EnableDpiAwareness()
        {
            try { if (SetProcessDpiAwarenessContext(new IntPtr(-4))) return; } catch { }
            try { SetProcessDPIAware(); } catch { }
        }
    }

    // --------------------------------------------------------------- metrics
    internal sealed class Metrics : IDisposable
    {
        private long prevIdle, prevKernel, prevUser;
        private bool haveSystemTimes;

        private IntPtr pdhQuery, pdhCounter;
        private bool pdhReady;

        private IntPtr nvmlDevice;
        private bool nvmlReady;

        public double? CpuLoad { get; private set; }
        public double? CpuTemp { get; private set; }
        public double? GpuLoad { get; private set; }
        public double? GpuTemp { get; private set; }
        public double? GpuFan { get; private set; }
        public double? GpuPowerW { get; private set; }
        public double? MemLoad { get; private set; }

        public string CpuTempSource { get; private set; }
        public string GpuName { get; private set; }
        public string Status { get; private set; }

        public Metrics()
        {
            CpuTempSource = null;
            GpuName = null;
            Status = "ok";
            TryInitPdh();
            TryInitNvml();
        }

        private void TryInitPdh()
        {
            try
            {
                IntPtr query;
                if (Native.PdhOpenQuery(null, IntPtr.Zero, out query) != 0) { Status = "pdh-open-failed"; return; }
                IntPtr counter;
                // ACPI thermal zones: the only CPU-adjacent temperature available
                // to an unelevated process on most machines.
                if (Native.PdhAddCounter(query, @"\Thermal Zone Information(*)\Temperature", IntPtr.Zero, out counter) != 0)
                {
                    Native.PdhCloseQuery(query);
                    Status = "pdh-counter-missing";
                    return;
                }
                pdhQuery = query;
                pdhCounter = counter;
                pdhReady = true;
                CpuTempSource = "acpi";
            }
            catch
            {
                Status = "pdh-unavailable";
            }
        }

        private void TryInitNvml()
        {
            try
            {
                if (Native.NvmlInit() != 0) { Status = "nvml-init-failed"; return; }
                IntPtr device;
                if (Native.NvmlHandle(0, out device) != 0) { Native.NvmlShutdown(); return; }
                nvmlDevice = device;
                nvmlReady = true;
            }
            catch
            {
                nvmlReady = false;
            }
        }

        public void Sample()
        {
            SampleCpuLoad();
            SampleMemory();
            SampleCpuTemp();
            SampleGpu();
        }

        private void SampleCpuLoad()
        {
            long idle, kernel, user;
            if (!Native.GetSystemTimes(out idle, out kernel, out user)) return;
            if (!haveSystemTimes)
            {
                prevIdle = idle; prevKernel = kernel; prevUser = user;
                haveSystemTimes = true;
                return;
            }
            long idleDelta = idle - prevIdle;
            long totalDelta = (kernel - prevKernel) + (user - prevUser);
            prevIdle = idle; prevKernel = kernel; prevUser = user;
            if (totalDelta <= 0) return;
            // Kernel time includes idle time, so busy = total - idle.
            double busy = totalDelta - idleDelta;
            if (busy < 0) busy = 0;
            CpuLoad = Math.Round(busy * 100.0 / totalDelta, 0);
        }

        private void SampleMemory()
        {
            Native.MEMORYSTATUSEX status = new Native.MEMORYSTATUSEX();
            status.Length = (uint)Marshal.SizeOf(typeof(Native.MEMORYSTATUSEX));
            if (!Native.GlobalMemoryStatusEx(ref status)) return;
            MemLoad = status.MemoryLoad;
        }

        private void SampleCpuTemp()
        {
            if (!pdhReady) return;
            try
            {
                Native.PdhCollectQueryData(pdhQuery);
                uint size = 0, count = 0;
                uint rc = Native.PdhGetFormattedCounterArray(pdhCounter, Native.PDH_FMT_DOUBLE, ref size, ref count, IntPtr.Zero);
                if (size == 0) return;
                IntPtr buffer = Marshal.AllocHGlobal((int)size);
                try
                {
                    rc = Native.PdhGetFormattedCounterArray(pdhCounter, Native.PDH_FMT_DOUBLE, ref size, ref count, buffer);
                    if (rc != 0 || count == 0) return;
                    int stride = Marshal.SizeOf(typeof(Native.PDH_FMT_COUNTERVALUE_ITEM));
                    double hottest = double.MinValue;
                    for (int i = 0; i < count; i++)
                    {
                        IntPtr itemPtr = new IntPtr(buffer.ToInt64() + i * stride);
                        Native.PDH_FMT_COUNTERVALUE_ITEM item =
                            (Native.PDH_FMT_COUNTERVALUE_ITEM)Marshal.PtrToStructure(itemPtr, typeof(Native.PDH_FMT_COUNTERVALUE_ITEM));
                        double value = item.doubleValue;
                        if (value <= 0) continue;
                        if (value > 1000.0) value = value / 10.0;   // tenths of kelvin
                        if (value > 150.0) value = value - 273.15;  // kelvin
                        if (value < -20.0 || value > 150.0) continue;
                        if (value > hottest) hottest = value;
                    }
                    if (hottest > double.MinValue) CpuTemp = Math.Round(hottest, 0);
                }
                finally
                {
                    Marshal.FreeHGlobal(buffer);
                }
            }
            catch
            {
                pdhReady = false;
            }
        }

        private void SampleGpu()
        {
            if (!nvmlReady) return;
            try
            {
                uint celsius;
                if (Native.NvmlTemperature(nvmlDevice, 0, out celsius) == 0) GpuTemp = celsius;
                Native.NVML_UTILIZATION utilization;
                if (Native.NvmlUtilization(nvmlDevice, out utilization) == 0) GpuLoad = utilization.Gpu;
                uint fan;
                // Fans stopped at idle report 0, which is a real reading; only a
                // driver error means "unknown".
                if (Native.NvmlFanSpeed(nvmlDevice, out fan) == 0) GpuFan = fan;
                uint milliwatts;
                if (Native.NvmlPowerUsage(nvmlDevice, out milliwatts) == 0) GpuPowerW = milliwatts / 1000.0;
                if (GpuName == null) GpuName = "NVIDIA GPU";
            }
            catch
            {
                nvmlReady = false;
            }
        }

        public void Dispose()
        {
            try
            {
                if (pdhQuery != IntPtr.Zero) Native.PdhCloseQuery(pdhQuery);
            }
            catch { }
            pdhQuery = IntPtr.Zero;
            try
            {
                if (nvmlReady) Native.NvmlShutdown();
            }
            catch { }
            nvmlReady = false;
        }
    }

    // -------------------------------------------------------------- geometry

    internal static class Taskbar
    {
        private static readonly string[] SystemChildren =
        {
            "MSTaskSwWClass", "MSTaskListWClass", "DynamicContent1", "DynamicContent2",
            "TrayNotifyWnd", "TrayButton", "Start", "ReBarWindow32", "ToolbarWindow32",
        };

        /// <summary>Cached across the 150 ms hover poll: FindWindow is a window walk, not a lookup.</summary>
        private static IntPtr shellHandle;
        private static uint shellProcessId;

        public static IntPtr Handle
        {
            get
            {
                if (shellHandle != IntPtr.Zero && Native.IsWindow(shellHandle)) return shellHandle;
                shellProcessId = 0;
                shellHandle = Native.FindWindow("Shell_TrayWnd", null);
                return shellHandle;
            }
        }

        /// <summary>The explorer.exe process that owns the taskbar, resolved once per shell window.</summary>
        private static uint ShellProcessId()
        {
            IntPtr shell = Handle;
            if (shell == IntPtr.Zero) return 0;
            if (shellProcessId != 0) return shellProcessId;
            uint pid;
            Native.GetWindowThreadProcessId(shell, out pid);
            shellProcessId = pid;
            return pid;
        }

        public static Native.RECT RectOf(IntPtr hWnd)
        {
            Native.RECT rect;
            Native.GetWindowRect(hWnd, out rect);
            return rect;
        }

        /// <summary>
        /// Right edge of the space a status readout may occupy: the left side of
        /// the nearest taskbar-hosted widget (the 360 deskband on this machine,
        /// for instance), or the notification area when no such widget exists.
        /// </summary>
        public static int RightBoundary(out Native.RECT taskbar, out int minBarLeft)
        {
            taskbar = new Native.RECT();
            int seenLeft = int.MaxValue;
            IntPtr shell = Handle;
            if (shell == IntPtr.Zero)
            {
                minBarLeft = seenLeft;
                return 0;
            }
            taskbar = RectOf(shell);
            int taskTop = taskbar.Top;
            int taskBottom = taskbar.Bottom;
            IntPtr notify = Native.FindWindowEx(shell, IntPtr.Zero, "TrayNotifyWnd", null);
            int boundary = notify != IntPtr.Zero ? RectOf(notify).Left : taskbar.Right - 200;

            IntPtr rebar = Native.FindWindowEx(shell, IntPtr.Zero, "ReBarWindow32", null);
            IntPtr parent = rebar != IntPtr.Zero ? rebar : shell;
            Native.EnumChildProc callback = delegate(IntPtr child, IntPtr param)
            {
                Native.RECT rect;
                if (!Native.GetWindowRect(child, out rect)) return true;
                if (rect.Right <= rect.Left || rect.Bottom <= rect.Top) return true;
                if (rect.Top < taskTop || rect.Bottom > taskBottom) return true;
                if (!Native.IsWindowVisible(child)) return true;
                StringBuilder cls = new StringBuilder(128);
                GetClassNameSafe(child, cls);
                string name = cls.ToString();
                for (int i = 0; i < SystemChildren.Length; i++)
                {
                    if (string.Equals(name, SystemChildren[i], StringComparison.OrdinalIgnoreCase)) return true;
                }
                // A foreign widget docked on the taskbar: keep clear of it.
                if (rect.Left < seenLeft) seenLeft = rect.Left;
                if (rect.Left < boundary) boundary = rect.Left;
                return true;
            };
            Native.EnumChildWindows(parent, callback, IntPtr.Zero);
            minBarLeft = seenLeft;
            return boundary;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder text, int count);

        private static void GetClassNameSafe(IntPtr hWnd, StringBuilder text)
        {
            try { GetClassName(hWnd, text, text.Capacity); } catch { }
        }

        public static bool IsTaskbarShown(Native.RECT taskbar)
        {
            if (taskbar.Right - taskbar.Left < 8 || taskbar.Bottom - taskbar.Top < 8) return false;
            IntPtr shell = Handle;
            if (shell == IntPtr.Zero) return false;
            if (!Native.IsWindowVisible(shell)) return false;
            // An auto-hidden taskbar keeps its window "visible" while sliding off
            // the monitor edge, so judge by the on-screen part.
            Rectangle bounds = Screen.FromHandle(shell).Bounds;
            int top = Math.Max(taskbar.Top, bounds.Top);
            int bottom = Math.Min(taskbar.Bottom, bounds.Bottom);
            int left = Math.Max(taskbar.Left, bounds.Left);
            int right = Math.Min(taskbar.Right, bounds.Right);
            return (bottom - top) >= 8 && (right - left) >= 8;
        }

        /// <summary>
        /// True when the taskbar sits above the given window in the z-order.
        /// Explorer raises it to the top of the topmost band while the tray flyout
        /// opens or closes, which would leave this window covered by the opaque
        /// taskbar until something happens to repaint it.
        /// </summary>
        public static bool IsShellAbove(IntPtr hwnd)
        {
            IntPtr shell = Handle;
            if (shell == IntPtr.Zero || hwnd == IntPtr.Zero) return false;
            IntPtr current = hwnd;
            for (int i = 0; i < 80; i++)
            {
                current = Native.GetWindow(current, Native.GW_HWNDPREV);
                if (current == IntPtr.Zero) return false;
                if (current == shell) return true;
            }
            return false;
        }

        /// <summary>
        /// True when the foreground window belongs to the taskbar's own process
        /// (the shell): tray flyouts, Start, menus, the taskbar itself.
        /// </summary>
        public static bool IsShellForeground()
        {
            IntPtr shell = Handle;
            if (shell == IntPtr.Zero) return false;
            IntPtr foreground = Native.GetForegroundWindow();
            if (foreground == IntPtr.Zero || foreground == shell) return true;
            uint foregroundProcess;
            Native.GetWindowThreadProcessId(foreground, out foregroundProcess);
            return foregroundProcess == ShellProcessId();
        }

        /// <summary>
        /// True when a real application covers its monitor. Shell surfaces (tray
        /// overflow flyout, Start, context menus, the IME host) are monitor-sized
        /// too, so they must never count as "someone went fullscreen".
        /// </summary>
        public static bool ForegroundIsFullscreen(IntPtr ownHandle)
        {
            IntPtr foreground = Native.GetForegroundWindow();
            if (foreground == IntPtr.Zero || foreground == ownHandle) return false;
            StringBuilder cls = new StringBuilder(128);
            GetClassNameSafe(foreground, cls);
            string name = cls.ToString();
            if (name == "Progman" || name == "WorkerW" || name == "Shell_TrayWnd"
                || name == "MultitaskingViewFrame" || name == "ForegroundStaging"
                || name == "NotifyIconOverflowWindow" || name == "TopLevelWindowForOverflowXamlIsland"
                || name == "Windows.UI.Core.CoreWindow" || name == "XamlExplorerHostIslandWindow"
                || name == "TaskListThumbnailWnd" || name == "MSCTFIME UI" || name == "IME")
            {
                return false;
            }

            // Everything the shell owns (flyouts, Start, menus) belongs to the
            // taskbar's own process; a fullscreen application never does.
            if (ShellProcessId() != 0)
            {
                uint foregroundProcess;
                Native.GetWindowThreadProcessId(foreground, out foregroundProcess);
                if (foregroundProcess == ShellProcessId()) return false;
            }

            // Cloaked windows are composed away by DWM even though they report as
            // visible; the text-input host is a permanent example.
            int cloaked;
            if (Native.DwmGetWindowAttribute(foreground, 14, out cloaked, sizeof(int)) == 0 && cloaked != 0) return false;

            Native.RECT rect;
            if (!Native.GetWindowRect(foreground, out rect)) return false;
            Rectangle bounds = Screen.FromHandle(foreground).Bounds;
            return rect.Left <= bounds.Left && rect.Top <= bounds.Top
                && rect.Right >= bounds.Right && rect.Bottom >= bounds.Bottom;
        }
    }

    // -------------------------------------------------------------- settings
    internal sealed class Settings
    {
        public int IntervalMs = 2000;
        public bool Visible = true;

        private static string Directory
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WinSimpleSysBar");
            }
        }

        private static string FilePath
        {
            get { return Path.Combine(Directory, "settings.txt"); }
        }

        public static Settings Load()
        {
            Settings settings = new Settings();
            try
            {
                if (!File.Exists(FilePath)) return settings;
                foreach (string line in File.ReadAllLines(FilePath))
                {
                    int split = line.IndexOf('=');
                    if (split <= 0) continue;
                    string key = line.Substring(0, split).Trim();
                    string value = line.Substring(split + 1).Trim();
                    if (key == "intervalMs")
                    {
                        int parsed;
                        if (int.TryParse(value, out parsed) && parsed >= 500 && parsed <= 30000) settings.IntervalMs = parsed;
                    }
                    else if (key == "visible")
                    {
                        settings.Visible = value != "0";
                    }
                }
            }
            catch { }
            return settings;
        }

        public void Save()
        {
            try
            {
                if (!System.IO.Directory.Exists(Directory)) System.IO.Directory.CreateDirectory(Directory);
                File.WriteAllText(FilePath, "intervalMs=" + IntervalMs + Environment.NewLine + "visible=" + (Visible ? "1" : "0") + Environment.NewLine);
            }
            catch { }
        }
    }

    // ------------------------------------------------------------- the strip
    internal sealed class BarForm : Form
    {
        private const int PadY = 3;

        private readonly IntPtr ownHandle;
        private readonly Metrics metrics;
        private readonly Timer hoverTimer;
        private string lastSignature;
        private Font font;
        private Font smallFont;
        private int fontPixels;
        /// <summary>Measured run widths, keyed by font role + text; cleared when the font changes.</summary>
        private readonly Dictionary<string, float> widthCache = new Dictionary<string, float>(StringComparer.Ordinal);
        private float lineHeightPx;
        private bool hovered;
        /// <summary>How long the pointer must rest on the strip before the bubble shows.</summary>
        private const int HoverDwellMs = 320;
        private int hoverArmedAt;
        /// <summary>Poll cadence: fast only while the pointer is near the strip or the shell owns focus.</summary>
        private const int PollFastMs = 120;
        private const int PollSlowMs = 400;
        /// <summary>Top edge of the taskbar, so the poller can tell "near" from "far"; 0 when unknown.</summary>
        private int stripTop;
        /// <summary>Diagnostic only: `--hover` pins the bubble open for screenshots.</summary>
        private readonly bool forceHover;
        /// <summary>Right anchor last accepted; frozen while the shell owns focus.</summary>
        private int stableBarrier;
        private Rectangle hitBox;
        private Color frameFill;
        private Color frameBorder;
        private Color bubbleFill;
        private Color bubbleBorder;
        /// <summary>Taskbar theme, cached until a settings broadcast or the slow recheck.</summary>
        private bool cachedLightTheme;
        private bool themeDirty = true;
        private int themeRecheckTick;
        /// <summary>Z-order watchdog: re-raise the strip whenever the shell climbs above it.</summary>
        private Native.WinEventDelegate winEventCallback;
        private IntPtr winEventHook;
        private int lastRaiseAt;
        private int raiseCheckTick;
        /// <summary>Reused layered-window surface; recreated only when the bitmap size changes.</summary>
        private IntPtr paintDc = IntPtr.Zero;
        private IntPtr paintDib = IntPtr.Zero;
        private IntPtr paintBits = IntPtr.Zero;
        private int paintWidth;
        private int paintHeight;
        private int paintedX = int.MinValue;
        private int paintedY = int.MinValue;
        private int paintedWidth;
        private int paintedHeight;

        public bool Wanted = true;

        public BarForm(Metrics metrics)
        {
            this.metrics = metrics;
            foreach (string arg in Environment.GetCommandLineArgs())
            {
                if (string.Equals(arg, "--hover", StringComparison.OrdinalIgnoreCase)) forceHover = true;
            }
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            BackColor = Color.Black;
            ownHandle = Handle;
            UpdateFont(70);

            // The strip is click-through, so it can never raise a mouse event:
            // hover is polled against the last laid-out box instead.
            hoverTimer = new Timer();
            hoverTimer.Interval = 150;
            hoverTimer.Tick += delegate { CheckHover(); };
            hoverTimer.Start();

            // Explorer re-raises the taskbar while the tray flyout animates; react
            // to the z-order change itself instead of waiting for the next repaint.
            winEventCallback = delegate(IntPtr hook, uint eventType, IntPtr hWnd,
                int idObject, int idChild, uint eventThread, uint eventTime)
            {
                if (eventType == Native.EVENT_OBJECT_REORDER) KeepOnTopIfCovered();
            };
            winEventHook = Native.SetWinEventHook(Native.EVENT_OBJECT_REORDER, Native.EVENT_OBJECT_REORDER,
                IntPtr.Zero, winEventCallback, 0, 0,
                Native.WINEVENT_OUTOFCONTEXT | Native.WINEVENT_SKIPOWNPROCESS);
        }

        /// <summary>Re-assert topmost when the taskbar has climbed above the strip.</summary>
        private void KeepOnTopIfCovered()
        {
            if (!Visible || ownHandle == IntPtr.Zero) return;
            // Walking the z-order costs up to 80 GetWindow calls, which is far too
            // much at the hover-timer cadence. Only a shell-owned window (flyout,
            // Start, menu) can legitimately climb above a topmost strip, so the
            // walk runs then, plus once every ~2 s as a watchdog.
            raiseCheckTick++;
            if (!Taskbar.IsShellForeground() && raiseCheckTick % 13 != 0) return;
            if (!Taskbar.IsShellAbove(ownHandle)) return;
            int now = Environment.TickCount;
            if (unchecked(now - lastRaiseAt) < 16) return;
            lastRaiseAt = now;
            Native.SetWindowPos(ownHandle, Native.HWND_TOPMOST, 0, 0, 0, 0,
                Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
            Log.Trace("re-raise: taskbar was above the strip");
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= Native.WS_EX_LAYERED | Native.WS_EX_TRANSPARENT | Native.WS_EX_NOACTIVATE | Native.WS_EX_TOOLWINDOW;
                return cp;
            }
        }

        /// <summary>Windows broadcasts WM_SETTINGCHANGE when the taskbar theme changes.</summary>
        protected override void WndProc(ref Message message)
        {
            const int WM_SETTINGCHANGE = 0x001A;
            if (message.Msg == WM_SETTINGCHANGE) themeDirty = true;
            base.WndProc(ref message);
        }

        private static bool ReadLightTheme()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", false))
                {
                    if (key == null) return false;
                    object value = key.GetValue("SystemUsesLightTheme");
                    if (value is int) return (int)value != 0;
                }
            }
            catch { }
            return false;
        }

        private void UpdateFont(int taskbarHeight)
        {
            // Aim the frame's outer edge at the clock's text block, which is the
            // tallest thing already on the taskbar: about 9 px in on a 70 px bar.
            int margin = Math.Max(4, (int)Math.Round(taskbarHeight * 0.13));
            int budget = taskbarHeight - margin * 2 - PadY * 2 - 2;
            int chosen = 8;
            for (int pixels = Math.Min(22, Math.Max(9, taskbarHeight / 2)); pixels >= 8; pixels--)
            {
                if ((int)Math.Ceiling(MeasureLineHeight(pixels) * 2) <= budget)
                {
                    chosen = pixels;
                    break;
                }
            }
            if (font != null && chosen == fontPixels) return;
            if (font != null) font.Dispose();
            if (smallFont != null) smallFont.Dispose();
            widthCache.Clear();
            fontPixels = chosen;
            font = new Font("Segoe UI", chosen, FontStyle.Regular, GraphicsUnit.Pixel);
            // Unit letters are set smaller so they do not compete with the numbers.
            int unitPixels = (int)Math.Round(chosen * 0.68);
            if (unitPixels < 7) unitPixels = 7;
            smallFont = new Font("Segoe UI", unitPixels, FontStyle.Regular, GraphicsUnit.Pixel);
            lineHeightPx = MeasureLineHeight(chosen);
        }

        private static float MeasureLineHeight(int pixels)
        {
            using (Font candidate = new Font("Segoe UI", pixels, FontStyle.Regular, GraphicsUnit.Pixel))
            using (Bitmap probe = new Bitmap(1, 1))
            using (Graphics measure = Graphics.FromImage(probe))
            {
                return candidate.GetHeight(measure);
            }
        }

        /// <summary>Outer height of a box holding the given number of rows.</summary>
        private int BoxHeight(int rowCount)
        {
            return (int)Math.Ceiling(lineHeightPx * rowCount) + PadY * 2 + 2;
        }

        public void Refresh(bool force)
        {
            Native.RECT taskbar;
            int boundaryLeft;
            int rawBarrier = Taskbar.RightBoundary(out taskbar, out boundaryLeft);
            stripTop = taskbar.Top;

            // Opening the tray flyout re-lays out the notification area: its left
            // edge jumps by one icon slot and the strip would visibly hop. While
            // the shell owns the foreground, only follow a move that would otherwise
            // overlap the tray; a gap can wait until a normal window has focus.
            bool shellForeground = Taskbar.IsShellForeground();
            if (stableBarrier == 0)
            {
                stableBarrier = rawBarrier;
            }
            else if (!shellForeground || rawBarrier <= stableBarrier)
            {
                stableBarrier = rawBarrier;
            }
            int barrier = stableBarrier;

            bool noBarrier = barrier == 0;
            bool taskbarHidden = !Taskbar.IsTaskbarShown(taskbar);
            bool fullscreen = Taskbar.ForegroundIsFullscreen(ownHandle);
            if (Log.Enabled)
            {
                Log.Trace(string.Concat("tick raw=", rawBarrier, " anchor=", barrier, " shellFg=", shellForeground,
                    " shown=", !taskbarHidden, " wanted=", Wanted, " full=", fullscreen, " vis=", Visible,
                    " fg=", Log.ForegroundClass()));
            }
            if (noBarrier || taskbarHidden || !Wanted || fullscreen)
            {
                if (Log.Enabled)
                {
                    Log.Trace(string.Concat("hide barrier=", barrier, " shown=", !taskbarHidden,
                        " wanted=", Wanted, " fullscreen=", fullscreen, " fg=", Log.ForegroundClass()));
                }
                Hide();
                lastSignature = null;
                return;
            }

            int taskbarHeight = taskbar.Bottom - taskbar.Top;
            UpdateFont(taskbarHeight);

            // The taskbar follows the system theme. Reading the registry costs ~0.06 ms,
            // which is real at one tick per two seconds, so it is cached and refreshed
            // only when Windows broadcasts a settings change (plus a slow fallback).
            if (themeDirty || ++themeRecheckTick >= 30)
            {
                cachedLightTheme = ReadLightTheme();
                themeDirty = false;
                themeRecheckTick = 0;
            }
            bool lightTheme = cachedLightTheme;
            Color labelColor = lightTheme ? Color.FromArgb(0x60, 0x60, 0x60) : Color.FromArgb(0x9C, 0x9C, 0x9C);
            Color valueColor = lightTheme ? Color.FromArgb(0x1A, 0x1A, 0x1A) : Color.FromArgb(0xF2, 0xF2, 0xF2);
            Color slashColor = lightTheme ? Color.FromArgb(0x8A, 0x8A, 0x8A) : Color.FromArgb(0x78, 0x78, 0x78);
            Color unitColor = lightTheme ? Color.FromArgb(0x70, 0x70, 0x70) : Color.FromArgb(0x8E, 0x8E, 0x8E);
            Color warnColor = lightTheme ? Color.FromArgb(0xA8, 0x77, 0x00) : Color.FromArgb(0xE8, 0xC0, 0x4A);
            Color hotColor = lightTheme ? Color.FromArgb(0xC0, 0x2B, 0x1F) : Color.FromArgb(0xFF, 0x6B, 0x5C);
            // Barely-there tint plus a hairline: the frame should group the rows
            // without drawing attention to itself.
            frameFill = lightTheme ? Color.FromArgb(6, 0, 0, 0) : Color.FromArgb(10, 255, 255, 255);
            frameBorder = lightTheme ? Color.FromArgb(34, 0, 0, 0) : Color.FromArgb(42, 255, 255, 255);
            // The bubble floats over application content, so it needs a solid body.
            bubbleFill = lightTheme ? Color.FromArgb(248, 250, 250, 250) : Color.FromArgb(242, 32, 34, 38);
            bubbleBorder = lightTheme ? Color.FromArgb(70, 0, 0, 0) : Color.FromArgb(80, 255, 255, 255);

            // Pressure bands: white is comfortable, amber is working hard, red is
            // near the limit. Temperatures run hotter than load percentages, so the
            // two scales differ; memory sits between them.
            Color memColor = Band(metrics.MemLoad, 60, 85, valueColor, warnColor, hotColor);
            Color cpuTempColor = Band(metrics.CpuTemp, 70, 85, valueColor, warnColor, hotColor);
            Color cpuLoadColor = Band(metrics.CpuLoad, 50, 80, valueColor, warnColor, hotColor);
            Color gpuTempColor = Band(metrics.GpuTemp, 70, 85, valueColor, warnColor, hotColor);
            Color gpuLoadColor = Band(metrics.GpuLoad, 50, 80, valueColor, warnColor, hotColor);

            // The strip itself carries the two temperature rows only; memory is
            // hidden behind a hover bubble so the bar stays quiet.
            List<List<Run>> rows = new List<List<Run>>();
            rows.Add(TempLoadRow(labelColor, slashColor, unitColor, "CPU:", metrics.CpuTemp, cpuTempColor, metrics.CpuLoad, cpuLoadColor));
            rows.Add(TempLoadRow(labelColor, slashColor, unitColor, "GPU:", metrics.GpuTemp, gpuTempColor, metrics.GpuLoad, gpuLoadColor));
            List<Run> bubble = new List<Run>();
            bubble.Add(new Run("Mem:", labelColor));
            bubble.Add(new Run(FormatPercent(metrics.MemLoad), memColor));
            bubble.Add(new Run("   ", labelColor));
            // These two come from the GPU only, so say so instead of a bare label.
            bubble.Add(new Run("GPU Fan:", labelColor));
            bubble.Add(new Run(FormatPercent(metrics.GpuFan), valueColor));
            bubble.Add(new Run("   ", labelColor));
            bubble.Add(new Run("GPU Power:", labelColor));
            bubble.Add(new Run(FormatWatts(metrics.GpuPowerW), valueColor));

            StringBuilder signature = new StringBuilder();
            foreach (Run run in bubble)
            {
                signature.Append(run.Text).Append(run.Color.ToArgb());
            }
            signature.Append('|');
            foreach (List<Run> row in rows)
            {
                foreach (Run run in row)
                {
                    signature.Append(run.Text).Append(run.Color.ToArgb()).Append(run.Small ? 's' : 'n');
                }
                signature.Append('\n');
            }
            signature.Append(taskbarHeight).Append('|').Append(boundaryLeft).Append('|').Append(lightTheme)
                .Append('|').Append(hovered);
            if (!force && signature.ToString() == lastSignature && Visible) return;
            lastSignature = signature.ToString();

            int padX = Math.Max(10, taskbarHeight / 7);
            int width, totalHeight, boxHeight, boxOffsetY, boxOffsetX;
            Bitmap bitmap = Compose(rows, bubble, padX, out width, out totalHeight, out boxHeight, out boxOffsetY, out boxOffsetX);
            try
            {
                int right = Math.Min(barrier, taskbar.Right) - (taskbarHeight / 10) - 4;
                int x = right - width;
                if (x < taskbar.Left + 4) x = taskbar.Left + 4;
                // The frame is centred in the taskbar; a hover bubble extends the
                // window upwards without moving the frame.
                int boxTop = taskbar.Top + (taskbarHeight - boxHeight) / 2;
                int y = boxTop - boxOffsetY;
                // A wider bubble must not make the transparent margin hoverable.
                hitBox = new Rectangle(x + boxOffsetX, boxTop, width - boxOffsetX, boxHeight);
                PaintLayered(bitmap, x, y);
            }
            finally
            {
                bitmap.Dispose();
            }
        }

        /// <summary>
        /// Poll the pointer against the strip; resting on it reveals the bubble.
        /// The dwell delay is what keeps a pointer that merely travels to the tray
        /// from popping the bubble open and shut again.
        /// </summary>
        private void CheckHover()
        {
            KeepOnTopIfCovered();
            if (forceHover)
            {
                if (!hovered)
                {
                    hovered = true;
                    Refresh(true);
                }
                return;
            }
            if (!Visible || hitBox.Width <= 0)
            {
                hoverArmedAt = 0;
                SetPollInterval(PollSlowMs);
                if (hovered)
                {
                    hovered = false;
                    Refresh(true);
                }
                return;
            }
            Native.POINT point;
            if (!Native.GetCursorPos(out point)) return;
            // 120 ms is only worth paying while the pointer is approaching the strip
            // or a shell flyout could climb above it; otherwise 400 ms is plenty.
            bool approaching = stripTop > 0 && point.Y >= stripTop - 120;
            SetPollInterval(approaching || Taskbar.IsShellForeground() ? PollFastMs : PollSlowMs);
            bool inside = hitBox.Contains(point.X, point.Y);
            if (!inside)
            {
                hoverArmedAt = 0;
                if (hovered)
                {
                    hovered = false;
                    Refresh(true);
                }
                return;
            }
            if (hovered) return;
            int now = Environment.TickCount;
            if (hoverArmedAt == 0)
            {
                hoverArmedAt = now;
                return;
            }
            if (unchecked(now - hoverArmedAt) < HoverDwellMs) return;
            hovered = true;
            Refresh(true);
        }

        private void SetPollInterval(int milliseconds)
        {
            if (hoverTimer.Interval == milliseconds) return;
            hoverTimer.Interval = milliseconds;
        }

        /// <summary>One temperature/load row: `CPU:35°C/30%`, with a quiet unit letter.</summary>
        private static List<Run> TempLoadRow(Color label, Color slash, Color unit, string name,
            double? temperature, Color temperatureColor, double? load, Color loadColor)
        {
            List<Run> runs = new List<Run>();
            runs.Add(new Run(name, label));
            if (temperature.HasValue)
            {
                runs.Add(new Run(((int)Math.Round(temperature.Value)).ToString(), temperatureColor));
                runs.Add(new Run("\u00b0", temperatureColor));
                runs.Add(new Run("C", unit, true));
            }
            else
            {
                runs.Add(new Run("--", temperatureColor));
            }
            runs.Add(new Run("/", slash));
            runs.Add(new Run(FormatPercent(load), loadColor));
            return runs;
        }

        /// <summary>Pick the colour for a pressure band.</summary>
        private static Color Band(double? value, double warm, double hot, Color normal, Color warn, Color error)
        {
            if (!value.HasValue) return normal;
            if (value.Value >= hot) return error;
            if (value.Value >= warm) return warn;
            return normal;
        }

        private static string FormatPercent(double? value)
        {
            if (!value.HasValue) return "--";
            return ((int)Math.Round(value.Value)) + "%";
        }

        private static string FormatWatts(double? value)
        {
            if (!value.HasValue) return "--";
            return ((int)Math.Round(value.Value)) + "W";
        }

        private struct Run
        {
            public readonly string Text;
            public readonly Color Color;
            public readonly bool Small;
            public Run(string text, Color color) : this(text, color, false) { }
            public Run(string text, Color color, bool small) { Text = text; Color = color; Small = small; }
        }

        private Bitmap Compose(List<List<Run>> rows, List<Run> bubble, int padX,
            out int width, out int totalHeight, out int boxHeight, out int boxOffsetY, out int boxOffsetX)
        {
            using (Bitmap probe = new Bitmap(1, 1))
            using (Graphics measure = Graphics.FromImage(probe))
            using (StringFormat format = (StringFormat)StringFormat.GenericTypographic.Clone())
            {
                format.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
                int boxWidth = Measure(measure, format, rows, true) + padX * 2;
                int bubbleWidth = Measure(measure, format, new List<List<Run>> { bubble }, false) + padX * 2;
                width = Math.Max(boxWidth, bubbleWidth);
                boxOffsetX = width - boxWidth;
                boxHeight = BoxHeight(rows.Count);
                int bubbleHeight = BoxHeight(1);
                int gap = 6;
                // Always reserve the bubble band: showing or hiding the bubble then
                // changes pixels only, never the window size, so nothing can flash.
                boxOffsetY = bubbleHeight + gap;
                totalHeight = boxHeight + boxOffsetY;

                Bitmap bitmap = new Bitmap(width, totalHeight, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.Transparent);
                    graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    int boxX = width - boxWidth;
                    if (hovered)
                    {
                        int bubbleX = width - bubbleWidth;
                        PaintFrame(graphics, bubbleX, 0, bubbleWidth, bubbleHeight, bubbleFill, bubbleBorder);
                        DrawRuns(graphics, format, bubble, bubbleX + padX, 1 + PadY);
                    }
                    PaintFrame(graphics, boxX, boxOffsetY, boxWidth, boxHeight, frameFill, frameBorder);
                    for (int index = 0; index < rows.Count; index++)
                    {
                        DrawRuns(graphics, format, rows[index], boxX + padX,
                            boxOffsetY + 1 + PadY + index * lineHeightPx);
                    }
                }
                return bitmap;
            }
        }

        private int Measure(Graphics graphics, StringFormat format, List<List<Run>> rows, bool includeSmall)
        {
            int widest = 0;
            foreach (List<Run> row in rows)
            {
                float total = 0;
                foreach (Run run in row)
                {
                    total += RunWidth(graphics, format, run);
                }
                widest = Math.Max(widest, (int)Math.Ceiling(total));
            }
            return widest;
        }

        /// <summary>
        /// Cache a run's advance width. GDI+ text measurement is the most expensive
        /// call in the paint path, and values repeat from tick to tick ("31%", "40°C").
        /// </summary>
        private float RunWidth(Graphics graphics, StringFormat format, Run run)
        {
            string key = (run.Small ? "s|" : "n|") + run.Text;
            float cached;
            if (widthCache.TryGetValue(key, out cached)) return cached;
            float width = graphics.MeasureString(run.Text, run.Small ? smallFont : font, new PointF(0, 0), format).Width;
            if (widthCache.Count > 512) widthCache.Clear();
            widthCache[key] = width;
            return width;
        }

        /// <summary>Draw one row of coloured runs starting at the given top-left.</summary>
        private void DrawRuns(Graphics graphics, StringFormat format, List<Run> runs, float left, float top)
        {
            float x = left;
            float baseline = top + Ascent(font);
            float smallAscent = Ascent(smallFont);
            using (SolidBrush brush = new SolidBrush(Color.White))
            {
                foreach (Run run in runs)
                {
                    Font runFont = run.Small ? smallFont : font;
                    float y = run.Small ? baseline - smallAscent : top;
                    float runWidth = RunWidth(graphics, format, run);
                    brush.Color = run.Color;
                    graphics.DrawString(run.Text, runFont, brush, new PointF(x, y), format);
                    x += runWidth;
                }
            }
        }

        /// <summary>Rounded, hairline frame used by both the strip and its bubble.</summary>
        private static void PaintFrame(Graphics graphics, int x, int y, int width, int height, Color fillColor, Color borderColor)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                const float radius = 4f;
                float edge = radius * 2;
                float left = x + 0.5f;
                float top = y + 0.5f;
                float right = x + width - 1.5f;
                float bottom = y + height - 1.5f;
                path.AddArc(left, top, edge, edge, 180f, 90f);
                path.AddArc(right - edge, top, edge, edge, 270f, 90f);
                path.AddArc(right - edge, bottom - edge, edge, edge, 0f, 90f);
                path.AddArc(left, bottom - edge, edge, edge, 90f, 90f);
                path.CloseFigure();
                using (SolidBrush fill = new SolidBrush(fillColor)) graphics.FillPath(fill, path);
                using (Pen pen = new Pen(borderColor, 1f)) graphics.DrawPath(pen, path);
            }
        }

        private void PaintLayered(Bitmap bitmap, int x, int y)
        {
            int width = bitmap.Width;
            int height = bitmap.Height;
            try
            {
                EnsurePaintSurface(width, height);
                if (paintDib == IntPtr.Zero) return;

                byte[] pixels = Premultiplied(bitmap);
                Marshal.Copy(pixels, 0, paintBits, pixels.Length);

                IntPtr screenDc = Native.GetDC(IntPtr.Zero);
                try
                {
                    Native.SIZE size = new Native.SIZE(width, height);
                    Native.POINT destination = new Native.POINT(x, y);
                    Native.POINT source = new Native.POINT(0, 0);
                    Native.BLENDFUNCTION blend = new Native.BLENDFUNCTION();
                    blend.BlendOp = Native.AC_SRC_OVER;
                    blend.SourceConstantAlpha = 255;
                    blend.AlphaFormat = Native.AC_SRC_ALPHA;

                    // The window already sits at this spot: re-entering SetWindowPos
                    // every repaint queues a window-manager operation for nothing.
                    if (x != paintedX || y != paintedY || width != paintedWidth || height != paintedHeight)
                    {
                        Native.SetWindowPos(Handle, Native.HWND_TOPMOST, x, y, width, height,
                            Native.SWP_NOACTIVATE | Native.SWP_SHOWWINDOW);
                        paintedX = x;
                        paintedY = y;
                        paintedWidth = width;
                        paintedHeight = height;
                    }
                    Native.UpdateLayeredWindow(Handle, screenDc, ref destination, ref size, paintDc, ref source, 0, ref blend, Native.ULW_ALPHA);
                    if (!Visible) Show();
                }
                finally
                {
                    Native.ReleaseDC(IntPtr.Zero, screenDc);
                }
            }
            catch
            {
                // A failed frame must not take the app down; the next tick retries.
            }
        }

        /// <summary>Reuse one memory DC + DIB section for every frame of a given size.</summary>
        private void EnsurePaintSurface(int width, int height)
        {
            if (paintDib != IntPtr.Zero && paintWidth == width && paintHeight == height) return;
            ReleasePaintSurface();

            IntPtr screenDc = Native.GetDC(IntPtr.Zero);
            try
            {
                paintDc = Native.CreateCompatibleDC(screenDc);
            }
            finally
            {
                Native.ReleaseDC(IntPtr.Zero, screenDc);
            }
            if (paintDc == IntPtr.Zero) return;

            Native.BITMAPINFO info = new Native.BITMAPINFO();
            info.bmiHeader.biSize = (uint)Marshal.SizeOf(typeof(Native.BITMAPINFOHEADER));
            info.bmiHeader.biWidth = width;
            info.bmiHeader.biHeight = -height;   // top-down
            info.bmiHeader.biPlanes = 1;
            info.bmiHeader.biBitCount = 32;
            info.bmiHeader.biCompression = Native.BI_RGB;
            IntPtr bits;
            paintDib = Native.CreateDIBSection(paintDc, ref info, Native.DIB_RGB_COLORS, out bits, IntPtr.Zero, 0);
            if (paintDib == IntPtr.Zero)
            {
                Native.DeleteDC(paintDc);
                paintDc = IntPtr.Zero;
                return;
            }
            Native.SelectObject(paintDc, paintDib);
            paintBits = bits;
            paintWidth = width;
            paintHeight = height;
        }

        private void ReleasePaintSurface()
        {
            if (paintDib != IntPtr.Zero) { Native.DeleteObject(paintDib); paintDib = IntPtr.Zero; }
            if (paintDc != IntPtr.Zero) { Native.DeleteDC(paintDc); paintDc = IntPtr.Zero; }
            paintBits = IntPtr.Zero;
            paintWidth = 0;
            paintHeight = 0;
        }

        /// <summary>Layered windows need premultiplied BGRA; GDI+ hands back straight alpha.</summary>
        private static byte[] Premultiplied(Bitmap bitmap)
        {
            Rectangle rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            System.Drawing.Imaging.BitmapData data = bitmap.LockBits(rect, System.Drawing.Imaging.ImageLockMode.ReadOnly,
                System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            try
            {
                int bytes = Math.Abs(data.Stride) * bitmap.Height;
                byte[] buffer = new byte[bytes];
                Marshal.Copy(data.Scan0, buffer, 0, bytes);
                for (int i = 0; i + 3 < bytes; i += 4)
                {
                    int alpha = buffer[i + 3];
                    if (alpha == 255) continue;
                    if (alpha == 0)
                    {
                        buffer[i] = 0; buffer[i + 1] = 0; buffer[i + 2] = 0;
                        continue;
                    }
                    buffer[i] = (byte)(buffer[i] * alpha / 255);
                    buffer[i + 1] = (byte)(buffer[i + 1] * alpha / 255);
                    buffer[i + 2] = (byte)(buffer[i + 2] * alpha / 255);
                }
                return buffer;
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
        }

        /// <summary>Distance from the top of the em box to the text baseline, in pixels.</summary>
        private static float Ascent(Font value)
        {
            try
            {
                return value.FontFamily.GetCellAscent(value.Style) * value.Size
                    / value.FontFamily.GetEmHeight(value.Style);
            }
            catch
            {
                return value.Size * 0.8f;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (winEventHook != IntPtr.Zero)
                {
                    Native.UnhookWinEvent(winEventHook);
                    winEventHook = IntPtr.Zero;
                }
                winEventCallback = null;
                if (hoverTimer != null)
                {
                    hoverTimer.Stop();
                    hoverTimer.Dispose();
                }
                if (font != null) font.Dispose();
                if (smallFont != null) smallFont.Dispose();
                ReleasePaintSurface();
            }
            base.Dispose(disposing);
        }
    }

    // ---------------------------------------------------------- tray context
    internal sealed class TrayContext : ApplicationContext
    {
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RunValueName = "WinSimpleSysBar";

        private readonly NotifyIcon tray;
        private readonly Timer timer;
        private readonly BarForm bar;
        private readonly Settings settings;
        private readonly Metrics metrics;
        private readonly ToolStripMenuItem visibilityItem;
        private readonly ToolStripMenuItem autostartItem;
        private readonly ToolStripMenuItem[] intervalItems;
        private Icon icon;
        /// <summary>Tooltip text throttling: the shell call is not free.</summary>
        private string lastTooltip;
        private int lastTooltipAt;
        private int ticksSinceTrim;

        public TrayContext()
        {
            settings = Settings.Load();
            metrics = new Metrics();
            bar = new BarForm(metrics);

            visibilityItem = new ToolStripMenuItem("显示状态条", null, delegate { ToggleVisibility(); });
            visibilityItem.Checked = settings.Visible;

            autostartItem = new ToolStripMenuItem("开机自启", null, delegate { ToggleAutostart(); });
            autostartItem.Checked = IsAutostartEnabled();

            intervalItems = new ToolStripMenuItem[3];
            ToolStripMenuItem intervalMenu = new ToolStripMenuItem("刷新间隔");
            int[] intervals = new int[] { 2000, 5000, 10000 };
            string[] labels = new string[] { "2 秒", "5 秒", "10 秒" };
            for (int i = 0; i < intervals.Length; i++)
            {
                int value = intervals[i];
                ToolStripMenuItem item = new ToolStripMenuItem(labels[i], null, delegate { SetInterval(value); });
                item.Checked = settings.IntervalMs == value;
                intervalItems[i] = item;
                intervalMenu.DropDownItems.Add(item);
            }

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add(visibilityItem);
            menu.Items.Add(intervalMenu);
            menu.Items.Add(autostartItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem("退出", null, delegate { ExitThread(); }));

            icon = BuildTrayIcon();
            tray = new NotifyIcon();
            tray.Icon = icon;
            tray.Text = "任务栏硬件状态";
            tray.Visible = true;
            tray.ContextMenuStrip = menu;

            timer = new Timer();
            timer.Interval = settings.IntervalMs;
            timer.Tick += delegate { Tick(); };
            timer.Start();

            // A CPU-load reading needs two system-time samples; prime the delta so
            // the first painted frame already shows a percentage instead of "--".
            metrics.Sample();
            System.Threading.Thread.Sleep(250);
            metrics.Sample();

            bar.Wanted = settings.Visible;
            Tick();
        }

        private void Tick()
        {
            try
            {
                metrics.Sample();
                bar.Refresh(false);

                // NotifyIcon.Text pushes a shell message each time it is written, and
                // the tooltip is only read on hover, so a few seconds of lag is free.
                string tip = BuildTooltip();
                int now = Environment.TickCount;
                if (tip != lastTooltip && (lastTooltip == null || now - lastTooltipAt >= 5000))
                {
                    lastTooltip = tip;
                    lastTooltipAt = now;
                    tray.Text = tip;
                }

                // One trim after the runtime settles is enough: the working set then
                // hovers around 10 MB, and re-trimming would only fault pages back in.
                ticksSinceTrim++;
                if (ticksSinceTrim == 10)
                {
                    try { Native.EmptyWorkingSet(Process.GetCurrentProcess().Handle); }
                    catch { }
                }
            }
            catch
            {
                // A single bad sample must not kill the app.
            }
        }

        private string BuildTooltip()
        {
            string cpuLoad = metrics.CpuLoad.HasValue ? metrics.CpuLoad.Value.ToString("F0") + "%" : "--";
            string cpuTemp = metrics.CpuTemp.HasValue ? metrics.CpuTemp.Value.ToString("F0") + "\u2103" : "--";
            string gpuLoad = metrics.GpuLoad.HasValue ? metrics.GpuLoad.Value.ToString("F0") + "%" : "--";
            string gpuTemp = metrics.GpuTemp.HasValue ? metrics.GpuTemp.Value.ToString("F0") + "\u2103" : "--";
            string mem = metrics.MemLoad.HasValue ? metrics.MemLoad.Value.ToString("F0") + "%" : "--";
            string text = "内存:" + mem + "\nCPU:" + cpuTemp + "/" + cpuLoad + "\nGPU:" + gpuTemp + "/" + gpuLoad;
            if (text.Length > 63) text = text.Substring(0, 63);
            return text;
        }

        private void ToggleVisibility()
        {
            settings.Visible = !settings.Visible;
            visibilityItem.Checked = settings.Visible;
            bar.Wanted = settings.Visible;
            settings.Save();
            bar.Refresh(true);
        }

        private void SetInterval(int intervalMs)
        {
            settings.IntervalMs = intervalMs;
            timer.Interval = intervalMs;
            for (int i = 0; i < intervalItems.Length; i++)
            {
                int[] intervals = new int[] { 2000, 5000, 10000 };
                intervalItems[i].Checked = intervals[i] == intervalMs;
            }
            settings.Save();
        }

        private static bool IsAutostartEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false))
                {
                    if (key == null) return false;
                    object value = key.GetValue(RunValueName);
                    return value is string && ((string)value).Length > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        private void ToggleAutostart()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RunKeyPath))
                {
                    if (key == null) return;
                    if (autostartItem.Checked)
                    {
                        key.DeleteValue(RunValueName, false);
                        autostartItem.Checked = false;
                    }
                    else
                    {
                        key.SetValue(RunValueName, "\"" + Application.ExecutablePath + "\"");
                        autostartItem.Checked = true;
                    }
                }
            }
            catch
            {
                autostartItem.Checked = IsAutostartEnabled();
            }
        }

        private static Icon BuildTrayIcon()
        {
            using (Bitmap canvas = new Bitmap(32, 32, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
            {
                using (Graphics graphics = Graphics.FromImage(canvas))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.Transparent);
                    using (Pen arc = new Pen(Color.FromArgb(0x4A, 0x7D, 0xBE), 3.2f))
                    {
                        arc.StartCap = LineCap.Round;
                        arc.EndCap = LineCap.Round;
                        graphics.DrawArc(arc, 6.5f, 10f, 19f, 19f, 180f, 180f);
                    }
                    using (Pen needle = new Pen(Color.FromArgb(0xE0, 0xA3, 0x2E), 3f))
                    {
                        needle.StartCap = LineCap.Round;
                        needle.EndCap = LineCap.Round;
                        graphics.DrawLine(needle, 16f, 19.5f, 21f, 14f);
                    }
                    using (SolidBrush dot = new SolidBrush(Color.FromArgb(0x4A, 0x7D, 0xBE)))
                    {
                        graphics.FillEllipse(dot, 13.6f, 17.1f, 4.8f, 4.8f);
                    }
                }
                IntPtr handle = canvas.GetHicon();
                return Icon.FromHandle(handle);
            }
        }

        protected override void ExitThreadCore()
        {
            timer.Stop();
            tray.Visible = false;
            tray.Dispose();
            bar.Dispose();
            metrics.Dispose();
            if (icon != null) icon.Dispose();
            base.ExitThreadCore();
        }
    }

    /// <summary>Diagnostic trace; enabled by `--trace [path]` on the command line.</summary>
    internal static class Log
    {
        private static string path;

        public static bool Enabled { get { return path != null; } }

        public static void Enable(string target)
        {
            path = target;
            try
            {
                File.WriteAllText(path, "# trace " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + Environment.NewLine);
            }
            catch { }
        }

        public static void Trace(string message)
        {
            if (path == null) return;
            try
            {
                File.AppendAllText(path, DateTime.Now.ToString("HH:mm:ss.fff") + " " + message + Environment.NewLine);
            }
            catch { }
        }

        public static string ForegroundClass()
        {
            IntPtr foreground = Native.GetForegroundWindow();
            if (foreground == IntPtr.Zero) return "(none)";
            StringBuilder cls = new StringBuilder(128);
            try { Native.GetClassName(foreground, cls, cls.Capacity); } catch { return "(?)"; }
            uint pid;
            Native.GetWindowThreadProcessId(foreground, out pid);
            return cls + "#" + pid;
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Native.EnableDpiAwareness();
            if (args.Length >= 2 && args[0] == "--probe")
            {
                RunProbe(args[1]);
                return;
            }
            if (args.Length >= 1 && args[0] == "--trace")
            {
                Log.Enable(args.Length >= 2 ? args[1] : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "trace.log"));
            }

            bool created;
            using (System.Threading.Mutex mutex = new System.Threading.Mutex(true, "WinSimpleSysBar.SingleInstance", out created))
            {
                if (!created) return;
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new TrayContext());
            }
        }

        /// <summary>Diagnostic one-shot: sample once and dump the numbers to a file.</summary>
        private static void RunProbe(string path)
        {
            StringBuilder report = new StringBuilder();
            using (Metrics metrics = new Metrics())
            {
                metrics.Sample();
                System.Threading.Thread.Sleep(700);
                metrics.Sample();
                report.AppendLine("cpu_load=" + Describe(metrics.CpuLoad));
                report.AppendLine("cpu_temp=" + Describe(metrics.CpuTemp) + " source=" + (metrics.CpuTempSource ?? "-"));
                report.AppendLine("gpu_load=" + Describe(metrics.GpuLoad));
                report.AppendLine("gpu_temp=" + Describe(metrics.GpuTemp));
                report.AppendLine("mem_load=" + Describe(metrics.MemLoad));
                report.AppendLine("status=" + metrics.Status);
                Native.RECT taskbar;
                int left;
                int boundary = Taskbar.RightBoundary(out taskbar, out left);
                report.AppendLine("taskbar=" + taskbar.Left + "," + taskbar.Top + "," + taskbar.Right + "," + taskbar.Bottom);
                report.AppendLine("boundary=" + boundary + " foreignWidgetLeft=" + (left == int.MaxValue ? -1 : left));
                report.AppendLine("taskbar_shown=" + Taskbar.IsTaskbarShown(taskbar));
            }
            File.WriteAllText(path, report.ToString(), Encoding.UTF8);
        }

        private static string Describe(double? value)
        {
            return value.HasValue ? value.Value.ToString("F1") : "null";
        }
    }
}
