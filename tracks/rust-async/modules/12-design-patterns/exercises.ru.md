---
title: "Упражнения: 12 · Проектирование асинхронных программ"
lang: ru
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

# Упражнения: 12 · Проектирование асинхронных программ

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Новый метод актора

**Задача:** добавьте в `StockHandle` метод `left()`, возвращающий остаток.

<details>
<summary>Решение</summary>


```rust
// Message: Left { reply: oneshot::Sender<u32> }
// run:     Message::Left { reply } => { let _ = reply.send(self.left); }

async fn left(&self) -> u32 {
    let (reply, answer) = oneshot::channel();
    self.outbox.send(Message::Left { reply }).await.expect("stock is running");
    answer.await.expect("stock is running")
}
```

К моменту получения ответа остаток мог измениться: решения принимают внутри актора, как `take`.


</details>

## 2. Отказ после ожидания

**Задача:** заказ готов подождать печь 200 мс, но не дольше.

<details>
<summary>Подсказка</summary>


Соедините семафор и `timeout`.


</details>

<details>
<summary>Решение</summary>


```rust
let permit = match timeout(Duration::from_millis(200), ovens.acquire()).await {
    Ok(Ok(permit)) => permit,
    _ => return Err(Busy),
};
```


</details>

## 3. Спроектируйте уведомления

**Задача:** после заказа нужно отправить письмо. Почтовый сервер бывает недоступен час. Почему `spawn(send_mail())` не подходит и что взамен?

<details>
<summary>Решение</summary>


Задача живёт в памяти: перезапуск сервиса потеряет письма, а при долгом сбое задачи накопятся без предела. Запись «отправить письмо» сохраняют в базу в одной транзакции с заказом, а одна фоновая задача под надзором читает её порциями и отмечает отправленные. Это шаблон outbox.


</details>
