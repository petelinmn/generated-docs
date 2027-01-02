---
title: "09 · RTIC: приоритеты и ресурсы: базовая теория"
lang: ru
track: rust-embedded
kind: module
doc: basics
slug: 09-rtic
part: 3
tags: [rust, embedded, rtic, real-time, priorities]
versions: "Rust 1.101, rtic 2.4, rtic-sync 1.6, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 09 · RTIC: приоритеты и ресурсы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 05](../05-interrupts/basics.ru.md), [модуль 08](../08-embassy/basics.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Контроллер склада научился управлять клапаном охлаждения: закрыть его надо не позже чем через миллисекунду после сигнала. В Embassy срочная задача ждёт, пока обычная дойдёт до `.await`. К концу модуля читатель умеет:

- задать задачам приоритеты;
- разделить общие и личные данные;
- прочитать ошибку о доступе без блокировки.

## Модель: приёмный покой

Врач перевязывает палец. Привозят тяжёлого пациента, и врач тут же идёт к нему, а палец подождёт. С таким же пальцем пришлось бы ждать очереди. Порядок определяет тяжесть, а не время прихода.

```mermaid
flowchart TB
  T["TIMER0, приоритет 3<br>measure"] -->|"spawn"| C["check, приоритет 2"]
  T -->|"spawn"| F["finish, приоритет 1"]
  C --> S[("shared: limit, alarms")]
  F --> S
  T --> L[("local: timer, tick")]
```

**RTIC** (Real-Time Interrupt-driven Concurrency) строит это прямо на прерываниях процессора: выбором занят блок NVIC, а не программа-планировщик.

- **Аппаратная задача** привязана к прерыванию устройства: `binds = TIMER0`.
- **Программная задача** — `async fn`, её запускает `spawn`.
- **Ресурс** — данные из `#[shared]` или `#[local]`.

## Подготовка

`.cargo/config.toml` и `memory.x` — из [модуля 01](../01-no-std/basics.ru.md).

`Cargo.toml`:

```toml
[package]
name = "controller"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
nrf51-pac = { version = "0.12", features = ["rt"] }
panic-semihosting = { version = "0.7", features = ["exit"] }
portable-atomic = { version = "1", features = ["critical-section"] }
rtic = { version = "2.4", features = ["thumbv6-backend"] }
rtic-sync = "1.6"
```

`thumbv6-backend` выбирает реализацию для Cortex-M0. `portable-atomic` с критической секцией нужен из-за того, что у этого процессора [нет атомарного прибавления](../05-interrupts/expert.ru.md).

## Разбор программы

Код — в [обзоре](overview.ru.md).

1. `dispatchers = [SWI0, SWI1]` — свободные прерывания. RTIC вызывает через них программные задачи, по одному на каждый приоритет.
2. `init` выполняется первым, с закрытыми прерываниями, и возвращает начальные значения ресурсов.
3. `measure` — обработчик таймера. Таймер и счётчик лежат в `local`: больше никто их не видит, поэтому блокировка не нужна.
4. `check::spawn(tenths)` ставит задачу в очередь. Как только `measure` закончится, начнётся `check`: её приоритет выше, чем у `finish`.
5. `cx.shared.limit.lock(…)` открывает доступ к общему значению на время замыкания.
6. `idle` не описан, поэтому в промежутках процессор спит.

В RTIC **большее число важнее**, в отличие от регистров NVIC.

## Забытая блокировка

`src/bin/nolock.rs`:

```rust
#![no_std]
#![no_main]

use panic_semihosting as _;

#[rtic::app(device = nrf51_pac, dispatchers = [SWI0, SWI1])]
mod app {
    #[shared]
    struct Shared { alarms: u32 }

    #[local]
    struct Local {}

    #[init]
    fn init(_: init::Context) -> (Shared, Local) { (Shared { alarms: 0 }, Local {}) }

    #[task(shared = [alarms], priority = 1)]
    async fn slow(cx: slow::Context) { *cx.shared.alarms += 1; }

    #[task(shared = [alarms], priority = 2)]
    async fn urgent(mut cx: urgent::Context) { cx.shared.alarms.lock(|alarms| *alarms += 1); }
}
```

```bash
cargo build -q --release --bin nolock
```

```text
error[E0614]: type `alarms_that_needs_to_be_locked<'_>` cannot be dereferenced
  --> src/bin/nolock.rs:18:40
   |
18 |     async fn slow(cx: slow::Context) { *cx.shared.alarms += 1; }
   |                                        ^^^^^^^^^^^^^^^^^ can't be dereferenced

For more information about this error, try `rustc --explain E0614`.
error: could not compile `controller` (bin "nolock") due to 1 previous error
```

`slow` хочет изменить общие данные напрямую, хотя задача `urgent` может её прервать. Ошибка названа прямо в типе: `alarms_that_needs_to_be_locked`.

А у `urgent`, самой важной из пользователей, блокировка ничего не делает: прервать её некому. Макрос это знает и убирает лишние команды.

## Когда использовать

| | RTIC | Embassy | RTOS |
|---|---|---|---|
| кто вытесняет | процессор, по приоритету | никто; второй исполнитель | планировщик |
| стек | один на всех | один на всех | у каждого потока |
| общие данные | `lock` с проверкой | `Mutex`, каналы | мьютексы на совести автора |
| взаимная остановка | невозможна | возможна | возможна |
| драйверы с `async` | любые совместимые | своих больше всего | на C |

**Подходит:** управление мотором, клапанами, измерения по расписанию. **Не подходит:** сетевое приложение с десятком соединений, там удобнее Embassy.

## Попробуйте сами

<details>
<summary>Дайте `check` приоритет 1, а `finish` — 2.</summary>


Порядок в этом примере не изменится: `finish` запускается последним. Но при одновременном запуске первым пошёл бы `finish`.


</details>

<details>
<summary>Уберите `SWI1` из `dispatchers`.</summary>


Ошибка сборки: программных приоритетов два, а свободное прерывание одно.


</details>

## Ошибки новичка

- ❌ Долгая работа в задаче с высоким приоритетом → ✅ отметить и `spawn` менее важной.
- ❌ Всё в `shared` → ✅ `local` для данных одной задачи.
- ❌ Прерывание-диспетчер занято устройством → ✅ брать те, что не используются.
- ❌ Одинаковый приоритет у всех → ✅ по сроку: чем короче срок, тем выше.

## Итоги

- Приоритет решает, кто кого прервёт.
- `shared` требует `lock`, `local` — нет.
- Ошибку доступа находит компилятор.

**Дальше:** как передавать данные, вообще не занимая процессор, и сколько проработает батарея — [модуль 10](../10-dma-and-power/overview.ru.md).

## Связанные материалы

- [Прерывания](../05-interrupts/overview.ru.md)
- [Async и Embassy](../08-embassy/overview.ru.md)
- [Операционные системы: планирование](../../../operating-systems/overview.ru.md)

## Источники

- [RTIC book](https://rtic.rs/2/book/en/)
- [RTIC: ресурсы](https://rtic.rs/2/book/en/by-example/resources.html)
- [RTIC: аппаратные задачи](https://rtic.rs/2/book/en/by-example/hardware_tasks.html)
