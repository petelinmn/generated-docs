---
title: "Квиз: Рекомендации и временные ряды"
lang: ru
track: machine-learning
kind: module
doc: quiz
slug: 11-recommendations-and-time-series
part: 3
tags: [machine-learning, recommender-systems, collaborative-filtering, time-series, forecasting]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Квиз: Рекомендации и временные ряды

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 На чём основана коллаборативная фильтрация?

- A) на описаниях товаров
- B) на поведении многих людей
- C) на ценах
- D) на случайности

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что такое лаг?

<details><summary>Ответ</summary>

Прошлое значение ряда как признак.

</details>

## 3. 🟢 Что рекомендовать новичку?

<details><summary>Ответ</summary>

Популярное или по признакам.

</details>

## 4. 🟢 Как разбить ряд?

<details><summary>Ответ</summary>

По времени: тест — конец.

</details>

## 5. 🟡 Сходство 0 между сенчей и ассамом. Что значит?

<details><summary>Ответ</summary>

Нет общих покупателей.

</details>

## 6. 🟡 Модель 3,82, «как неделю назад» 3,83. Вывод?

<details><summary>Ответ</summary>

Модель почти ничего не добавляет; простое решение достаточно.

</details>

## 7. 🟡 Найдите ошибку: `rolling(7).mean()` без `shift`

<details><summary>Ответ</summary>

Утечка текущего значения.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🟡 Какая метрика учитывает порядок в списке?

<details><summary>Ответ</summary>

NDCG.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что такое смещение позиции?

<details><summary>Ответ</summary>

Верхние элементы кликают чаще независимо от качества.

</details>

## 10. 🔴 Как запустить рекомендации в новом магазине?

<details><summary>Ключевые пункты ответа</summary>

- правила и популярное;
- сбор событий;
- item-item при накоплении;
- A/B-проверка.

</details>
