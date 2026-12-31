---
title: "Exercises: 09 · Testing asynchronous code"
lang: en
track: rust-async
kind: module
doc: exercises
slug: 09-testing-async
part: 2
tags: [rust, tokio, testing, test-clock, mocking]
versions: "Rust 1.101, Tokio 1.55, tokio-test 0.4"
status: draft
updated: 2026-12-31
---

# Exercises: 09 · Testing asynchronous code

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Stopping by a token

**Task:** check that the worker of [module 05](../05-timeouts-and-shutdown/overview.en.md) stops after `cancel`.

<details>
<summary>Solution</summary>


```rust
#[tokio::test(start_paused = true)]
async fn stops_on_cancel() {
    let stop = CancellationToken::new();
    let task = tokio::spawn(worker("kitchen", 100, stop.clone()));
    stop.cancel();
    timeout(Duration::from_secs(5), task).await.expect("did not stop").unwrap();
}
```

`timeout` turns a hang into a clear test failure.


</details>

## 2. Success on the second attempt

**Task:** check that `with_retry` returns the price if the second attempt succeeds, and waits exactly a second.

<details>
<summary>Hint</summary>


The closure can count calls.


</details>

<details>
<summary>Solution</summary>


```rust
#[tokio::test(start_paused = true)]
async fn succeeds_on_second_attempt() {
    let start = Instant::now();
    let mut calls = 0;
    let price = with_retry(async || {
        calls += 1;
        (calls == 2).then_some(450)
    })
    .await;
    assert_eq!(price, Some(450));
    assert_eq!(start.elapsed(), Duration::from_secs(1));
}
```


</details>

## 3. An unreliable test

**Task:** a test starts a server with `spawn`, sleeps for 50 ms and connects to port 8080. Name two causes of random failures.

<details>
<summary>Solution</summary>


The port may be taken by another test, and the server may not have started listening. Reliable: `TcpListener::bind("127.0.0.1:0")` **before** `spawn`, with the address from `local_addr`. A listening socket already accepts connections, and no pause is needed.


</details>
