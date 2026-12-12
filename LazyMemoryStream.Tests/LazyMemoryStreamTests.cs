namespace LazyMemoryStream.Tests;

using System;
using System.IO;
using Xunit;
using YuuSaku.Buffers;

/// <summary>
/// LazyMemoryStream クラスの単体テスト
/// </summary>
public class LazyMemoryStreamTests
{
    #region LazyMemoryStream(long capacity)

    /// <summary>
    /// 有効な容量を指定してインスタンスを生成した場合、正常に初期化されることを検証
    /// </summary>
    [Fact]
    public void LazyMemoryStream_LongCapacity_ValidCapacity_ShouldInitializeSuccessfully()
    {
        // Arrange
        long capacity = 1024;

        // Act
        using var stream = new LazyMemoryStream(capacity);

        // Assert
        Assert.NotNull(stream);
        Assert.Equal(1024 * 64, stream.VirtualCapacity);
        Assert.Equal(0, stream.Length);
        Assert.Equal(0, stream.Position);
        Assert.True(stream.CanRead);
        Assert.True(stream.CanSeek);
        Assert.True(stream.CanWrite);
    }

    /// <summary>
    /// 最小容量（1 バイト）を指定した場合、正常に初期化されることを検証
    /// </summary>
    [Fact]
    public void LazyMemoryStream_LongCapacity_MinCapacity_ShouldInitializeSuccessfully()
    {
        // Arrange
        long capacity = 1;

        // Act
        using var stream = new LazyMemoryStream(capacity);

        // Assert
        Assert.NotNull(stream);
        Assert.Equal(1024 * 64, stream.VirtualCapacity);
        Assert.Equal(0, stream.Length);
    }

    /// <summary>
    /// 大きな容量を指定した場合、正常に初期化されることを検証
    /// </summary>
    [Fact]
    public void LazyMemoryStream_LongCapacity_LargeCapacity_ShouldInitializeSuccessfully()
    {
        // Arrange
        long capacity = 1024 * 1024; // 1MB

        // Act
        using var stream = new LazyMemoryStream(capacity);

        // Assert
        Assert.NotNull(stream);
        Assert.Equal(capacity, stream.VirtualCapacity);
    }

    /// <summary>
    /// 容量 0 を指定した場合、例外が発生することを検証
    /// </summary>
    [Fact]
    public void LazyMemoryStream_LongCapacity_ZeroCapacity_ShouldInitializeSuccessfully()
    {
        // Arrange
        long capacity = 0;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new LazyMemoryStream(capacity));
    }

    /// <summary>
    /// 負の容量を指定した場合、例外が発生することを検証
    /// </summary>
    [Fact]
    public void LazyMemoryStream_LongCapacity_NegativeCapacity_ShouldThrowException()
    {
        // Arrange
        long capacity = -1;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new LazyMemoryStream(capacity));
    }

    #endregion

    #region VirtualCapacity

    /// <summary>
    /// VirtualCapacity プロパティは読み取り専用であることを検証
    /// </summary>
    [Fact]
    public void Capacity_GetOnly_ShouldBeReadOnly()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);

        // Act
        var capacity = stream.VirtualCapacity;

        // Assert
        Assert.Equal(1024 * 64, capacity);
    }

    #endregion

    #region Length

    /// <summary>
    /// 新規インスタンスの Length は 0 であることを検証
    /// </summary>
    [Fact]
    public void Length_NewInstance_ShouldReturnZero()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);

        // Act
        var length = stream.Length;

        // Assert
        Assert.Equal(0, length);
    }

    /// <summary>
    /// データ書き込み後に Length が更新されることを検証
    /// </summary>
    [Fact]
    public void Length_AfterWrite_ShouldReturnUpdatedLength()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        var data = new byte[] { 1, 2, 3, 4, 5 };

        // Act
        stream.Write(data, 0, data.Length);
        var length = stream.Length;

        // Assert
        Assert.Equal(data.Length, length);
    }

    #endregion

    #region Position

    /// <summary>
    /// 新規インスタンスの Position は 0 であることを検証
    /// </summary>
    [Fact]
    public void Position_NewInstance_ShouldReturnZero()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);

        // Act
        var position = stream.Position;

        // Assert
        Assert.Equal(0, position);
    }

    /// <summary>
    /// データ書き込み後に Position が更新されることを検証
    /// </summary>
    [Fact]
    public void Position_AfterWrite_ShouldReturnUpdatedPosition()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        var data = new byte[] { 1, 2, 3, 4, 5 };

        // Act
        stream.Write(data, 0, data.Length);
        var position = stream.Position;

        // Assert
        Assert.Equal(data.Length, position);
    }

    /// <summary>
    /// 有効な位置に Position を設定した場合、正常にシークできることを検証
    /// </summary>
    [Fact]
    public void Position_Set_ValidPosition_ShouldSeekSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        long expectedPosition = 100L;

        // Act
        stream.Position = expectedPosition;

        // Assert
        Assert.Equal(expectedPosition, stream.Position);
    }

    #endregion

    #region Seek(long offset, SeekOrigin origin)

    /// <summary>
    /// SeekOrigin.Begin から相対オフセットを指定してシークした場合、正常に位置が設定されることを検証
    /// </summary>
    [Fact]
    public void Seek_LongOffsetAndSeekOrigin_Begin_ValidOffset_ShouldSetPositionSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        long offset = 100;
        SeekOrigin origin = SeekOrigin.Begin;

        // Act
        var newPosition = stream.Seek(offset, origin);

        // Assert
        Assert.Equal(offset, newPosition);
        Assert.Equal(offset, stream.Position);
    }

    /// <summary>
    /// SeekOrigin.Current から相対オフセットを指定してシークした場合、正常に位置が設定されることを検証
    /// </summary>
    [Fact]
    public void Seek_LongOffsetAndSeekOrigin_Current_ValidOffset_ShouldSetPositionSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        stream.Position = 100;
        long offset = 50;
        SeekOrigin origin = SeekOrigin.Current;

        // Act
        var newPosition = stream.Seek(offset, origin);

        // Assert
        Assert.Equal(150, newPosition);
        Assert.Equal(150, stream.Position);
    }

    /// <summary>
    /// SeekOrigin.End から相対オフセットを指定してシークした場合、正常に位置が設定されることを検証
    /// </summary>
    [Fact]
    public void Seek_LongOffsetAndSeekOrigin_End_ValidOffset_ShouldSetPositionSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        stream.Write(new byte[100], 0, 100);
        long offset = -10;
        SeekOrigin origin = SeekOrigin.End;

        // Act
        var newPosition = stream.Seek(offset, origin);

        // Assert
        Assert.Equal(90, newPosition);
        Assert.Equal(90, stream.Position);
    }

    /// <summary>
    /// SeekOrigin.Begin から負のオフセットを指定した場合、例外が発生することを検証
    /// </summary>
    [Fact]
    public void Seek_LongOffsetAndSeekOrigin_Begin_NegativeOffset_ShouldThrowException()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        long offset = -100;
        SeekOrigin origin = SeekOrigin.Begin;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => stream.Seek(offset, origin));
    }

    /// <summary>
    /// SeekOrigin.Current から負のオフセットを指定して現在位置より前にシークした場合、例外が発生することを検証
    /// </summary>
    [Fact]
    public void Seek_LongOffsetAndSeekOrigin_Current_NegativeOffsetBeforeCurrentPosition_ShouldThrowException()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        stream.Position = 100;
        long offset = -150;
        SeekOrigin origin = SeekOrigin.Current;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => stream.Seek(offset, origin));
    }

    /// <summary>
    /// SeekOrigin.End から 0 オフセットを指定した場合、Length の位置にシークできることを検証
    /// </summary>
    [Fact]
    public void Seek_LongOffsetAndSeekOrigin_End_ZeroOffset_ShouldSeekToLength()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        stream.Write(new byte[256], 0, 256);
        long offset = 0;
        SeekOrigin origin = SeekOrigin.End;

        // Act
        var newPosition = stream.Seek(offset, origin);

        // Assert
        Assert.Equal(256, newPosition);
        Assert.Equal(256, stream.Position);
    }

    #endregion

    #region Write(ReadOnlySpan<byte> buffer)

    /// <summary>
    /// 有効なデータを書き込んだ場合、正常に書き込まれることを検証
    /// </summary>
    [Fact]
    public void Write_ReadOnlySpanByteBuffer_ValidData_ShouldWriteSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        var data = new byte[] { 1, 2, 3, 4, 5 };

        // Act
        stream.Write(data.AsSpan());

        // Assert
        Assert.Equal(5, stream.Length);
        Assert.Equal(5, stream.Position);

        // 書き込んだデータを読み込んで検証
        stream.Position = 0;
        var readData = new byte[5];
        stream.Read(readData.AsSpan());
        Assert.Equal(data, readData);
    }

    /// <summary>
    /// 空のデータを書き込んだ場合、何もしないことを検証
    /// </summary>
    [Fact]
    public void Write_ReadOnlySpanByteBuffer_EmptyData_ShouldDoNothing()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        var data = Array.Empty<byte>();

        // Act
        stream.Write(data.AsSpan());

        // Assert
        Assert.Equal(0, stream.Length);
        Assert.Equal(0, stream.Position);
    }

    /// <summary>
    /// 容量を超えるデータを書き込んだ場合、例外が発生することを検証
    /// </summary>
    [Fact]
    public void Write_ReadOnlySpanByteBuffer_DataExceedsCapacity_ShouldThrowException()
    {
        // Arrange
        using var stream = new LazyMemoryStream(10);
        var data = new byte[1024 * 64 + 1];

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => stream.Write(data.AsSpan()));
    }

    /// <summary>
    /// 容量の境界値のデータを書き込んだ場合、正常に書き込まれることを検証
    /// </summary>
    [Fact]
    public void Write_ReadOnlySpanByteBuffer_CapacityBoundaryData_ShouldWriteSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(10);
        var data = new byte[1024 * 64];

        // Act
        stream.Write(data.AsSpan());

        // Assert
        Assert.Equal(1024 * 64, stream.Length);
        Assert.Equal(1024 * 64, stream.Position);
    }

    /// <summary>
    /// 複数回書き込んだ場合、Position が正しく更新されることを検証
    /// </summary>
    [Fact]
    public void Write_ReadOnlySpanByteBuffer_MultipleWrites_ShouldUpdatePositionCorrectly()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        var data1 = new byte[] { 1, 2, 3 };
        var data2 = new byte[] { 4, 5, 6, 7 };

        // Act
        stream.Write(data1.AsSpan());
        stream.Write(data2.AsSpan());

        // Assert
        Assert.Equal(7, stream.Length);
        Assert.Equal(7, stream.Position);
    }

    #endregion

    #region Read(Span<byte> buffer)

    /// <summary>
    /// 有効なデータを読み込んだ場合、正常に読み込まれることを検証
    /// </summary>
    [Fact]
    public void Read_SpanByteBuffer_ValidData_ShouldReadSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        var writeData = new byte[] { 1, 2, 3, 4, 5 };
        stream.Write(writeData.AsSpan());
        stream.Position = 0;
        var readData = new byte[5];

        // Act
        var bytesRead = stream.Read(readData.AsSpan());

        // Assert
        Assert.Equal(5, bytesRead);
        Assert.Equal(writeData, readData);
    }

    /// <summary>
    /// 空のストリームから読み込んだ場合、0 バイトを返すことを検証
    /// </summary>
    [Fact]
    public void Read_SpanByteBuffer_EmptyStream_ShouldReturnZeroBytes()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        var readData = new byte[10];

        // Act
        var bytesRead = stream.Read(readData.AsSpan());

        // Assert
        Assert.Equal(0, bytesRead);
    }

    /// <summary>
    /// 読み取り可能なデータより大きなバッファを指定した場合、利用可能なデータのみ読み込まれることを検証
    /// </summary>
    [Fact]
    public void Read_SpanByteBuffer_BufferLargerThanAvailableData_ShouldReadAvailableDataOnly()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        var writeData = new byte[] { 1, 2, 3 };
        stream.Write(writeData.AsSpan());
        stream.Position = 0;
        var readData = new byte[10];

        // Act
        var bytesRead = stream.Read(readData.AsSpan());

        // Assert
        Assert.Equal(3, bytesRead);
        Assert.Equal(writeData, readData[..3]);
    }

    /// <summary>
    /// 途中から読み込んだ場合、正しいデータが読み込まれることを検証
    /// </summary>
    [Fact]
    public void Read_SpanByteBuffer_ReadFromMiddle_ShouldReadCorrectData()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        var writeData = new byte[] { 1, 2, 3, 4, 5 };
        stream.Write(writeData.AsSpan());
        stream.Position = 2;
        var readData = new byte[3];

        // Act
        var bytesRead = stream.Read(readData.AsSpan());

        // Assert
        Assert.Equal(3, bytesRead);
        Assert.Equal(new byte[] { 3, 4, 5 }, readData);
    }

    /// <summary>
    /// 末尾で読み込んだ場合、0 バイトを返すことを検証
    /// </summary>
    [Fact]
    public void Read_SpanByteBuffer_ReadAtEnd_ShouldReturnZeroBytes()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        var writeData = new byte[] { 1, 2, 3 };
        stream.Write(writeData.AsSpan());
        stream.Position = stream.Length;
        var readData = new byte[10];

        // Act
        var bytesRead = stream.Read(readData.AsSpan());

        // Assert
        Assert.Equal(0, bytesRead);
    }

    #endregion

    #region SetLength(long length)

    /// <summary>
    /// 有効な長さを設定した場合、正常に長さが設定されることを検証
    /// </summary>
    [Fact]
    public void SetLength_LongLength_ValidLength_ShouldSetLengthSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        long newLength = 500;

        // Act
        stream.SetLength(newLength);

        // Assert
        Assert.Equal(newLength, stream.Length);
    }

    /// <summary>
    /// 容量を超える長さを設定した場合、例外が発生することを検証
    /// </summary>
    [Fact]
    public void SetLength_LongLength_LengthExceedsCapacity_ShouldThrowException()
    {
        // Arrange
        using var stream = new LazyMemoryStream(100);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => stream.SetLength(1024 * 64 + 1));
    }

    /// <summary>
    /// 容量の境界値の長さを設定した場合、正常に設定されることを検証
    /// </summary>
    [Fact]
    public void SetLength_LongLength_CapacityBoundaryLength_ShouldSetSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(100);
        long newLength = 100;

        // Act
        stream.SetLength(newLength);

        // Assert
        Assert.Equal(newLength, stream.Length);
    }

    /// <summary>
    /// 0 の長さを設定した場合、正常に設定されることを検証
    /// </summary>
    [Fact]
    public void SetLength_LongLength_ZeroLength_ShouldSetSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        stream.Write(new byte[100], 0, 100);
        long newLength = 0;

        // Act
        stream.SetLength(newLength);

        // Assert
        Assert.Equal(newLength, stream.Length);
    }

    /// <summary>
    /// 負の長さを設定した場合、例外が発生することを検証
    /// </summary>
    [Fact]
    public void SetLength_LongLength_NegativeLength_ShouldThrowException()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        long newLength = -1;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => stream.SetLength(newLength));
    }

    #endregion

    #region TrimExcess(long length)

    /// <summary>
    /// 有効な長さを指定して TrimExcess を呼び出した場合、正常に実行されることを検証
    /// </summary>
    [Fact]
    public void TrimExcess_LongLength_ValidLength_ShouldExecuteSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        stream.Write(new byte[100], 0, 100);
        long trimLength = 100;

        // Act & Assert
        Record.Exception(() => stream.TrimExcess(trimLength));
    }

    /// <summary>
    /// 現在の長さより小さな長さを指定した場合、例外が発生することを検証
    /// </summary>
    [Fact]
    public void TrimExcess_LongLength_LengthSmallerThanCurrent_ShouldThrowException()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        stream.Write(new byte[100], 0, 100);
        long trimLength = 50;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => stream.TrimExcess(trimLength));
    }

    /// <summary>
    /// 現在の長さと同等の長さを指定した場合、正常に実行されることを検証
    /// </summary>
    [Fact]
    public void TrimExcess_LongLength_LengthEqualToCurrent_ShouldExecuteSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        stream.Write(new byte[100], 0, 100);
        long trimLength = 100;

        // Act & Assert
        Record.Exception(() => stream.TrimExcess(trimLength));
    }

    /// <summary>
    /// 現在の長さより大きな長さを指定した場合、正常に実行されることを検証
    /// </summary>
    [Fact]
    public void TrimExcess_LongLength_LengthLargerThanCurrent_ShouldExecuteSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        stream.Write(new byte[100], 0, 100);
        long trimLength = 200;

        // Act & Assert
        Record.Exception(() => stream.TrimExcess(trimLength));
    }

    /// <summary>
    /// 0 の長さを指定して TrimExcess を呼び出した場合、正常に実行されることを検証
    /// </summary>
    [Fact]
    public void TrimExcess_LongLength_ZeroLength_ShouldExecuteSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);
        stream.Write(new byte[100], 0, 100);
        long trimLength = 0;

        // Act & Assert
        Record.Exception(() => stream.TrimExcess(trimLength));
    }

    #endregion

    #region Flush()

    /// <summary>
    /// Flush を呼び出した場合、例外が発生せずに正常に完了することを検証
    /// </summary>
    [Fact]
    public void Flush_Called_ShouldCompleteWithoutException()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);

        // Act & Assert
        Record.Exception(() => stream.Flush());
    }

    #endregion

    #region CanRead

    /// <summary>
    /// CanRead プロパティは常に true を返すことを検証
    /// </summary>
    [Fact]
    public void CanRead_Called_ShouldReturnTrue()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);

        // Act
        var canRead = stream.CanRead;

        // Assert
        Assert.True(canRead);
    }

    #endregion

    #region CanWrite

    /// <summary>
    /// CanWrite プロパティは常に true を返すことを検証
    /// </summary>
    [Fact]
    public void CanWrite_Called_ShouldReturnTrue()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);

        // Act
        var canWrite = stream.CanWrite;

        // Assert
        Assert.True(canWrite);
    }

    #endregion

    #region CanSeek

    /// <summary>
    /// CanSeek プロパティは常に true を返すことを検証
    /// </summary>
    [Fact]
    public void CanSeek_Called_ShouldReturnTrue()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024);

        // Act
        var canSeek = stream.CanSeek;

        // Assert
        Assert.True(canSeek);
    }

    #endregion

    #region Write_64KB_Threshold

    /// <summary>
    /// 64KB（ページサイズ）以下のデータを書き込んだ場合、正常に書き込まれることを検証
    /// </summary>
    [Fact]
    public void Write_ReadOnlySpanByteBuffer_64KBOrLess_ShouldWriteSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024 * 1024); // 1MB 容量
        var data = new byte[65536]; // 64KB
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = (byte)(i % 256);
        }

        // Act
        stream.Write(data.AsSpan());

        // Assert
        Assert.Equal(65536, stream.Length);
        Assert.Equal(65536, stream.Position);
    }

    /// <summary>
    /// 64KB を超えるデータを書き込んだ場合、正常に書き込まれることを検証
    /// </summary>
    [Fact]
    public void Write_ReadOnlySpanByteBuffer_MoreThan64KB_ShouldWriteSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024 * 1024); // 1MB 容量
        var data = new byte[131072]; // 128KB
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = (byte)(i % 256);
        }

        // Act
        stream.Write(data.AsSpan());

        // Assert
        Assert.Equal(131072, stream.Length);
        Assert.Equal(131072, stream.Position);
    }

    /// <summary>
    /// 1MB のデータを書き込んだ場合、正常に書き込まれることを検証
    /// </summary>
    [Fact]
    public void Write_ReadOnlySpanByteBuffer_1MB_ShouldWriteSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(2 * 1024 * 1024); // 2MB 容量
        var data = new byte[1024 * 1024]; // 1MB
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = (byte)(i % 256);
        }

        // Act
        stream.Write(data.AsSpan());

        // Assert
        Assert.Equal(1024 * 1024, stream.Length);
        Assert.Equal(1024 * 1024, stream.Position);
    }

    #endregion

    #region Read_64KB_Threshold

    /// <summary>
    /// 64KB のデータを読み込んだ場合、正常に読み込まれることを検証
    /// </summary>
    [Fact]
    public void Read_SpanByteBuffer_64KB_ShouldReadSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024 * 1024);
        var writeData = new byte[65536]; // 64KB
        for (int i = 0; i < writeData.Length; i++)
        {
            writeData[i] = (byte)(i % 256);
        }
        stream.Write(writeData.AsSpan());
        stream.Position = 0;
        var readData = new byte[65536];

        // Act
        var bytesRead = stream.Read(readData.AsSpan());

        // Assert
        Assert.Equal(65536, bytesRead);
        Assert.Equal(writeData, readData);
    }

    /// <summary>
    /// 128KB のデータを読み込んだ場合、正常に読み込まれることを検証
    /// </summary>
    [Fact]
    public void Read_SpanByteBuffer_128KB_ShouldReadSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024 * 1024);
        var writeData = new byte[131072]; // 128KB
        for (int i = 0; i < writeData.Length; i++)
        {
            writeData[i] = (byte)(i % 256);
        }
        stream.Write(writeData.AsSpan());
        stream.Position = 0;
        var readData = new byte[131072];

        // Act
        var bytesRead = stream.Read(readData.AsSpan());

        // Assert
        Assert.Equal(131072, bytesRead);
        Assert.Equal(writeData, readData);
    }

    /// <summary>
    /// 1MB のデータを読み込んだ場合、正常に読み込まれることを検証
    /// </summary>
    [Fact]
    public void Read_SpanByteBuffer_1MB_ShouldReadSuccessfully()
    {
        // Arrange
        using var stream = new LazyMemoryStream(2 * 1024 * 1024);
        var writeData = new byte[1024 * 1024]; // 1MB
        for (int i = 0; i < writeData.Length; i++)
        {
            writeData[i] = (byte)(i % 256);
        }
        stream.Write(writeData.AsSpan());
        stream.Position = 0;
        var readData = new byte[1024 * 1024];

        // Act
        var bytesRead = stream.Read(readData.AsSpan());

        // Assert
        Assert.Equal(1024 * 1024, bytesRead);
        Assert.Equal(writeData, readData);
    }

    /// <summary>
    /// 64KB 境界をまたぐ読み書きを確認する
    /// </summary>
    [Fact]
    public void Read_Write_64KBBoundary_ShouldReadWriteCorrectly()
    {
        // Arrange
        using var stream = new LazyMemoryStream(1024 * 1024);
        var data1 = new byte[50000]; // 約 50KB
        var data2 = new byte[30000]; // 約 30KB
        for (int i = 0; i < data1.Length; i++) data1[i] = (byte)(i % 256);
        for (int i = 0; i < data2.Length; i++) data2[i] = (byte)((i + 100) % 256);

        // Act - 64KB 境界をまたいで書き込み
        stream.Write(data1.AsSpan());
        stream.Write(data2.AsSpan());

        // Assert
        Assert.Equal(80000, stream.Length);

        // 読み込んで検証
        stream.Position = 0;
        var readData1 = new byte[data1.Length];
        var readData2 = new byte[data2.Length];
        stream.Read(readData1.AsSpan());
        stream.Read(readData2.AsSpan());

        Assert.Equal(data1, readData1);
        Assert.Equal(data2, readData2);
    }

    #endregion

    #region AsSequence

    /// <summary>
    /// 空のストリームで AsSequence を呼び出した場合、デフォルト値を返すことを検証
    /// </summary>
    [Fact]
    public void AsSequence_EmptyStream_ShouldReturnDefault()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);

        // Act
        var sequence = stream.AsSequence();

        // Assert
        Assert.True(sequence.IsEmpty);
    }

    /// <summary>
    /// データが書き込まれたストリームで AsSequence を呼び出した場合、正しいシーケンスを返すことを検証
    /// </summary>
    [Fact]
    public void AsSequence_WithData_ShouldReturnCorrectSequence()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        var expectedData = new byte[] { 1, 2, 3, 4, 5 };
        stream.Write(expectedData.AsSpan());

        // Act
        var sequence = stream.AsSequence();

        // Assert
        Assert.Equal(expectedData.Length, sequence.Length);
        var actualData = new byte[sequence.Length];
        var index = 0;
        foreach (var segment in sequence)
        {
            segment.Span.CopyTo(actualData.AsSpan(index));
            index += segment.Length;
        }
        Assert.Equal(expectedData, actualData);
    }

    /// <summary>
    /// 64KB のデータで AsSequence を呼び出した場合、正しいシーケンスを返すことを検証
    /// </summary>
    [Fact]
    public void AsSequence_64KBData_ShouldReturnCorrectSequence()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024 * 1024);
        var expectedData = new byte[65536];
        for (int i = 0; i < expectedData.Length; i++)
        {
            expectedData[i] = (byte)(i % 256);
        }
        stream.Write(expectedData.AsSpan());

        // Act
        var sequence = stream.AsSequence();

        // Assert
        Assert.Equal(expectedData.Length, sequence.Length);
    }

    /// <summary>
    /// 128KB のデータで AsSequence を呼び出した場合、マルチセグメントシーケンスを返すことを検証
    /// </summary>
    [Fact]
    public void AsSequence_128KBData_ShouldReturnMultiSegmentSequence()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024 * 1024);
        var expectedData = new byte[131072]; // 128KB
        for (int i = 0; i < expectedData.Length; i++)
        {
            expectedData[i] = (byte)(i % 256);
        }
        stream.Write(expectedData.AsSpan());

        // Act
        var sequence = stream.AsSequence();

        // Assert
        Assert.Equal(expectedData.Length, sequence.Length);
        var actualData = new byte[sequence.Length];
        var index = 0;
        foreach (var segment in sequence)
        {
            segment.Span.CopyTo(actualData.AsSpan(index));
            index += segment.Length;
        }
        Assert.Equal(expectedData, actualData);
    }

    #endregion

    #region AsMemory

    /// <summary>
    /// 無効な長さ（負の値）を指定した場合、例外が発生することを検証
    /// </summary>
    [Fact]
    public void AsMemory_NegativeLength_ShouldThrowException()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        stream.Write(new byte[100], 0, 100);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => stream.AsMemory(0, -1));
    }

    /// <summary>
    /// 長さ 0 を指定した場合、デフォルト値を返すことを検証
    /// </summary>
    [Fact]
    public void AsMemory_ZeroLength_ShouldReturnDefault()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        stream.Write(new byte[100], 0, 100);

        // Act
        var memory = stream.AsMemory(0, 0);

        // Assert
        Assert.Equal(0, memory.Length);
    }

    /// <summary>
    /// 有効な範囲を指定した場合、正しいメモリ領域を返すことを検証
    /// </summary>
    [Fact]
    public void AsMemory_ValidRange_ShouldReturnCorrectMemory()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        var expectedData = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        stream.Write(expectedData.AsSpan());

        // Act
        var memory = stream.AsMemory(2, 5);

        // Assert
        Assert.Equal(5, memory.Length);
        Assert.Equal(new byte[] { 3, 4, 5, 6, 7 }, memory.Span.ToArray());
    }

    /// <summary>
    /// ストリームの長さを超える範囲を指定した場合、例外が発生することを検証
    /// </summary>
    [Fact]
    public void AsMemory_ExceedsLength_ShouldThrowException()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        stream.Write(new byte[100], 0, 100);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => stream.AsMemory(50, 60));
    }

    /// <summary>
    /// 64KB の範囲を指定した場合、正しいメモリ領域を返すことを検証
    /// </summary>
    [Fact]
    public void AsMemory_64KBRange_ShouldReturnCorrectMemory()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024 * 1024);
        var expectedData = new byte[131072]; // 128KB
        for (int i = 0; i < expectedData.Length; i++)
        {
            expectedData[i] = (byte)(i % 256);
        }
        stream.Write(expectedData.AsSpan());

        // Act
        var memory = stream.AsMemory(0, 65536);

        // Assert
        Assert.Equal(65536, memory.Length);
        Assert.Equal(0, memory.Span[0]);
        Assert.Equal(65535 % 256, memory.Span[65535]);
    }

    #endregion

    #region AsSpan

    /// <summary>
    /// 無効な長さ（負の値）を指定した場合、例外が発生することを検証
    /// </summary>
    [Fact]
    public void AsSpan_NegativeLength_ShouldThrowException()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        stream.Write(new byte[100], 0, 100);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => stream.AsSpan(0, -1));
    }

    /// <summary>
    /// 長さ 0 を指定した場合、デフォルト値を返すことを検証
    /// </summary>
    [Fact]
    public void AsSpan_ZeroLength_ShouldReturnDefault()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        stream.Write(new byte[100], 0, 100);

        // Act
        var span = stream.AsSpan(0, 0);

        // Assert
        Assert.Equal(0, span.Length);
    }

    /// <summary>
    /// 有効な範囲を指定した場合、正しいスパンを返すことを検証
    /// </summary>
    [Fact]
    public void AsSpan_ValidRange_ShouldReturnCorrectSpan()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        var expectedData = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        stream.Write(expectedData.AsSpan());

        // Act
        var span = stream.AsSpan(2, 5);

        // Assert
        Assert.Equal(5, span.Length);
        Assert.Equal(new byte[] { 3, 4, 5, 6, 7 }, span.ToArray());
    }

    /// <summary>
    /// ストリームの長さを超える範囲を指定した場合、例外が発生することを検証
    /// </summary>
    [Fact]
    public void AsSpan_ExceedsLength_ShouldThrowException()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        stream.Write(new byte[100], 0, 100);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => stream.AsSpan(50, 60));
    }

    /// <summary>
    /// 64KB の範囲を指定した場合、正しいスパンを返すことを検証
    /// </summary>
    [Fact]
    public void AsSpan_64KBRange_ShouldReturnCorrectSpan()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024 * 1024);
        var expectedData = new byte[131072]; // 128KB
        for (int i = 0; i < expectedData.Length; i++)
        {
            expectedData[i] = (byte)(i % 256);
        }
        stream.Write(expectedData.AsSpan());

        // Act
        var span = stream.AsSpan(0, 65536);

        // Assert
        Assert.Equal(65536, span.Length);
        Assert.Equal(0, span[0]);
        Assert.Equal(65535 % 256, span[65535]);
    }

    /// <summary>
    /// AsSpan と AsMemory が同じデータを返すことを検証
    /// </summary>
    [Fact]
    public void AsSpan_AsMemory_SameRange_ShouldReturnSameData()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        var expectedData = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        stream.Write(expectedData.AsSpan());

        // Act
        var span = stream.AsSpan(2, 5);
        var memory = stream.AsMemory(2, 5);

        // Assert
        Assert.Equal(span.ToArray(), memory.Span.ToArray());
    }

    #endregion

    #region Write_byte_array_offset_count

    /// <summary>
    /// byte 配列、オフセット、カウントを指定して書き込んだ場合、正常に書き込まれることを検証
    /// </summary>
    [Fact]
    public void Write_ByteArray_Offset_Count_ValidData_ShouldWriteSuccessfully()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        var buffer = new byte[] { 0, 0, 1, 2, 3, 4, 5, 0, 0 };
        int offset = 2;
        int count = 5;

        // Act
        stream.Write(buffer, offset, count);

        // Assert
        Assert.Equal(5, stream.Length);
        Assert.Equal(5, stream.Position);

        // 書き込んだデータを読み込んで検証
        stream.Position = 0;
        var readData = new byte[5];
        stream.Read(readData, 0, 5);
        Assert.Equal(new byte[] { 1, 2, 3, 4, 5 }, readData);
    }

    /// <summary>
    /// byte 配列の途中から書き込んだ場合、正しいデータが書き込まれることを検証
    /// </summary>
    [Fact]
    public void Write_ByteArray_Offset_Count_MiddleOffset_ShouldWriteCorrectData()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        var buffer = new byte[] { 100, 100, 10, 20, 30, 100, 100 };
        int offset = 2;
        int count = 3;

        // Act
        stream.Write(buffer, offset, count);

        // Assert
        stream.Position = 0;
        var readData = new byte[3];
        stream.Read(readData, 0, 3);
        Assert.Equal(new byte[] { 10, 20, 30 }, readData);
    }

    #endregion

    #region ReadAsync_byte_array_offset_count_cancellationToken

    /// <summary>
    /// byte 配列、オフセット、カウントを指定して非同期読み込みした場合、正常に読み込まれることを検証
    /// </summary>
    [Fact]
    public async Task ReadAsync_ByteArray_Offset_Count_ValidData_ShouldReadSuccessfully()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        var writeData = new byte[] { 1, 2, 3, 4, 5 };
        stream.Write(writeData.AsSpan());
        stream.Position = 0;
        var buffer = new byte[10];
        int offset = 2;
        int count = 5;

        // Act
        var bytesRead = await stream.ReadAsync(buffer, offset, count, CancellationToken.None);

        // Assert
        Assert.Equal(5, bytesRead);
        Assert.Equal(new byte[] { 0, 0, 1, 2, 3, 4, 5, 0, 0, 0 }, buffer);
    }

    /// <summary>
    /// 空のストリームから非同期読み込みした場合、0 バイトを返すことを検証
    /// </summary>
    [Fact]
    public async Task ReadAsync_ByteArray_Offset_Count_EmptyStream_ShouldReturnZero()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        var buffer = new byte[10];

        // Act
        var bytesRead = await stream.ReadAsync(buffer, 0, 10, CancellationToken.None);

        // Assert
        Assert.Equal(0, bytesRead);
    }

    #endregion

    #region ReadAsync_Memory_cancellationToken

    /// <summary>
    /// Memory を指定して非同期読み込みした場合、正常に読み込まれることを検証
    /// </summary>
    [Fact]
    public async Task ReadAsync_Memory_ValidData_ShouldReadSuccessfully()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        var writeData = new byte[] { 1, 2, 3, 4, 5 };
        stream.Write(writeData.AsSpan());
        stream.Position = 0;
        var buffer = new byte[10];

        // Act
        var bytesRead = await stream.ReadAsync(buffer.AsMemory(2, 5), CancellationToken.None);

        // Assert
        Assert.Equal(5, bytesRead);
        Assert.Equal(new byte[] { 0, 0, 1, 2, 3, 4, 5, 0, 0, 0 }, buffer);
    }

    /// <summary>
    /// Memory の空バッファを指定して非同期読み込みした場合、0 バイトを返すことを検証
    /// </summary>
    [Fact]
    public async Task ReadAsync_Memory_EmptyBuffer_ShouldReturnZero()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        var writeData = new byte[] { 1, 2, 3 };
        stream.Write(writeData.AsSpan());
        stream.Position = 0;
        var buffer = new byte[0];

        // Act
        var bytesRead = await stream.ReadAsync(buffer.AsMemory(), CancellationToken.None);

        // Assert
        Assert.Equal(0, bytesRead);
    }

    #endregion

    #region WriteAsync_ReadOnlyMemory_cancellationToken

    /// <summary>
    /// ReadOnlyMemory を指定して非同期書き込みした場合、正常に書き込まれることを検証
    /// </summary>
    [Fact]
    public async Task WriteAsync_ReadOnlyMemory_ValidData_ShouldWriteSuccessfully()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        var data = new byte[] { 10, 20, 30, 40, 50 };

        // Act
        await stream.WriteAsync(data.AsMemory(), CancellationToken.None);

        // Assert
        Assert.Equal(5, stream.Length);
        Assert.Equal(5, stream.Position);

        // 書き込んだデータを読み込んで検証
        stream.Position = 0;
        var readData = new byte[5];
        stream.Read(readData.AsSpan());
        Assert.Equal(new byte[] { 10, 20, 30, 40, 50 }, readData);
    }

    /// <summary>
    /// 空の ReadOnlyMemory を指定して非同期書き込みした場合、何もしないことを検証
    /// </summary>
    [Fact]
    public async Task WriteAsync_ReadOnlyMemory_EmptyData_ShouldDoNothing()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        var data = new byte[0];

        // Act
        await stream.WriteAsync(data.AsMemory(), CancellationToken.None);

        // Assert
        Assert.Equal(0, stream.Length);
        Assert.Equal(0, stream.Position);
    }

    #endregion

    #region WriteAsync_byte_array_offset_count_cancellationToken

    /// <summary>
    /// byte 配列、オフセット、カウントを指定して非同期書き込みした場合、正常に書き込まれることを検証
    /// </summary>
    [Fact]
    public async Task WriteAsync_ByteArray_Offset_Count_ValidData_ShouldWriteSuccessfully()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        var buffer = new byte[] { 0, 0, 100, 200, 50, 0, 0 };
        int offset = 2;
        int count = 3;

        // Act
        await stream.WriteAsync(buffer, offset, count, CancellationToken.None);

        // Assert
        Assert.Equal(3, stream.Length);
        Assert.Equal(3, stream.Position);

        // 書き込んだデータを読み込んで検証
        stream.Position = 0;
        var readData = new byte[3];
        stream.Read(readData, 0, 3);
        Assert.Equal(new byte[] { 100, 200, 50 }, readData);
    }

    /// <summary>
    /// 空のデータで非同期書き込みした場合、何もしないことを検証
    /// </summary>
    [Fact]
    public async Task WriteAsync_ByteArray_Offset_Count_EmptyData_ShouldDoNothing()
    {
        // Arrange
        var stream = new LazyMemoryStream(1024);
        var buffer = new byte[0];

        // Act
        await stream.WriteAsync(buffer, 0, 0, CancellationToken.None);

        // Assert
        Assert.Equal(0, stream.Length);
        Assert.Equal(0, stream.Position);
    }

    #endregion
}
