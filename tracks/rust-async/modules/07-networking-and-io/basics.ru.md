---
title: "07 · Сеть и ввод-вывод: базовая теория"
lang: ru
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

# 07 · Сеть и ввод-вывод: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 06](../06-streams/basics.ru.md), [`Read` и `Write`](../../../rust/modules/14-io-and-serde/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Кассы «Лавки чая» спрашивают цены у центрального сервера по сети. Клиентов десятки, и каждый большую часть времени молчит. Держать для каждого поток операционной системы расточительно; задача Tokio стоит сотни байт. К концу модуля читатель умеет:

- принимать соединения;
- читать и писать без блокировки;
- выделять отдельные сообщения из потока байтов.

## Модель: труба, а не почта

Почта доставляет письма по одному. TCP — это труба: на одном конце вливают байты, на другом они вытекают в том же порядке, но порциями произвольного размера. Два «письма» могут прийти вместе, а одно — двумя частями. Где кончается сообщение, договариваются сами: это **кадрирование** (framing). Простейший договор — перевод строки.

```mermaid
flowchart LR
  A["write: sencha\\n"] --> P((TCP: bytes))
  B["write: assam\\n"] --> P
  P --> R["read: sencha\\nass"]
  P --> Q["read: am\\n"]
  R --> L[BufReader: whole lines]
  Q --> L
```

## Подготовка

Проект из [модуля 02](../02-runtime-and-tasks/basics.ru.md) с `tokio` и `features = full`.

## Сервер цен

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

Разбор:

- `bind("127.0.0.1:0")` просит у системы свободный порт. Настоящий сервер указывает постоянный.
- `accept` ждёт следующее соединение.
- `into_split` делит сокет на читающую и пишущую половины, чтобы пользоваться ими независимо.
- `BufReader` копит байты и отдаёт целые строки: договор — `\n` в конце.
- `next_line` вернул `None`, когда клиент закрыл соединение. Это обычное завершение, а не ошибка.
- `write_all` пишет всё; простой `write` может записать только часть.

## Много клиентов

Чтобы один медленный клиент не задерживал остальных, `accept` крутится в цикле, а каждое соединение уходит в свою [задачу](../02-runtime-and-tasks/basics.ru.md):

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

Каждый клиент ждал 100 мс, но все пятьдесят — одновременно. По очереди вышло бы пять секунд.

## Почему нельзя читать «одно сообщение»

`duplex` создаёт пару концов в памяти, которая ведёт себя как сокет:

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

Две записи пришли одним чтением, а третий заказ разорвался пополам. Код, который считает, что один `read` вернёт одно сообщение, работает на своём ноутбуке и ломается под нагрузкой.

## Когда использовать

| Критерий | Построчный протокол | Длина перед кадром | HTTP |
|---|---|---|---|
| отладка | `telnet`, глазами | нужны инструменты | `curl` |
| двоичные данные | нет | да | да |
| готовые клиенты | нет | нет | везде |

Свой протокол пишут редко: ради скорости или совместимости. Синхронный вариант на потоках рассмотрен [в треке Rust](../../../rust/modules/14-io-and-serde/overview.ru.md), сами соединения — в треке [«Сети»](../../../networks/overview.ru.md).

## Попробуйте сами

<details>
<summary>Уберите `\n` из запроса клиента. Что произойдёт?</summary>


Программа зависнет: сервер ждёт конца строки, а клиент — ответа.


</details>

<details>
<summary>Перенесите обработку соединения из `spawn` прямо в цикл `accept` во втором примере. Сколько займёт работа?</summary>


Около пяти секунд: следующий клиент ждёт, пока обслужат предыдущего.


</details>

## Ошибки новичка

- ❌ Один `read` = одно сообщение → ✅ кадрирование.
- ❌ `write` вместо `write_all` → ✅ `write_all`.
- ❌ Соединение без предела ожидания → ✅ [`timeout`](../05-timeouts-and-shutdown/basics.ru.md) вокруг чтения.

## Итоги

- TCP — поток байтов без границ.
- Соединение обслуживает отдельная задача.
- `0` байтов или `None` означают конец.
- Границы сообщений задаёт протокол.

**Дальше:** как описать общий интерфейс для асинхронного кода: [модуль 08](../08-async-traits-and-closures/overview.ru.md).

## Связанные материалы

- [Потоки значений](../06-streams/overview.ru.md)
- [Таймауты и остановка](../05-timeouts-and-shutdown/overview.ru.md)
- [Ввод-вывод и serde (Rust)](../../../rust/modules/14-io-and-serde/overview.ru.md)
- [Сети](../../../networks/overview.ru.md)

## Источники

- [Tokio: I/O](https://tokio.rs/tokio/tutorial/io)
- [TcpListener](https://docs.rs/tokio/1/tokio/net/struct.TcpListener.html)
