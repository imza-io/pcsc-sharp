using System;
using System.Runtime.InteropServices;

namespace PCSC.Interop.Linux
{
    [StructLayout(LayoutKind.Sequential)]
    internal class SCARD_IO_REQUEST
    {
        internal SCARD_IO_REQUEST() {
            dwProtocol = IntPtr.Zero;
        }

#pragma warning disable IDE1006 // Naming Styles
        internal IntPtr dwProtocol; // Protocol identifier
#pragma warning restore IDE1006 // Naming Styles
#pragma warning disable IDE1006 // Naming Styles
        internal IntPtr cbPciLength; // Protocol Control Inf Length
#pragma warning restore IDE1006 // Naming Styles
    }
}
