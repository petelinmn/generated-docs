---
title: "Квиз: property-based тесты"
lang: ru
track: testing
kind: module
doc: quiz
slug: 08-property-based-testing
part: 2
tags: [property-based-testing, hypothesis, fscheck, shrinking]
status: draft
updated: 2026-12-16
---

# Квиз: property-based тесты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что генерирует библиотека?

- A) Ассерты
- B) Входные данные
- C) Код функции
- D) Документацию

<details><summary>Ответ</summary>

**B.** Свойство пишете вы.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что такое shrinking?

- A) Уменьшение покрытия
- B) Удаление тестов
- C) Поиск минимального контрпримера
- D) Сжатие кода

<details><summary>Ответ</summary>

**C.** Так проще понять ошибку.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Свойство для пары `encode`/`decode`?

- A) `encode(x) == x`
- B) `len(x) > 0`
- C) `decode(x) == x`
- D) `decode(encode(x)) == x`

<details><summary>Ответ</summary>

**D.** Обратимость.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Декоратор Hypothesis для входов?

- A) `@given`
- B) `@fixture`
- C) `@patch`
- D) `@property`

<details><summary>Ответ</summary>

**A.** Ему передают стратегии.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что проверяет сравнение `Counter`?

- A) Скорость
- B) Те же элементы с теми же количествами
- C) Порядок
- D) Типы

<details><summary>Ответ</summary>

**B.** Порядок проверен отдельно.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что генерирует stateful-тест?

- A) HTML
- B) Потоки
- C) Последовательности действий
- D) Только числа

<details><summary>Ответ</summary>

**C.** Сравнивают с моделью.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что делает `@example([])`?

- A) Запрещает пустой список
- B) Отключает генерацию
- C) Задаёт seed
- D) Всегда проверяет этот случай

<details><summary>Ответ</summary>

**D.** Дополнительно к случайным.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Чем плох частый `assume`?

- A) Мало примеров проходит, health check
- B) Ничего
- C) Ломает покрытие
- D) Отключает shrinking

<details><summary>Ответ</summary>

**A.** Лучше строить стратегией.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Где Hypothesis хранит падения?

- A) Нигде
- B) `.hypothesis/`
- C) В реестре
- D) В `conftest.py`

<details><summary>Ответ</summary>

**B.** И проверяет первыми.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему `st.floats()` может уронить равенство?

- A) Нет отрицательных
- B) Всегда целые
- C) `NaN != NaN`
- D) Float запрещён

<details><summary>Ответ</summary>

**C.** Отключите `allow_nan`.
→ [Экспертная](expert.ru.md)

</details>
