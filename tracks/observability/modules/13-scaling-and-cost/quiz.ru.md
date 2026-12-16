---
title: "Квиз: масштаб и стоимость"
lang: ru
track: observability
kind: module
doc: quiz
slug: 13-scaling-and-cost
part: 3
tags: [observability, cardinality, retention, long-term-storage, cost]
status: draft
updated: 2026-12-16
---

# Квиз: масштаб и стоимость

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько рядов у `method+status`?

- A) 6
- B) 2
- C) 3
- D) 5

<details><summary>Ответ</summary>

**A.** 2 × 3.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Добавил ли `route` рядов?

- A) В тысячи раз
- B) Нет
- C) Удвоил
- D) Утроил

<details><summary>Ответ</summary>

**B.** Одно значение.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что дало больше всего рядов?

- A) `status`
- B) `route`
- C) `user_id`
- D) `method`

<details><summary>Ответ</summary>

**C.** 15000.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что такое кардинальность?

- A) Размер диска
- B) Частота сбора
- C) Число дашбордов
- D) Число рядов

<details><summary>Ответ</summary>

**D.** Сочетания меток.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Как уменьшить число сэмплов вдвое без потери рядов?

- A) Собирать вдвое реже
- B) Удвоить хранение
- C) Добавить метку
- D) Увеличить память

<details><summary>Ответ</summary>

**A.** Интервал.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что отбрасывает ненужные ряды?

- A) `for`
- B) `metric_relabel_configs`
- C) `scrape_timeout`
- D) `group_by`

<details><summary>Ответ</summary>

**B.** После сбора.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Срок хранения Prometheus по умолчанию?

- A) 1 год
- B) Бесконечно
- C) 15 дней
- D) 1 день

<details><summary>Ответ</summary>

**C.** Локальный TSDB.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Чем ограничить трассы?

- A) Метками
- B) Alertmanager
- C) PromQL
- D) Сэмплированием

<details><summary>Ответ</summary>

**D.** Доля сохраняемых.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Почему гистограммы дороги?

- A) Каждая корзина — ряд
- B) Хранят строки
- C) Не сжимаются вовсе
- D) Требуют JSON

<details><summary>Ответ</summary>

**A.** Умножение на метки.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что даёт `hashmod`?

- A) Сжать блоки
- B) Разделить цели между серверами
- C) Шифровать метки
- D) Считать перцентили

<details><summary>Ответ</summary>

**B.** Шардирование сбора.
→ [Экспертная](expert.ru.md)

</details>
