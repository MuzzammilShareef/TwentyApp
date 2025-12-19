#if WINDOWS
using System.Runtime.InteropServices;

namespace TwentyApp.Platforms.Windows
{
    public static class WindowsTaskbarHelper
    {
        [DllImport("user32.dll")]
        private static extern bool FlashWindowEx(ref FLASHWINFO pwfi);

        [StructLayout(LayoutKind.Sequential)]
        private struct FLASHWINFO
        {
            public uint cbSize;
            public IntPtr hwnd;
            public uint dwFlags;
            public uint uCount;
            public uint dwTimeout;
        }

        private const uint FLASHW_ALL = 3;
        private const uint FLASHW_TIMERNOFG = 12;

        public static void FlashTaskbar(IntPtr windowHandle)
        {
            FLASHWINFO fInfo = new FLASHWINFO();
            fInfo.cbSize = Convert.ToUInt32(Marshal.SizeOf(fInfo));
            fInfo.hwnd = windowHandle;
            fInfo.dwFlags = FLASHW_ALL | FLASHW_TIMERNOFG;
            fInfo.uCount = 5; // flash 5 times
            fInfo.dwTimeout = 0;

            FlashWindowEx(ref fInfo);
        }

        public static IntPtr GetWindowHandle()
        {
            var window = App.Current?.Windows[0]?.Handler?.PlatformView as Microsoft.UI.Xaml.Window;
            return window != null ? WinRT.Interop.WindowNative.GetWindowHandle(window) : IntPtr.Zero;
        }
    }
}
#endif
