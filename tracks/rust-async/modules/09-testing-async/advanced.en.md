---
title: "09 · Testing asynchronous code: advanced"
lang: en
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

# 09 · Testing asynchronous code: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## A fake dependency

A test must not take money. The function accepts a [trait](../08-async-traits-and-closures/basics.en.md), and a struct is substituted for the bank:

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

The fake records the calls, so both the answer and **what** was asked of the bank are checked. A manual struct of ten lines is usually clearer than the `mockall` crate, which is useful for big traits.

## A protocol without a network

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

`tokio_test::io::Builder` describes the conversation step by step: what the server reads and what it must write. An extra or different write fails the test. Here a line is torn on purpose: this reproduces a rare case that cannot be caught on a network. An HTTP service is replaced with the `wiremock` crate instead.

## Checking cancellation

To make sure a function is [cancellation safe](../04-select-and-cancellation/advanced.en.md), its future is polled once and dropped, and then the data is checked to be in place:

```rust
let mut read = tokio_test::task::spawn(read_pair(&mut rx));
assert_pending!(read.poll()); // took one item and waits
drop(read);
assert_eq!(rx.try_recv(), Ok(1)); // fails: the item is gone
```

## Related materials

- [Async in traits and closures](../08-async-traits-and-closures/overview.en.md)
- [select! and cancellation](../04-select-and-cancellation/overview.en.md)
- [Testing (Rust)](../../../rust/modules/07-testing/overview.en.md)

## Sources

- [tokio_test::io](https://docs.rs/tokio-test/0.4/tokio_test/io/index.html)
- [wiremock](https://docs.rs/wiremock/0.6/wiremock/)
- [mockall](https://docs.rs/mockall/latest/mockall/)
