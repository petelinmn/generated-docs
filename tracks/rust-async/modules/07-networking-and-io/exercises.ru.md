---
title: "Упражнения: 07 · Сеть и ввод-вывод"
lang: ru
track: rust-async
kind: module
doc: exercises
slug: 07-networking-and-io
part: 2
tags: [rust, tokio, tcp, framing, async-io]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# Упражнения: 07 · Сеть и ввод-вывод

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Молчащий клиент

**Задача:** закрывайте соединение, если клиент молчит 30 секунд.

<details>
<summary>Решение</summary>


```rust
loop {
    match timeout(Duration::from_secs(30), lines.next_line()).await {
        Ok(Ok(Some(line))) => answer(&mut writer, &line).await?,
        Ok(Ok(None)) => break,
        Ok(Err(error)) => return Err(error),
        Err(_) => break, // silence
    }
}
```

`next_line` безопасен для отмены, поэтому прерванное ожидание не теряет байтов.


</details>

## 2. Прокси

**Задача:** пересылайте всё между клиентом и сервером цен.

<details>
<summary>Подсказка</summary>


`tokio::io::copy_bidirectional`.


</details>

<details>
<summary>Решение</summary>


```rust
let (mut client, _) = listener.accept().await?;
tokio::spawn(async move {
    let mut server = TcpStream::connect("127.0.0.1:7000").await?;
    copy_bidirectional(&mut client, &mut server).await
});
```


</details>

## 3. Рассылка

**Задача:** сервер отправляет каждое изменение цены всем подключённым кассам. Какие средства выбрать?

<details>
<summary>Решение</summary>


`broadcast::channel` для цен, задача на соединение с `select!`: ветвь `prices.recv()` пишет в сокет, ветвь `lines.next_line()` замечает отключение. Отставшая касса получит `Lagged` и должна запросить цены заново.


</details>
