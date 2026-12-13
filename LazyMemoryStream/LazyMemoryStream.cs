using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace YuuSaku.Buffers
{
    /// <summary>
    /// Represents a stream that reserves virtual memory first and allocates physical memory as needed on access.<br/>
    /// 仮想メモリだけを先に予約して、アクセス時に必要に応じて物理メモリを割り当てるストリームを表します。
    /// </summary>
    public sealed class LazyMemoryStream : Stream
    {
        #region Hiden

        /// <summary>
        /// Gets a value indicating whether the stream supports reading.<br/>
        /// ストリームが読み込みをサポートしているかどうかを示す値を取得します。
        /// </summary>
        public override bool CanRead => true;

        /// <summary>
        /// Gets a value indicating whether the stream supports seeking.<br/>
        /// ストリームがシークをサポートしているかどうかを示す値を取得します。
        /// </summary>
        public override bool CanSeek => true;

        /// <summary>
        /// Gets a value indicating whether the stream supports writing.<br/>
        /// ストリームが書き込みをサポートしているかどうかを示す値を取得します。
        /// </summary>
        public override bool CanWrite => true;

        /// <summary>
        /// Flushes the stream.<br/>
        /// ストリームをフラッシュします。
        /// </summary>
        public override void Flush() { }

        /// <summary>
        /// Reads data from the stream into a buffer.<br/>
        /// ストリームからデータを読み込んでバッファに格納します。
        /// </summary>
        /// <param name="buffer">The buffer to read data into.<br/>データを読み込むバッファ。</param>
        /// <param name="offset">The zero-based offset in the buffer.<br/>バッファ内のゼロベースのオフセット。</param>
        /// <param name="count">The maximum number of bytes to read.<br/>読み込む最大バイト数。</param>
        /// <returns>The number of bytes read.<br/>読み込んだバイト数。</returns>
        public override int Read(byte[] buffer, int offset, int count) => Read(new Span<byte>(buffer, offset, count));

        /// <summary>
        /// Writes data to the stream from a buffer.<br/>
        /// バッファからデータを書き込んでストリームに書き込みます。
        /// </summary>
        /// <param name="buffer">The buffer containing data to write.<br/>書き込むデータを含むバッファ。</param>
        /// <param name="offset">The zero-based offset in the buffer.<br/>バッファ内のゼロベースのオフセット。</param>
        /// <param name="count">The number of bytes to write.<br/>書き込むバイト数。</param>
        public override void Write(byte[] buffer, int offset, int count) => Write(new ReadOnlySpan<byte>(buffer, offset, count));

        /// <summary>
        /// Reads data from the stream asynchronously.<br/>
        /// ストリームからデータを非同期に読み込みます。
        /// </summary>
        /// <param name="buffer">The buffer to read data into.<br/>データを読み込むバッファ。</param>
        /// <param name="offset">The zero-based offset in the buffer.<br/>バッファ内のゼロベースのオフセット。</param>
        /// <param name="count">The maximum number of bytes to read.<br/>読み込む最大バイト数。</param>
        /// <param name="cancellationToken">A token to cancel the operation.<br/>操作をキャンセルするためのトークン。</param>
        /// <returns>A task representing the asynchronous operation, containing the number of bytes read.<br/>非同期操作を表すタスクで、読み込んだバイト数を含みます。</returns>
        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        { 
            return Task.FromResult(Read(new Span<byte>(buffer, offset, count)));
        }

        /// <summary>
        /// Reads data from the stream asynchronously.<br/>
        /// ストリームからデータを非同期に読み込みます。
        /// </summary>
        /// <param name="buffer">The buffer to read data into.<br/>データを読み込むバッファ。</param>
        /// <param name="cancellationToken">A token to cancel the operation.<br/>操作をキャンセルするためのトークン。</param>
        /// <returns>A value task representing the asynchronous operation, containing the number of bytes read.<br/>非同期操作を表すバリュータスクで、読み込んだバイト数を含みます。</returns>
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            return ValueTask.FromResult(Read(buffer.Span));
        }

        /// <summary>
        /// Writes data to the stream asynchronously.<br/>
        /// ストリームにデータを非同期に書き込みます。
        /// </summary>
        /// <param name="buffer">The buffer containing data to write.<br/>書き込むデータを含むバッファ。</param>
        /// <param name="cancellationToken">A token to cancel the operation.<br/>操作をキャンセルするためのトークン。</param>
        public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
        {
            Write(buffer.Span);
            return ValueTask.CompletedTask;
        }

        /// <summary>
        /// Writes data to the stream asynchronously.<br/>
        /// ストリームにデータを非同期に書き込みます。
        /// </summary>
        /// <param name="buffer">The buffer containing data to write.<br/>書き込むデータを含むバッファ。</param>
        /// <param name="offset">The zero-based offset in the buffer.<br/>バッファ内のゼロベースのオフセット。</param>
        /// <param name="count">The number of bytes to write.<br/>書き込むバイト数。</param>
        /// <param name="cancellationToken">A token to cancel the operation.<br/>操作をキャンセルするためのトークン。</param>
        public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            Write(new ReadOnlySpan<byte>(buffer, offset, count));
            return Task.CompletedTask;
        }

        /// <summary>
        /// Gets the length of the stream.<br/>
        /// ストリームの長さを取得します。
        /// </summary>
        public override long Length
        {
            get => _length;
        }

        /// <summary>
        /// Gets the capacity of the stream in bytes.<br/>
        /// このストリームの容量（バイト単位）を取得します。
        /// </summary>
        public long VirtualCapacity
        {
            get;
        }

        /// <summary>
        /// Physical memory usage.<br/>
        /// 物理メモリ使用量
        /// </summary>
        public long PhysicalMemoryUsage
        {
            get => _physicalLength;
        }

        /// <summary>
        /// Gets or sets the position of the stream.<br/>
        /// ストリームの位置を取得または設定します。
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The position is negative.<br/>位置が負の値です。</exception>
        public override long Position
        {
            get;
            set 
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(Position));
                field = value;
            }
        }

        /// <summary>
        /// Sets the position of the stream.<br/>
        /// ストリームの位置を設定します。
        /// </summary>
        /// <param name="offset">The byte offset to seek.<br/>シークするバイトオフセット。</param>
        /// <param name="origin">The origin to seek from.<br/>シークの起点。</param>
        /// <returns>The new position of the stream.<br/>ストリームの新しい位置。</returns>
        /// <exception cref="ArgumentOutOfRangeException">length > Capacity</exception>
        /// <exception cref="OverflowException">length > Capacity</exception>
        public override long Seek(long offset, SeekOrigin origin)
        {
            var position = Position;

            switch (origin)
            {
                case SeekOrigin.Begin:
                    position = offset;
                    break;
                case SeekOrigin.Current:
                    position = checked(position + offset);
                    break;
                case SeekOrigin.End:
                    position = checked(Length + offset);
                    break;
            }

            if (position < 0)
                throw new ArgumentOutOfRangeException(nameof(offset));

            Position = position;
            return position;
        }

        #endregion

        private const long PageSize = 65536;
        private const long PageSizeMask = 0x0000ffff;
        private const int PageSizeShift = 16;

        private bool _disposedValue;
        private long _length;
        private long _physicalLength;
        private readonly IntPtr _reservedPtr;

        /// <summary>
        /// Initializes a new instance of the <see cref="LazyMemoryStream"/> class with the specified capacity of virtual memory.<br/>
        /// 指定した仮想メモリの容量で <see cref="LazyMemoryStream"/> クラスの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="capacity">The maximum capacity of the stream in bytes.<br/>ストリームの最大容量（バイト単位）。</param>
        /// <exception cref="OutOfMemoryException">Thrown when virtual memory allocation fails.<br/>仮想メモリの割り当てに失敗した場合に発生します。</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when capacity is zero or negative.<br/>容量がゼロ以下の場合に発生します。</exception>
        public LazyMemoryStream(long capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));

            capacity = (capacity + PageSize - 1) & (~PageSizeMask);
            VirtualCapacity = capacity;
            _length = 0;
            _physicalLength = 0;
            _disposedValue = false;

            UIntPtr reserveSize = (UIntPtr)(capacity);

            // 仮想メモリの予約 (MEM_RESERVE)
            _reservedPtr = WinAPI.VirtualAlloc(
                IntPtr.Zero,
                reserveSize,
                WinAPI.MEM_RESERVE,
                WinAPI.PAGE_NOACCESS);

            if (_reservedPtr == IntPtr.Zero)
            {
                var inner = new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
                throw new OutOfMemoryException(inner.Message, inner);
            }
        }

        /// <summary>
        /// Releases the unmanaged resources used by the stream and optionally releases the managed resources.<br/>
        /// ストリームによって使用されているアンマネージリソースを解放し、オプションでマネージリソースも解放します。
        /// </summary>
        /// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.<br/>マネージリソースとアンマネージリソースの両方を解放する場合は true。アンマネージリソースのみを解放する場合は false。</param>
        protected override void Dispose(bool disposing)
        {
            if (!Interlocked.CompareExchange(ref _disposedValue, true, false))
            {
                // 解放（MEM_RELEASE の場合、サイズは必ず 0 を指定する）
                WinAPI.VirtualFree(_reservedPtr, UIntPtr.Zero, WinAPI.MEM_RELEASE);
            }
        }

        /// <summary>
        /// Releases unmanaged resources before garbage collection.<br/>
        /// ガベージコレクションの前にアンマネージリソースを解放します。
        /// </summary>
        ~LazyMemoryStream()
        {
            Dispose(false);
        }

        /// <summary>
        /// Reads data from the stream.<br/>
        /// ストリームからデータを読み込みます。
        /// </summary>
        /// <param name="buffer">The buffer to read data into.<br/>データを読み込むバッファ。</param>
        /// <returns>The number of bytes read.<br/>読み込んだバイト数。</returns>
        public override int Read(Span<byte> buffer)
        {
            if (buffer.Length >= (_length - Position))
            {
                buffer = buffer.Slice(0, (int)Math.Min(_length - Position, buffer.Length));
            }

            if (buffer.IsEmpty)
            {
                return 0;
            }

            unsafe
            {
                fixed (byte* ptr = buffer)
                {
                    CopyParallel((byte*)(_reservedPtr + Position), ptr, buffer.Length);
                }

                Position += buffer.Length;

                return buffer.Length;
            }
        }

        /// <summary>
        /// Writes data to the stream.<br/>
        /// ストリームにデータを書き込みます。
        /// </summary>
        /// <param name="buffer">The buffer containing data to write.<br/>書き込むデータを含むバッファ。</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when writing exceeds stream capacity.<br/>ストリームの容量を超えて書き込んだ場合に発生します。</exception>
        /// <exception cref="OutOfMemoryException">Thrown when physical memory allocation fails.<br/>物理メモリの割り当てに失敗した場合に発生します。</exception>
        public override void Write(ReadOnlySpan<byte> buffer)
        {
            if ((Position + buffer.Length) > VirtualCapacity)
            {
                throw new ArgumentOutOfRangeException();
            }

            SetLength(Position + buffer.Length);

            unsafe
            {
                fixed (byte* ptr = buffer)
                {
                    CopyParallel(ptr, (byte*)(_reservedPtr + Position), buffer.Length);
                }
                Position += buffer.Length;
                _length = Math.Max(Position, _length);
            }
        }

        /// <summary>
        /// Sets the length of the stream.<br/>
        /// ストリームの長さを設定します。
        /// </summary>
        /// <param name="length">The new length of the stream.<br/>ストリームの新しい長さ。</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when length is negative or exceeds capacity.<br/>長さが負の値または容量を超えている場合に発生します。</exception>
        /// <exception cref="OutOfMemoryException">Thrown when physical memory allocation fails.<br/>物理メモリの割り当てに失敗した場合に発生します。</exception>
        public override void SetLength(long length)
        {
            if (length < 0)
                throw new ArgumentOutOfRangeException(nameof(length));
            if (length > VirtualCapacity)
                throw new ArgumentOutOfRangeException(nameof(length));

            if (_physicalLength < length)
            {
                var endPosition = (length + PageSize - 1) & (~PageSizeMask);

                // コミット (MEM_COMMIT)
                IntPtr committedPtr = WinAPI.VirtualAlloc(
                    (IntPtr)(_reservedPtr + _physicalLength),
                    (UIntPtr)(endPosition - _physicalLength),
                    WinAPI.MEM_COMMIT,
                    WinAPI.PAGE_READWRITE);

                if (committedPtr == IntPtr.Zero)
                {
                    var inner = new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
                    throw new OutOfMemoryException(inner.Message, inner);
                }

                _physicalLength = endPosition;
            }

            _length = length;
        }

        /// <summary>
        /// Trims excess physical memory allocation to the specified length.<br/>
        /// 指定した長さまで物理メモリの割り当てを削減します。
        /// </summary>
        /// <param name="length">The length to trim excess memory to.<br/>削減対象の長さ（バイト単位）。</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// A value smaller than the current length has been specified.<br/>
        /// 現在の長さより小さい値を指定している。</exception>
        public void TrimExcess(long length)
        {
            if (length < _length)
                throw new ArgumentOutOfRangeException(nameof(length));

            if (_physicalLength > length)
            {
                var startPosition = (length + PageSize - 1) & (~PageSizeMask);
                var endPosition = _physicalLength;

                if (startPosition < endPosition)
                {
                    // 予約した先頭アドレスから物理メモリを解放する
                    bool success = WinAPI.VirtualFree(
                        (IntPtr)(_reservedPtr + startPosition),  // 解放したい開始アドレス
                        (UIntPtr)(endPosition - startPosition),  // 解放したいサイズ
                        WinAPI.MEM_DECOMMIT);

                    _physicalLength = startPosition;
                }
            }
        }

        /// <summary>
        /// Creates a read-only sequence representing the entire content of the stream.<br/>
        /// ストリーム全体のコンテンツを表す読み取り専用シーケンスを作成します。
        /// </summary>
        /// <returns>A <see cref="ReadOnlySequence{Byte}"/> containing all bytes in the stream.<br/>
        /// ストリーム内のすべてのバイトを含む <see cref="ReadOnlySequence{Byte}"/>。</returns>
        public ReadOnlySequence<byte> AsSequence()
        {
            if (_length <= 0)
            {
                return default;
            }

            var intmax = int.MaxValue & (~PageSizeMask);
            var length = (int)Math.Min(_length, intmax);
            var manager = new LazyMemoryManager(_reservedPtr, length);
            var start = new LazyMemorySegment(manager.Memory);
            var end = start;
            long position = length;

            while (position < _length)
            {
                length = (int)Math.Min(_length - position, intmax);
                manager = new LazyMemoryManager((IntPtr)(_reservedPtr + position), length);
                end = end.Append(manager.Memory);
                position += length;
            }

            return new ReadOnlySequence<byte>(start, 0, end, end.Memory.Length);
        }

        /// <summary>
        /// Returns a memory region representing the specified range of bytes in the stream.<br/>
        /// ストリーム内の指定した範囲のバイトを表すメモリ領域を返します。
        /// </summary>
        /// <param name="offset">The offset from the beginning of the stream.<br/>ストリーム先頭からのオフセット。</param>
        /// <param name="length">The number of bytes to return.<br/>返すバイト数。</param>
        /// <returns>A <see cref="Memory{Byte}"/> containing the specified range of bytes.<br/>
        /// 指定した範囲のバイトを含む <see cref="Memory{Byte}"/>。</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The specified length is invalid or exceeds the stream length.<br/>
        /// 指定した長さが無効またはストリームの長さを超えています。</exception>
        public Memory<byte> AsMemory(long offset, int length)
        {
            if (length < 0)
                throw new ArgumentOutOfRangeException(nameof(length));

            if ((offset + length) > _length)
            {
                throw new ArgumentOutOfRangeException(nameof(length));
            }

            if (_length <= 0 || length <= 0)
            {
                return default;
            }

            var reservedPtr = (IntPtr)(_reservedPtr + offset);
            var manager = new LazyMemoryManager(reservedPtr, length);

            return manager.Memory;
        }

        /// <summary>
        /// Returns a span representing the specified range of bytes in the stream.<br/>
        /// ストリーム内の指定した範囲のバイトを表すスパンを返します。
        /// </summary>
        /// <param name="offset">The offset from the beginning of the stream.<br/>ストリーム先頭からのオフセット。</param>
        /// <param name="length">The number of bytes to return.<br/>返すバイト数。</param>
        /// <returns>A <see cref="Span{Byte}"/> containing the specified range of bytes.<br/>
        /// 指定した範囲のバイトを含む <see cref="Span{Byte}"/>。</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The specified length is invalid or exceeds the stream length.<br/>
        /// 指定した長さが無効またはストリームの長さを超えています。</exception>
        public Span<byte> AsSpan(long offset, int length)
        {
            if (length < 0)
                throw new ArgumentOutOfRangeException(nameof(length));

            if ((offset + length) > _length)
            {
                throw new ArgumentOutOfRangeException(nameof(length));
            }

            if (_length <= 0 || length <= 0)
            {
                return default;
            }

            unsafe
            {
                var reservedPtr = (IntPtr)(_reservedPtr + offset);
                return new Span<byte>((void*)reservedPtr, length);
            }
        }

        /// <summary>
        /// 静的コンストラクタ
        /// </summary>
        static LazyMemoryStream()
        {
            var parallelNumber = Math.Max(1, Math.Min((Environment.ProcessorCount / 2) & ~1, 8));
            _parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = parallelNumber };
        }

        /// <summary>
        /// オプション
        /// </summary>
        private static readonly ParallelOptions _parallelOptions;

        /// <summary>
        /// パラレルループクラス
        /// </summary>
        private unsafe class CopyParallelClass
        {
            private readonly Action<int> _cachedAction;

            private byte* _source;
            private byte* _destination;
            private int _chunkSize;
            private int _copyLength;

            public CopyParallelClass()
            {
                _cachedAction = Execute;
            }

            public void CopyParallel(byte* source, byte* destination, int copyLength)
            {
                // 分割数
                int workerCount = _parallelOptions.MaxDegreeOfParallelism * 8;

                // 1スレッドあたりの処理サイズを計算
                int chunkSize = (copyLength + workerCount - 1) / workerCount;

                // 静的領域の情報を排他してループ
                _source = source;
                _destination = destination;
                _chunkSize = chunkSize;
                _copyLength = copyLength;

                Parallel.For(0, workerCount, _parallelOptions, Execute);
            }

            private void Execute(int i)
            {
                int start = i * _chunkSize;
                if (start >= _copyLength) return;

                int length = Math.Min(_chunkSize, _copyLength - start);

                Unsafe.CopyBlock((void*)(_destination + start), (void*)(_source + start), (uint)length);
            }
        }

        /// <summary>
        /// パラレルループクラス
        /// </summary>
        private CopyParallelClass _copyParallel
        {
            get
            {
                field ??= new CopyParallelClass();
                return field;
            }
        }

        /// <summary>
        /// パラレルコピー
        /// </summary>
        private unsafe void CopyParallel(byte* source, byte* destination, int copyLength)
        {
            // 2MB未満ならシングルスレッド
            if (copyLength < (1024 * 1024 * 2) || _parallelOptions.MaxDegreeOfParallelism <= 1)
            {
                Unsafe.CopyBlock((void*)destination, (void*)source, (uint)copyLength);
                return;
            }

            _copyParallel.CopyParallel(source, destination, copyLength);
        }

    }
}
