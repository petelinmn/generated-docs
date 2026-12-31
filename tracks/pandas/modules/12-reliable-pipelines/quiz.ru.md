---
title: "Квиз: 12 · Надёжные конвейеры"
lang: ru
track: pandas
kind: module
doc: quiz
slug: 12-reliable-pipelines
part: 3
tags: [pandas, data-quality, validation, testing, idempotency]
versions: "pandas 3.1, pandera 0.37, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Квиз: 12 · Надёжные конвейеры

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Поставщик прислал новый столбец. Что сделает схема со `strict=True`?

- A) удалит столбец
- B) отклонит таблицу
- C) пропустит столбец
- D) добавит его в схему

<details>
<summary>Ответ</summary>


**B.** A сделал бы `strict="filter"`. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Зачем `lazy=True`?

<details>
<summary>Ответ</summary>


Получить все нарушения сразу. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему чтение файла отделено от расчёта?

<details>
<summary>Ответ</summary>


Расчёт проверяется на таблице из теста, без файлов. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Чем `assert_frame_equal` лучше `(a == b).all()`?

<details>
<summary>Ответ</summary>


Сверяет типы, имена и показывает различие; пропуски считает равными. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему молчаливая ошибка хуже падения?

<details>
<summary>Ответ</summary>


По неверному отчёту примут решения. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Конвейер запустили дважды, выручка удвоилась. Что исправить?

<details>
<summary>Ответ</summary>


Заменять результат дня, а не дописывать. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Зачем писать во временный файл?

<details>
<summary>Ответ</summary>


Переименование атомарно, половину файла никто не увидит. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Когда карантин нужно прекратить и остановиться?

<details>
<summary>Ответ</summary>


Когда доля плохих строк выше предела: сломан источник. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Цены стали в сто раз больше, схема молчит. Как заметить?

<details>
<summary>Ответ</summary>


Сравнить медиану с прошлыми днями. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Чем вредно `coerce=True`?

<details>
<summary>Ответ</summary>


Скрывает, что источник сменил тип. → [Экспертная теория](expert.ru.md)


</details>
