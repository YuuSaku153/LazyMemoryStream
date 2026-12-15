using System;
using System.Runtime.InteropServices;

namespace YuuSaku.Buffers
{
    internal static partial class LinuxAPI
    {
        // Memory allocation types (mmap)
        internal const int MAP_FAILED = -1;
        internal const int MAP_PRIVATE = 0x02;
        internal const int MAP_ANONYMOUS = 0x20;
        internal const int MAP_NORESERVE = 0x4000;
        internal const int MAP_FIXED = 0x10;

        // Memory protection flags
        internal const int PROT_NONE = 0x00;
        internal const int PROT_READ = 0x01;
        internal const int PROT_WRITE = 0x02;
        internal const int PROT_EXEC = 0x04;

        // munmap flags
        internal const int MS_SYNC = 0x0004;
        internal const int MS_ASYNC = 0x0001;

        // Flags for mlock
        internal const int MADV_DONTNEED = 4;

        [LibraryImport("libc", EntryPoint = "mmap", SetLastError = true)]
        internal static partial IntPtr mmap(
            nint addr,
            nuint length,
            int prot,
            int flags,
            int fd,
            long offset);

        [LibraryImport("libc", EntryPoint = "munmap", SetLastError = true)]
        internal static partial int munmap(
            nint addr,
            nuint length);

        [LibraryImport("libc", EntryPoint = "mprotect", SetLastError = true)]
        internal static partial int mprotect(
            nint addr,
            nuint length,
            int prot);

        [LibraryImport("libc", EntryPoint = "madvise", SetLastError = true)]
        public static partial int madvise(
            nint addr,
            nuint length,
            int advice);
    }
}
