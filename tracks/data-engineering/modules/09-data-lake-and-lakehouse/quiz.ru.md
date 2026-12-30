---
title: "Квиз: Data lake и lakehouse"
lang: ru
track: data-engineering
kind: module
doc: quiz
slug: 09-data-lake-and-lakehouse
part: 3
tags: [data-engineering, data-lake, lakehouse, delta-lake, iceberg, compaction]
versions: "Python 3.13; deltalake 1.7"
status: draft
updated: 2026-12-30
---

# Квиз: Data lake и lakehouse

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что добавляет табличный формат?

- A) сжатие
- B) журнал и транзакции поверх файлов
- C) новый SQL
- D) сервер

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Можно ли изменить Parquet на месте?

<details><summary>Ответ</summary>

Нет.

</details>

## 3. 🟢 Что такое time travel?

<details><summary>Ответ</summary>

Чтение прошлой версии.

</details>

## 4. 🟢 Зачем компакция?

<details><summary>Ответ</summary>

Объединить мелкие файлы.

</details>

## 5. 🟡 После компакции 1 действующий файл, на диске 5. Почему?

<details><summary>Ответ</summary>

Старые нужны прошлым версиям.

</details>

## 6. 🟡 Что случится при лишнем столбце?

<details><summary>Ответ</summary>

Ошибка схемы.

</details>

## 7. 🟡 Что делает `MERGE`?

<details><summary>Ответ</summary>

Upsert по условию.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: чтение всех `*.parquet` из каталога таблицы

<details><summary>Ответ</summary>

Попадут устаревшие файлы.

</details>

## 9. 🔴 Как два писателя не портят таблицу?

<details><summary>Ответ</summary>

Атомарное создание следующей версии и повтор при конфликте.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Нужно удалить данные пользователя. Шаги?

<details><summary>Ключевые пункты ответа</summary>

- `DELETE` во всех таблицах;
- `vacuum` после срока;
- сырой слой и копии;
- запись о выполнении.

</details>
