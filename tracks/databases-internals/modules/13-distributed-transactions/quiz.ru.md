---
title: "Квиз: распределённые транзакции"
lang: ru
track: databases-internals
kind: module
doc: quiz
slug: 13-distributed-transactions
part: 3
tags: [distributed-transactions, two-phase-commit, saga, prepared-transactions, outbox-pattern, truetime, commit-wait, calvin, idempotency, atomic-commit]
status: draft
updated: 2026-12-28
---

# Квиз: распределённые транзакции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что означает, что участник проголосовал «да» в 2PC?

- A) транзакция уже зафиксирована
- B) он может передумать
- C) он обещал зафиксировать и ждёт решения
- D) он завершил работу

<details><summary>Ответ</summary>

**C.** Обещание записано на диск. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 В каком состоянии остались участники при отказе координатора после голосования?

- A) `PREPARED`
- B) `COMMITTED`
- C) `ABORTED`
- D) `INIT`

<details><summary>Ответ</summary>

**A.** Они не знают решения. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что делает третий сеанс, пытаясь изменить строку подготовленной транзакции?

- A) изменяет сразу
- B) получает ошибку
- C) видит старую версию и пишет поверх
- D) ждёт решения

<details><summary>Ответ</summary>

**D.** Блокировки удерживаются до `COMMIT PREPARED`. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Какое значение `max_prepared_transactions` по умолчанию?

- A) 10
- B) 0
- C) 100
- D) 1

<details><summary>Ответ</summary>

**B.** `boot_val = 0`. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что делает сага при сбое на третьем шаге?

- A) откатывает транзакцию
- B) выполняет компенсации выполненных шагов в обратном порядке
- C) повторяет шаг вечно
- D) игнорирует сбой

<details><summary>Ответ</summary>

**B.** `compensate charge card`, затем `compensate reserve stock`. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Чего нет у саги по сравнению с 2PC?

- A) атомарности
- B) компенсаций
- C) локальных транзакций
- D) изоляции: промежуточные состояния видны

<details><summary>Ответ</summary>

**D.** Деньги уже списаны, товар зарезервирован. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Сколько раз вызван `deliver()` в примере outbox и сколько событий сохранил потребитель?

- A) 2 раза, 1 событие
- B) 1 раз, 1 событие
- C) 2 раза, 2 события
- D) 0 раз

<details><summary>Ответ</summary>

**A.** Доставка «хотя бы раз» + идемпотентность. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Какая задержка у commit wait в примере TrueTime?

- A) нет
- B) ≈ ε/2
- C) ≈ 2ε
- D) ≈ 100ε

<details><summary>Ответ</summary>

**C.** Подтверждение в 1015 вместо 1000. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Чего добивается Calvin вместо согласования результата?

- A) блокировок
- B) часов
- C) отката
- D) согласованного порядка транзакций

<details><summary>Ответ</summary>

**D.** Детерминированные транзакции дают одинаковое состояние. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Как обойти единую точку отказа координатора 2PC?

- A) увеличить таймаут
- B) убрать фазу подготовки
- C) использовать больше участников
- D) реплицировать координатора и участников консенсусом (Paxos/Raft)

<details><summary>Ответ</summary>

**D.** Так делает Spanner. ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Что означает «предполагаемая отмена» (presumed abort)?

- A) отсутствие записи о транзакции у координатора означает отмену
- B) все транзакции отменяются
- C) отмена не логируется
- D) отмена невозможна

<details><summary>Ответ</summary>

**A.** Отмены становятся дешевле. ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что такое XA?

- A) алгоритм сжатия
- B) тип индекса
- C) стандартный интерфейс менеджера транзакций к ресурсам для 2PC
- D) формат журнала

<details><summary>Ответ</summary>

**C.** PostgreSQL поддерживает через `PREPARE TRANSACTION`. ⚠️ по документации. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>
