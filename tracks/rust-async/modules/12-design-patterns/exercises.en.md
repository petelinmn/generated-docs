---
title: "Exercises: 12 · Designing asynchronous programs"
lang: en
track: rust-async
kind: module
doc: exercises
slug: 12-design-patterns
part: 3
tags: [rust, tokio, actor-model, backpressure, architecture]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Exercises: 12 · Designing asynchronous programs

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A new actor method

**Task:** add to `StockHandle` a method `left()` returning the stock.

<details>
<summary>Solution</summary>


```rust
// Message: Left { reply: oneshot::Sender<u32> }
// run:     Message::Left { reply } => { let _ = reply.send(self.left); }

async fn left(&self) -> u32 {
    let (reply, answer) = oneshot::channel();
    self.outbox.send(Message::Left { reply }).await.expect("stock is running");
    answer.await.expect("stock is running")
}
```

By the time the answer arrives the stock may have changed: decisions are made inside the actor, as `take` does.


</details>

## 2. A refusal after waiting

**Task:** an order is ready to wait for an oven for 200 ms, but no longer.

<details>
<summary>Hint</summary>


Combine a semaphore and `timeout`.


</details>

<details>
<summary>Solution</summary>


```rust
let permit = match timeout(Duration::from_millis(200), ovens.acquire()).await {
    Ok(Ok(permit)) => permit,
    _ => return Err(Busy),
};
```


</details>

## 3. Design notifications

**Task:** an e-mail must be sent after an order. The mail server is sometimes down for an hour. Why does `spawn(send_mail())` not fit, and what instead?

<details>
<summary>Solution</summary>


The task lives in memory: a service restart loses the e-mails, and during a long failure tasks pile up without a limit. A record "send an e-mail" is saved to the database in one transaction with the order, and one supervised background task reads such records in batches and marks the sent ones. This is the outbox pattern.


</details>
