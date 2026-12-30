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
status: verified
updated: 2026-12-30
---

# Квиз: Interop и unsafe

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает P/Invoke?

<details><summary>Ответ</summary>

Вызывает функцию из нативной библиотеки: по объявлению с сигнатурой .NET загружает библиотеку, преобразует аргументы и передаёт управление.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какому типу соответствует `size_t`?

- A) `int`
- B) `long`
- C) `nuint`
- D) `uint`

<details><summary>Ответ</summary>

**C.** `size_t` имеет размер указателя, как и `nuint`. `int` и `uint` всегда 32 бита, `long` — всегда 64, поэтому на части платформ они не совпадают.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что вернёт `ByteLength("чай")`?

<details><summary>Ответ</summary>

6: строка передаётся в UTF-8, и каждая буква кириллицы занимает два байта, а `strlen` считает байты.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что будет, если функции нет в библиотеке?

<details><summary>Ответ</summary>

`EntryPointNotFoundException` в момент первого вызова: при сборке наличие функции не проверяется.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Зачем `fixed`?

<details><summary>Ответ</summary>

Чтобы адрес массива не изменился при сборке мусора, пока код работает с указателем.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выберите верное

- [ ] A) Порядок полей влияет на размер структуры.
- [ ] B) `Span` требует `unsafe`.
- [ ] C) `SafeHandle` освобождает ресурс один раз.
- [ ] D) `stackalloc` выделяет в куче.

<details><summary>Ответ</summary>

**A, C.** B неверно: `Span` безопасен и проверяет границы. D неверно: `stackalloc` выделяет память на стеке.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найдите ошибку: `fixed (int* p = a) { saved = p; }`, затем чтение `saved`.

<details><summary>Ответ</summary>

Указатель вышел за пределы `fixed`: массив больше не закреплён и может переместиться, так что `saved` смотрит в чужую память.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что нельзя делать в callback из C?

<details><summary>Ключевые пункты ответа</summary>

- выпускать исключения: они завершают процесс;
- полагаться на то, что делегат жив без ссылки: сборщик мусора может собрать его, пока нативный код хранит указатель.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `Unsafe.SizeOf` и `Marshal.SizeOf` для `{bool; char}`?

<details><summary>Ответ</summary>

4 и 8: в управляемой памяти `bool` занимает 1 байт, `char` — 2 плюс выравнивание; при маршалинге по умолчанию `bool` становится 4-байтовым `BOOL`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему `LibraryImport` лучше для Native AOT?

<details><summary>Ответ</summary>

Код маршалинга создаётся при сборке, а `DllImport` строит заглушку во время выполнения, чего Native AOT не умеет для сложных сигнатур.
→ [Экспертная теория](expert.ru.md)

</details>
