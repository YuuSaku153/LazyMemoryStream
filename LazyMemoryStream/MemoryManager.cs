using System;
using System.Runtime.InteropServices;

namespace YuuSaku.Buffers
{
    internal static unsafe class MemoryManager
    {
        private static readonly bool IsWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
        private static readonly bool IsLinux = RuntimeInformation.IsOSPlatform(OSPlatform.Linux);

        internal static nint AllocateMemory(nint address, nuint size, bool commit, bool readOnly)
        {
            if (IsWindows)
            {
                return WinAllocateMemory(address, size, commit, readOnly);
            }
            else if (IsLinux)
            {
                return LinuxAllocateMemory(address, size, commit, readOnly);
            }
            else
            {
                throw new NotSupportedException();
            }
        }

        internal static bool FreeMemory(nint address, nuint size, bool decommit)
        {
            if (IsWindows)
            {
                return WinFreeMemory(address, size, decommit);
            }
            else if (IsLinux)
            {
                return LinuxFreeMemory(address, size, decommit);
            }
            else
            {
                throw new NotSupportedException();
            }
        }

        #region Windows Implementation

        private static nint WinAllocateMemory(nint address, nuint size, bool commit, bool readOnly)
        {
            uint allocationType = commit ? WinAPI.MEM_COMMIT : WinAPI.MEM_RESERVE;
            uint protection = readOnly ? WinAPI.PAGE_NOACCESS : WinAPI.PAGE_READWRITE;

            return WinAPI.VirtualAlloc(address, size, allocationType, protection);
        }

        private static bool WinFreeMemory(nint address, nuint size, bool decommit)
        {
            uint freeType = decommit ? WinAPI.MEM_DECOMMIT : WinAPI.MEM_RELEASE;
            return WinAPI.VirtualFree(address, size, freeType);
        }

        #endregion

        #region Linux Implementation

        private static nint LinuxAllocateMemory(nint address, nuint size, bool commit, bool readOnly)
        {
            if (!commit)
            {
                nint result = LinuxAPI.mmap(
                    nint.Zero,
                    size,
                    LinuxAPI.PROT_NONE,
                    LinuxAPI.MAP_PRIVATE | LinuxAPI.MAP_ANONYMOUS,
                    -1,
                    0L);

                if (result == (nint)LinuxAPI.MAP_FAILED)
                {
                    return nint.Zero;
                }

                return result;
            }
            else
            {
                int result = LinuxAPI.mprotect(address, size, LinuxAPI.PROT_READ | LinuxAPI. PROT_WRITE);

                if (result == (nint)LinuxAPI.MAP_FAILED)
                {
                    return nint.Zero;
                }

                return address;
            }
        }

        private static bool LinuxFreeMemory(nint address, nuint size, bool decommit)
        {
            if (decommit)
            {
                int result = LinuxAPI.mprotect(address, size, LinuxAPI.PROT_NONE);
                if (result == (nint)LinuxAPI.MAP_FAILED)
                {
                    return false;
                }

                result = LinuxAPI.madvise(address, size, LinuxAPI.MADV_DONTNEED);
                return result != (nint)LinuxAPI.MAP_FAILED;
            }
            else
            {
                int result = LinuxAPI.munmap(address, size);
                return result != (nint)LinuxAPI.MAP_FAILED;
            }
        }

        #endregion
    }
}
