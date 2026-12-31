---
title: "07 · Сеть и ввод-вывод: продвинутая теория"
lang: ru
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

# 07 · Сеть и ввод-вывод: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Кадры с длиной

`Framed` из `tokio-util` (функция `codec`) превращает сокет в [поток](../06-streams/basics.ru.md) готовых сообщений. `LengthDelimitedCodec` пишет перед каждым четыре байта длины:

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

Разбор:

- Перевод строки внутри сообщения больше не мешает.
- `Framed` — одновременно `Stream` (чтение) и `Sink` (запись, метод `send`).
- Четыре байта `ff` означали бы кадр в 4 ГиБ. Предел отверг его сразу. Без предела чужая сторона заставила бы сервер выделять память; по умолчанию он равен 8 МиБ.

## Свой декодер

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

`decode` вызывают, когда пришли новые байты. Он вынимает из буфера один кадр или возвращает `None`: «ещё мало». Разорванный `ord`+`er:3` собран буфером без участия нашего кода. Готовые варианты: `LinesCodec`, `AnyDelimiterCodec`.

## Разделение сокета

| Способ | Половины | Когда |
|---|---|---|
| `split()` | заимствуют сокет | обе в одной задаче |
| `into_split()` | владеют, без блокировок | в разных задачах, только `TcpStream` |
| `tokio::io::split` | владеют, внутри мьютекс | любой поток, например TLS |

Писать в сокет из нескольких задач напрямую нельзя: куски перемешаются. Записью занимается одна задача, остальные шлют ей сообщения через [`mpsc`](../03-channels-and-sync/basics.ru.md).

## Связанные материалы

- [Потоки значений](../06-streams/overview.ru.md)
- [Таймауты и остановка](../05-timeouts-and-shutdown/overview.ru.md)
- [Ввод-вывод и serde (Rust)](../../../rust/modules/14-io-and-serde/overview.ru.md)
- [Сети](../../../networks/overview.ru.md)

## Источники

- [Tokio: framing](https://tokio.rs/tokio/tutorial/framing)
- [tokio_util::codec](https://docs.rs/tokio-util/0.7/tokio_util/codec/index.html)
- [LengthDelimitedCodec](https://docs.rs/tokio-util/0.7/tokio_util/codec/length_delimited/index.html)
