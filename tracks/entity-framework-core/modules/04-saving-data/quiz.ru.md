---
title: "Квиз: сохранение данных"
lang: ru
track: entity-framework-core
kind: module
doc: quiz
slug: 04-saving-data
part: 1
tags: [ef-core, savechanges, change-tracking]
status: draft
updated: 2026-12-15
---

# Квиз: сохранение данных

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Когда данные попадают в базу?

```csharp
context.Products.Add(new Product { Name = "Kite", Price = 9m, CategoryId = 2 });   // 1
context.Products.Remove(old);                                                      // 2
context.SaveChanges();                                                             // 3
```

- A) на строке 1
- B) на строке 2
- C) на строке 3
- D) на каждой строке

<details><summary>Ответ</summary>

**C.** `Add` и `Remove` только меняют состояния сущностей в трекере; команды уходят в `SaveChanges`.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что вернёт `SaveChanges()`, если ничего не менялось?

- A) `-1`
- B) `0`, и ни одной команды не отправлено
- C) `1`
- D) исключение

<details><summary>Ответ</summary>

**B.** Метод возвращает число затронутых строк. Без изменений это `0`, и команд нет (проверено: `(0, 0)`).
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Какое состояние у только что созданного и добавленного через `Add` объекта?

- A) `Detached`
- B) `Unchanged`
- C) `Added`
- D) `Modified`

<details><summary>Ответ</summary>

**C.** После `Add` — `Added`; после успешного `SaveChanges` — `Unchanged`. `Detached` — до `Add`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как удалить строку, не читая её из базы?

- A) нельзя, сначала нужен `Find`
- B) `Remove` на объекте-заглушке с ключом
- C) `Update` с пустым объектом
- D) `Attach` и `SaveChanges`

<details><summary>Ответ</summary>

**B.** `Remove(new Product { Id = 6 })` помечает `Deleted`, и уходит один `DELETE` без `SELECT` (проверено: `(1, 1)`). Также подойдёт `ExecuteDelete`. D не удалит ничего.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Какие столбцы попадут в `UPDATE` после `Update(obj)` на отключённом объекте?

- A) только изменённые
- B) только ключ
- C) все столбцы, кроме ключа
- D) ни один: `Update` не меняет базу

<details><summary>Ответ</summary>

**C.** `Update` помечает объект `Modified` целиком: `SET "CategoryId", "Name", "Price", "Stock" WHERE "Id"`. Только изменённые даст `Attach` + `IsModified`.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что делает `Update` с объектом, у которого `Id = 0`?

- A) ошибка
- B) `Modified`
- C) `Added`
- D) `Deleted`

<details><summary>Ответ</summary>

**C.** `Update` смотрит на ключ: заданный — `Modified`, не заданный — `Added` (проверено: `(Modified, Added)`).
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что верно про `ExecuteUpdate`? (несколько ответов)

- A) выполняется сразу, без `SaveChanges`
- B) обновляет уже загруженные объекты в трекере
- C) шлёт одну команду на всё условие
- D) возвращает число изменённых строк

<details><summary>Ответ</summary>

**A, C, D.** Трекер не обновляется (B неверно): объект хранит `25`, а в базе `100`, пока не вызван `Reload`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Вторая из двух новых записей нарушает внешний ключ. Что в базе после `SaveChanges`?

- A) первая запись сохранена
- B) обе записи сохранены
- C) ничего не сохранено, выброшено `DbUpdateException`
- D) вторая сохранена с `NULL`

<details><summary>Ответ</summary>

**C.** `SaveChanges` атомарен: откат всего (проверено: 6 товаров, сущности остались `Added`).
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что покажет `Entry(product).State` сразу после `product.Price = 27m` без `SaveChanges`?

- A) `Unchanged`
- B) `Modified`
- C) `Detached`
- D) зависит от провайдера

<details><summary>Ответ</summary>

**B.** `Entry` сам запускает `DetectChanges` (проверено). `Unchanged` останется только при `AutoDetectChangesEnabled = false`.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему десять вставок на SQLite дают десять команд, а на SQL Server — меньше?

- A) SQLite не поддерживает транзакции
- B) SQLite-провайдер не пакетирует команды, а SQL Server — да
- C) EF Core пакетирует только `UPDATE`
- D) на SQL Server вставки откладываются

<details><summary>Ответ</summary>

**B.** Пакетирование — свойство провайдера (проверено: 10 команд на SQLite). Выводы о числе запросов на SQLite не переносятся на SQL Server.
→ [Экспертная](expert.ru.md)

</details>
