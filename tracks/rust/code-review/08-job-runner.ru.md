---
title: "08 · Обработка заданий в потоках"
lang: ru
track: rust
kind: code-review
doc: task
slug: 08-job-runner
part: 2
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 08 · Обработка заданий в потоках 🟡

🌐 **Русский** · [English](08-job-runner.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Функция считает квадраты (вместо настоящей тяжёлой работы — `work`) в нескольких потоках. Требования:

- Результаты — в порядке заданий.
- Потоков не больше `workers` (минимум один).
- Паника в `work` превращается в `Err`, а не теряет результат молча.
- Функция всегда возвращается.

## Код

`job_runner.rs`:

```rust
use std::sync::mpsc;
use std::thread;

pub fn run(jobs: Vec<u64>, workers: usize, work: fn(u64) -> u64) -> Result<Vec<u64>, String> {
    let (sender, receiver) = mpsc::channel();
    for job in jobs {
        let sender = sender.clone();
        thread::spawn(move || {
            sender.send(work(job)).unwrap();
        });
    }
    Ok(receiver.iter().collect())
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 2 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 5 · блокер · исходный `sender` никогда не уничтожается**

`receiver.iter()` заканчивается, только когда уничтожены **все** отправители. Клоны уходят в потоки, а оригинал жив до конца функции: она зависает всегда. Нужен `drop(sender)` перед чтением или scoped-потоки.

**Комментарий к PR:** «Блокер: функция никогда не возвращается»

</details>

<details><summary>Проблема 2</summary>

**Строка 6 · важно · поток на каждое задание**

Параметр `workers` не используется: тысяча заданий — тысяча потоков. Запусти фиксированное число потоков, берущих задания по индексу.

**Комментарий к PR:** «`workers` игнорируется»

</details>

<details><summary>Проблема 3</summary>

**Строка 9 · блокер · порядок произвольный, паника теряется**

Результаты приходят по мере готовности, а не в порядке заданий. Если `work` паникует, поток умирает, результата просто нет, и всё равно возвращается `Ok`. Передавай индекс и проверяй `join`.

**Комментарий к PR:** «Блокер: нужен индекс и `join`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 7.** Клон отправителя для каждого потока — правильный приём: канал рассчитан на много производителей. Проблема в оригинале, а не в клонах.

</details>

<details><summary>Замечания вне счёта</summary>

Параметр `jobs: Vec<u64>` забирает владение без необходимости: достаточно `&[u64]`. Для такого распараллеливания в проектах обычно берут крейт `rayon`.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/src/fixed/job_runner.rs](code/src/fixed/job_runner.rs), [code/tests/job_runner.rs](code/tests/job_runner.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test job_runner
```

</details>

<details><summary>Связанные материалы</summary>

- [12 · Многопоточность](../modules/12-concurrency/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [std::sync::mpsc](https://doc.rust-lang.org/std/sync/mpsc/index.html)
- [std::thread::scope](https://doc.rust-lang.org/std/thread/fn.scope.html)

</details>
