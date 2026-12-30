---
title: "Квиз: Математический минимум"
lang: ru
track: machine-learning
kind: module
doc: quiz
slug: 02-math-minimum
part: 1
tags: [machine-learning, statistics, linear-algebra, gradient-descent, probability]
versions: "Python 3.13; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Квиз: Математический минимум

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что вычисляет `w @ x` для двух векторов?

- A) поэлементные произведения
- B) сумму произведений
- C) длину вектора
- D) среднее

<details><summary>Ответ</summary>

**B.** Поэлементные даёт `w * x`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Производная ошибки положительна. Что делать с параметром?

<details><summary>Ответ</summary>

Уменьшить.

</details>

## 3. 🟢 Что устойчивее к выбросу?

<details><summary>Ответ</summary>

Медиана.

</details>

## 4. 🟢 Во что сигмоида переводит 0?

<details><summary>Ответ</summary>

В 0,5.

</details>

## 5. 🟡 Что напечатает?

```python
print(sum(2 * (0 - d) for d in [1, 3]) / 2)
```

<details><summary>Ответ</summary>

`-4.0`.

</details>

## 6. 🟡 Ошибка растёт с каждым шагом. Причина?

<details><summary>Ответ</summary>

Шаг слишком велик.

</details>

## 7. 🟡 Почему отмеченный фильтром заказ чаще честный?

<details><summary>Ответ</summary>

Честных заказов намного больше, ложные срабатывания преобладают.

</details>

## 8. 🟡 Во сколько раз точнее среднее при в 100 раз большей выборке?

<details><summary>Ответ</summary>

Примерно в 10.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что получится при вычитании массивов `(n,)` и `(n, 1)`?

<details><summary>Ответ</summary>

Матрица `(n, n)`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему log loss сильнее штрафует уверенные ошибки?

<details><summary>Ключевые пункты ответа</summary>

- логарифм вероятности верного ответа уходит в минус бесконечность при вероятности, стремящейся к нулю.

</details>
