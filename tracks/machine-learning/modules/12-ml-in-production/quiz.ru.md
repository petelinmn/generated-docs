---
title: "Квиз: ML в эксплуатации"
lang: ru
track: machine-learning
kind: module
doc: quiz
slug: 12-ml-in-production
part: 3
tags: [machine-learning, mlops, model-versioning, data-drift, monitoring]
versions: "Python 3.13; scikit-learn 1.10; joblib"
status: draft
updated: 2026-12-30
---

# Квиз: ML в эксплуатации

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что сохранять?

- A) только веса
- B) весь конвейер и паспорт
- C) только метрику
- D) только код

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что такое дрейф данных?

<details><summary>Ответ</summary>

Изменение распределения входов.

</details>

## 3. 🟢 Оценка всех покупателей раз в ночь — это?

<details><summary>Ответ</summary>

Пакетная выдача.

</details>

## 4. 🟢 Можно ли загружать чужой `pickle`?

<details><summary>Ответ</summary>

Нет.

</details>

## 5. 🟡 PSI 0,357. Действия?

<details><summary>Ответ</summary>

Разобраться, что изменилось, проверить качество, возможно переобучить.

</details>

## 6. 🟡 Означает ли малый PSI, что модель хороша?

<details><summary>Ответ</summary>

Нет: могла измениться связь с ответом.

</details>

## 7. 🟡 Зачем отпечаток данных?

<details><summary>Ответ</summary>

Знать, на чём обучена модель, и воспроизвести.

</details>

## 8. 🟡 Найдите ошибку: в сервисе признаки пересчитаны заново другим кодом

<details><summary>Ответ</summary>

Риск расхождения.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что такое теневой запуск и что он не показывает?

<details><summary>Ответ</summary>

Не показывает влияние решений модели на поведение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Качество упало на 10 пунктов. План?

<details><summary>Ключевые пункты ответа</summary>

- откат или запасное правило;
- проверить данные и источники;
- найти сегмент;
- переобучить и проверить.

</details>
