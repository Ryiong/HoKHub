using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace HoKHub.Theme
{
    public class MaximizeHelper
    {
        private const int WM_GETMINMAXINFO = 0x0024;
        private const int MONITOR_DEFAULTONEAREST = 2;

        public static void Attach(Window window)
        {
            window.SourceInitialized += (_, _) =>
            {
                var handle = new WindowInteropHelper(window).Handle;
                HwndSource.FromHwnd(handle)?.AddHook(
                    (IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled) =>
                    {
                        if (msg == WM_GETMINMAXINFO)
                        {
                            handled = ApplyWorkArea(window, hwnd, lParam);
                        }
                        return IntPtr.Zero;
                    });
            };
        }

        private static bool ApplyWorkArea(Window window, IntPtr hwnd, IntPtr lParam)
        {
            var monitor = MonitorFromWindow(hwnd, MONITOR_DEFAULTONEAREST);
            var info = new MONITORINFO { cbSize = Marshal.SizeOf<MONITORINFO>() };
            if (monitor == IntPtr.Zero || !GetMonitorInfo(monitor, ref info))
            {
                return false;
            }

            var mmi = Marshal.PtrToStructure<MINMAXINFO>(lParam);
            RECT work = info.rcWork, screen = info.rcMonitor;

            mmi.ptMaxPosition.X = work.Left - screen.Left;
            mmi.ptMaxPosition.Y = work.Top - screen.Top;
            mmi.ptMaxSize.X = work.Right - work.Left;
            mmi.ptMaxSize.Y = work.Bottom - work.Top;

            DpiScale dpi = VisualTreeHelper.GetDpi(window);
            mmi.ptMinTrackSize.X = (int)(window.MinWidth * dpi.DpiScaleX);
            mmi.ptMinTrackSize.Y = (int)(window.MinHeight * dpi.DpiScaleY);

            Marshal.StructureToPtr(mmi, lParam, false);
            return true;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromWindow(IntPtr hwnd, int flags);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool GetMonitorInfo(IntPtr monitor, ref MONITORINFO info);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int X, Y; }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        private struct MINMAXINFO
        {
            public POINT ptReserved, ptMaxSize, ptMaxPosition, ptMinTrackSize, ptMaxTrackSize;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MONITORINFO
        {
            public int cbSize;
            public RECT rcMonitor, rcWork;
            public int dwFlags;
        }
    }
}
