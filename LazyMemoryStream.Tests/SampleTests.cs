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
        var buffer = new byte[1024];
        var buffer2 = new byte[1024];
        var buffer3 = new byte[1024];

        // Act
        using var stream = new LazyMemoryStream(capacity);
        var fstream = File.Open("test.bin", FileMode.Create, FileAccess.ReadWrite);

        fstream.SetLength(0);

        while (stream.Length < capacity)
        {
            Random.Shared.NextBytes(buffer);
            stream.Write(buffer);
            fstream.Write(buffer);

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

        while (stream.Position < capacity)
        {
            var a = stream.Read(buffer);
            var b = fstream.Read(buffer2);
            var c = reader.TryCopyTo(buffer3);
            reader.Advance(buffer3.Length);

            Assert.True(c);
            Assert.Equal(b, a);
            Assert.Equal(fstream.Position, stream.Position);
            Assert.Equal(buffer, buffer2);
            Assert.Equal(buffer, buffer3);
        }

        fstream.Dispose();
        File.Delete("test.bin");
    }

}
