---
title: "Квиз: формат на проводе"
lang: ru
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 11-wire-format
part: 3
tags: [protobuf, wire-format, varint, zigzag, http2, framing]
status: draft
updated: 2026-12-16
---

# Квиз: формат на проводе

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как кодируется 150?

- A) `96`
- B) `01 50`
- C) `96 01`
- D) `00 96`

<details><summary>Ответ</summary>

**C.** Два байта varint.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что содержит тег?

- A) Имя поля
- B) Длину сообщения
- C) Версию схемы
- D) Номер и тип на проводе

<details><summary>Ответ</summary>

**D.** Этого хватает, чтобы пропустить поле.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что значит первый байт префикса gRPC?

- A) Сжато ли сообщение
- B) Версию
- C) Тип вызова
- D) Статус

<details><summary>Ответ</summary>

**A.** Флаг сжатия.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Где приходит `grpc-status`?

- A) В префиксе
- B) В завершающем `HEADERS`
- C) В первом `DATA`
- D) В пути

<details><summary>Ответ</summary>

**B.** Trailers.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Сколько байт у `d = -1` типа `int32`?

- A) 5
- B) 1
- C) 11
- D) 2

<details><summary>Ответ</summary>

**C.** Тег и 10 байт varint.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Чем помогает `sint32`?

- A) Шифрует
- B) Всегда 4 байта
- C) Убирает тег
- D) ZigZag делает малые отрицательные короткими

<details><summary>Ответ</summary>

**D.** 2 байта вместо 11.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Для случайных 64-битных идентификаторов выгоднее…

- A) `fixed64`
- B) `int64`
- C) `string`
- D) `sint64`

<details><summary>Ответ</summary>

**A.** Varint большого числа длиннее 8 байт.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Как упакован `[1, 2, 300]`?

- A) JSON
- B) Одна запись с длиной
- C) Три записи с тегами
- D) Строкой

<details><summary>Ответ</summary>

**B.** `2a 04 01 02 ac 02`.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Скалярное поле встретилось дважды. Что возьмут?

- A) Сумму
- B) Ошибку
- C) Последнее
- D) Первое

<details><summary>Ответ</summary>

**C.** Правило слияния.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему прокси не печатает путь из `HEADERS`?

- A) Они зашифрованы protobuf
- B) Пути там нет
- C) Они идут по UDP
- D) Заголовки сжаты HPACK

<details><summary>Ответ</summary>

**D.** Нужно состояние декодера.
→ [Экспертная](expert.ru.md)

</details>
