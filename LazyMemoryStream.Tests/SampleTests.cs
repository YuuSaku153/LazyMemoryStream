namespace LazyMemoryStream.Tests;

using System;
using System.IO;
using System.Buffers;
using Xunit;
using YuuSaku.Buffers;

public class SanpleTests
{
    [Fact]
    public void SanpleTest()
    {
        // Arrange
        long capacity = 5L * 1024 * 1024 * 1024;
        var buffer = new byte[1024 * 1024 * 8];
        var buffer2 = new byte[1024 * 1024 * 8];
        var buffer3 = new byte[1024 * 1024 * 8];

        // Act
        using var stream = new LazyMemoryStream(capacity);
        var fstream = File.Open("test.bin", FileMode.Create, FileAccess.ReadWrite);

        fstream.SetLength(0);

        while (stream.Length < capacity - buffer.Length)
        {
            var span = buffer.AsSpan(0, Random.Shared.Next(buffer.Length) + 1);

            Random.Shared.NextBytes(span);
            stream.Write(span);
            fstream.Write(span);

            Assert.Equal(fstream.Length, stream.Length);
            Assert.Equal(fstream.Position, stream.Position);
        }

        // Assert
        Assert.Equal(fstream.Length, stream.Length);

        var sequence = stream.AsSequence();
        var reader = new SequenceReader<byte>(sequence);
        stream.Position = 0;
        fstream.Position = 0;

        Assert.Equal(fstream.Length, sequence.Length);

        while (stream.Position < stream.Length)
        {
            var length = (int)Math.Min((fstream.Length - stream.Position), Random.Shared.Next(buffer.Length) + 1);
            var d = stream.AsMemory(stream.Position, length);
            var e = stream.AsSpan(stream.Position, length);
            var a = stream.Read(buffer.AsSpan(0, length));
            var b = fstream.Read(buffer2.AsSpan(0, length));
            var c = reader.TryCopyTo(buffer3.AsSpan(0, length));
            reader.Advance(length);

            Assert.True(c);
            Assert.Equal(b, a);
            Assert.Equal(fstream.Position, stream.Position);
            Assert.Equal(buffer.AsSpan(0, length), buffer2.AsSpan(0, length));
            Assert.Equal(buffer.AsSpan(0, length), buffer3.AsSpan(0, length));
            Assert.Equal(buffer.AsSpan(0, length), d.Span);
            Assert.Equal(buffer.AsSpan(0, length), e);
        }

        fstream.Dispose();
        File.Delete("test.bin");
    }

}
