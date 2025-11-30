using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    internal class NativeMethods
    {

        [DllImport("user32.dll" , CharSet = CharSet.Unicode)]

        internal static extern int MessageBox(IntPtr hwnd, string text, string caption, uint type);
    }
}
