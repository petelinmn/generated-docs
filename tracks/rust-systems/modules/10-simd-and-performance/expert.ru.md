---
title: "10 · SIMD и производительность: экспертная теория"
lang: ru
track: rust-systems
kind: module
doc: expert
slug: 10-simd-and-performance
part: 3
tags: [rust, simd, performance, cache, vectorization]
versions: "Rust 1.101, x86-64"
status: draft
updated: 2027-01-01
---

# 10 · SIMD и производительность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~50 мин

## std::arch: команды напрямую

Сосчитать строки в файле — сравнить каждый байт с `\n`. AVX2 сравнивает 32 за раз:

```rust
#[cfg(target_arch = "x86_64")]
use std::arch::x86_64::*;
use std::{hint::black_box, time::{Duration, Instant}};

/// Number of lines in the file of the store.
fn lines(text: &[u8]) -> usize {
    #[cfg(target_arch = "x86_64")]
    if is_x86_feature_detected!("avx2") {
        // SAFETY: the processor has just said that it knows AVX2.
        return unsafe { lines_avx2(text) };
    }
    lines_simple(text)
}

fn lines_simple(text: &[u8]) -> usize {
    let mut n = 0;
    for byte in text { if *byte == b'\n' { n += 1; } }
    n
}

#[cfg(target_arch = "x86_64")]
#[target_feature(enable = "avx2")]
fn lines_avx2(text: &[u8]) -> usize {
    let (blocks, rest) = text.as_chunks::<32>();
    let wanted = _mm256_set1_epi8(b'\n' as i8); // 32 copies of the letter
    let mut n = 0;
    for block in blocks {
        // SAFETY: the block has exactly 32 bytes; `loadu` needs no alignment.
        let bytes = unsafe { _mm256_loadu_si256(block.as_ptr().cast()) };
        let equal = _mm256_cmpeq_epi8(bytes, wanted); // 32 comparisons at once
        n += _mm256_movemask_epi8(equal).count_ones() as usize; // one bit from each
    }
    n + lines_simple(rest)
}

fn best(work: impl Fn() -> usize) -> Duration {
    (0..30).map(|_| { let t = Instant::now(); black_box(work()); t.elapsed() }).min().unwrap()
}

fn main() {
    let text = "sencha;450;5\n".repeat(100_000);
    let text = text.as_bytes();
    println!("{} {}", lines(text), lines_simple(text));
    let (fast, simple) = (best(|| lines(black_box(text))), best(|| lines_simple(black_box(text))));
    println!("faster than the plain loop: {}", fast < simple);
    println!("speed above 10 GB/s: {}", text.len() as f64 / fast.as_secs_f64() > 10e9);
}
```

```text
100000 100000
faster than the plain loop: true
speed above 10 GB/s: true
```

| Шаг | Что получается |
|---|---|
| `_mm256_set1_epi8` | 32 копии искомого байта |
| `_mm256_loadu_si256` | 32 байта текста |
| `_mm256_cmpeq_epi8` | `FF` где совпало, `00` где нет |
| `_mm256_movemask_epi8` | по одному биту от каждого байта — `u32` |
| `count_ones` | число совпадений |

**Выбор при запуске.** `is_x86_feature_detected!` спрашивает процессор и запоминает ответ. `#[target_feature]` разрешает команды только в этой функции. Вызвать её без проверки — UB, поэтому вызов из обычного кода требует `unsafe`. Проверяют снаружи цикла: функция с другим набором команд не встраивается в вызывающую.

С Rust 1.87 большинство команд `std::arch`, не работающих с указателями, безопасны внутри `#[target_feature]`-функции. Поэтому `unsafe` остался лишь у загрузки.

Готовое для этой задачи — crate `memchr`. Писать своё стоит, когда готового нет.

| Средство | Переносимость |
|---|---|
| автовекторизация | любая |
| crate `wide` | стабильная, своя запись |
| `std::simd` | только nightly |
| `std::arch` | отдельный код для x86 и ARM |

## Найти горячее место

| Средство | Что показывает |
|---|---|
| `perf record -g`, `samply`, `cargo flamegraph` | где идёт время |
| `perf stat -d` | промахи кэша, ошибки предсказания, команд за такт |
| `cargo asm`, Compiler Explorer | во что превратился код |
| `valgrind --tool=cachegrind` | число команд: не зависит от шума, годится для CI |
| `heaptrack`, `dhat` | выделения |

Для имён в профиле нужны отладочные сведения: `[profile.release] debug = "line-tables-only"`.

Как читать `perf stat`: меньше одной команды за такт при многих промахах — ждём память, надо менять размещение. Около трёх–четырёх — считаем на пределе, поможет SIMD или меньше работы.

## Закон Амдала

Ускорили в 8 раз то, что занимало 20% времени: осталось 0,8 + 0,2 / 8 = 0,825, то есть программа быстрее на 21%. Поэтому первый вопрос — какую долю занимает это место.

## Подвохи

- **AVX-512 и частота:** на части процессоров тяжёлые команды снижали частоту всего ядра.
- **Хвост** короче блока забывают обработать или проверить тестом. Длины 0, 1, 31, 32, 33 — обязательны.
- **Выравнивание:** `_mm256_load_si256` требует 32 байтов, `loadu` — нет, и на современных процессорах почти не медленнее.
- **Порядок размещения кода** меняет результат на несколько процентов: разницу в 2% не обсуждают.
- **Одинаковые данные** при измерении обучают предсказатель, в жизни будет хуже.
- **SIMD и `f32`** дают другой последний знак: тесты сравнивают с допуском.

## Вопросы с собеседований

<details>
<summary>Почему обход по столбцам медленный?</summary>


Каждая ячейка в новой строке кэша.


</details>

<details>
<summary>AoS против SoA?</summary>


Запись целиком против одного поля у всех.


</details>

<details>
<summary>Что делает `black_box`?</summary>


Мешает компилятору выбросить или вычислить заранее.


</details>

<details>
<summary>Почему сумма `f32` не векторизуется?</summary>


Порядок сложений влияет на округление.


</details>

<details>
<summary>Как разрешить?</summary>


Несколько независимых сумм.


</details>

<details>
<summary>Почему сортировка ускоряет цикл с `if`?</summary>


Процессор начинает верно угадывать ветку.


</details>

<details>
<summary>Чем грозит `target-cpu=native`?</summary>


Программа упадёт на процессоре без этих команд.


</details>

<details>
<summary>Зачем `#[target_feature]`?</summary>


Разрешает команды одной функции; вызов — после проверки.


</details>

<details>
<summary>Что значит мало команд за такт?</summary>


Процессор ждёт: память или ошибки предсказания.


</details>

<details>
<summary>Что делать первым?</summary>


Профиль: найти место с большой долей.


</details>

## Чек-лист code review

- Ускорение подтверждено числами до и после на настоящих данных.
- Рядом есть простой вариант, и тест сравнивает оба.
- Хвосты проверены.
- `unsafe` нужен по измерению, а не по привычке.
- Набор команд проверяется при запуске.
- Данные разложены под обход.

## Связанные материалы

- [Раскладка данных](../01-memory-layout/overview.ru.md)
- [Lock-free структуры](../09-lock-free/overview.ru.md)
- [Иерархия памяти](../../../computer-architecture/modules/05-memory-hierarchy/overview.ru.md)
- [SIMD и GPU](../../../computer-architecture/modules/09-simd-and-gpu/overview.ru.md)
- [Производительность Rust](../../../rust/modules/19-performance-and-memory/overview.ru.md)

## Источники

- [std::arch](https://doc.rust-lang.org/std/arch/)
- [Intel Intrinsics Guide](https://www.intel.com/content/www/us/en/docs/intrinsics-guide/index.html)
- [Algorithms for Modern Hardware](https://en.algorithmica.org/hpc/)
