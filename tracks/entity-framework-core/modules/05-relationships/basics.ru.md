---
title: "Связи между сущностями: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 05-relationships
part: 1
tags: [ef-core, relationships, foreign-key, navigation, fixup]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Связи между сущностями: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [моделирование](../02-modeling-basics/basics.ru.md) и [сохранение данных](../04-saving-data/basics.ru.md). Код: [Ex02_Conventions.cs](code/Examples/Ex02_Conventions.cs), [Ex03_Fixup.cs](code/Examples/Ex03_Fixup.cs), модели — [Shop.cs](code/Examples/Shop.cs) и [Library.cs](code/Examples/Library.cs).

## Из чего состоит связь

```mermaid
erDiagram
    CUSTOMER ||--o{ ORDER : "CustomerId"
    ORDER ||--o{ ORDERLINE : "OrderId"
```

- **Главная сторона (principal)** — та, на чей ключ ссылаются (`Customer`).
- **Зависимая сторона (dependent)** — та, где лежит внешний ключ (`Order.CustomerId`).
- **Навигации**: `Order.Customer` (ссылка) и `Customer.Orders` (коллекция).

## Что определяется по соглашениям

Если есть навигации и свойство `<Навигация>Id` (или `<Тип>Id`), EF Core строит связь сам. Для `Order → Customer` получается внешний ключ `CustomerId`, обязательный, с каскадным удалением: `("CustomerId", true, Cascade)`.

```csharp
var fk = context.Model.FindEntityType(typeof(Order))!
    .GetForeignKeys().Single(k => k.PrincipalEntityType.ClrType == typeof(Customer));
// fk.Properties.Single().Name == "CustomerId", fk.IsRequired == true, fk.DeleteBehavior == Cascade
```

Обязательность задаёт тип: `int CustomerId` — обязательная связь, `int? ManagerId` — необязательная.

## Три способа соединить объекты

```csharp
var byNavigation = new Book { Title = "A", Author = julie };
var byKey        = new Book { Title = "B", AuthorId = julie.Id };
var byCollection = new Book { Title = "C" };
julie.Books.Add(byCollection);
```

После `SaveChanges` у всех трёх один и тот же `AuthorId` (проверено). Выбирайте то, что удобнее: ключ — когда объекта-родителя в памяти нет, навигацию — когда он есть.

## Fix-up

Для объектов, которые уже отслеживаются, EF Core сам синхронизирует концы связи:

```csharp
var book = new Book { Title = "New", AuthorId = jon.Id };
context.Books.Add(book);
// jon.Books.Contains(book) == true, book.Author == jon — no query was made
```

Результат: `(True, True)`. Fix-up работает только с тем, что отслеживается: объект, не загруженный в контекст, не появится в коллекции.

## Граф целиком

`Add` родителя с новыми детьми вставляет всех и проставляет ключи: у двух книг нового автора `AuthorId` равен `author.Id` (проверено).

## Частые ошибки

- ❌ Ждать, что `customer.Orders` заполнится сама → ✅ нужен `Include` ([загрузка связанных данных](../../overview.ru.md#часть-2-продвинутые-темы)).
- ❌ Объявить внешний ключ с `int?` «чтобы не мучиться» → ✅ связь станет необязательной, а в базе появятся «сироты».
- ❌ Назвать ключ нестандартно без `HasForeignKey` → ✅ EF Core создаст второй, теневой ключ.

## Связанные материалы

- [Обзор](overview.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core](../../../csharp/modules/15-ef-core/basics.ru.md)

## Источники

- [Relationships](https://learn.microsoft.com/en-us/ef/core/modeling/relationships)
- [Foreign and principal keys](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/foreign-and-principal-keys)
- [Relationship conventions](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/conventions)
