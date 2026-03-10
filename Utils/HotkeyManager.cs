using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Aion2DpsMeter.Utils
{
    /// <summary>
    /// Win32 RegisterHotKey/UnregisterHotKey 기반 단축키 관리자
    /// MainForm.WndProc에서 ProcessMessage를 호출해야 합니다.
    /// </summary>
    public class HotkeyManager : IDisposable
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const int WM_HOTKEY = 0x0312;

        public const int MOD_ALT     = 0x0001;
        public const int MOD_CONTROL = 0x0002;
        public const int MOD_SHIFT   = 0x0004;
        public const int MOD_WIN     = 0x0008;

        private IntPtr _hwnd;
        private int _id;
        private int _modifiers;
        private int _vkCode;
        private bool _registered;

        public event Action HotkeyPressed;

        public HotkeyManager(int id = 1)
        {
            _id = id;
        }

        public void Register(IntPtr hwnd, int modifiers, int vkCode)
        {
            Unregister();
            _hwnd = hwnd;
            _modifiers = modifiers;
            _vkCode = vkCode;
            _registered = RegisterHotKey(hwnd, _id, modifiers, vkCode);
        }

        public void Unregister()
        {
            if (_registered)
            {
                UnregisterHotKey(_hwnd, _id);
                _registered = false;
            }
        }

        /// <summary>MainForm.WndProc에서 호출</summary>
        public void ProcessMessage(Message m)
        {
            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == _id)
                HotkeyPressed?.Invoke();
        }

        public int Modifiers => _modifiers;
        public int VkCode    => _vkCode;

        public string ToSettingString() => $"modifiers={_modifiers},vkCode={_vkCode}";

        public static bool TryParseSettingString(string s, out int modifiers, out int vkCode)
        {
            modifiers = 0; vkCode = 0;
            if (string.IsNullOrEmpty(s)) return false;
            try
            {
                var parts = s.Split(',');
                foreach (var part in parts)
                {
                    var kv = part.Trim().Split('=');
                    if (kv.Length != 2) continue;
                    if (kv[0].Trim() == "modifiers") modifiers = int.Parse(kv[1].Trim());
                    if (kv[0].Trim() == "vkCode")    vkCode    = int.Parse(kv[1].Trim());
                }
                return true;
            }
            catch { return false; }
        }

        public void Dispose() => Unregister();
    }
}
