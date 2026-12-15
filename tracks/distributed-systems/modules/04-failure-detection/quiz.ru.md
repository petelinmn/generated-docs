---
title: "Квиз: обнаружение сбоев"
lang: ru
track: distributed-systems
kind: module
doc: quiz
slug: 04-failure-detection
part: 1
tags: [failure-detector, heartbeat, phi-accrual, gossip, swim, membership, completeness, accuracy, suspicion]
status: draft
updated: 2026-12-15
---

# Квиз: обнаружение сбоев

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что даёт детектор сбоев?

- A) знание об отказе
- B) подозрение об отказе
- C) гарантию отсутствия отказов
- D) исправление отказов

<details><summary>Ответ</summary>

**B.** Вывод по молчанию. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что такое полнота детектора?

- A) нет ложных тревог
- B) быстро
- C) шифрование
- D) настоящий отказ в итоге замечен

<details><summary>Ответ</summary>

**D.** См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что даёт короткий таймаут?

- A) быстрое обнаружение и больше ложных тревог
- B) меньше тревог
- C) идеальную точность
- D) отсутствие сердцебиений

<details><summary>Ответ</summary>

**A.** См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что означает φ = 8?

- A) 8 секунд
- B) 8 узлов
- C) вероятность ошибки ≈ 10⁻⁸ в модели
- D) 8 сообщений

<details><summary>Ответ</summary>

**C.** `−log₁₀ P`. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Сколько ложных тревог дал φ = 8 в шумной сети (из 20 000)?

- A) 103
- B) 0
- C) 193
- D) 5

<details><summary>Ответ</summary>

**D.** Против 103 у fixed 250. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Как растёт число раундов gossip с числом узлов?

- A) логарифмически
- B) линейно
- C) квадратично
- D) не растёт

<details><summary>Ответ</summary>

**A.** 6 → 28,6 раунда. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что делает SWIM, если прямой ping не получил ответа?

- A) исключает узел
- B) ждёт вечно
- C) просит k помощников опросить цель
- D) перезапускает узел

<details><summary>Ответ</summary>

**C.** Косвенный опрос. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Какова доля ложных подозрений при потере 10% и k = 0?

- A) ≈ 1%
- B) ≈ 19%
- C) ≈ 50%
- D) 0%

<details><summary>Ответ</summary>

**B.** ping + ack: (0,9)² = 0,81. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Чем плох центральный монитор?

- A) слишком быстр
- B) не имеет таймаутов
- C) шифрует
- D) единая точка отказа и узкое место

<details><summary>Ответ</summary>

**D.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Что означает класс ◇S?

- A) слабая полнота
- B) сильная точность
- C) сильная полнота и слабая точность в конце концов
- D) отсутствие отказов

<details><summary>Ответ</summary>

**C.** Достаточен для консенсуса. ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Что защищает от «зомби»-лидера после паузы?

- A) токен ограждения
- B) больший таймаут
- C) больше узлов
- D) gossip

<details><summary>Ответ</summary>

**A.** ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Почему φ дал ложные тревоги в спокойной сети?

- A) сеть была шумной
- B) нормальная модель недооценила редкие большие задержки
- C) сбой
- D) не было сердцебиений

<details><summary>Ответ</summary>

**B.** 193 из 20 000. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>
