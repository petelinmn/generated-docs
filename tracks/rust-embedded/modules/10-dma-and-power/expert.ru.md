---
title: "10 · DMA и энергопотребление: экспертная теория"
lang: ru
track: rust-embedded
kind: module
doc: expert
slug: 10-dma-and-power
part: 3
tags: [rust, embedded, dma, low-power, ownership]
versions: "Rust 1.101, cortex-m 0.7, portable-atomic 1, embassy-nrf 0.11, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 10 · DMA и энергопотребление: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Почему заём не защищает

В библиотеке из [базовой части](basics.ru.md) есть и второй метод, `read_borrowed`. Он берёт буфер взаймы и останавливает устройство в `Drop`. Выглядит надёжно:

`src/bin/forget.rs`:

```rust
#![no_std]
#![no_main]

use core::{hint::black_box, mem};
use cortex_m_semihosting::{debug, hprintln};
use dma::Channel;
use nrf51_pac::Peripherals;
use panic_semihosting as _;

#[inline(never)]
fn start_and_leave(channel: &mut Channel) {
    let mut buffer = [0; 64];
    let transfer = channel.read_borrowed(&mut buffer);
    mem::forget(transfer); // allowed in safe code: drop will not stop the device
} // the buffer is gone, the device keeps writing there

#[inline(never)]
fn prices() -> bool {
    let prices = black_box([100_u8; 64]); // the same place on the stack
    cortex_m::asm::delay(2_000_000);
    black_box(&prices).iter().all(|p| *p == 100)
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let mut channel = Channel::new(Peripherals::take().unwrap().TIMER0);
    hprintln!("prices are right: {}", prices());
    start_and_leave(&mut channel);
    hprintln!("prices are right: {}", prices());
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin forget
```

```text
prices are right: true
prices are right: false
```

`mem::forget` — безопасная функция. Она закончила заём, но `Drop` не вызвала. Буфер исчез, а устройство испортило прайс на том же месте стека. В программе нет ни одного `unsafe`, значит, виноват интерфейс библиотеки.

Правило: **безопасность не может зависеть от того, что `Drop` выполнится**. Отсюда два решения.

| Решение | Кто так делает | Цена |
|---|---|---|
| передача владеет буфером `'static` | HAL на трейтах `embedded-dma` | буфер только статический |
| заём и `Drop`, который останавливает передачу | Embassy | `mem::forget` для такой future опасен, об этом должен помнить пользователь |

## Барьеры

`compiler_fence(Release)` перед стартом не даёт компилятору перенести запись в буфер за команду пуска: для него эти записи не связаны. `compiler_fence(Acquire)` после конца не даёт прочесть буфер заранее. На Cortex-M0…M4 этого достаточно. На Cortex-M7 есть кэш: перед отправкой его сбрасывают в память, после приёма — объявляют недействительным, а буферы выравнивают по 32 байта.

## Настоящий DMA

Вторая версия micro:bit построена на nRF52833, где DMA есть у UART, SPI и I2C. Так выглядит эхо по UART:

`Cargo.toml`:

```toml
[package]
name = "uart-dma"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
embassy-executor = { version = "0.10", features = ["platform-cortex-m", "executor-thread"] }
embassy-nrf = { version = "0.11", features = ["nrf52833", "time-driver-rtc1", "gpiote"] }
panic-halt = "1"
```

`src/main.rs`:

```rust
#![no_std]
#![no_main]

use embassy_executor::Spawner;
use embassy_nrf::{bind_interrupts, peripherals, uarte::{self, Uarte}};
use panic_halt as _;

bind_interrupts!(struct Irqs { UARTE0 => uarte::InterruptHandler<peripherals::UARTE0>; });

#[embassy_executor::main]
async fn main(_spawner: Spawner) {
    let p = embassy_nrf::init(Default::default());
    let uart = Uarte::new(p.UARTE0, p.P1_08, p.P0_06, Irqs, uarte::Config::default());
    let (mut tx, mut rx) = uart.split_with_idle(p.TIMER0, p.PPI_CH0, p.PPI_CH1);

    let mut line = [0; 64];
    loop {
        // DMA fills the buffer, the processor sleeps. Ready when the line is silent.
        let Ok(n) = rx.read_until_idle(&mut line).await else { continue };
        let _ = tx.write_from_ram(&line[..n]).await; // the buffer is in RAM, as EasyDMA needs
    }
}
```

```bash

```

```text
$ cargo build --release && rust-size target/thumbv7em-none-eabihf/release/uart-dma
   text	   data	    bss	    dec	    hex	filename
  10540	     24	    672	  11236	   2be4	target/thumbv7em-none-eabihf/release/uart-dma
```

> ⚠️ Проверить: программа собрана, но не запускалась: QEMU не изображает nRF52833. Поведение описано по документации `embassy-nrf`.

- `read_until_idle` заканчивается, когда буфер полон или линия замолчала. Для этого ей нужны таймер и два канала PPI.
- `write_from_ram` не копирует. EasyDMA читает только RAM: строка из Flash вернула бы `Error::BufferNotInRAM`. Обычный `write` в таком случае копирует данные в RAM кусками.
- Для этой платы другая цель, `thumbv7em-none-eabihf`, и свой `memory.x`: 512 КБ Flash и 128 КБ RAM.

## Справочник

| Настройка DMA | Варианты |
|---|---|
| направление | устройство → память, память → устройство, память → память |
| размер элемента | 1, 2, 4 байта; должен совпасть с регистром устройства |
| приращение адреса | у памяти да, у регистра нет |
| режим | один раз, по кругу, цепочка описаний |
| события | половина, конец, ошибка |

| Состояние чипа | Что работает | Чем будят |
|---|---|---|
| работа | всё | — |
| сон (`wfi`) | устройства и такты | любым прерыванием |
| глубокий сон | часы RTC, часть RAM | RTC, выводом |
| выключен | почти ничего | выводом, через сброс |

Названия и токи состояний у каждого чипа свои. У nRF глубокий сон включается сам, когда устройства выключены; у STM32 режим выбирают заранее битом `SLEEPDEEP` и регистрами питания.

## Подвохи

- **Включённый высокочастотный такт** ради одного таймера держит чип в неглубоком сне. Ждать лучше по RTC.
- **Отладчик мешает мерить ток**: отключите его и переподайте питание.
- **Короткие импульсы тока** мультиметр не видит: нужен измеритель с записью или шунт и осциллограф.
- **Буфер в памяти, недоступной DMA**: у STM32F4 это CCM, у nRF — Flash.
- **Канал DMA занят другим устройством**: связи каналов указаны в руководстве.
- **`Drop` передачи** должен дождаться остановки, а не только попросить о ней.

## Вопросы с собеседований

<details>
<summary>Что такое DMA?</summary>


Блок, который переносит данные без процессора.


</details>

<details>
<summary>Почему буфер требуют `'static`?</summary>


Устройство может писать дольше, чем живёт любая функция.


</details>

<details>
<summary>Почему нельзя положиться на `Drop`?</summary>


`mem::forget` и циклы `Rc` безопасны, и `Drop` не выполнится.


</details>

<details>
<summary>Зачем барьер перед запуском?</summary>


Чтобы записи в буфер случились раньше пуска.


</details>

<details>
<summary>Что добавляет кэш?</summary>


Память и кэш расходятся: нужны очистка и объявление недействительным.


</details>

<details>
<summary>Зачем два полубуфера?</summary>


Обрабатывать одну часть, пока пишется другая.


</details>

<details>
<summary>Как посчитать срок батареи?</summary>


Ёмкость делить на средний за цикл ток.


</details>

<details>
<summary>Чем опасна проверка флага перед `wfi`?</summary>


Событие между ними не разбудит.


</details>

<details>
<summary>Почему `wfi` просыпается при закрытых прерываниях?</summary>


Его будит ждущее прерывание, маска `PRIMASK` этому не мешает.


</details>

<details>
<summary>Устройство спит, а ток высокий. Где искать?</summary>


Висящие входы, подтяжки, делители, датчики, стабилизатор, подключённый отладчик.


</details>

## Чек-лист code review

- Буферы DMA статические и во владении передачи.
- Есть барьеры, а при кэше — его обслуживание.
- Размер половины сверен с худшей задержкой.
- Проверка перед сном защищена.
- Расчёт батареи приложен и подтверждён измерением.
- Выводы и датчики во сне приведены в порядок.

## Связанные материалы

- [Прерывания](../05-interrupts/overview.ru.md)
- [Async и Embassy](../08-embassy/overview.ru.md)
- [Владение и заимствование](../../../rust/modules/02-ownership-and-borrowing/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [embedded-dma](https://docs.rs/embedded-dma/latest/embedded_dma/)
- [embassy-nrf: EasyDMA](https://github.com/embassy-rs/embassy/blob/main/embassy-nrf/README.md)
- [std::mem::forget](https://doc.rust-lang.org/std/mem/fn.forget.html)
- [Nordic: nRF52833](https://docs.nordicsemi.com/bundle/ps_nrf52833/page/keyfeatures_html5.html)
