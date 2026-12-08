---
title: "Квиз: 19 · Производительность и память"
lang: ru
track: rust
kind: module
doc: quiz
slug: 19-performance-and-memory
part: 3
tags: [rust, performance, memory-layout, profiling, allocations]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# Квиз: 19 · Производительность и память

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где измерять производительность?

- A) Везде одинаково
- B) В release-сборке
- C) В dev-сборке
- D) В `cargo test`

<details><summary>Ответ</summary>

**B.** `dev` не оптимизирован.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 1000 `push` в `Vec::new` — выделений:

- A) 1
- B) 0
- C) Несколько, ёмкость растёт скачками
- D) 1000

<details><summary>Ответ</summary>

**C.** Амортизированный рост.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 После `clear` ёмкость вектора:

- A) 0
- B) Равна длине
- C) Удвоенной
- D) Прежней

<details><summary>Ответ</summary>

**D.** Память сохраняется.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `Option<NonZeroU32>` занимает:

- A) 4 байта
- B) 8 байт
- C) 5 байт
- D) 1 байт

<details><summary>Ответ</summary>

**A.** `None` кодируется нулём.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `enum { Small(u8), Large([u8; 1024]) }`: значение `Small` занимает:

- A) 8 байт
- B) Больше килобайта
- C) 1 байт
- D) 2 байта

<details><summary>Ответ</summary>

**B.** Размер один на все варианты.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `format!` внутри цикла добавления в строку:

- A) Выполняется при компиляции
- B) Не выделяет
- C) Выделяет память на каждой итерации
- D) Пишет сразу в строку

<details><summary>Ответ</summary>

**C.** Используйте `write!`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как ускорить зависимости в отладочной сборке?

- A) `[profile.release]`
- B) `panic = "abort"`
- C) `strip = true`
- D) `[profile.dev.package."*"]` с `opt-level`

<details><summary>Ответ</summary>

**D.** Переопределение для пакетов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `codegen-units` по умолчанию в release:

- A) 16
- B) 1
- C) 256
- D) 4

<details><summary>Ответ</summary>

**A.** 256 — у инкрементальной сборки.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `lto = false` означает:

- A) LTO только зависимостей
- B) Локальную thin LTO внутри крейта
- C) Никакой LTO
- D) Fat LTO

<details><summary>Ответ</summary>

**B.** Отключает полностью `"off"`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Порядок полей `struct` без `repr`:

- A) Всегда по убыванию размера
- B) Как в C
- C) Может быть изменён компилятором
- D) Гарантированно как в коде

<details><summary>Ответ</summary>

**C.** Раскладка не гарантируется.
→ [Экспертная теория](expert.ru.md)

</details>
