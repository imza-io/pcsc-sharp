using System;
using System.Runtime.InteropServices;

namespace PCSC.Interop.Linux
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct SCARD_READERSTATE
    {
#pragma warning disable IDE1006 // Naming Styles
        internal IntPtr pszReader;
#pragma warning restore IDE1006 // Naming Styles
#pragma warning disable IDE1006 // Naming Styles
        internal IntPtr pvUserData;
#pragma warning restore IDE1006 // Naming Styles
#pragma warning disable IDE1006 // Naming Styles
        internal IntPtr dwCurrentState;
#pragma warning restore IDE1006 // Naming Styles
#pragma warning disable IDE1006 // Naming Styles
        internal IntPtr dwEventState;
#pragma warning restore IDE1006 // Naming Styles
#pragma warning disable IDE1006 // Naming Styles
        internal IntPtr cbAtr;
#pragma warning restore IDE1006 // Naming Styles

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = PCSCliteLinux.MAX_ATR_SIZE)]
#pragma warning disable IDE1006 // Naming Styles
        internal byte[] rgbAtr;
#pragma warning restore IDE1006 // Naming Styles
    }
}
