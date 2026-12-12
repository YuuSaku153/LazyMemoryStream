using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace YuuSaku.Buffers
{
    internal sealed class LazyMemorySegment : ReadOnlySequenceSegment<byte>
    {
        internal LazyMemorySegment(Memory<byte> array)
        {
            Memory = array;
            RunningIndex = 0;
        }

        internal LazyMemorySegment Append(Memory<byte> array)
        {
            var nextSegment = new LazyMemorySegment(array)
            {
                RunningIndex = RunningIndex + Memory.Length
            };
            Next = nextSegment;
            return nextSegment;
        }
    }

}
