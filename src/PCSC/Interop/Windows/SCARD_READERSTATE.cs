using System;
using System.Runtime.InteropServices;

namespace PCSC.Interop.Windows
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    internal struct SCARD_READERSTATE
    {
#pragma warning disable IDE1006 // Naming Styles
        internal IntPtr pszReader;
#pragma warning restore IDE1006 // Naming Styles
#pragma warning disable IDE1006 // Naming Styles
        internal IntPtr pvUserData;
#pragma warning restore IDE1006 // Naming Styles
#pragma warning disable IDE1006 // Naming Styles
        internal int dwCurrentState;
#pragma warning restore IDE1006 // Naming Styles
#pragma warning disable IDE1006 // Naming Styles
        internal int dwEventState;
#pragma warning restore IDE1006 // Naming Styles
#pragma warning disable IDE1006 // Naming Styles
        internal int cbAtr;
#pragma warning restore IDE1006 // Naming Styles

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = WinSCardAPI.MAX_ATR_SIZE, ArraySubType = UnmanagedType.U1)]
#pragma warning disable IDE1006 // Naming Styles
        internal byte[] rgbAtr;
#pragma warning restore IDE1006 // Naming Styles
    }
}
