using System;
using System.Runtime.InteropServices;

namespace PCSC.Interop.MacOSX
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal class SCARD_IO_REQUEST
    {
#pragma warning disable IDE1006 // Naming Styles
        internal int dwProtocol; // Protocol identifier
#pragma warning restore IDE1006 // Naming Styles
#pragma warning disable IDE1006 // Naming Styles
        internal int cbPciLength; // Protocol Control Inf Length
#pragma warning restore IDE1006 // Naming Styles
    }
}
