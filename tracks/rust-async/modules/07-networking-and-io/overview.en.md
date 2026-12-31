---
title: "07 · Networking and I/O"
lang: en
track: rust-async
kind: module
doc: overview
slug: 07-networking-and-io
part: 2
levels: [1, 2, 3, 4]
tags: [rust, tokio, tcp, framing, async-io]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# 07 · Networking and I/O

🌐 [Русский](overview.ru.md) · **English**

> TCP carries a stream of bytes without message boundaries. Tokio gives asynchronous `read` and `write`, and framing restores the boundaries.

## In short

The module builds a TCP server, shows why messages stick together and covers `Framed`.

## Key ideas

- Every connection gets its own task.
- `read` returns as much as there is, `0` means the end.
- One write does not equal one read.
- A frame is bounded by a separator or a length.
- A frame length from the other side must be limited.

## Minimal example

```rust
use tokio::io::{AsyncBufReadExt, AsyncWriteExt, BufReader};
use tokio::net::{TcpListener, TcpStream};

async fn serve(socket: TcpStream) -> std::io::Result<()> {
    let (reader, mut writer) = socket.into_split();
    let mut lines = BufReader::new(reader).lines();
    while let Some(line) = lines.next_line().await? {
        let answer = match line.as_str() {
            "sencha" => "450\n".to_string(),
            other => format!("no {other}\n"),
        };
        writer.write_all(answer.as_bytes()).await?;
    }
    println!("client left");
    Ok(())
}

#[tokio::main]
async fn main() -> std::io::Result<()> {
    let listener = TcpListener::bind("127.0.0.1:0").await?;
    let addr = listener.local_addr()?;
    let server = tokio::spawn(async move {
        let (socket, _) = listener.accept().await?;
        serve(socket).await
    });

    let mut socket = TcpStream::connect(addr).await?;
    let (reader, mut writer) = socket.split();
    let mut lines = BufReader::new(reader).lines();
    for tea in ["sencha", "coffee"] {
        writer.write_all(format!("{tea}\n").as_bytes()).await?;
        println!("{tea}: {}", lines.next_line().await?.unwrap());
    }
    drop(socket);
    server.await.unwrap()
}
```

## When to use it and when not

| Task | Tool |
|---|---|
| your own protocol, a database, a broker | TCP and `Framed` |
| an API for other services | HTTP: [axum](../../../rust-web/overview.en.md) |
| a lost packet is acceptable | UDP |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a TCP server, reading and writing, a line protocol |
| [2. Advanced](advanced.en.md) | framing, `Framed`, splitting a socket |
| [3. Expert](expert.en.md) | files, UDP, buffers, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-async 07-networking-and-io level 5` |
| 6. Tests | not created yet — `/learn rust-async 07-networking-and-io level 6` |

## Related materials

- [Streams](../06-streams/overview.en.md)
- [Timeouts and shutdown](../05-timeouts-and-shutdown/overview.en.md)
- [I/O and serde (Rust)](../../../rust/modules/14-io-and-serde/overview.en.md)
- [Networks](../../../networks/overview.en.md)
