---
title: "Упражнения: 12 · Производительность и поставка"
lang: ru
track: rust-web
kind: module
doc: exercises
slug: 12-delivery
part: 3
tags: [rust, cargo, docker, load-testing, deployment, performance]
versions: "Rust 1.101, axum 0.8, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Упражнения: 12 · Производительность и поставка

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Свои профили

**Задача:** соберите свой сервис профилями `dev`, `release` и `small`, запишите размер и время сборки. Какой выбрать для выпуска?

<details>
<summary>Решение</summary>


Обычно `release`; `small` оправдан, если образ часто передают по сети, а лишние секунды сборки не мешают. Решение подтверждают своими числами.


</details>

## 2. Открытый генератор

**Задача:** переделайте генератор: запросы уходят с частотой 2000 в секунду независимо от ответов.

<details>
<summary>Подсказка</summary>


`tokio::time::interval` и `spawn` на каждый запрос; задержку считайте от **запланированного** момента.


</details>

<details>
<summary>Решение</summary>


```rust
let mut tick = tokio::time::interval(Duration::from_micros(500));
tick.set_missed_tick_behavior(MissedTickBehavior::Burst);
let mut tasks = JoinSet::new();
for _ in 0..10_000 {
    let planned = tick.tick().await;
    let request = client.get(&url).send();
    tasks.spawn(async move {
        let ok = request.await.is_ok_and(|response| response.status().is_success());
        (ok, planned.elapsed())
    });
}
```

Таймер Tokio имеет точность около миллисекунды, поэтому запросы пойдут маленькими пачками. Для точной частоты берут `wrk2` или `oha`.


</details>

## 3. Прочитайте график

**Задача:** до 8000 запросов в секунду p99 = 20 мс, при 9000 — 60 мс, при 10000 — 900 мс. Какую нагрузку разрешить одному экземпляру?

<details>
<summary>Решение</summary>


Излом около 9000. С запасом 60–70% — примерно 5500–6000 запросов в секунду, а дальше добавлять экземпляры.


</details>
