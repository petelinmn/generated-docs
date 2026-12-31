---
title: "Упражнения: 09 · Тестирование асинхронного кода"
lang: ru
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

# Упражнения: 09 · Тестирование асинхронного кода

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Остановка по токену

**Задача:** проверьте, что обработчик из [модуля 05](../05-timeouts-and-shutdown/overview.ru.md) останавливается после `cancel`.

<details>
<summary>Решение</summary>


```rust
#[tokio::test(start_paused = true)]
async fn stops_on_cancel() {
    let stop = CancellationToken::new();
    let task = tokio::spawn(worker("kitchen", 100, stop.clone()));
    stop.cancel();
    timeout(Duration::from_secs(5), task).await.expect("did not stop").unwrap();
}
```

`timeout` превращает зависание в понятную ошибку теста.


</details>

## 2. Успех со второй попытки

**Задача:** проверьте, что `with_retry` возвращает цену, если вторая попытка удалась, и ждёт ровно секунду.

<details>
<summary>Подсказка</summary>


Замыкание может считать вызовы.


</details>

<details>
<summary>Решение</summary>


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

## 3. Ненадёжный тест

**Задача:** тест запускает сервер через `spawn`, спит 50 мс и подключается к порту 8080. Назовите две причины случайных падений.

<details>
<summary>Решение</summary>


Порт может быть занят другим тестом, а сервер — не успеть начать слушать. Надёжно: `TcpListener::bind("127.0.0.1:0")` **до** `spawn`, адрес взять из `local_addr`. Слушающий сокет уже принимает подключения, и пауза не нужна.


</details>
