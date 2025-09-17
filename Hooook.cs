using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace KoishiKeys_WPF
{
    internal class Hooook
    {
        public delegate int HookProc(int nCode, int wParam, IntPtr lParam);
        private static int hHook = 0;
        public const int WH_KEYBOARD_LL = 13;

        //LowLevel键盘截获，如果是WH_KEYBOARD＝2，并不能对系统键盘截取，会在你截取之前获得键盘。 
        private static HookProc? KeyBoardHookProcedure;
        //键盘Hook结构函数 
        [StructLayout(LayoutKind.Sequential)]
        public class KeyBoardHookStruct
        {
            public int vkCode;
            public int scanCode;
            public int flags;
            public int time;
            public int dwExtraInfo;
        }

        
        [DllImport("user32.dll")]
        public static extern int SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hInstance, int threadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        
        public static extern bool UnhookWindowsHookEx(int idHook);

        [DllImport("user32.dll")]
        
        public static extern int CallNextHookEx(int idHook, int nCode, int wParam, IntPtr lParam);

        [DllImport("kernel32.dll")]
        public static extern int GetCurrentThreadId();

        [DllImport("kernel32.dll")]
        public static extern IntPtr GetModuleHandle(string name);

        public static void Hook_Start()
        {
            // 安装键盘钩子 
            if (hHook == 0)
            {
                KeyBoardHookProcedure = new HookProc(KeyBoardHookProc);
                hHook = SetWindowsHookEx(WH_KEYBOARD_LL, KeyBoardHookProcedure,
                GetModuleHandle(Process.GetCurrentProcess().MainModule.ModuleName), 0);
                //如果设置钩子失败. 
                if (hHook == 0)
                {
                    Hook_Clear();
                }
            }
        }

        //取消钩子事件 
        public static void Hook_Clear()
        {
            bool retKeyboard = true;
            if (hHook != 0)
            {
                retKeyboard = UnhookWindowsHookEx(hHook);
                hHook = 0;
            }
            //如果去掉钩子失败. 
            if (!retKeyboard) throw new Exception("UnhookWindowsHookEx failed.");
        }



        //引出KeyPress

        public static string? KeyPress;
        public static int KeyBoardHookProc(int nCode, int wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                KeyBoardHookStruct kbh = (KeyBoardHookStruct)Marshal.PtrToStructure(lParam, typeof(KeyBoardHookStruct));

                if (kbh.vkCode == 87&&wParam==256)
                {
                    KeyPress = "W";
                    
                }
                if (kbh.vkCode == 83&&wParam==256)
                {
                    KeyPress = "S";
                    
                }
                if (kbh.vkCode == 65&&wParam==256)
                {
                    KeyPress = "A";
                    
                }
                if (kbh.vkCode == 68&&wParam==256) 
                {
                    KeyPress = "D";

                }
                //方向键
                if (kbh.vkCode == 38 && wParam == 256)
                {
                    KeyPress = "UP";

                }
                if (kbh.vkCode == 40 && wParam == 256)
                {
                    KeyPress = "DOWN";

                }
                if (kbh.vkCode == 37 && wParam == 256)
                {
                    KeyPress = "LEFT";

                }
                if (kbh.vkCode == 39 && wParam == 256)
                {
                    KeyPress = "RIGHT";

                }
            }

            return CallNextHookEx(hHook, nCode, wParam, lParam);
        }
    }
}
