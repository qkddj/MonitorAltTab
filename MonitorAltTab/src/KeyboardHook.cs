using System;
using System.Runtime.InteropServices;

namespace MonitorAltTab
{
    internal sealed class HotkeyEventArgs : EventArgs
    {
        public HotkeyEventArgs(Direction direction)
        {
            Direction = direction;
        }

        public Direction Direction { get; private set; }
        public bool Handled { get; set; }
    }

    internal sealed class KeyboardHook : IDisposable
    {
        private readonly NativeMethods.LowLevelKeyboardProc callback;
        private IntPtr hookHandle;
        private bool disposed;

        public KeyboardHook()
        {
            Enabled = true;
            callback = HookCallback;
        }

        public event EventHandler<HotkeyEventArgs> HotkeyPressed;

        public bool Enabled { get; set; }

        public void Install()
        {
            if (hookHandle != IntPtr.Zero)
            {
                return;
            }

            var moduleHandle = NativeMethods.GetModuleHandle(null);
            hookHandle = NativeMethods.SetWindowsHookEx(
                NativeMethods.WH_KEYBOARD_LL,
                callback,
                moduleHandle,
                0);

            if (hookHandle == IntPtr.Zero)
            {
                throw new InvalidOperationException("Failed to install keyboard hook.");
            }
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            if (hookHandle != IntPtr.Zero)
            {
                NativeMethods.UnhookWindowsHookEx(hookHandle);
                hookHandle = IntPtr.Zero;
            }
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && Enabled && IsKeyDownMessage(wParam))
            {
                var data = (NativeMethods.KBDLLHOOKSTRUCT)Marshal.PtrToStructure(
                    lParam,
                    typeof(NativeMethods.KBDLLHOOKSTRUCT));

                if (data.vkCode == NativeMethods.VK_TAB && IsKeyPressed(NativeMethods.VK_MENU))
                {
                    var direction = IsKeyPressed(NativeMethods.VK_SHIFT)
                        ? Direction.Previous
                        : Direction.Next;

                    var handler = HotkeyPressed;
                    var args = new HotkeyEventArgs(direction);
                    if (handler != null)
                    {
                        handler(this, args);
                    }

                    if (args.Handled)
                    {
                        return new IntPtr(1);
                    }
                }
            }

            return NativeMethods.CallNextHookEx(hookHandle, nCode, wParam, lParam);
        }

        private static bool IsKeyDownMessage(IntPtr wParam)
        {
            var message = wParam.ToInt32();
            return message == NativeMethods.WM_KEYDOWN || message == NativeMethods.WM_SYSKEYDOWN;
        }

        private static bool IsKeyPressed(int virtualKey)
        {
            return (NativeMethods.GetAsyncKeyState(virtualKey) & 0x8000) != 0;
        }
    }
}
