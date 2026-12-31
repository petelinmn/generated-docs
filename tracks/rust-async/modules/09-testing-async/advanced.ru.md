---
title: "09 · Тестирование асинхронного кода: продвинутая теория"
lang: ru
track: rust-async
kind: module
doc: advanced
slug: 09-testing-async
part: 2
tags: [rust, tokio, testing, test-clock, mocking]
versions: "Rust 1.101, Tokio 1.55, tokio-test 0.4"
status: draft
updated: 2026-12-31
---

# 09 · Тестирование асинхронного кода: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Поддельная зависимость

Тест не должен списывать деньги. Функция принимает [трейт](../08-async-traits-and-closures/basics.ru.md), и вместо банка подставляют структуру:

```rust
use std::sync::Mutex;

trait Bank {
    async fn charge(&self, amount: u32) -> Result<u64, String>;
}

async fn pay(bank: &impl Bank, amount: u32) -> String {
    match bank.charge(amount).await {
        Ok(id) => format!("paid, receipt {id}"),
        Err(reason) => format!("not paid: {reason}"),
    }
}

fn main() {}

#[cfg(test)]
mod tests {
    use super::*;

    struct FakeBank {
        answer: Result<u64, String>,
        charged: Mutex<Vec<u32>>,
    }

    impl Bank for FakeBank {
        async fn charge(&self, amount: u32) -> Result<u64, String> {
            self.charged.lock().unwrap().push(amount);
            self.answer.clone()
        }
    }

    #[tokio::test]
    async fn reports_a_refusal() {
        let bank = FakeBank { answer: Err("no money".into()), charged: Mutex::default() };
        assert_eq!(pay(&bank, 450).await, "not paid: no money");
        assert_eq!(*bank.charged.lock().unwrap(), [450]);
    }
}
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

Подделка записывает вызовы, поэтому проверяется и ответ, и то, **что** попросили у банка. Ручная структура из десяти строк обычно понятнее, чем крейт `mockall`; он полезен для больших трейтов.

## Протокол без сети

```rust
use tokio::io::{AsyncBufReadExt, AsyncRead, AsyncWrite, AsyncWriteExt, BufReader};

// Generic over the socket, so a test needs no network.
async fn serve(socket: impl AsyncRead + AsyncWrite + Unpin) -> std::io::Result<()> {
    let mut socket = BufReader::new(socket);
    let mut line = String::new();
    while socket.read_line(&mut line).await? > 0 {
        let answer = if line.trim() == "sencha" { "450\n" } else { "none\n" };
        socket.write_all(answer.as_bytes()).await?;
        line.clear();
    }
    Ok(())
}

fn main() {}

#[cfg(test)]
mod tests {
    use super::*;

    #[tokio::test]
    async fn answers_even_if_a_line_is_split() {
        let socket = tokio_test::io::Builder::new()
            .read(b"sen")
            .read(b"cha\n")
            .write(b"450\n")
            .read(b"coffee\n")
            .write(b"none\n")
            .build();
        serve(socket).await.unwrap();
    }
}
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

`tokio_test::io::Builder` описывает разговор по шагам: что прочтёт сервер и что обязан записать. Лишняя или другая запись уронит тест. Здесь строка нарочно разорвана: так воспроизводится редкий случай, который в сети не поймать. HTTP-сервис вместо этого подменяют крейтом `wiremock`.

## Проверка отмены

Чтобы убедиться, что функция [безопасна для отмены](../04-select-and-cancellation/advanced.ru.md), её будущее опрашивают один раз и бросают, затем проверяют, что данные на месте:

```rust
let mut read = tokio_test::task::spawn(read_pair(&mut rx));
assert_pending!(read.poll()); // took one item and waits
drop(read);
assert_eq!(rx.try_recv(), Ok(1)); // fails: the item is gone
```

## Связанные материалы

- [Async в трейтах и замыканиях](../08-async-traits-and-closures/overview.ru.md)
- [select! и отмена](../04-select-and-cancellation/overview.ru.md)
- [Тестирование (Rust)](../../../rust/modules/07-testing/overview.ru.md)

## Источники

- [tokio_test::io](https://docs.rs/tokio-test/0.4/tokio_test/io/index.html)
- [wiremock](https://docs.rs/wiremock/0.6/wiremock/)
- [mockall](https://docs.rs/mockall/latest/mockall/)
