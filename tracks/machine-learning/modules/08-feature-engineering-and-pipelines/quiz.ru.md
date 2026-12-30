---
title: "Квиз: Признаки и конвейеры"
lang: ru
track: machine-learning
kind: module
doc: quiz
slug: 08-feature-engineering-and-pipelines
part: 2
tags: [machine-learning, feature-engineering, pipeline, hyperparameter-tuning]
versions: "Python 3.13; scikit-learn 1.10; pandas 3.1"
status: draft
updated: 2026-12-30
---

# Квиз: Признаки и конвейеры

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое построение признаков?

- A) подбор весов
- B) вычисление новых столбцов
- C) удаление строк
- D) выбор метрики

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что даёт конвейер?

<details><summary>Ответ</summary>

Одинаковую подготовку при обучении и работе.

</details>

## 3. 🟢 Что такое гиперпараметр?

<details><summary>Ответ</summary>

Настройка, задаваемая до обучения.

</details>

## 4. 🟢 Какой признак извлечь из даты в примере?

<details><summary>Ответ</summary>

День недели.

</details>

## 5. 🟡 Почему номер дня не помог?

<details><summary>Ответ</summary>

Закономерность периодическая, а модель видит монотонное влияние.

</details>

## 6. 🟡 Как назвать `alpha` шага `model` в сетке?

<details><summary>Ответ</summary>

`model__alpha`.

</details>

## 7. 🟡 Сколько обучений при 5 значениях и 5 частях с `refit`?

<details><summary>Ответ</summary>

26.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🟡 Найдите ошибку: среднее по клиенту посчитано по всей таблице

<details><summary>Ответ</summary>

Утечка из будущего и теста.

</details>

## 9. 🔴 Почему лямбда в `FunctionTransformer` — проблема?

<details><summary>Ответ</summary>

Объект не сериализуется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Модель хуже в работе, чем на тесте. Что проверить?

<details><summary>Ключевые пункты ответа</summary>

- расчёт признаков в работе;
- доступность признаков во времени;
- смену распределения.

</details>
