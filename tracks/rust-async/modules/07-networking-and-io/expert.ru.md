---
title: "07 · Сеть и ввод-вывод: экспертная теория"
lang: ru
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

# 07 · Сеть и ввод-вывод: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Как это устроено

Сокет Tokio переведён в неблокирующий режим. Если данных нет, система отвечает «пока нечего», задача засыпает, а сокет регистрируется в **реакторе** (epoll, kqueue, IOCP). Когда система сообщает о готовности, реактор будит задачу. Поэтому тысячи молчащих соединений не занимают потоков.

## Файлы и буферы

Обычные файлы так не умеют: система всегда считает их готовыми, а чтение блокирует поток. `tokio::fs` прячет это в `spawn_blocking`, поэтому много мелких операций обходится дорого.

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

`BufWriter` копит данные. Без `flush` они пропадут при уничтожении: `Drop` синхронный и дописать их не может.

## Справочник

| Средство | Заметка |
|---|---|
| `read` | 0 — конец; безопасно для отмены |
| `read_exact(n)` | ошибка `UnexpectedEof`, если конец раньше |
| `read_to_end` | до закрытия; без предела опасно |
| `take(n)` | ограничивает чтение |
| `copy`, `copy_bidirectional` | прокси в одну строку |
| `set_nodelay(true)` | отключает алгоритм Нейгла: меньше задержка мелких сообщений |
| `UdpSocket` | `send_to`, `recv_from`: границы сохраняются, доставка — нет |

## Подвохи

- `accept` тоже возвращает ошибки (кончились дескрипторы). `?` в цикле остановит весь сервер: ошибку пишут в журнал и ждут перед повтором.
- `write_all` закончился — данные в буфере ядра, а не у собеседника. Подтверждение даёт только ответ протокола.
- Число соединений ограничивают `Semaphore`: иначе память растёт вместе с ними.
- Молчащий клиент может умереть без закрытия соединения. Помогает таймаут чтения и сообщения-пульсы.
- `lines()` не ограничивает длину строки. Против чужого клиента берут `LinesCodec::new_with_max_length`.

## Вопросы с собеседований

<details>
<summary>Почему один `read` не равен одному сообщению?</summary>


TCP не хранит границ записи.


</details>

<details>
<summary>Что означает `read`, вернувший 0?</summary>


Другая сторона закончила передачу.


</details>

<details>
<summary>Какие бывают способы кадрирования?</summary>


Разделитель, длина перед кадром, фиксированный размер.


</details>

<details>
<summary>Зачем предел длины кадра?</summary>


Иначе чужая сторона заставит выделить сколько угодно памяти.


</details>

<details>
<summary>Чем `into_split` отличается от `split`?</summary>


Половины владеют сокетом и живут в разных задачах.


</details>

<details>
<summary>Асинхронны ли файлы в Tokio?</summary>


Нет, работу выполняет пул блокирующих потоков.


</details>

<details>
<summary>Как писать в один сокет из многих задач?</summary>


Через канал к задаче, владеющей записью.


</details>

<details>
<summary>Зачем `set_nodelay`?</summary>


Не задерживать мелкие пакеты ради объединения.


</details>

<details>
<summary>Что делать с ошибкой `accept`?</summary>


Записать и продолжить, а не завершать сервер.


</details>

<details>
<summary>Почему нужен `flush` у `BufWriter`?</summary>


Иначе остаток буфера не будет записан.


</details>

## Чек-лист code review

- Границы сообщений заданы протоколом.
- Длина кадра и строки ограничена.
- Чтение имеет таймаут.
- Ошибка одного соединения не останавливает сервер.
- Число соединений ограничено.

## Связанные материалы

- [Потоки значений](../06-streams/overview.ru.md)
- [Таймауты и остановка](../05-timeouts-and-shutdown/overview.ru.md)
- [Ввод-вывод и serde (Rust)](../../../rust/modules/14-io-and-serde/overview.ru.md)
- [Сети](../../../networks/overview.ru.md)

## Источники

- [tokio::io](https://docs.rs/tokio/1/tokio/io/index.html)
- [tokio::fs](https://docs.rs/tokio/1/tokio/fs/index.html)
- [LinesCodec](https://docs.rs/tokio-util/0.7/tokio_util/codec/struct.LinesCodec.html)
