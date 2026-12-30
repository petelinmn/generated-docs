---
title: "Квиз: Распределённая обработка"
lang: ru
track: data-engineering
kind: module
doc: quiz
slug: 07-distributed-processing
part: 2
tags: [data-engineering, spark, distributed-processing, partitioning, shuffle, data-skew]
versions: "Python 3.13; Apache Spark 4 (по документации)"
status: draft
updated: 2026-12-30
---

# Квиз: Распределённая обработка

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое shuffle?

- A) сортировка файла
- B) перераспределение строк по машинам по ключу
- C) удаление дублей
- D) сжатие

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что обрабатывает одна задача?

<details><summary>Ответ</summary>

Одну партицию.

</details>

## 3. 🟢 Когда выполняется план Spark?

<details><summary>Ответ</summary>

При действии.

</details>

## 4. 🟢 Что такое перекос?

<details><summary>Ответ</summary>

Часть партиций намного больше.

</details>

## 5. 🟡 Поможет ли добавить машин при одном горячем ключе?

<details><summary>Ответ</summary>

Нет.

</details>

## 6. 🟡 Что нужно после соли?

<details><summary>Ответ</summary>

Вторая агрегация.

</details>

## 7. 🟡 Маленький справочник и огромные факты: какое соединение?

<details><summary>Ответ</summary>

Broadcast.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: `collect()` миллиарда строк

<details><summary>Ответ</summary>

Драйверу не хватит памяти.

</details>

## 9. 🔴 Что делает AQE с перекосом?

<details><summary>Ответ</summary>

Разбивает большие партиции при соединении.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Задача идёт час, 199 задач из 200 — минуту. План?

<details><summary>Ключевые пункты ответа</summary>

- найти горячий ключ;
- проверить `NULL` в ключе;
- соль, broadcast или отдельная обработка;
- AQE.

</details>
