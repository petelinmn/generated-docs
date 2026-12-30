---
title: "Квиз: Нейросети"
lang: ru
track: machine-learning
kind: module
doc: quiz
slug: 09-neural-networks
part: 2
tags: [machine-learning, neural-networks, backpropagation, optimizer, regularization]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Квиз: Нейросети

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает функция активации?

- A) вносит нелинейность
- B) считает метрику
- C) делит данные
- D) хранит веса

<details><summary>Ответ</summary>

**A.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что вычисляет обратный проход?

<details><summary>Ответ</summary>

Градиенты ошибки по весам.

</details>

## 3. 🟢 Что такое скрытый слой?

<details><summary>Ответ</summary>

Слой между входом и выходом.

</details>

## 4. 🟢 Решит ли линейная модель XOR?

<details><summary>Ответ</summary>

Нет.

</details>

## 5. 🟡 Сеть застряла с ответами 0,5. Что попробовать?

<details><summary>Ответ</summary>

Другую инициализацию, больше нейронов, другой темп.

</details>

## 6. 🟡 Обучение 1,000, тест 0,973. Нужно ли добавить слой?

<details><summary>Ответ</summary>

Скорее нет: в примере это не помогло.

</details>

## 7. 🟡 Какой выход и ошибка для 10 классов?

<details><summary>Ответ</summary>

Softmax и cross-entropy.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: входы от 0 до 10 000 без масштабирования

<details><summary>Ответ</summary>

Обучение будет медленным или неустойчивым.

</details>

## 9. 🔴 Почему градиенты затухают?

<details><summary>Ответ</summary>

Произведение многих производных меньше единицы.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Сеть или бустинг для таблицы на 5000 строк?

<details><summary>Ключевые пункты ответа</summary>

- начать с бустинга и линейной модели;
- сеть — если даст измеримый прирост на проверке.

</details>
