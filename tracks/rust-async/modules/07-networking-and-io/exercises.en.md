---
title: "Exercises: 07 · Networking and I/O"
lang: en
track: rust-async
kind: module
doc: exercises
slug: 07-networking-and-io
part: 2
tags: [rust, tokio, tcp, framing, async-io]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# Exercises: 07 · Networking and I/O

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A silent client

**Task:** close the connection if the client is silent for 30 seconds.

<details>
<summary>Solution</summary>


```rust
loop {
    match timeout(Duration::from_secs(30), lines.next_line()).await {
        Ok(Ok(Some(line))) => answer(&mut writer, &line).await?,
        Ok(Ok(None)) => break,
        Ok(Err(error)) => return Err(error),
        Err(_) => break, // silence
    }
}
```

`next_line` is cancellation safe, so an interrupted wait loses no bytes.


</details>

## 2. A proxy

**Task:** forward everything between a client and the price server.

<details>
<summary>Hint</summary>


`tokio::io::copy_bidirectional`.


</details>

<details>
<summary>Solution</summary>


```rust
let (mut client, _) = listener.accept().await?;
tokio::spawn(async move {
    let mut server = TcpStream::connect("127.0.0.1:7000").await?;
    copy_bidirectional(&mut client, &mut server).await
});
```


</details>

## 3. A broadcast

**Task:** the server sends every price change to all connected tills. Which tools to choose?

<details>
<summary>Solution</summary>


A `broadcast::channel` for the prices and a task per connection with `select!`: the `prices.recv()` branch writes to the socket, the `lines.next_line()` branch notices a disconnect. A till that fell behind gets `Lagged` and must request the prices anew.


</details>
