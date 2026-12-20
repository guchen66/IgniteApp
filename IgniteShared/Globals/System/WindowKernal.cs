using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace IgniteShared.Globals.System
{
    public static class WindowsKernel
    {
        // Token: 0x06000265 RID: 613
        [DllImport("Kernel32.dll")]
        public static extern int GetCurrentProcessorNumber();
    }
}
