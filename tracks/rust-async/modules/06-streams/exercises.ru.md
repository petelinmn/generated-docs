---
title: "Упражнения: 06 · Потоки значений"
lang: ru
track: rust-async
kind: module
doc: exercises
slug: 06-streams
part: 2
tags: [rust, tokio, streams, concurrency-limits, backpressure]
versions: "Rust 1.101, Tokio 1.55, futures 0.3"
status: draft
updated: 2026-12-31
---

# Упражнения: 06 · Потоки значений

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Пять самых дорогих заказов

**Задача:** поток отдаёт пары «номер, сумма». Соберите пять заказов дороже 1000, не читая лишнего.

<details>
<summary>Решение</summary>


```rust
let big: Vec<(u32, u32)> = orders()
    .filter(|(_, sum)| futures::future::ready(*sum > 1000))
    .take(5)
    .collect()
    .await;
```

`take` после `filter` останавливает чтение, как только набралось пять.


</details>

## 2. Проверка адресов с пределом

**Задача:** проверьте 100 адресов, одновременно не больше восьми, каждый не дольше двух секунд; верните недоступные.

<details>
<summary>Подсказка</summary>


Предел времени ставьте внутрь будущего.


</details>

<details>
<summary>Решение</summary>


```rust
let down: Vec<String> = stream::iter(urls)
    .map(|url| async move {
        let ok = matches!(timeout(Duration::from_secs(2), ping(&url)).await, Ok(Ok(())));
        (!ok).then_some(url)
    })
    .buffer_unordered(8)
    .filter_map(futures::future::ready)
    .collect()
    .await;
```


</details>

## 3. Остановка потока по сигналу

**Задача:** обрабатывайте поток, пока не отменён [токен](../05-timeouts-and-shutdown/overview.ru.md).

<details>
<summary>Решение</summary>


```rust
let mut orders = Box::pin(orders().take_until(stop.cancelled_owned()));
while let Some(id) = orders.next().await {
    handle(id).await;
}
```

`take_until` заканчивает поток, когда будущее готово; начатый `handle` доработает.


</details>
