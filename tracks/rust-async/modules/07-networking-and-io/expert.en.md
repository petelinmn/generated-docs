---
title: "07 · Networking and I/O: expert"
lang: en
track: rust-async
kind: module
doc: expert
slug: 07-networking-and-io
part: 2
tags: [rust, tokio, tcp, framing, async-io]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# 07 · Networking and I/O: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## How it works

A Tokio socket is switched to non-blocking mode. If there is no data, the system answers "nothing yet", the task goes to sleep, and the socket is registered in the **reactor** (epoll, kqueue, IOCP). When the system reports readiness, the reactor wakes the task. So thousands of silent connections occupy no threads.

## Files and buffers

Ordinary files cannot do that: the system always considers them ready, and reading blocks the thread. `tokio::fs` hides this in `spawn_blocking`, so many small operations are expensive.

```rust
use tokio::fs;
use tokio::io::{AsyncWriteExt, BufWriter};

#[tokio::main]
async fn main() -> std::io::Result<()> {
    let path = std::env::temp_dir().join("teas.txt");
    let mut file = BufWriter::new(fs::File::create(&path).await?);
    file.write_all(b"sencha\nassam\n").await?;
    println!("before flush: {} bytes", fs::metadata(&path).await?.len());
    file.flush().await?;
    println!("after flush: {} bytes", fs::metadata(&path).await?.len());
    fs::remove_file(&path).await
}
```

```text
before flush: 0 bytes
after flush: 13 bytes
```

`BufWriter` collects data. Without `flush` it is lost on dropping: `Drop` is synchronous and cannot write the rest.

## Reference

| Tool | Note |
|---|---|
| `read` | 0 is the end; cancellation safe |
| `read_exact(n)` | an `UnexpectedEof` error if the end comes earlier |
| `read_to_end` | until closing; dangerous without a limit |
| `take(n)` | limits reading |
| `copy`, `copy_bidirectional` | a proxy in one line |
| `set_nodelay(true)` | turns off Nagle's algorithm: less delay for small messages |
| `UdpSocket` | `send_to`, `recv_from`: boundaries are kept, delivery is not guaranteed |

## Gotchas

- `accept` returns errors too (out of descriptors). A `?` in the loop stops the whole server: the error is logged and followed by a pause before retrying.
- When `write_all` has finished, the data is in the kernel buffer, not at the other side. Only a protocol answer confirms delivery.
- The number of connections is limited with a `Semaphore`: otherwise memory grows with them.
- A silent client may die without closing the connection. A read timeout and heartbeat messages help.
- `lines()` does not limit the line length. Against a foreign client use `LinesCodec::new_with_max_length`.

## Interview questions

<details>
<summary>Why does one `read` not equal one message?</summary>


TCP does not keep write boundaries.


</details>

<details>
<summary>What does a `read` returning 0 mean?</summary>


The other side has finished sending.


</details>

<details>
<summary>What ways of framing are there?</summary>


A separator, a length before the frame, a fixed size.


</details>

<details>
<summary>Why limit the frame length?</summary>


Otherwise the other side makes you allocate any amount of memory.


</details>

<details>
<summary>How does `into_split` differ from `split`?</summary>


The halves own the socket and live in different tasks.


</details>

<details>
<summary>Are files asynchronous in Tokio?</summary>


No, the work is done by a pool of blocking threads.


</details>

<details>
<summary>How to write to one socket from many tasks?</summary>


Through a channel to the task that owns the writing.


</details>

<details>
<summary>What is `set_nodelay` for?</summary>


Not to delay small packets for the sake of merging.


</details>

<details>
<summary>What to do with an `accept` error?</summary>


Log it and go on instead of ending the server.


</details>

<details>
<summary>Why does `BufWriter` need `flush`?</summary>


Otherwise the rest of the buffer is not written.


</details>

## Code review checklist

- Message boundaries are set by the protocol.
- The length of a frame and a line is limited.
- Reading has a timeout.
- An error of one connection does not stop the server.
- The number of connections is limited.

## Related materials

- [Streams](../06-streams/overview.en.md)
- [Timeouts and shutdown](../05-timeouts-and-shutdown/overview.en.md)
- [I/O and serde (Rust)](../../../rust/modules/14-io-and-serde/overview.en.md)
- [Networks](../../../networks/overview.en.md)

## Sources

- [tokio::io](https://docs.rs/tokio/1/tokio/io/index.html)
- [tokio::fs](https://docs.rs/tokio/1/tokio/fs/index.html)
- [LinesCodec](https://docs.rs/tokio-util/0.7/tokio_util/codec/struct.LinesCodec.html)
