---
title: "Упражнения: 11 · Потоки и ограничения"
lang: ru
track: rust-wasm
kind: module
doc: exercises
slug: 11-threads-and-limits
part: 3
tags: [rust, webassembly, web-workers, shared-memory, threads]
versions: "Rust 1.101, Node.js 24"
status: draft
updated: 2027-01-01
---

# Упражнения: 11 · Потоки и ограничения

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Работа по кусочкам

**Задача:** без Worker посчитайте простые числа до двух миллионов, показывая полосу прогресса. За кадр — не больше 8 мс.

<details>
<summary>Подсказка</summary>


Состояние — в структуре, функция возвращает процент.


</details>

<details>
<summary>Решение</summary>


`Cargo.toml`:

```toml
[package]
name = "slices"
version = "0.1.0"
edition = "2024"

[lib]
crate-type = ["cdylib"]

[dependencies]
wasm-bindgen = "0.2.132"
web-time = "1"
```

`src/lib.rs`:

```rust
use wasm_bindgen::prelude::*;
use web_time::{Duration, Instant};

/// Long work that can be stopped and continued: the state lives between calls.
#[wasm_bindgen]
pub struct Job { next: u32, limit: u32, found: u32 }

#[wasm_bindgen]
impl Job {
    #[wasm_bindgen(constructor)]
    pub fn new(limit: u32) -> Self { Self { next: 2, limit, found: 0 } }

    /// Works no longer than `ms` and returns the percent done.
    pub fn work(&mut self, ms: u32) -> u32 {
        let end = Instant::now() + Duration::from_millis(ms.into());
        while self.next < self.limit {
            // The clock is a call into JavaScript: look at it once in 256 steps.
            if self.next % 256 == 0 && Instant::now() >= end { break; }
            let n = self.next;
            self.found += u32::from((2..).take_while(|d| d * d <= n).all(|d| n % d != 0));
            self.next += 1;
        }
        (u64::from(self.next) * 100 / u64::from(self.limit.max(1))) as u32
    }

    #[wasm_bindgen(getter)]
    pub fn found(&self) -> u32 { self.found }
}
```

`index.html`:

```html
<!doctype html>
<meta charset="utf-8">
<progress max="100" value="0"></progress>
<script type="module">
  import init, { Job } from './pkg/slices.js'
  await init()
  const job = new Job(2_000_000)
  const bar = document.querySelector('progress')
  let frames = 0
  const step = () => {
    bar.value = job.work(8) // at most 8 ms, then the page lives
    frames++
    if (bar.value < 100) requestAnimationFrame(step)
    else console.log(job.found, 'found, more than 10 frames:', frames > 10)
  }
  step()
</script>
```

```text
148933 found, more than 10 frames: true
```

Часы спрашивают раз в 256 шагов: это вызов JavaScript. Тот же приём позволяет добавить кнопку «Отмена».


</details>

## 2. Выбрать способ

**Задача:** для каждого случая — страница, Worker, пул или Rayon: а) скидка при вводе; б) поиск по 50 000 товаров; в) 200 фотографий уменьшить; г) расчёт маршрута на одном графе в 1 ГБ.

<details>
<summary>Подсказка</summary>


Время, число частей, общие ли данные.


</details>

<details>
<summary>Решение</summary>

а) Страница: микросекунды. б) Один Worker с индексом, который живёт в нём. в) Пул: фотографии независимы, буферы передаются без копии. г) Общая память: копия графа на каждый Worker не поместится в 4 ГБ на экземпляр и в память телефона. Но сначала стоит спросить, не место ли этому на сервере.

</details>

## 3. Найти причину

**Задача:** в пуле после одной плохой фотографии зависает вся загрузка. Почему и как исправить?

<details>
<summary>Подсказка</summary>


Что возвращает рабочего в список свободных?


</details>

<details>
<summary>Решение</summary>

Паника в Worker не присылает сообщения: `onmessage` не вызван, рабочий не вернулся в `#free`, а `Promise` не завершён.

Исправление: `worker.onerror` отклоняет задание с сохранённым `id`, завершает этот Worker через `terminate()` и заводит новый — после паники экземпляру нельзя верить. Ожидаемые ошибки («не картинка») возвращают обычным сообщением с полем `error`.

</details>
