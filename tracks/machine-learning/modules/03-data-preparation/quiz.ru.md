---
title: "Квиз: Подготовка данных"
lang: ru
track: machine-learning
kind: module
doc: quiz
slug: 03-data-preparation
part: 1
tags: [machine-learning, data-preparation, missing-values, encoding, scaling, data-leakage]
versions: "Python 3.13; pandas 3.1; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Квиз: Подготовка данных

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое one-hot encoding?

- A) номер категории
- B) отдельный столбец 0/1 на каждое значение
- C) удаление редких значений
- D) масштабирование

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чем заполнить возраст при выбросах?

<details><summary>Ответ</summary>

Медианой.

</details>

## 3. 🟢 Зачем столбец `age_missing`?

<details><summary>Ответ</summary>

Сохранить факт пропуска.

</details>

## 4. 🟢 Нужен ли масштаб случайному лесу?

<details><summary>Ответ</summary>

Нет.

</details>

## 5. 🟡 Оценка 0,85 на случайных ответах. Почему?

<details><summary>Ответ</summary>

Признаки отбирались по всем данным.

</details>

## 6. 🟡 Что выдаст `handle_unknown="ignore"` для нового города?

<details><summary>Ответ</summary>

Строку из нулей.

</details>

## 7. 🟡 Найдите ошибку: `scaler.fit_transform(X_test)`

<details><summary>Ответ</summary>

На тесте только `transform`.

</details>

## 8. 🟡 Как обработать числовые и категориальные столбцы по-разному?

<details><summary>Ответ</summary>

`ColumnTransformer`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Чему равно `np.nan == np.nan`?

<details><summary>Ответ</summary>

`False`; используют `isna`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Модель даёт 99,8%. Что проверить?

<details><summary>Ключевые пункты ответа</summary>

- признаки из будущего и следствия цели;
- дубликаты между частями;
- где выполнялся `fit`.

</details>
