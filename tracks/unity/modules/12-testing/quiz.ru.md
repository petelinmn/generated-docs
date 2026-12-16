---
title: "Квиз: тестирование"
lang: ru
track: unity
kind: module
doc: quiz
slug: 12-testing
part: 2
tags: [unity, testing, test-framework, editmode, playmode, nunit]
status: draft
updated: 2026-12-16
---

# Квиз: тестирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где быстрее всего проверить расчёт урона?

- A) В сборке
- B) EditMode
- C) PlayMode
- D) Вручную

<details><summary>Ответ</summary>

**B.** Без цикла.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что даёт `[UnityTest]`?

- A) Отключает тест
- B) Пишет в Git
- C) Ждать кадры
- D) Ускоряет

<details><summary>Ответ</summary>

**C.** Корутина.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что проверяет модель при 1,2 с?

- A) Выстрел
- B) Критический удар
- C) Ошибку
- D) Отказ до перезарядки

<details><summary>Ответ</summary>

**D.** 0,5 с не прошло.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Зачем фиксировать `roll`?

- A) Предсказуемый результат
- B) Быстрее
- C) Меньше памяти
- D) Для графики

<details><summary>Ответ</summary>

**A.** Детерминизм.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Какой флаг не добавлять?

- A) `-testResults`
- B) `-quit`
- C) `-batchmode`
- D) `-testPlatform`

<details><summary>Ответ</summary>

**B.** Закроет раньше.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Формат результатов?

- A) PNG
- B) Только консоль
- C) XML NUnit
- D) CSV

<details><summary>Ответ</summary>

**C.** `-testResults`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Где лежит тестовый код?

- A) В `Library`
- B) В префабе
- C) В настройках
- D) В отдельной сборке

<details><summary>Ответ</summary>

**D.** `.asmdef`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что делать с объектами после теста?

- A) Удалять в `TearDown`
- B) Оставлять
- C) Сохранять в ассет
- D) Ничего

<details><summary>Ответ</summary>

**A.** Изоляция.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Чем заменить фиксированное ожидание?

- A) Удалением проверки
- B) Ожиданием условия с таймаутом
- C) Большей задержкой всегда
- D) `Thread.Sleep`

<details><summary>Ответ</summary>

**B.** Стабильнее.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Как передать время в правило?

- A) Читать `Time.time` внутри
- B) Никак
- C) Параметром или интерфейсом
- D) Через статику

<details><summary>Ответ</summary>

**C.** Тестируемость.
→ [Экспертная](expert.ru.md)

</details>
