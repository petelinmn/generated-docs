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
updated: 2026-12-07
---

# Квиз: 19 · Производительность и память

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 1000 `push` в `Vec::new` — выделений:

- A) 0
- B) Несколько, ёмкость растёт скачками
- C) 1000
- D) 1

<details><summary>Ответ</summary>

**B.** Амортизированный рост.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 После `clear` ёмкость вектора:

- A) Равна длине
- B) Удвоенной
- C) Прежней
- D) 0

<details><summary>Ответ</summary>

**C.** Память сохраняется.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `Option<NonZeroU32>` занимает:

- A) 8 байт
- B) 5 байт
- C) 1 байт
- D) 4 байта

<details><summary>Ответ</summary>

**D.** `None` кодируется нулём.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `enum { Small(u8), Large([u8; 1024]) }`: значение `Small` занимает:

- A) Больше килобайта
- B) 1 байт
- C) 2 байта
- D) 8 байт

<details><summary>Ответ</summary>

**A.** Размер один на все варианты.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `format!` внутри цикла добавления в строку:

- A) Не выделяет
- B) Выделяет память на каждой итерации
- C) Пишет сразу в строку
- D) Выполняется при компиляции

<details><summary>Ответ</summary>

**B.** Используйте `write!`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как ускорить зависимости в отладочной сборке?

- A) `panic = "abort"`
- B) `strip = true`
- C) `[profile.dev.package."*"]` с `opt-level`
- D) `[profile.release]`

<details><summary>Ответ</summary>

**C.** Переопределение для пакетов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 `codegen-units` по умолчанию в release:

- A) 1
- B) 256
- C) 4
- D) 16

<details><summary>Ответ</summary>

**D.** 256 — у инкрементальной сборки.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 `lto = false` означает:

- A) Локальную thin LTO внутри крейта
- B) Никакой LTO
- C) Fat LTO
- D) LTO только зависимостей

<details><summary>Ответ</summary>

**A.** Отключает полностью `"off"`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Порядок полей `struct` без `repr`:

- A) Как в C
- B) Может быть изменён компилятором
- C) Гарантированно как в коде
- D) Всегда по убыванию размера

<details><summary>Ответ</summary>

**B.** Раскладка не гарантируется.
→ [Экспертная теория](expert.ru.md)

</details>
