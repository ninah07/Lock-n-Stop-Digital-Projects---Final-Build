using System.Runtime.InteropServices;

using System.Windows.Forms;

using System;

class HotKeyManager

{

    // P/Invoke declarations

    [DllImport("user32.dll")]

    public static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);



    [DllImport("user32.dll")]

    public static extern bool UnregisterHotKey(IntPtr hWnd, int id);



    // Modifiers and Virtual-Keys for hotkeys

    public const int MOD_SHIFT = 0x0004;

    public const int WM_HOTKEY = 0x0312;

}