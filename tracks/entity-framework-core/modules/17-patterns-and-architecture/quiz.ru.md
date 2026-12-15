---
title: "Квиз: паттерны и архитектура"
lang: ru
track: entity-framework-core
kind: module
doc: quiz
slug: 17-patterns-and-architecture
part: 3
tags: [ef-core, repository, unit-of-work, ddd, aggregate, cqrs, dapper, specification, domain-events, code-review]
status: draft
updated: 2026-12-15
---

# Квиз: паттерны и архитектура

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что в EF Core играет роль Unit of Work?

- A) `DbSet<T>`
- B) `Migration`
- C) `DbContext`
- D) `ModelBuilder`

<details><summary>Ответ</summary>

**C.** `DbContext` накапливает изменения и записывает их одним `SaveChanges`; `DbSet` — репозиторий.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Сколько транзакций у одного `SaveChanges` с двумя корзинами?

- A) одна
- B) две
- C) ни одной
- D) по одной на репозиторий

<details><summary>Ответ</summary>

**A.** Проверено: одна фиксация на два агрегата.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Для чего репозиторий по агрегату оправдан сильнее, чем `IRepository<T>`?

- A) он быстрее
- B) он говорит на языке предметной области и скрывает `Include`
- C) EF Core требует его
- D) он заменяет `DbContext`

<details><summary>Ответ</summary>

**B.** Метод вроде `OpenCartsOf` описывает намерение; универсальный репозиторий дублирует `DbSet`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что нужно EF Core, чтобы заполнить закрытую коллекцию агрегата?

- A) публичный сеттер
- B) отключить трекер
- C) `HasField` и режим доступа `Field`
- D) атрибут `[NotMapped]`

<details><summary>Ответ</summary>

**C.** Навигация настраивается на поле `_lines`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Кто хранит инварианты агрегата?

- A) вызывающий код
- B) сам корень агрегата через свои методы
- C) база данных
- D) репозиторий

<details><summary>Ответ</summary>

**B.** `AddItem` и `CheckOut` отклоняют недопустимые изменения.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Как EF Core переводит спецификацию в SQL?

- A) спецификация хранит условие как `Expression`
- B) она выполняется в памяти
- C) через рефлексию
- D) не переводит

<details><summary>Ответ</summary>

**A.** Из `Expression` строится `WHERE`.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Когда доставляются доменные события в примере?

- A) сразу при `CheckOut`
- B) до `SaveChanges`
- C) после успешной фиксации в `SavedChanges`
- D) при закрытии контекста

<details><summary>Ответ</summary>

**C.** До сохранения `0` событий, после — `1`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что вернёт проекция `AsNoTracking().Select(...)` в трекер?

- A) все корзины
- B) только корзины
- C) строки без корзин
- D) ничего: `0` сущностей

<details><summary>Ответ</summary>

**D.** Проекция в DTO не отслеживается.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Почему `record CartSummary(int Id, ...)` не работает с Dapper на SQLite?

- A) Dapper не умеет записи
- B) SQLite отдаёт целые как `Int64`, а конструктор ждёт `int`
- C) нужен `AsNoTracking`
- D) нужна миграция

<details><summary>Ответ</summary>

**B.** Появляется `InvalidOperationException`: нужен конструктор с `Int64`.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Как включить ручной SQL Dapper в транзакцию EF Core?

- A) передать `transaction: tx.GetDbTransaction()`
- B) открыть второе соединение
- C) вызвать `SaveChanges` дважды
- D) это невозможно

<details><summary>Ответ</summary>

**A.** При `Rollback` откатываются обе записи: `(2, 1)`.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Что даст `Lines => _lines` с типом `IReadOnlyList<CartLine>`?

- A) неизменяемый список
- B) исключение
- C) копию списка
- D) список, который можно привести к `List` и менять

<details><summary>Ответ</summary>

**D.** Нужен `AsReadOnly()`: тогда `is List` — `False`.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что произойдёт, если подходят сразу поля `_foo` и `m_foo`?

- A) берётся `_foo`
- B) берётся `m_foo`
- C) `InvalidOperationException`: нужен `HasField`
- D) поле игнорируется

<details><summary>Ответ</summary>

**C.** EF Core не выбирает за вас.
→ [Экспертная](expert.ru.md)

</details>
