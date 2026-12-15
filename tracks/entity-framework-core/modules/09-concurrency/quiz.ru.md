---
title: "Квиз: конкурентный доступ"
lang: ru
track: entity-framework-core
kind: module
doc: quiz
slug: 09-concurrency
part: 2
tags: [ef-core, concurrency, optimistic-concurrency, concurrency-token, rowversion]
status: draft
updated: 2026-12-15
---

# Квиз: конкурентный доступ

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое потерянное обновление?

- A) откат транзакции
- B) запись одного пользователя затёрла запись другого без ошибки
- C) исключение при `SaveChanges`
- D) удаление строки

<details><summary>Ответ</summary>

**B.** Без маркера конкурентности второй `UPDATE` молча затирает первый.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Как EF Core обнаруживает конфликт?

- A) блокирует строку
- B) добавляет исходное значение маркера в `WHERE`
- C) сравнивает таблицы
- D) использует транзакцию `Serializable`

<details><summary>Ответ</summary>

**B.** 0 затронутых строк — конфликт.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Какое исключение бросается?

- A) `InvalidOperationException`
- B) `DbUpdateConcurrencyException`
- C) `TimeoutException`
- D) `SqliteException` всегда

<details><summary>Ответ</summary>

**B.** Потомок `DbUpdateException` с `Entries`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что останется в базе, если второй писатель получил исключение?

- A) значение второго
- B) значение первого
- C) сумма
- D) `NULL`

<details><summary>Ответ</summary>

**B.** Проверено: `110`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Как реализовать «победу базы»?

- A) `Entries.Single().Reload()`
- B) повторить `SaveChanges`
- C) `ChangeTracker.Clear()` и сохранить
- D) удалить сущность

<details><summary>Ответ</summary>

**A.** `Reload` берёт значения базы; правки теряются.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Как реализовать «победу клиента»?

- A) `Reload()`
- B) `OriginalValues.SetValues(GetDatabaseValues())` и повторный `SaveChanges`
- C) отключить маркер
- D) `ExecuteDelete`

<details><summary>Ответ</summary>

**B.** Новые «исходные» значения совпадут с базой, и запись пройдёт.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Сколько попыток потребовалось слиянию с повтором в примере?

- A) 1
- B) 2
- C) 3
- D) бесконечно

<details><summary>Ответ</summary>

**B.** Первая — конфликт, вторая — успех; итог `130`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Почему `ExecuteUpdate(s => s.SetProperty(a => a.Balance, a => a.Balance + 10))` не теряет обновлений?

- A) использует блокировку таблицы
- B) арифметика выполняется в SQL одной командой
- C) проверяет маркеры
- D) откатывает другие транзакции

<details><summary>Ответ</summary>

**B.** Чтение-изменение-запись в одной команде.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что вернёт `GetDatabaseValues()`, если строку удалили?

- A) пустой набор
- B) `null`
- C) исключение
- D) старые значения

<details><summary>Ответ</summary>

**B.** Проверено.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему в SQLite нужен «ручной» номер версии?

- A) SQLite не поддерживает `UPDATE`
- B) нет автоматического `rowversion`
- C) EF Core запрещает токены в SQLite
- D) версия хранится в `__EFMigrationsHistory`

<details><summary>Ответ</summary>

**B.** Версию ведёт приложение и увеличивает при каждой записи.
→ [Экспертная](expert.ru.md)

</details>
