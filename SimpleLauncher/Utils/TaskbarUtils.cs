using System.Runtime.InteropServices;

namespace SimpleLauncher.Utils
{
    public static class TaskbarUtils
    {
        private const int SW_HIDE = 0;
        private const int SW_SHOW = 5;

        [DllImport("user32.dll")]
        private static extern int FindWindow(string className, string windowTitle);

        [DllImport("user32.dll")]
        private static extern int ShowWindow(int hwnd, int command);

        public static void HideTaskbar()
        {
            int taskbarHandle = FindWindow("Shell_TrayWnd", null);
            if (taskbarHandle != 0)
            {
                ShowWindow(taskbarHandle, SW_HIDE);
            }
        }

        public static void ShowTaskbar()
        {
            int taskbarHandle = FindWindow("Shell_TrayWnd", null);
            if (taskbarHandle != 0)
            {
                ShowWindow(taskbarHandle, SW_SHOW);
            }
        }
    }
}
