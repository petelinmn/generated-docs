---
title: "06 · WASI: продвинутая теория"
lang: ru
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

# 06 · WASI: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Что доступно

Программа, которая пробует всё подряд:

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

Часы, сон и случайные числа есть всегда. Сеть запрещена (`PermissionDenied`), а процессов и потоков нет совсем (`Unsupported`). Разрешим сеть:

```bash
wasmtime run --dir data -S inherit-network probe.wasm | grep -E "files|network"
```

```text
files: Ok(())
network: Err(ConnectionRefused)
```

Теперь отказал уже сам адрес: на порту 1 никто не слушает.

## Сервер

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

`std::net` работает без изменений. Поток один, поэтому соединения обслуживают по очереди или через async: Tokio собирается для WASI частично, проверяйте нужные функции.

## Обработчик HTTP

Чаще сервер пишет не программа, а среда: она принимает соединения и на каждый запрос зовёт обработчик.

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

- Программа сама не открывает порт: её интерфейс — `wasi:http`.
- Каждый запрос получает **новый экземпляр** с чистой памятью. Данные одного покупателя не попадут к другому, но и кэш в `static` не живёт.
- Тот же файл запускают Spin, wasmCloud и другие среды с `wasi:http`.

`-S cli` нужен потому, что `std` в Rust просит и обычные функции командной строки.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `-S inherit-network` для чужого кода | доступ к внутренней сети | без сети или свой посредник |
| `thread::spawn` | паника | один поток, async |
| кэш в `static` у HTTP-обработчика | пуст на каждый запрос | внешнее хранилище |
| `--env` с секретом для чужого кода | отдали секрет | не передавать |
| нет ограничения времени | вечный цикл | `-W timeout=5s`, `-W fuel=…` |

## Связанные материалы

- [Модель WebAssembly](../01-wasm-model/overview.ru.md)
- [Компонентная модель](../07-component-model/overview.ru.md)
- [Встраивание](../08-embedding/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [Wasmtime: serve](https://docs.wasmtime.dev/cli-options.html)
- [wstd](https://docs.rs/wstd/latest/wstd/)
- [wasi:http](https://github.com/WebAssembly/wasi-http)
