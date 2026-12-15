---
title: "Квиз: транзакции"
lang: ru
track: entity-framework-core
kind: module
doc: quiz
slug: 10-transactions
part: 2
tags: [ef-core, transactions, savepoint, isolation-level, execution-strategy]
status: draft
updated: 2026-12-15
---

# Квиз: транзакции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько записей останется, если два `SaveChanges` в одной явной транзакции завершились `Rollback`?

- A) обе
- B) только первая
- C) ни одной
- D) только вторая

<details><summary>Ответ</summary>

**C.** Откатываются оба (проверено: 6 товаров, как до начала).
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что будет, если выйти из `using var tx` без `Commit`?

- A) фиксация
- B) откат
- C) исключение
- D) зависит от провайдера

<details><summary>Ответ</summary>

**B.** `Dispose` откатывает незавершённую транзакцию.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Нужна ли явная транзакция вокруг одного `SaveChanges`?

- A) да, всегда
- B) нет, он уже атомарен
- C) только в SQLite
- D) только в SQL Server

<details><summary>Ответ</summary>

**B.** Неявная транзакция покрывает все команды одного вызова.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Можно ли включить `ExecuteUpdate` в атомарную единицу с `SaveChanges`?

- A) нет
- B) да, внутри явной транзакции
- C) только после `SaveChanges`
- D) только в async-версии

<details><summary>Ответ</summary>

**B.** Проверено: с `Rollback` цена вернулась к `25`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что делает `RollbackToSavepoint`?

- A) откатывает всю транзакцию
- B) откатывает работу после точки
- C) фиксирует транзакцию
- D) закрывает соединение

<details><summary>Ответ</summary>

**B.** Остаётся то, что было до точки (в примере `Keep`).
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что произойдёт при `AutoTransactionBehavior.Never`, если второй объект невалиден?

- A) откат обоих
- B) первый сохранён
- C) оба сохранены
- D) зависание

<details><summary>Ответ</summary>

**B.** Проверено: `1` добавленный товар.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что нужно, чтобы два контекста использовали одну транзакцию?

- A) одно соединение и `UseTransaction`
- B) одинаковые типы контекстов
- C) `AsNoTracking`
- D) ничего

<details><summary>Ответ</summary>

**A.** Второй контекст присоединяется к `DbTransaction` первого.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что вернёт `Database.CurrentTransaction` вне транзакции?

- A) пустую транзакцию
- B) `null`
- C) исключение
- D) `false`

<details><summary>Ответ</summary>

**B.** `null`; внутри — объект.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Сколько раз выполнится делегат `Execute` при вечной временной ошибке и `maxRetryCount: 3`?

- A) 1
- B) 3
- C) 4
- D) бесконечно

<details><summary>Ответ</summary>

**C.** Первая попытка + 3 повтора, затем `RetryLimitExceededException`.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему в начале повторяемой единицы нужен `ChangeTracker.Clear()`?

- A) чтобы ускорить запрос
- B) трекер хранит состояния отменённой попытки: возможен конфликт идентичности
- C) это требует SQLite
- D) чтобы закрыть соединение

<details><summary>Ответ</summary>

**B.** Проверено: без него вторая вставка падает.
→ [Экспертная](expert.ru.md)

</details>
