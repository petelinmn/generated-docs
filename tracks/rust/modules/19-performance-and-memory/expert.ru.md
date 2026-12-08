---
title: "19 · Производительность и память: экспертная теория"
lang: ru
track: rust
kind: module
doc: expert
slug: 19-performance-and-memory
part: 3
tags: [rust, performance, memory-layout, profiling, allocations]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# 19 · Производительность и память: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Настройки профилей

| Ключ | `dev` | `release` | Значения |
|---|---|---|---|
| `opt-level` | 0 | 3 | `0`–`3`, `"s"`, `"z"` |
| `debug` | `true` | `false` | `"none"`, `"line-tables-only"`, `"limited"`, `"full"` и числа |
| `strip` | `"none"` | `"none"` | `"none"`, `"debuginfo"`, `"symbols"` |
| `debug-assertions` | `true` | `false` | |
| `overflow-checks` | `true` | `false` | |
| `lto` | `false` | `false` | `false`, `"thin"`, `"fat"`/`true`, `"off"` |
| `panic` | `"unwind"` | `"unwind"` | `"unwind"`, `"abort"` |
| `incremental` | `true` | `false` | |
| `codegen-units` | 256 | 16 | целое больше 0 |

`test` наследует `dev`, `bench` — `release`. Отдельной зависимости можно задать свои настройки: `[profile.dev.package."*"]` с `opt-level = 3` ускоряет отладочный запуск, не трогая ваш код.

`lto = false` — это всё же локальная thin LTO между codegen units одного крейта.

## Цена абстракций

| Конструкция | Цена |
|---|---|
| дженерики, `impl Trait` | вызов прямой; код копируется для каждого типа, растут сборка и бинарник |
| `dyn Trait` | косвенный вызов, обычно без встраивания |
| `Box`, `Vec`, `String` | выделение в куче |
| `Rc`, `Arc` | счётчики; у `Arc` атомарные операции |
| `Mutex` | синхронизация, ожидание при конкуренции |
| проверка границ | сравнение и ветвление, если не убрана |

Для кодогенерации под свой процессор есть `RUSTFLAGS="-C target-cpu=native"`; такой бинарник может не запуститься на другой машине. Следующий шаг — оптимизация по профилю выполнения (PGO).

> ⚠️ Проверить: 

## Подвохи

- Бенчмарк без `black_box` может измерить пустой цикл.
- `println!` в горячем цикле блокирует stdout на каждый вызов; берите `stdout().lock()` и `BufWriter`.
- Небуферизованное чтение файла по байту — системный вызов на байт.
- Стандартный hasher устойчив к атакам коллизиями, но не самый быстрый.
- `collect` в промежуточный вектор между адаптерами не нужен.
- `to_string()` и `clone()` ради успокоения borrow checker накапливаются.
- `#[inline(always)]` без измерений часто ухудшает результат.
- `Vec` почти всегда выигрывает у `LinkedList` из-за локальности памяти.
- `panic = "abort"` отключает раскрутку: деструкторы при панике не выполняются, а `catch_unwind` не перехватывает.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что происходит при переполнении `u8` в release по умолчанию?</summary>

Значение заворачивается.

→ [основы](basics.ru.md#dev-и-release)

</details>

<details><summary>2. Зачем `with_capacity`?</summary>

Избежать повторных выделений.

→ [основы](basics.ru.md#рост-вектора)

</details>

<details><summary>3. Освобождает ли `clear` память?</summary>

Нет.

→ [основы](basics.ru.md#переиспользование-буфера)

</details>

<details><summary>4. Что делает `mem::take`?</summary>

Забирает значение, оставляя пустое.

→ [основы](basics.ru.md#ёмкость)

</details>

<details><summary>5. Что такое ниша?</summary>

Недопустимое значение, пригодное для `None`.

→ [продвинутая](advanced.ru.md#размер-и-выравнивание)

</details>

<details><summary>6. Сколько занимает `enum`?</summary>

Не меньше самого большого варианта.

→ [продвинутая](advanced.ru.md#большие-варианты)

</details>

<details><summary>7. Зачем `black_box`?</summary>

Чтобы работу не выбросили.

→ [продвинутая](advanced.ru.md#измерение)

</details>

<details><summary>8. Где настраивают профили?</summary>

В корневом `Cargo.toml`.

→ [продвинутая](advanced.ru.md#свой-профиль)

</details>

<details><summary>9. Что наследует `bench`?</summary>

`release`.

→ [эксперт](expert.ru.md#настройки-профилей)

</details>

<details><summary>10. Чем платят за дженерики?</summary>

Временем сборки и размером.

→ [эксперт](expert.ru.md#цена-абстракций)

</details>

<details><summary>11. Что отключает `panic = "abort"`?</summary>

Раскрутку стека.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [04 · Коллекции и строки](../../modules/04-collections-and-strings/overview.ru.md)
- [11 · Умные указатели](../../modules/11-smart-pointers/overview.ru.md)
- [18 · Unsafe и FFI](../../modules/18-unsafe-and-ffi/overview.ru.md)
- [Производительность в C#](../../../csharp/modules/19-performance/overview.ru.md)
- [Производительность в Go](../../../golang/modules/17-performance-and-profiling/overview.ru.md)
- [Производительность в Python](../../../python/modules/18-performance/overview.ru.md)

## Источники

- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [Reference: type layout](https://doc.rust-lang.org/reference/type-layout.html)
- [std::hint::black_box](https://doc.rust-lang.org/std/hint/fn.black_box.html)
- [std::alloc::GlobalAlloc](https://doc.rust-lang.org/std/alloc/trait.GlobalAlloc.html)
- [The Rust Performance Book](https://nnethercote.github.io/perf-book/)
- [rustc: codegen options](https://doc.rust-lang.org/rustc/codegen-options/index.html)
