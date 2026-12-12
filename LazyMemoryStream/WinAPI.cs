using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace YuuSaku.Buffers
{
    internal static partial class WinAPI
    {
        // メモリ割り当てのタイプ
        internal const uint MEM_COMMIT = 0x00001000;
        internal const uint MEM_RESERVE = 0x00002000;
        internal const uint MEM_RELEASE = 0x00008000;
        internal const uint MEM_DECOMMIT = 0x00004000;

        // メモリ保護オプション
        internal const uint PAGE_NOACCESS = 0x01;
        internal const uint PAGE_READWRITE = 0x04;

        [LibraryImport("kernel32.dll", SetLastError = true)]
        internal static partial IntPtr VirtualAlloc(
            IntPtr lpAddress,
            UIntPtr dwSize,
            uint flAllocationType,
            uint flProtect);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static partial bool VirtualFree(
            IntPtr lpAddress,
            UIntPtr dwSize,
            uint dwFreeType);


    }

}
