---
title: "07 · Networking and I/O: advanced"
lang: en
track: rust-async
kind: module
doc: advanced
slug: 07-networking-and-io
part: 2
tags: [rust, tokio, tcp, framing, async-io]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# 07 · Networking and I/O: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Frames with a length

`Framed` from `tokio-util` (the `codec` feature) turns a socket into a [stream](../06-streams/basics.en.md) of ready messages. `LengthDelimitedCodec` writes four bytes of length before each:

```rust
use futures::{SinkExt, StreamExt};
use tokio::io::{AsyncWriteExt, duplex};
use tokio_util::bytes::Bytes;
use tokio_util::codec::{Framed, LengthDelimitedCodec};

#[tokio::main]
async fn main() -> std::io::Result<()> {
    let (client, server) = duplex(1024);
    let mut client = Framed::new(client, LengthDelimitedCodec::new());
    client.send(Bytes::from("order 1")).await?;
    client.send(Bytes::from("order\nwith a line break")).await?;

    let codec = LengthDelimitedCodec::builder().max_frame_length(100).new_codec();
    let mut server = Framed::new(server, codec);
    for _ in 0..2 {
        println!("{:?}", server.next().await.unwrap()?);
    }

    client.get_mut().write_all(&[0xff, 0xff, 0xff, 0xff]).await?; // a "4 GiB" frame
    println!("{}", server.next().await.unwrap().unwrap_err());
    Ok(())
}
```

```text
b"order 1"
b"order\nwith a line break"
frame size too big
```

Walkthrough:

- A line break inside a message no longer gets in the way.
- `Framed` is both a `Stream` (reading) and a `Sink` (writing, the `send` method).
- Four `ff` bytes would mean a frame of 4 GiB. The limit rejected it at once. Without a limit the other side would make the server allocate memory; the default is 8 MiB.

## Your own decoder

```rust
use futures::StreamExt;
use tokio::io::{AsyncWriteExt, duplex};
use tokio_util::bytes::{Buf, BytesMut};
use tokio_util::codec::{Decoder, FramedRead};

struct Orders;

impl Decoder for Orders {
    type Item = String;
    type Error = std::io::Error;

    fn decode(&mut self, buffer: &mut BytesMut) -> std::io::Result<Option<String>> {
        let Some(end) = buffer.iter().position(|byte| *byte == b';') else {
            return Ok(None); // not enough bytes yet
        };
        let frame = buffer.split_to(end);
        buffer.advance(1); // the separator
        Ok(Some(String::from_utf8_lossy(&frame).into_owned()))
    }
}

#[tokio::main]
async fn main() -> std::io::Result<()> {
    let (mut client, server) = duplex(64);
    client.write_all(b"order:1;order:2;ord").await?;
    client.write_all(b"er:3;").await?;
    drop(client);

    let mut orders = FramedRead::new(server, Orders);
    while let Some(order) = orders.next().await {
        println!("{}", order?);
    }
    Ok(())
}
```

```text
order:1
order:2
order:3
```

`decode` is called when new bytes arrive. It takes one frame out of the buffer or returns `None`: "not enough yet". The torn `ord`+`er:3` was assembled by the buffer without our code. Ready variants are `LinesCodec` and `AnyDelimiterCodec`.

## Splitting a socket

| Way | Halves | When |
|---|---|---|
| `split()` | borrow the socket | both in one task |
| `into_split()` | own it, without locks | in different tasks, `TcpStream` only |
| `tokio::io::split` | own it, a mutex inside | any stream, for example TLS |

Several tasks must not write to a socket directly: the pieces get mixed. One task does the writing, and the others send it messages through [`mpsc`](../03-channels-and-sync/basics.en.md).

## Related materials

- [Streams](../06-streams/overview.en.md)
- [Timeouts and shutdown](../05-timeouts-and-shutdown/overview.en.md)
- [I/O and serde (Rust)](../../../rust/modules/14-io-and-serde/overview.en.md)
- [Networks](../../../networks/overview.en.md)

## Sources

- [Tokio: framing](https://tokio.rs/tokio/tutorial/framing)
- [tokio_util::codec](https://docs.rs/tokio-util/0.7/tokio_util/codec/index.html)
- [LengthDelimitedCodec](https://docs.rs/tokio-util/0.7/tokio_util/codec/length_delimited/index.html)
