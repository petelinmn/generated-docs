---
title: "Упражнения: 05 · Таймауты и остановка"
lang: ru
track: rust-async
kind: module
doc: exercises
slug: 05-timeouts-and-shutdown
part: 2
tags: [rust, tokio, timeouts, graceful-shutdown, cancellation]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# Упражнения: 05 · Таймауты и остановка

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Запасной поставщик

**Задача:** спросите цену у основного поставщика; если за 200 мс ответа нет, спросите у запасного.

<details>
<summary>Решение</summary>


```rust
let price = match timeout(Duration::from_millis(200), ask("main")).await {
    Ok(price) => price,
    Err(_) => ask("backup").await,
};
```

У запасного тоже должен быть предел: оберните и второй вызов.


</details>

## 2. Очередь при остановке

**Задача:** после сигнала обработчик должен доделать заказы, уже лежащие в канале, но не принимать новые.

<details>
<summary>Подсказка</summary>


`Receiver::close` закрывает канал, но отдаёт накопленное.


</details>

<details>
<summary>Решение</summary>


```rust
loop {
    tokio::select! {
        _ = stop.cancelled() => {
            orders.close();
            while let Some(id) = orders.recv().await {
                handle(id).await;
            }
            break;
        }
        Some(id) = orders.recv() => handle(id).await,
    }
}
```


</details>

## 3. Повторы в пределах срока

**Задача:** повторяйте запрос, пока не истечёт общий срок в одну секунду.

<details>
<summary>Решение</summary>


```rust
let result = timeout(Duration::from_secs(1), async {
    loop {
        match ask("main").await {
            Ok(price) => break price,
            Err(_) => sleep(Duration::from_millis(100)).await,
        }
    }
})
.await;
```

Предел стоит вокруг всего цикла, поэтому число попыток считать не нужно.


</details>
