---
title: "Квиз: перехватчики и аудит"
lang: ru
track: entity-framework-core
kind: module
doc: quiz
slug: 16-interceptors-and-auditing
part: 3
tags: [ef-core, interceptors, auditing, soft-delete, multitenancy, query-filters, save-changes, events]
status: draft
updated: 2026-12-15
---

# Квиз: перехватчики и аудит

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой базовый класс используют, чтобы выполнить код при каждом `SaveChanges`?

- A) `DbCommandInterceptor`
- B) `ChangeTracker`
- C) `SaveChangesInterceptor`
- D) `ModelBuilder`

<details><summary>Ответ</summary>

**C.** `SaveChangesInterceptor` с методами `SavingChanges` и `SavedChanges`.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Как зарегистрировать перехватчик?

- A) `optionsBuilder.AddInterceptors(...)`
- B) в `OnModelCreating`
- C) атрибутом на сущности
- D) в `appsettings.json`

<details><summary>Ответ</summary>

**A.** Перехватчики добавляют в параметры контекста.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что делает перехватчик мягкого удаления с состоянием `Deleted`?

- A) оставляет как есть
- B) превращает в `Added`
- C) отменяет сохранение
- D) превращает в `Modified` и ставит `IsDeleted`

<details><summary>Ответ</summary>

**D.** Вместо `DELETE` идёт `UPDATE` с флагом.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как скрыть мягко удалённые строки из всех запросов?

- A) `AsNoTracking`
- B) глобальный фильтр `HasQueryFilter`
- C) `Include`
- D) индекс

<details><summary>Ответ</summary>

**B.** Фильтр добавляется к каждому запросу сущности; `IgnoreQueryFilters` отключает его.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Почему время в перехватчике берут из `TimeProvider`?

- A) так быстрее
- B) этого требует EF Core
- C) чтобы в тесте управлять часами и проверять точные значения
- D) чтобы получать местное время

<details><summary>Ответ</summary>

**C.** Тест подменяет часы (`10:00` и `10:00` следующего дня).
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Как добавить запись аудита, чтобы она сохранилась вместе с данными?

- A) добавить сущность в контекст внутри `SavingChanges`
- B) отдельным `SaveChanges` после
- C) записать в файл
- D) нельзя

<details><summary>Ответ</summary>

**A.** Сущность уйдёт тем же `SaveChanges`, в той же транзакции.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что видит аудит, если мягкое удаление зарегистрировано раньше?

- A) `Deleted`
- B) `Added`
- C) ничего
- D) `Modified`

<details><summary>Ответ</summary>

**D.** Порядок регистрации — порядок выполнения; запись `Modified ... IsDeleted: False -> True`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Откуда фильтр арендатора знает текущего арендатора?

- A) из статической переменной
- B) из свойства контекста, читаемого при каждом запросе
- C) из кэша модели
- D) из строки соединения

<details><summary>Ответ</summary>

**B.** После смены `TenantId` тот же контекст видит строки другого арендатора.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что даёт перехватчик `TenantStampInterceptor`?

- A) фильтрует чтение
- B) удаляет чужие строки
- C) ставит `TenantId` у новых сущностей из контекста
- D) шифрует данные

<details><summary>Ответ</summary>

**C.** Прикладной код не может забыть арендатора.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Что покажет `TagWith("dashboard: recent notes")` в `ToQueryString()`?

- A) строку `-- dashboard: recent notes` перед SQL
- B) ничего
- C) ошибку
- D) план запроса

<details><summary>Ответ</summary>

**A.** Метка попадает комментарием в SQL.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Перехватчик переопределяет только `SavingChanges`. Что при `SaveChangesAsync`?

- A) сработает
- B) исключение
- C) сработает дважды
- D) не сработает

<details><summary>Ответ</summary>

**D.** Асинхронный путь вызывает `SavingChangesAsync`: проверено `(True, False)`.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Сработает ли `SaveChangesInterceptor` при `ExecuteUpdate`?

- A) да
- B) нет, массовая операция идёт мимо `SaveChanges`
- C) только в транзакции
- D) только для SQLite

<details><summary>Ответ</summary>

**B.** `UpdatedAt` не меняется; команду увидит `DbCommandInterceptor` (`NonQueryExecuting`).
→ [Экспертная](expert.ru.md)

</details>
