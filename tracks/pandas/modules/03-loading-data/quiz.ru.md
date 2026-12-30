---
title: "Квиз: 03 · Загрузка и сохранение"
lang: ru
track: pandas
kind: module
doc: quiz
slug: 03-loading-data
part: 1
tags: [pandas, csv, parquet, excel, sql]
versions: "pandas 3.1; PyArrow; openpyxl; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Квиз: 03 · Загрузка и сохранение

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Файл с разделителем `;` прочитан без параметров:

- A) ошибка
- B) разбиение по запятым, столбцы неверные
- C) разделитель определится сам
- D) пустая таблица

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Зачем `index=False` в `to_csv`?

- A) ускорить запись
- B) не добавлять столбец индекса
- C) убрать заголовок
- D) сжать файл

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Как прочитать дроби `1,5`?

- A) `decimal=","`
- B) `sep=","`
- C) `float=True`
- D) `parse_dates`

<details>
<summary>Ответ</summary>


**A.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Какой формат хранит типы?

- A) CSV
- B) Parquet
- C) TXT
- D) никакой

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 `zip = 00501` без `dtype`:

- A) строка `00501`
- B) число `501`
- C) пропуск
- D) ошибка

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 `to_sql` в существующую таблицу без `if_exists`:

- A) добавит строки
- B) `ValueError`
- C) заменит таблицу
- D) ничего

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что нельзя объединить по порциям простым сложением?

- A) сумму
- B) количество
- C) медиану
- D) минимум

<details>
<summary>Ответ</summary>


**C.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Столбец `code` со значением `NA` (Намибия):

<details>
<summary>Ответ</summary>


Прочитается как пропуск; нужно `keep_default_na=False`. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 `05/04/2026` с `parse_dates` без `dayfirst` даст:

<details>
<summary>Ответ</summary>


4 мая: по умолчанию первым идёт месяц. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Что опасно загружать из чужого источника?

- A) CSV
- B) pickle
- C) Parquet
- D) JSON

<details>
<summary>Ответ</summary>


**B.** Выполняет код. → [Экспертная теория](expert.ru.md)


</details>
