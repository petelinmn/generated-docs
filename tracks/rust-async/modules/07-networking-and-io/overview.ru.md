---
title: "07 · Сеть и ввод-вывод"
lang: ru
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

# 07 · Сеть и ввод-вывод

🌐 **Русский** · [English](overview.en.md)

> TCP передаёт поток байтов без границ сообщений. Tokio даёт асинхронные `read` и `write`, а границы восстанавливает кадрирование.

## Коротко

Модуль строит TCP-сервер, показывает, почему сообщения слипаются, и разбирает `Framed`.

## Ключевые идеи

- На каждое соединение — своя задача.
- `read` возвращает сколько есть, `0` означает конец.
- Одна запись не равна одному чтению.
- Кадр ограничивают разделителем или длиной.
- Длину кадра от чужой стороны обязательно ограничивают.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| свой протокол, база, брокер | TCP и `Framed` |
| API для других сервисов | HTTP: [axum](../../../rust-web/overview.ru.md) |
| потеря пакета допустима | UDP |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | TCP-сервер, чтение и запись, построчный протокол |
| [2. Продвинутая теория](advanced.ru.md) | кадрирование, `Framed`, разделение сокета |
| [3. Экспертная теория](expert.ru.md) | файлы, UDP, буферы, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-async 07-networking-and-io level 5` |
| 6. Тесты | пока не создан — `/learn rust-async 07-networking-and-io level 6` |

## Связанные материалы

- [Потоки значений](../06-streams/overview.ru.md)
- [Таймауты и остановка](../05-timeouts-and-shutdown/overview.ru.md)
- [Ввод-вывод и serde (Rust)](../../../rust/modules/14-io-and-serde/overview.ru.md)
- [Сети](../../../networks/overview.ru.md)
