---
title: "Квиз: Качество данных"
lang: ru
track: data-engineering
kind: module
doc: quiz
slug: 10-data-quality
part: 3
tags: [data-engineering, data-quality, data-contracts, data-observability, data-testing]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Квиз: Качество данных

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что значит успешный запуск конвейера?

- A) данные верны
- B) код выполнился без ошибок
- C) нет дублей
- D) данные свежие

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какое измерение нарушает дубль?

<details><summary>Ответ</summary>

Уникальность.

</details>

## 3. 🟢 Что такое карантин?

<details><summary>Ответ</summary>

Место для отложенных строк.

</details>

## 4. 🟢 Что проверяет свежесть?

<details><summary>Ответ</summary>

Насколько новы данные.

</details>

## 5. 🟡 Сколько проверок упадёт на пустой таблице в примере?

<details><summary>Ответ</summary>

Ни одной из пяти.

</details>

## 6. 🟡 Найдёт ли `total < 0` пропуски?

<details><summary>Ответ</summary>

Нет.

</details>

## 7. 🟡 Дубли платежей обнаружены. Публиковать?

<details><summary>Ответ</summary>

Нет: критично.

</details>

## 8. 🟡 Найдите ошибку: `dropna()` перед публикацией

<details><summary>Ответ</summary>

Потеря строк без следа.

</details>

## 9. 🔴 Что даёт write–audit–publish?

<details><summary>Ответ</summary>

Потребители не видят непроверенных данных.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Неверные данные уже в отчётах. План?

<details><summary>Ключевые пункты ответа</summary>

- предупредить получателей;
- остановить распространение;
- lineage;
- исправить, пересчитать, добавить проверку.

</details>
