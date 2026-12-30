---
title: "Квиз: Interop и unsafe"
lang: ru
track: csharp
kind: module
doc: quiz
slug: 20a-interop-and-unsafe
part: 3
tags: [interop, pinvoke, unsafe, pointers, native-memory]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-29
---

# Квиз: Interop и unsafe

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает P/Invoke?

<details><summary>Ответ</summary>

Вызывает функцию из нативной библиотеки.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какому типу соответствует `size_t`?

- A) `int`
- B) `long`
- C) `nuint`
- D) `uint`

<details><summary>Ответ</summary>

**C.**

</details>

## 3. 🟢 Что вернёт `ByteLength("чай")`?

<details><summary>Ответ</summary>

6.

</details>

## 4. 🟢 Что будет, если функции нет в библиотеке?

<details><summary>Ответ</summary>

`EntryPointNotFoundException` при вызове.

</details>

## 5. 🟡 Зачем `fixed`?

<details><summary>Ответ</summary>

Чтобы адрес массива не изменился при сборке мусора.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выберите верное

- [ ] A) Порядок полей влияет на размер структуры.
- [ ] B) `Span` требует `unsafe`.
- [ ] C) `SafeHandle` освобождает ресурс один раз.
- [ ] D) `stackalloc` выделяет в куче.

<details><summary>Ответ</summary>

**A, C.**

</details>

## 7. 🟡 Найдите ошибку: `fixed (int* p = a) { saved = p; }`, затем чтение `saved`.

<details><summary>Ответ</summary>

После `fixed` массив может переместиться: указатель недействителен.

</details>

## 8. 🟡 Что нельзя делать в callback из C?

<details><summary>Ключевые пункты ответа</summary>

- выпускать исключения;
- полагаться на то, что делегат жив без ссылки.

</details>

## 9. 🔴 `Unsafe.SizeOf` и `Marshal.SizeOf` для `{bool; char}`?

<details><summary>Ответ</summary>

4 и 8.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему `LibraryImport` лучше для Native AOT?

<details><summary>Ответ</summary>

Код маршалинга создаётся при сборке, а не во время выполнения.

</details>
