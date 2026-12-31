---
title: "07 · Networking and I/O: basics"
lang: en
track: rust-async
kind: module
doc: basics
slug: 07-networking-and-io
part: 2
tags: [rust, tokio, tcp, framing, async-io]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# 07 · Networking and I/O: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 06](../06-streams/basics.en.md), [`Read` and `Write`](../../../rust/modules/14-io-and-serde/basics.en.md) · **Time:** ~1 h

## What this module is about

The "Tea Stall" tills ask a central server for prices over the network. There are dozens of clients, and each is silent most of the time. An operating system thread for each is wasteful; a Tokio task costs hundreds of bytes. By the end of the module the reader can:

- accept connections;
- read and write without blocking;
- pick separate messages out of a stream of bytes.

## Model: a pipe, not the post

The post delivers letters one by one. TCP is a pipe: bytes are poured in at one end and flow out at the other in the same order, but in portions of arbitrary size. Two "letters" may arrive together, and one in two parts. Where a message ends is agreed by the parties: this is **framing**. The simplest agreement is a line break.

```mermaid
flowchart LR
  A["write: sencha\\n"] --> P((TCP: bytes))
  B["write: assam\\n"] --> P
  P --> R["read: sencha\\nass"]
  P --> Q["read: am\\n"]
  R --> L[BufReader: whole lines]
  Q --> L
```

## Setup

The project of [module 02](../02-runtime-and-tasks/basics.en.md) with `tokio` and `features = full`.

## A price server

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

```text
sencha: 450
coffee: no coffee
client left
```

Walkthrough:

- `bind("127.0.0.1:0")` asks the system for a free port. A real server names a constant one.
- `accept` waits for the next connection.
- `into_split` divides the socket into a reading and a writing half to use them independently.
- `BufReader` collects bytes and gives whole lines: the agreement is a `\n` at the end.
- `next_line` returned `None` when the client closed the connection. That is a normal end, not an error.
- `write_all` writes everything; plain `write` may write only a part.

## Many clients

So that one slow client does not delay the others, `accept` runs in a loop and every connection goes to its own [task](../02-runtime-and-tasks/basics.en.md):

```rust
use std::time::{Duration, Instant};
use tokio::io::{AsyncReadExt, AsyncWriteExt};
use tokio::net::{TcpListener, TcpStream};
use tokio::task::JoinSet;

#[tokio::main]
async fn main() -> std::io::Result<()> {
    let listener = TcpListener::bind("127.0.0.1:0").await?;
    let addr = listener.local_addr()?;
    tokio::spawn(async move {
        loop {
            let (mut socket, _) = listener.accept().await.unwrap();
            tokio::spawn(async move {
                tokio::time::sleep(Duration::from_millis(100)).await; // slow kitchen
                let _ = socket.write_all(b"tea").await;
            });
        }
    });

    let start = Instant::now();
    let mut clients = JoinSet::new();
    for _ in 0..50 {
        clients.spawn(async move {
            let mut cup = String::new();
            TcpStream::connect(addr).await.unwrap().read_to_string(&mut cup).await.unwrap();
            cup
        });
    }
    let cups = clients.join_all().await;
    println!("{} cups, faster than 2 s: {}", cups.len(), start.elapsed().as_secs() < 2);
    Ok(())
}
```

```text
50 cups, faster than 2 s: true
```

Each client waited 100 ms, but all fifty at the same time. In turn it would take five seconds.

## Why "one message" cannot be read

`duplex` creates a pair of ends in memory that behaves like a socket:

```rust
use tokio::io::{AsyncReadExt, AsyncWriteExt, duplex};

#[tokio::main]
async fn main() -> std::io::Result<()> {
    let (mut client, mut server) = duplex(64); // an in-memory "socket"
    client.write_all(b"order:1;").await?;
    client.write_all(b"order:2;ord").await?;

    let mut buffer = [0; 64];
    let n = server.read(&mut buffer).await?;
    println!("read {n}: {}", String::from_utf8_lossy(&buffer[..n]));

    client.write_all(b"er:3;").await?;
    drop(client);
    let n = server.read(&mut buffer).await?;
    println!("read {n}: {}", String::from_utf8_lossy(&buffer[..n]));
    println!("read {}: end", server.read(&mut buffer).await?);
    Ok(())
}
```

```text
read 19: order:1;order:2;ord
read 5: er:3;
read 0: end
```

Two writes came in one read, and the third order was torn in half. Code that assumes one `read` returns one message works on its author's laptop and breaks under load.

## When to use

| Criterion | A line protocol | A length before the frame | HTTP |
|---|---|---|---|
| debugging | `telnet`, by eye | needs tools | `curl` |
| binary data | no | yes | yes |
| ready clients | no | no | everywhere |

Your own protocol is rarely written: for speed or compatibility. The synchronous variant on threads is covered [in the Rust track](../../../rust/modules/14-io-and-serde/overview.en.md), connections themselves in the [Networks](../../../networks/overview.en.md) track.

## Try it yourself

<details>
<summary>Remove `\n` from the client's request. What happens?</summary>


The program hangs: the server waits for the end of a line and the client for an answer.


</details>

<details>
<summary>In the second example move the connection handling out of `spawn` right into the `accept` loop. How long does it take?</summary>


About five seconds: the next client waits until the previous one is served.


</details>

## Beginner mistakes

- ❌ One `read` = one message → ✅ framing.
- ❌ `write` instead of `write_all` → ✅ `write_all`.
- ❌ A connection without a waiting limit → ✅ a [`timeout`](../05-timeouts-and-shutdown/basics.en.md) around the read.

## Summary

- TCP is a stream of bytes without boundaries.
- A separate task serves a connection.
- `0` bytes or `None` mean the end.
- The protocol sets message boundaries.

**Next:** how to describe a common interface for asynchronous code: [module 08](../08-async-traits-and-closures/overview.en.md).

## Related materials

- [Streams](../06-streams/overview.en.md)
- [Timeouts and shutdown](../05-timeouts-and-shutdown/overview.en.md)
- [I/O and serde (Rust)](../../../rust/modules/14-io-and-serde/overview.en.md)
- [Networks](../../../networks/overview.en.md)

## Sources

- [Tokio: I/O](https://tokio.rs/tokio/tutorial/io)
- [TcpListener](https://docs.rs/tokio/1/tokio/net/struct.TcpListener.html)
