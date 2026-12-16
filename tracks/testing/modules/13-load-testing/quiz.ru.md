---
title: "Квиз: нагрузочное тестирование"
lang: ru
track: testing
kind: module
doc: quiz
slug: 13-load-testing
part: 3
tags: [load-testing, k6, latency-percentiles, throughput, performance-testing]
status: draft
updated: 2026-12-16
---

# Квиз: нагрузочное тестирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что значит p99 = 2000 мс?

- A) 1% запросов медленнее 2000 мс
- B) 99% равны 2000 мс
- C) Среднее 2000 мс
- D) Максимум 99 мс

<details><summary>Ответ</summary>

**A.** Это хвост.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Зачем `thresholds`?

- A) Формат отчёта
- B) Автоматический критерий успеха
- C) Число пользователей
- D) Задержка между запросами

<details><summary>Ответ</summary>

**B.** Код выхода для CI.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что такое VU?

- A) Единица CPU
- B) Вид запроса
- C) Виртуальный пользователь
- D) Версия утилиты

<details><summary>Ответ</summary>

**C.** Выполняет сценарий в цикле.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Долгий прогон на поиск утечек?

- A) Spike
- B) Smoke
- C) Breakpoint
- D) Soak

<details><summary>Ответ</summary>

**D.** Часы нагрузки.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Почему среднее 49.8 вводит в заблуждение?

- A) Никто не получил такую задержку
- B) Оно больше максимума
- C) Оно отрицательное
- D) Медиана равна ему

<details><summary>Ответ</summary>

**A.** Два разных режима.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что происходит в закрытой модели при замедлении?

- A) Пользователей становится больше
- B) RPS падает сам
- C) RPS растёт
- D) Ничего

<details><summary>Ответ</summary>

**B.** VU ждут ответа.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что даёт `constant-arrival-rate`?

- A) Постоянную задержку
- B) Один запрос
- C) Заданный RPS независимо от ответов
- D) Постоянное число VU

<details><summary>Ответ</summary>

**C.** Открытая модель.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Concurrency при 200 rps и 0.25 с?

- A) 800
- B) 200
- C) 0.25
- D) 50

<details><summary>Ответ</summary>

**D.** Закон Литтла.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Можно ли усреднить p95 серверов?

- A) Нет
- B) Да
- C) Только двух
- D) Только при равной нагрузке

<details><summary>Ответ</summary>

**A.** Нужны распределения.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему растёт измеренная задержка при перегруженном генераторе?

- A) Пороги ниже
- B) Ждёт CPU сам генератор
- C) Сервер кэширует
- D) Сеть отключается

<details><summary>Ответ</summary>

**B.** Измерения искажаются.
→ [Экспертная](expert.ru.md)

</details>
