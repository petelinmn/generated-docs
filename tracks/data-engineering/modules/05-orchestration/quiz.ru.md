---
title: "Квиз: Оркестрация"
lang: ru
track: data-engineering
kind: module
doc: quiz
slug: 05-orchestration
part: 2
tags: [data-engineering, orchestration, airflow, dag, scheduling, retry]
versions: "Python 3.13; Apache Airflow 3 (по документации)"
status: draft
updated: 2026-12-30
---

# Квиз: Оркестрация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что означает «ациклический»?

- A) без повторных запусков
- B) зависимости не замыкаются в круг
- C) один поток
- D) без расписания

<details><summary>Ответ</summary>

**B.** Повторы задач при этом возможны.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `a >> b`?

<details><summary>Ответ</summary>

`b` запускается после успешной `a`.

</details>

## 3. 🟢 Помогут ли повторы от неверных данных?

<details><summary>Ответ</summary>

Нет.

</details>

## 4. 🟢 Что такое DAG run?

<details><summary>Ответ</summary>

Один прогон графа за период.

</details>

## 5. 🟡 `daily_revenue` упала. Что с отчётом?

<details><summary>Ответ</summary>

`upstream_failed`, не запускается.

</details>

## 6. 🟡 Почему плох `date.today()` в задаче?

<details><summary>Ответ</summary>

Перезапуск и backfill обработают не тот период.

</details>

## 7. 🟡 Какое правило подойдёт задаче уборки временных файлов?

<details><summary>Ответ</summary>

`all_done`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: DataFrame на гигабайт через XCom

<details><summary>Ответ</summary>

XCom для мелких значений; передавать путь.

</details>

## 9. 🔴 Что произойдёт при `catchup=True` и `start_date` год назад?

<details><summary>Ответ</summary>

Будут созданы запуски за все прошлые интервалы.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 API провайдера ограничен двумя соединениями. Что делать?

<details><summary>Ключевые пункты ответа</summary>

- пул на 2 слота для этих задач;
- повторы с паузой;
- ограничить параллельные запуски при backfill.

</details>
