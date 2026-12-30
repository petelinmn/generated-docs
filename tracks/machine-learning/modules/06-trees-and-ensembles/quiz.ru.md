---
title: "Квиз: Деревья и ансамбли"
lang: ru
track: machine-learning
kind: module
doc: quiz
slug: 06-trees-and-ensembles
part: 2
tags: [machine-learning, decision-tree, random-forest, gradient-boosting, feature-importance]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Квиз: Деревья и ансамбли

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что находится в листе дерева?

- A) вопрос
- B) ответ
- C) вес признака
- D) порог

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как объединяются деревья леса?

<details><summary>Ответ</summary>

Усреднением или голосованием.

</details>

## 3. 🟢 1,000 на обучении и 0,83 на тесте. Что это?

<details><summary>Ответ</summary>

Переобучение.

</details>

## 4. 🟢 Что значит важность 0,0 при перестановке?

<details><summary>Ответ</summary>

Модель не опирается на признак.

</details>

## 5. 🟡 Почему линейная модель хуже на правиле с «и»?

<details><summary>Ответ</summary>

Складывает признаки по отдельности.

</details>

## 6. 🟡 Что уменьшает бустинг?

<details><summary>Ответ</summary>

В первую очередь смещение.

</details>

## 7. 🟡 Нужен ли `SimpleImputer` перед `HistGradientBoosting`?

<details><summary>Ответ</summary>

Нет, он принимает `NaN`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: прогноз выручки растущего магазина случайным лесом на номере месяца

<details><summary>Ответ</summary>

Лес не продолжит тренд.

</details>

## 9. 🔴 Чем бустинг похож на градиентный спуск?

<details><summary>Ответ</summary>

Каждое дерево — шаг по антиградиенту в пространстве предсказаний.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как объяснить клиенту отказ, принятый ансамблем?

<details><summary>Ключевые пункты ответа</summary>

- разложение предсказания (SHAP) или более простая модель;
- объяснение модели не равно причине в жизни.

</details>
