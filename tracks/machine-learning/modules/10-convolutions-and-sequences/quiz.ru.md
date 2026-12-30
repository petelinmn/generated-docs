---
title: "Квиз: Свёртки и последовательности"
lang: ru
track: machine-learning
kind: module
doc: quiz
slug: 10-convolutions-and-sequences
part: 3
tags: [machine-learning, neural-networks, convolution, attention, transformer]
versions: "Python 3.13; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Квиз: Свёртки и последовательности

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает свёртка?

- A) скользит фильтром по входу
- B) перемешивает строки
- C) удаляет признаки
- D) считает метрику

<details><summary>Ответ</summary>

**A.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Сколько весов у фильтра 3×3 (без смещения)?

<details><summary>Ответ</summary>

9.

</details>

## 3. 🟢 Чему равна сумма весов внимания для одного элемента?

<details><summary>Ответ</summary>

1.

</details>

## 4. 🟢 Различает ли внимание порядок без позиций?

<details><summary>Ответ</summary>

Нет.

</details>

## 5. 🟡 Размер выхода для входа 6, ядра 3, шага 1 без дополнения?

<details><summary>Ответ</summary>

4.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что дал фильтр на ровной области?

<details><summary>Ответ</summary>

Ноль.

</details>

## 7. 🟡 Зачем causal mask?

<details><summary>Ответ</summary>

Чтобы при генерации не смотреть вперёд.

</details>

## 8. 🟡 Найдите ошибку: обнуление весов маской после softmax

<details><summary>Ответ</summary>

Сумма перестаёт быть 1.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Как растут затраты внимания при удвоении длины?

<details><summary>Ответ</summary>

Примерно вчетверо.

</details>

## 10. 🔴 Классифицировать фото чая, есть 300 снимков. Как?

<details><summary>Ключевые пункты ответа</summary>

- предобученная модель, дообучение последних слоёв;
- аугментация;
- честная отложенная выборка.

</details>
