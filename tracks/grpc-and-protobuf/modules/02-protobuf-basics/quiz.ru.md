---
title: "Квиз: protocol Buffers"
lang: ru
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 02-protobuf-basics
part: 1
tags: [protobuf, serialization, schema, field-numbers]
status: draft
updated: 2026-12-16
---

# Квиз: protocol Buffers

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что идентифицирует поле в байтах?

- A) Имя
- B) Позиция в файле
- C) Тип
- D) Номер

<details><summary>Ответ</summary>

**D.** Имя есть только в схеме.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что вернёт чтение незаданного `int64`?

- A) `0`
- B) `None`
- C) Ошибку
- D) Пустую строку

<details><summary>Ответ</summary>

**A.** Значение по умолчанию.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Как объявить список?

- A) `[]`
- B) `repeated`
- C) `list`
- D) `array`

<details><summary>Ответ</summary>

**B.** Ключевое слово protobuf.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что вернула сериализация пустого `Order`?

- A) Ошибку
- B) Имя типа
- C) Пустые байты
- D) Все поля с нулями

<details><summary>Ответ</summary>

**C.** Значения по умолчанию не пишутся.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Зачем `optional`?

- A) Ускорить разбор
- B) Разрешить повтор
- C) Сжать поле
- D) Отличать отсутствие от значения по умолчанию

<details><summary>Ответ</summary>

**D.** Появляется `HasField`.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что происходит при записи второго поля `oneof`?

- A) Первое очищается
- B) Ошибка
- C) Остаются оба
- D) Второе игнорируется

<details><summary>Ответ</summary>

**A.** Видно в `oneof.py`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что будет с `status=42`?

- A) Поле удаляется
- B) Значение принимается
- C) `ValueError`
- D) Заменяется на 0

<details><summary>Ответ</summary>

**B.** Enum в proto3 открытые.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Как выглядит `int64` в ProtoJSON?

- A) Байтами
- B) Объектом
- C) Строкой
- D) Числом

<details><summary>Ответ</summary>

**C.** Так не теряется точность.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Почему нельзя переиспользовать номер?

- A) Компилятор всегда это ловит
- B) Номера кончатся
- C) Это замедляет разбор
- D) Старые данные прочитаются как новое поле

<details><summary>Ответ</summary>

**D.** Для защиты есть `reserved`.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Гарантированы ли одинаковые байты для равных сообщений?

- A) Нет
- B) Да, всегда
- C) Только в Python
- D) Только без строк

<details><summary>Ответ</summary>

**A.** Канонической формы стандарт не обещает.
→ [Экспертная](expert.ru.md)

</details>
