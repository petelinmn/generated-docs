---
title: "06 · WASI: advanced"
lang: en
track: rust-wasm
kind: module
doc: advanced
slug: 06-wasi
part: 2
tags: [rust, webassembly, wasi, wasmtime, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# 06 · WASI: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## What is available

A program that tries everything in turn:

`src/main.rs`:

```rust
use std::{env, fs, net::TcpStream, process::Command, thread, time::{Duration, Instant, SystemTime}};

fn main() {
    println!("files: {:?}", fs::write("data/new.txt", "x").map_err(|e| e.kind()));
    println!("variables: {}", env::vars().count());
    println!("clock: {}", SystemTime::now().elapsed().is_ok());
    let start = Instant::now();
    thread::sleep(Duration::from_millis(20));
    println!("sleep: {}", start.elapsed() >= Duration::from_millis(20));
    println!("network: {:?}", TcpStream::connect("127.0.0.1:1").map(|_| ()).map_err(|e| e.kind()));
    println!("processes: {:?}", Command::new("ls").spawn().map(|_| ()).map_err(|e| e.kind()));
    println!("threads: {:?}", thread::Builder::new().spawn(|| ()).map(|_| ()).map_err(|e| e.kind()));
}
```

```bash
cargo build -q --release --target wasm32-wasip2
cp target/wasm32-wasip2/release/probe.wasm .
wasmtime run --dir data probe.wasm
```

```text
files: Ok(())
variables: 0
clock: true
sleep: true
network: Err(PermissionDenied)
processes: Err(Unsupported)
threads: Err(Unsupported)
```

Clocks, sleep and random numbers are always there. The network is forbidden (`PermissionDenied`), and processes and threads do not exist at all (`Unsupported`). Allow the network:

```bash
wasmtime run --dir data -S inherit-network probe.wasm | grep -E "files|network"
```

```text
files: Ok(())
network: Err(ConnectionRefused)
```

Now the address itself refused: nobody listens on port 1.

## A server

`src/main.rs`:

```rust
use std::{io::{BufRead, BufReader, Write}, net::TcpListener};

fn main() -> std::io::Result<()> {
    let listener = TcpListener::bind("127.0.0.1:18080")?;
    println!("listening");
    let (stream, _) = listener.accept()?;
    let mut line = String::new();
    BufReader::new(&stream).read_line(&mut line)?;
    let price = if line.trim() == "sencha" { "450" } else { "unknown" };
    writeln!(&stream, "{price}")
}
```

```bash
cargo build -q --release --target wasm32-wasip2
cp target/wasm32-wasip2/release/price-server.wasm .
wasmtime run -S inherit-network price-server.wasm &
```

```text
listening
answer: 450
```

`std::net` works without changes. There is one thread, so connections are served in turn or through async: Tokio builds for WASI partly, check the functions you need.

## An HTTP handler

More often the server is written not by the program but by the runtime: it accepts connections and calls a handler for every request.

`Cargo.toml`:

```toml
[package]
name = "prices"
version = "0.1.0"
edition = "2024"

[dependencies]
wstd = "0.7"
```

`src/main.rs`:

```rust
use wstd::http::{Body, Error, Request, Response, StatusCode};

#[wstd::http_server]
async fn main(request: Request<Body>) -> Result<Response<Body>, Error> {
    let price = match request.uri().path() {
        "/sencha" => 450,
        "/oolong" => 900,
        _ => return Ok(Response::builder().status(StatusCode::NOT_FOUND).body("no such tea\n".to_owned().into())?),
    };
    Ok(Response::builder().header("content-type", "text/plain").body(format!("{price}\n").into())?)
}
```

```bash
cargo build -q --release --target wasm32-wasip2
cp target/wasm32-wasip2/release/prices.wasm .
```

```text
$ wasmtime serve -S cli --addr 127.0.0.1:18081 prices.wasm &
$ curl http://127.0.0.1:18081/sencha
450
$ curl -i http://127.0.0.1:18081/milk
HTTP/1.1 404 Not Found
transfer-encoding: chunked

no such tea
```

- The program does not open a port itself: its interface is `wasi:http`.
- Every request gets **a new instance** with clean memory. The data of one buyer do not reach another, but a cache in a `static` does not live either.
- The same file is run by Spin, wasmCloud and other runtimes with `wasi:http`.

`-S cli` is needed because `std` in Rust also asks for ordinary command line functions.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `-S inherit-network` for someone else's code | access to the internal network | no network or a middleman of your own |
| `thread::spawn` | a panic | one thread, async |
| a cache in a `static` of an HTTP handler | empty at every request | external storage |
| `--env` with a secret for someone else's code | the secret is given away | do not pass it |
| no time limit | an endless loop | `-W timeout=5s`, `-W fuel=…` |

## Related materials

- [The WebAssembly model](../01-wasm-model/overview.en.md)
- [The component model](../07-component-model/overview.en.md)
- [Embedding](../08-embedding/overview.en.md)
- [Docker](../../../docker/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [Wasmtime: serve](https://docs.wasmtime.dev/cli-options.html)
- [wstd](https://docs.rs/wstd/latest/wstd/)
- [wasi:http](https://github.com/WebAssembly/wasi-http)
