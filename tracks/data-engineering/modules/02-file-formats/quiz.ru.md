---
title: "Квиз: Форматы файлов"
lang: ru
track: data-engineering
kind: module
doc: quiz
slug: 02-file-formats
part: 1
tags: [data-engineering, file-formats, parquet, avro, schema-evolution, compression]
versions: "Python 3.13; pyarrow 27; fastavro 1.15"
status: draft
updated: 2026-12-30
---

# Квиз: Форматы файлов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой формат не хранит типы?

- A) Parquet
- B) Avro
- C) CSV
- D) ORC

<details><summary>Ответ</summary>

**C.** Остальные двоичные и несут схему.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что удобнее для аналитики по двум столбцам из ста?

<details><summary>Ответ</summary>

Колоночный формат.

</details>

## 3. 🟢 Почему JSON Lines большой?

<details><summary>Ответ</summary>

Имена полей повторяются в каждой строке.

</details>

## 4. 🟢 Можно ли дописать строку в Parquet?

<details><summary>Ответ</summary>

Нет.

</details>

## 5. 🟡 `id` идут по порядку, групп четыре. Сколько читать для `id = 80000`?

<details><summary>Ответ</summary>

Одну — последнюю.

</details>

## 6. 🟡 Что выведет тип значения из `csv.DictReader`?

<details><summary>Ответ</summary>

`str`.

</details>

## 7. 🟡 Какое изменение Avro безопасно в обе стороны?

<details><summary>Ответ</summary>

Добавить поле с default.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: партиции по `order_id`

<details><summary>Ответ</summary>

Каталог на каждый заказ, миллионы мелких файлов.

</details>

## 9. 🔴 Где в Parquet метаданные?

<details><summary>Ответ</summary>

В конце файла.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Выберите форматы для пути «события → очередь → озеро → отчёт»

<details><summary>Ключевые пункты ответа</summary>

- Avro или Protobuf в очереди со схемой;
- сырой слой как есть;
- Parquet с партициями по дате;
- компакция.

</details>
