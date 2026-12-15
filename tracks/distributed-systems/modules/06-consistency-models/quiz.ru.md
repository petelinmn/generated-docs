---
title: "Квиз: модели согласованности"
lang: ru
track: distributed-systems
kind: module
doc: quiz
slug: 06-consistency-models
part: 2
tags: [consistency-models, linearizability, sequential-consistency, causal-consistency, eventual-consistency, read-your-writes, monotonic-reads, session-guarantees, jepsen]
status: draft
updated: 2026-12-15
---

# Квиз: модели согласованности

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какая история линеаризуема?

- A) устаревшее чтение после завершённой записи
- B) чтение завершённой записи
- C) новое, затем старое
- D) записи в обратном порядке

<details><summary>Ответ</summary>

**B.** H1. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что можно сказать про H2 (устаревшее чтение)?

- A) линеаризуема и последовательно согласована
- B) не последовательна
- C) линеаризуема
- D) не линеаризуема, но последовательно согласована

<details><summary>Ответ</summary>

**D.** См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что обеспечивает причинная доставка?

- A) следствие не видно раньше причины
- B) только скорость
- C) случайный порядок
- D) отсутствие записей

<details><summary>Ответ</summary>

**A.** Ответ после фото. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что даёт итоговая согласованность без правила слияния?

- A) сходимость всегда
- B) линеаризуемость
- C) возможное постоянное расхождение
- D) отказ записи

<details><summary>Ответ</summary>

**C.** 779 из 1000. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Какая модель сильнее: последовательная или причинная?

- A) причинная
- B) они равны
- C) последовательная
- D) несравнимы

<details><summary>Ответ</summary>

**C.** Иерархия. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что означает read-your-writes?

- A) клиент видит свои записи
- B) все видят все записи
- C) чтения быстрее
- D) записи упорядочены глобально

<details><summary>Ответ</summary>

**A.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Какая модель остаётся доступной при разрыве сети и сильнейшая из таких?

- A) линеаризуемость
- B) последовательная
- C) итоговая
- D) причинная

<details><summary>Ответ</summary>

**D.** ⚠️ по литературе. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что нужно для денежных операций?

- A) итоговая согласованность
- B) линеаризуемость или сериализуемые транзакции
- C) только кеш
- D) только причинная

<details><summary>Ответ</summary>

**B.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что такое monotonic reads?

- A) записи упорядочены
- B) чтения быстрее
- C) чтения клиента не откатываются назад
- D) чтения видят все записи

<details><summary>Ответ</summary>

**C.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Что объединяет строгая сериализуемость?

- A) два кворума
- B) сериализуемость и линеаризуемость (реальное время)
- C) репликацию и шардирование
- D) часы и векторы

<details><summary>Ответ</summary>

**B.** ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Что верно про композицию?

- A) последовательная компонуется, линеаризуемая — нет
- B) обе не компонуются
- C) обе компонуются
- D) линеаризуемость локальна (компонуется), последовательная — нет

<details><summary>Ответ</summary>

**D.** ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Почему проверка линеаризуемости дорога?

- A) NP-полная задача (поиск порядка)
- B) нужны часы
- C) нужна сеть
- D) нужен диск

<details><summary>Ответ</summary>

**A.** ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>
