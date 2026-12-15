---
title: "Квиз: распределённые транзакции"
lang: ru
track: distributed-systems
kind: module
doc: quiz
slug: 10-distributed-transactions
part: 2
tags: [distributed-transactions, two-phase-commit, three-phase-commit, saga, outbox, idempotency, blocking, compensation, atomic-commit]
status: draft
updated: 2026-12-15
---

# Квиз: распределённые транзакции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает голос «да» в 2PC?

- A) ничего
- B) обещание: участник уже не откатится сам
- C) фиксирует транзакцию
- D) удаляет данные

<details><summary>Ответ</summary>

**B.** См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 В каком состоянии застряли участники при падении координатора?

- A) `init`
- B) `committed`
- C) `aborted`
- D) `prepared`

<details><summary>Ответ</summary>

**D.** См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Как сага откатывает сбой на третьем шаге?

- A) компенсации выполненных шагов в обратном порядке
- B) повторяет все шаги
- C) глобальный откат
- D) игнорирует

<details><summary>Ответ</summary>

**A.** См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что гарантирует outbox?

- A) ровно один раз
- B) не более одного раза
- C) запись и событие атомарны, доставка «хотя бы раз»
- D) порядок глобально

<details><summary>Ответ</summary>

**C.** См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что происходит с 3PC при разделении сети в модели?

- A) все откатывают
- B) группы решают по-разному
- C) все фиксируют
- D) блокируются

<details><summary>Ответ</summary>

**B.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Какими должны быть компенсации?

- A) однократными
- B) случайными
- C) необратимыми
- D) идемпотентными

<details><summary>Ответ</summary>

**D.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Где ставить необратимые шаги саги?

- A) в конце
- B) в начале
- C) где угодно
- D) не используют

<details><summary>Ответ</summary>

**A.** ⚠️ по литературе. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Сколько дубликатов дал outbox при 20 запусках ретранслятора?

- A) 0
- B) 200
- C) 19
- D) 219 потерь

<details><summary>Ответ</summary>

**C.** См. [basics](basics.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Чем хореография отличается от оркестрации?

- A) ничем
- B) сервисы реагируют на события друг друга
- C) нужен 2PC
- D) без событий

<details><summary>Ответ</summary>

**B.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Что обещает Paxos Commit?

- A) отсутствие участников
- B) меньше сообщений
- C) решение без блокировки при отказе координатора
- D) изоляцию саг

<details><summary>Ответ</summary>

**C.** ⚠️ по статье. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Чем TCC отличается от саги?

- A) шаг Try резервирует ресурс, а не применяет
- B) ничем
- C) нет отмены
- D) только одна фаза

<details><summary>Ответ</summary>

**A.** ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Чем достигается «ровно один раз» поверх outbox?

- A) синхронными часами
- B) 3PC
- C) диском брокера
- D) идемпотентным потребителем

<details><summary>Ответ</summary>

**D.** См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>
