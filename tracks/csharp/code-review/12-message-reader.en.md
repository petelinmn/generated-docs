---
title: "12 · Reading messages from a stream"
lang: en
track: csharp
kind: code-review
doc: task
slug: 12-message-reader
part: 3
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 12 · Reading messages from a stream 🔴

🌐 [Русский](12-message-reader.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The PR adds reading of messages of a custom protocol from a network connection.

- A message is 4 bytes of length (big-endian), then a UTF-8 body.
- The body is no longer than 64 KiB. The other side is untrusted.
- A network stream may deliver data in any portions.
- The end of the stream between messages is a normal finish (`null`), inside a message it is an error.
- The caller may keep the result of `ReadAsync` for as long as it likes.
- Cancellation works while enumerating `ReadTextsAsync` too.
- The code is on a hot path, extra allocations are undesirable.

## Code

`MessageReader.cs`:

```csharp
using System.Buffers;
using System.Buffers.Binary;
using System.Text;

namespace Shop.Protocol;

public sealed class MessageReader(Stream stream)
{
    private const int MaxLength = 64 * 1024;

    public async Task<ReadOnlyMemory<byte>?> ReadAsync(CancellationToken ct = default)
    {
        var header = new byte[4];
        var read = await stream.ReadAsync(header, ct);

        if (read == 0)
        {
            return null;
        }

        var length = BinaryPrimitives.ReadInt32BigEndian(header);
        var buffer = ArrayPool<byte>.Shared.Rent(length);

        await stream.ReadAsync(buffer.AsMemory(0, length), ct);
        ArrayPool<byte>.Shared.Return(buffer);

        return buffer.AsMemory(0, length);
    }

    public async IAsyncEnumerable<string> ReadTextsAsync(CancellationToken ct = default)
    {
        while (await ReadAsync(ct) is { } message)
        {
            yield return Encoding.ASCII.GetString(message.Span);
        }
    }
}
```

## How to work through it

Write your comments as you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Open the walkthrough only after that.

## Walkthrough

<details><summary>How many problems are here</summary>

**6 problems:** 4 blockers and 2 important ones. There are also two places that look suspicious but are correct.

</details>

<details><summary>Problem 1</summary>

**Lines 14–19 · blocker · the header may arrive in parts**

`ReadAsync` returns **no more** than requested. If 3 bytes of 4 arrive, the rest of the header stays zero, the length is computed wrong, and all further parsing is off.

Fix: `ReadAtLeastAsync(header, 4, throwOnEndOfStream: false)`, handle 0 bytes and an incomplete header separately.

**PR comment:** "Blocker: `ReadAsync` may return fewer than 4 bytes. Use `ReadAtLeastAsync`."

</details>

<details><summary>Problem 2</summary>

**Lines 21–22 · blocker · the length is not validated**

The other side sends the number. A negative one gives an exception from `Rent`, and one near 2 GB makes us allocate a huge buffer: a denial of service in four bytes. The constant `MaxLength` is declared but not used.

Fix: check `0 <= length <= MaxLength` before allocating memory.

**PR comment:** "Blocker: `MaxLength` is not applied, a client can ask for 2 GB."

</details>

<details><summary>Problem 3</summary>

**Line 24 · blocker · the body is read with a single call**

The same error as with the header: part of the body is not read. Instead of it the buffer holds garbage from previous users of the pool, and the unread bytes will be taken for the next header.

Fix: `await stream.ReadExactlyAsync(body, ct)`.

**PR comment:** "Blocker: one `ReadAsync` does not guarantee the whole body. Use `ReadExactlyAsync`."

</details>

<details><summary>Problem 4</summary>

**Lines 25–27 · blocker · a buffer is returned to the pool and handed out**

After `Return` the array belongs to the pool: the next `Rent` gets it and overwrites it. The caller sees foreign data, and only under load or on the next message.

Fix: return your own array of the exact length. If savings are needed, hand out an `IMemoryOwner<byte>` (`MemoryPool<byte>`) so that the caller releases the buffer.

**PR comment:** "Blocker: use-after-return. A buffer returned to the pool must not be handed out."

</details>

<details><summary>Problem 5</summary>

**Line 30 · important · `[EnumeratorCancellation]` is missing**

A token passed through `WithCancellation` does not reach the method: the enumeration is not cancelled. The compiler warns about it (`CS8425`).

Fix: `[EnumeratorCancellation] CancellationToken ct = default`.

**PR comment:** "Without `[EnumeratorCancellation]` `WithCancellation` does nothing."

</details>

<details><summary>Problem 6</summary>

**Line 34 · important · ASCII instead of UTF-8**

Every character outside ASCII becomes `?`: the text is corrupted without any error.

Fix: `Encoding.UTF8.GetString`.

**PR comment:** "The protocol says the body is UTF-8, but we decode it as ASCII."

</details>

<details><summary>Traps: what is fine here</summary>

- **Line 13.** `new byte[4]` per message is a small allocation. It can be removed by reusing a field, but next to the body and the string it is not a problem.
- **Lines 16–19.** `null` for `read == 0` is right: it is the end of the stream on a message boundary.

</details>

<details><summary>Remarks that do not count</summary>

If `ReadAsync` throws, the rented buffer does not go back to the pool. It is not a leak (the GC collects it), but the pool drains. There is no time limit for a slow client. For heavily loaded protocol parsing there is `System.IO.Pipelines`.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/MessageReader.cs](code/Fixed/MessageReader.cs), [code/Tests/ReaderTests.cs](code/Tests/ReaderTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~ReaderTests"
```

</details>

<details><summary>Related materials</summary>

- [12a · Span and Memory](../modules/12a-span-and-memory/overview.en.md)
- [12b · Files and streams](../modules/12b-files-and-streams/overview.en.md)
- [19 · Performance](../modules/19-performance/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Stream.ReadExactlyAsync](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.readexactlyasync)
- [`ArrayPool<T>`](https://learn.microsoft.com/en-us/dotnet/api/system.buffers.arraypool-1)
- [EnumeratorCancellationAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.enumeratorcancellationattribute)

</details>
