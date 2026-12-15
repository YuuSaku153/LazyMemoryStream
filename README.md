# LazyMemoryStream

[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

## Overview

`LazyMemoryStream` is a high-performance .NET stream implementation that reserves virtual memory first and allocates physical memory lazily on access. This approach minimizes physical memory usage until data is actually written or read.

## Features

- **Virtual Memory Reservation**: Reserves large address space upfront without committing physical memory
- **Lazy Physical Allocation**: Physical memory is allocated only when data is written
- **On-Demand Commit**: Uses platform-specific APIs (VirtualAlloc on Windows, mmap on Linux) with proper commit/reserve semantics
- **Efficient Memory Management**: Pages physical memory in 64KB chunks
- **Full Stream Support**: Implements all standard Stream operations (Read, Write, Seek, etc.)
- **Async Support**: Includes async read/write methods
- **ReadOnlySequence Support**: Can create `ReadOnlySequence<byte>` for efficient zero-copy operations
- **Memory Trimming**: `TrimExcess()` method to release unused physical memory

## How It Works

1. **Virtual Memory Reservation**: On construction, the stream reserves the specified capacity using `VirtualAlloc` with `MEM_RESERVE` flag. This reserves address space without allocating physical RAM.

2. **Lazy Commit**: When data is written, the stream commits physical memory using `VirtualAlloc` with `MEM_COMMIT` flag. Memory is committed in page-aligned 64KB chunks.

3. **Physical Memory Release**: `TrimExcess()` can decommit unused physical memory using `VirtualAlloc` with `MEM_DECOMMIT` flag.

4. **Automatic Cleanup**: The stream implements `IDisposable` and a finalizer to release all reserved memory.

## Usage

### Basic Usage

```csharp
using YuuSaku.Buffers;

// Create a stream with 1GB capacity
using var stream = new LazyMemoryStream(1L * 1024 * 1024 * 1024);

// Write data - physical memory is allocated on demand
stream.Write(data);

// Read data
stream.Position = 0;
stream.Read(buffer);

// Trim unused physical memory
stream.TrimExcess(stream.Length);
```

### Creating ReadOnlySequence

```csharp
var sequence = stream.AsSequence();
// Use with System.IO.Pipelines for zero-copy processing
```

## API Reference

### Constructor

```csharp
public LazyMemoryStream(long capacity)
```

- **capacity**: Maximum capacity of the stream in bytes (must be positive)
- **Exceptions**: 
  - `ArgumentOutOfRangeException`: If capacity is zero or negative
  - `OutOfMemoryException`: If virtual memory allocation fails

### Properties

| Property | Description |
|----------|-------------|
| `VirtualCapacity` | Total reserved virtual memory capacity in bytes |
| `PhysicalMemoryUsage` | Current physical memory usage in bytes |
| `Length` | Current logical length of the stream |
| `Position` | Current position in the stream |
| `CanRead` | Always true |
| `CanWrite` | Always true |
| `CanSeek` | Always true |

### Methods

| Method | Description |
|--------|-------------|
| `Write(ReadOnlySpan<byte>)` | Write data to the stream |
| `Read(Span<byte>)` | Read data from the stream |
| `Seek(long, SeekOrigin)` | Change position in the stream |
| `SetLength(long)` | Set the logical length of the stream |
| `TrimExcess(long)` | Release physical memory beyond specified length |
| `AsSequence()` | Create a ReadOnlySequence representing stream content |
| `AsMemory(long, int)` | Create a Memory representing a range of bytes |
| `AsSpan(long, int)` | Create a Span representing a range of bytes |
| `Dispose()` | Release all reserved memory |

## Platform Support

This library supports **cross-platform operation**:

- **Windows**: Uses `VirtualAlloc`/`VirtualFree` APIs
- **Linux**: Uses `mmap`/`munmap`/`mprotect` POSIX APIs

The same code automatically uses the appropriate platform APIs at runtime.

## Performance Considerations

- **Memory Efficiency**: Only commits physical memory for data that is actually written
- **Large Allocations**: Can reserve very large address spaces (up to available virtual address space)
- **Page Alignment**: Memory is committed in 64KB pages for optimal performance
- **Zero-Copy**: `AsSequence()` enables zero-copy processing with System.IO.Pipelines

## License

MIT License

---

## 概要

`LazyMemoryStream` は、まず仮想メモリを予約し、アクセス時に遅延的に物理メモリを割り当てる高性能な .NET ストリーム実装です。このアプローチにより、実際にデータが書き込まれるまで物理メモリの使用量を最小限に抑えます。

## 機能

- **仮想メモリの予約**: 物理メモリを割り当てることなく、事前に大きなアドレス空間を予約
- **遅延物理割り当て**: データが書き込まれた時のみ物理メモリが割り当てられる
- **オンデマンドコミット**: プラットフォーム固有の API（Windows では VirtualAlloc、Linux では mmap）を適切なコミット/予約セマンティクスで使用
- **効率的なメモリ管理**: 64KB チャンクで物理メモリをページ単位で割り当て
- **完全なストリームサポート**: 標準のストリーム操作（Read、Write、Seek など）をすべて実装
- **非同期サポート**: 非同期読み書きメソッドを含む
- **ReadOnlySequence サポート**: 効率的なゼロコピー操作のための `ReadOnlySequence<byte>` を作成可能
- **メモリ削減**: 使用されていない物理メモリを解放する `TrimExcess()` メソッド

## 仕組み

1. **仮想メモリの予約**: 構築時に `MEM_RESERVE` フラグで `VirtualAlloc` を使用して指定した容量を予約します。これにより、物理 RAM を割り当てることなくアドレス空間を予約できます。

2. **遅延コミット**: データが書き込まれると、`MEM_COMMIT` フラグで `VirtualAlloc` を使用して物理メモリをコミットします。メモリはページアライメントされた 64KB チャンクでコミットされます。

3. **物理メモリの解放**: `TrimExcess()` を使用して、未使用の物理メモリを `MEM_DECOMMIT` フラグで解放できます。

4. **自動クリーンアップ**: ストリームは `IDisposable` とファイナライザを実装して、予約されたすべてのメモリを解放します。

## 使用方法

### 基本的な使用法

```csharp
using YuuSaku.Buffers;

// 1GB の容量でストリームを作成
using var stream = new LazyMemoryStream(1L * 1024 * 1024 * 1024);

// データを書き込む - 物理メモリは必要に応じて割り当てられる
stream.Write(data);

// データを読み込む
stream.Position = 0;
stream.Read(buffer);

// 使用されていない物理メモリを削減
stream.TrimExcess(stream.Length);
```

### ReadOnlySequence の作成

```csharp
var sequence = stream.AsSequence();
// System.IO.Pipelines でゼロコピー処理に使用
```

## API リファレンス

### コンストラクタ

```csharp
public LazyMemoryStream(long capacity)
```

- **capacity**: ストリーの最大容量（バイト単位、正の値であること）
- **例外**: 
  - `ArgumentOutOfRangeException`: 容量がゼロ以下の場合
  - `OutOfMemoryException`: 仮想メモリの割り当てに失敗した場合

### プロパティ

| プロパティ | 説明 |
|----------|-------------|
| `VirtualCapacity` | 予約された総仮想メモリ容量（バイト単位） |
| `PhysicalMemoryUsage` | 現在の物理メモリ使用量（バイト単位） |
| `Length` | ストリームの現在の論理長 |
| `Position` | ストリーム内の現在の位置 |
| `CanRead` | 常に true |
| `CanWrite` | 常に true |
| `CanSeek` | 常に true |

### メソッド

| メソッド | 説明 |
|--------|-------------|
| `Write(ReadOnlySpan<byte>)` | ストリームにデータを書き込む |
| `Read(Span<byte>)` | ストリームからデータを読み込む |
| `Seek(long, SeekOrigin)` | ストリーム内の位置を変更する |
| `SetLength(long)` | ストリームの論理長を設定する |
| `TrimExcess(long)` | 指定した長さを超えた物理メモリを解放する |
| `AsSequence()` | ストリームコンテンツを表す ReadOnlySequence を作成する |
| `AsMemory(long, int)` | 指定した範囲のバイトを表す Memory を作成する |
| `AsSpan(long, int)` | 指定した範囲のバイトを表す Span を作成する |
| `Dispose()` | 予約されたすべてのメモリを解放する |

## プラットフォームサポート

このライブラリは**クロスプラットフォームに対応**しています：

- **Windows**: `VirtualAlloc`/`VirtualFree` API を使用
- **Linux**: `mmap`/`munmap`/`mprotect` POSIX API を使用

同じコードが実行時に自動的に適切なプラットフォーム API を使用します。

## パフォーマンスに関する考慮事項

- **メモリ効率**: 実際に書き込まれたデータに対してのみ物理メモリをコミット
- **大規模割り当て**: 利用可能な仮想アドレス空間まで非常に大きなアドレス空間を予約可能
- **ページアライメント**: 最適化されたパフォーマンスのために 64KB ページ単位でメモリをコミット
- **ゼロコピー**: `AsSequence()` により System.IO.Pipelines とのゼロコピー処理が可能

## ライセンス

MIT ライセンス
