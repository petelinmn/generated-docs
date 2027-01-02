---
title: "11 · Тесты и обновление прошивки: базовая теория"
lang: ru
track: rust-embedded
kind: module
doc: basics
slug: 11-testing-and-updates
part: 3
tags: [rust, embedded, testing, bootloader, firmware-update, flash]
versions: "Rust 1.101, cortex-m 0.7, nrf51-pac 0.12, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 11 · Тесты и обновление прошивки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-hal-and-gpio/advanced.ru.md), [модуль 07](../07-debugging/basics.ru.md), [тесты в Rust](../../../rust/modules/07-testing/overview.ru.md) · **Время:** ~40 мин

## О чём этот модуль

Контроллер готов, и его собираются поставить на сто складов. Ошибка теперь стоит не минуты, а поездки с лестницей. К концу модуля читатель умеет:

- решить, что проверять на компьютере, а что на чипе;
- написать тест, который работает внутри контроллера;
- объяснить, зачем устройству загрузчик.

## Модель: репетиция и премьера

Актёры учат роли дома: быстро и сколько угодно раз. Потом — прогон на сцене: он медленнее, зато видно, хватает ли света и открывается ли дверь. Премьера — у зрителя.

```mermaid
flowchart LR
  A["тесты на компьютере<br>секунды, сотни штук"] --> B["тесты на чипе или в QEMU<br>десятки"] --> C["стенд с датчиками<br>единицы"] --> D["устройства у покупателей"]
```

Чем раньше найдена ошибка, тем дешевле. Поэтому логику выносят в отдельный crate без регистров, как термостат в [модуле 04](../04-hal-and-gpio/advanced.ru.md).

| Что проверяем | Где |
|---|---|
| формулы, разбор команд, автоматы состояний | компьютер |
| драйверы датчиков | компьютер, подделка шины |
| регистры, прерывания, запас стека | чип или QEMU |
| провода, настоящий датчик, расход тока | стенд |

## Подготовка

Файлы `.cargo/config.toml` и `memory.x` — из [модуля 01](../01-no-std/basics.ru.md).

`Cargo.toml`:

```toml
[package]
name = "fan"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
heapless = "0.9"
nrf51-pac = { version = "0.12", features = ["rt"] }
panic-semihosting = { version = "0.7", features = ["exit"] }

[[test]]
name = "on_chip"
harness = false # no standard library: the file has its own main
```

## Тест на чипе

Обычный `#[test]` требует `std`: потоки, вывод, код выхода. Отключите его строкой `harness = false`, и файл теста станет обычной программой:

`src/lib.rs`:

```rust
#![no_std]

/// The fan: on above 25.0, off below 23.0.
pub fn fan(on: bool, tenths: i32) -> bool {
    if tenths > 250 { true } else if tenths < 230 { false } else { on }
}
```

`tests/on_chip.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::{Peripherals, interrupt};
use panic_semihosting as _; // a failed assert prints the place and exits with an error

#[interrupt]
fn RNG() {}

fn keeps_the_state_between_limits() {
    assert!(fan::fan(true, 240));
    assert!(!fan::fan(false, 240));
}

fn the_random_generator_gives_numbers() {
    // SAFETY: tests run one after another, nobody else holds the devices.
    let rng = unsafe { Peripherals::steal() }.RNG;
    rng.tasks_start.write(|w| unsafe { w.bits(1) });
    while rng.events_valrdy.read().bits() == 0 {}
}

fn the_stack_has_reserve() {
    let here = cortex_m::register::msp::read();
    assert!(here - 0x2000_0000 > 8 * 1024, "only {} bytes", here - 0x2000_0000);
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let tests: [(&str, fn()); 3] = [
        ("keeps the state between limits", keeps_the_state_between_limits),
        ("the random generator gives numbers", the_random_generator_gives_numbers),
        ("the stack has reserve", the_stack_has_reserve),
    ];
    for (name, test) in tests {
        test();
        hprintln!("ok   {}", name);
    }
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo test -q --test on_chip; echo "exit code $?"
```

```text
ok   keeps the state between limits
ok   the random generator gives numbers
ok   the stack has reserve
exit code 0
```

- `cargo test` собирает программу под контроллер и запускает через тот же `runner`, что и `cargo run`.
- Неудачный `assert!` вызывает панику. `panic-semihosting` печатает место и завершает QEMU с ошибкой, поэтому CI увидит провал.
- Второй тест трогает настоящее устройство, третий измеряет [стек](../02-toolchain-and-memory/advanced.ru.md). На компьютере их не проверить.

Готовые наборы для этого — `defmt-test` и `embedded-test`: они перезапускают чип между тестами и работают через `probe-rs`.

## Зачем загрузчик

Программа не может стереть саму себя и продолжить работу. Если питание пропадёт посреди записи, во Flash останется половина старой и половина новой версии.

**Загрузчик (bootloader)** — маленькая программа, которая запускается первой и выбирает, какую из двух версий выполнить. Flash делят так:

| Адрес | Что |
|---|---|
| `0x0000` | загрузчик, 16 КБ |
| `0x4000` | запись об обновлении, страница 1 КБ |
| `0x8000` | слот A, 32 КБ: заводская версия |
| `0x10000` | слот B, 32 КБ: новая версия |

Новая версия пишется в слот B, пока работает A. Переключение — одна маленькая запись. До неё не изменилось ничего.

Вывод в [обзоре](overview.ru.md) показывает три запуска подряд: заводская версия приняла обновление; новая запустилась на пробу и подтвердила себя; третий запуск уже обычный.

## Когда использовать

| | Отладчик | Загрузчик чипа в ROM | Свой загрузчик | embassy-boot, MCUboot |
|---|---|---|---|---|
| доступ | провод | провод, кнопка | радио, сеть, UART | радио, сеть, UART |
| откат | нет | нет | есть, если сделан | есть |
| подпись | нет | редко | если сделана | есть |

**Не подходит:** свой загрузчик в серийном изделии без причины. Возьмите [embassy-boot](https://docs.rs/embassy-boot/latest/embassy_boot/) или MCUboot: ошибка здесь стоит всей партии. Написать свой полезно, чтобы понять, как они устроены.

## Попробуйте сами

<details>
<summary>Поменяйте в `tests/on_chip.rs` первое `assert!` на ложное.</summary>


Появится текст паники с номером строки, а код выхода станет ненулевым.


</details>

<details>
<summary>Сколько версий поместится, если программа вырастет до 130 КБ?</summary>


Одна: два слота по 130 КБ не входят в 256. Понадобится внешняя Flash или обновление через загрузчик с приёмом поверх старой версии, без отката.


</details>

## Ошибки новичка

- ❌ Проверять всё только на плате → ✅ логику — на компьютере.
- ❌ Обновлять программу поверх самой себя → ✅ второй слот.
- ❌ Считать запись удачной без проверки → ✅ контрольная сумма.
- ❌ Выпустить первую партию без загрузчика → ✅ добавить его до неё: потом не получится.

## Итоги

- Тесты на компьютере быстры, тесты на чипе проверяют то, чего на компьютере нет.
- Загрузчик выбирает между двумя целыми версиями.
- Переключение происходит одной записью в самом конце.

**Дальше:** трек закончен. Продолжить можно с [асинхронного Rust](../../../rust-async/overview.ru.md) или [внутренностей ОС](../../../operating-systems/overview.ru.md).

## Связанные материалы

- [Отладка](../07-debugging/overview.ru.md)
- [Инструменты и память](../02-toolchain-and-memory/overview.ru.md)
- [Тесты в Rust](../../../rust/modules/07-testing/overview.ru.md)
- [Криптография](../../../cryptography/overview.ru.md)

## Источники

- [Cargo: harness](https://doc.rust-lang.org/cargo/reference/cargo-targets.html#the-harness-field)
- [defmt-test](https://docs.rs/defmt-test/latest/defmt_test/)
- [embedded-test](https://docs.rs/embedded-test/latest/embedded_test/)
- [embassy-boot](https://docs.rs/embassy-boot/latest/embassy_boot/)
