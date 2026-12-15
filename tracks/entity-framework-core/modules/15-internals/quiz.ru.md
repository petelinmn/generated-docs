---
title: "Квиз: внутреннее устройство"
lang: ru
track: entity-framework-core
kind: module
doc: quiz
slug: 15-internals
part: 3
tags: [ef-core, internals, expression-trees, iqueryable, model, detect-changes, snapshot, query-pipeline]
status: draft
updated: 2026-12-15
---

# Квиз: внутреннее устройство

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Чем `Expression<Func<T,bool>>` отличается от `Func<T,bool>`?

- A) ничем
- B) это дерево-данные, а не вызываемый код
- C) быстрее
- D) только для `async`

<details><summary>Ответ</summary>

**B.** EF Core читает дерево и переводит в SQL.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Сколько сущностей загрузит `AsEnumerable().Where(func)` при шести товарах и четырёх подходящих?

- A) 4
- B) 6
- C) 0
- D) 2

<details><summary>Ответ</summary>

**B.** Фильтр идёт в памяти: `(6, 4)`.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Когда запрос уходит в базу?

- A) при `Where`
- B) при перечислении
- C) при создании контекста
- D) при `OrderBy`

<details><summary>Ответ</summary>

**B.** `(0, 1)`: после построения 0 команд, после `ToList()` одна.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Когда проявится ошибка «could not be translated»?

- A) при компиляции
- B) при выполнении запроса
- C) при старте приложения
- D) никогда

<details><summary>Ответ</summary>

**B.** Это `InvalidOperationException` во время выполнения.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Сколько раз строится модель для типа контекста?

- A) на каждый экземпляр
- B) один раз
- C) на каждый запрос
- D) на каждую транзакцию

<details><summary>Ответ</summary>

**B.** `ReferenceEquals(a.Model, b.Model)` — `True`.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Как узнать имя таблицы сущности из кода?

- A) `context.Model.FindEntityType(typeof(T))!.GetTableName()`
- B) `typeof(T).Name`
- C) `context.Tables[T]`
- D) через SQL

<details><summary>Ответ</summary>

**A.** Для `Product` — `Products`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Какое поведение удаления у обязательной связи по соглашению?

- A) `Restrict`
- B) `Cascade`
- C) `SetNull`
- D) `NoAction`

<details><summary>Ответ</summary>

**B.** Проверено: `CategoryId->Category Cascade`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что даёт `IInfrastructure<IServiceProvider>`?

- A) строку подключения
- B) внутренний сервис-провайдер EF Core
- C) модель
- D) транзакцию

<details><summary>Ответ</summary>

**B.** Через него доступны, например, `IModel` и генератор SQL.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что вернёт `Entry(e).State` после правки при выключенном `AutoDetectChangesEnabled`?

- A) `Modified`
- B) `Unchanged`
- C) `Detached`
- D) исключение

<details><summary>Ответ</summary>

**B.** До `DetectChanges()`; после — `Modified`.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Откуда берётся `OriginalValues`?

- A) из базы при каждом обращении
- B) из снимка трекера
- C) из кэша запросов
- D) из лога

<details><summary>Ответ</summary>

**B.** После `Price = 99m`: оригинал `25`, текущее `99`.
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Что произойдёт, если перечислить `IQueryable` дважды?

- A) один запрос
- B) два запроса к базе
- C) кэш вернёт результат
- D) ошибка

<details><summary>Ответ</summary>

**B.** Материализуйте один раз через `ToList()`.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Почему в `OnModelCreating` нельзя использовать данные экземпляра?

- A) это запрещено компилятором
- B) модель кэшируется и общая для экземпляров
- C) метод статический
- D) это замедляет

<details><summary>Ответ</summary>

**B.** Модель строится один раз на тип контекста.
→ [Экспертная](expert.ru.md)

</details>
