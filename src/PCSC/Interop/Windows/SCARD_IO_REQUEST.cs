using System.Runtime.InteropServices;

namespace PCSC.Interop.Windows
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    internal class SCARD_IO_REQUEST
    {
#pragma warning disable IDE1006 // Naming Styles
        internal int dwProtocol;
#pragma warning restore IDE1006 // Naming Styles
#pragma warning disable IDE1006 // Naming Styles
        internal int cbPciLength;
#pragma warning restore IDE1006 // Naming Styles

        internal SCARD_IO_REQUEST() {
            dwProtocol = 0;
        }
    }
}
