---
title: "Связи между сущностями: продвинутая теория"
lang: ru
track: entity-framework-core
kind: module
doc: advanced
slug: 05-relationships
part: 1
tags: [ef-core, relationships, cascade-delete, one-to-one, many-to-many, self-reference]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Связи между сущностями: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Код: [Ex04_DeleteBehavior.cs](code/Examples/Ex04_DeleteBehavior.cs), [Ex05_ManyToMany.cs](code/Examples/Ex05_ManyToMany.cs), [Ex06_Loading.cs](code/Examples/Ex06_Loading.cs).

## Поведение при удалении

`OnDelete` решает, что будет с зависимыми при удалении главной сущности.

| Значение | Что происходит |
|---|---|
| `Cascade` | зависимые удаляются (по умолчанию для обязательной связи) |
| `Restrict` | удаление главной блокируется, если есть зависимые |
| `SetNull` | внешний ключ зависимых становится `NULL` (нужен `int?`) |
| `ClientSetNull` | по умолчанию для необязательной связи: обнуляет только отслеживаемые зависимые, в базе ограничение без каскада |
| `NoAction`, `ClientCascade`, `ClientNoAction` | редкие варианты, где часть работы остаётся клиенту |

Примеры из кода (проверено):

- Удаление клиента Ada в магазине — каскад: остаётся `(2 клиента, 3 заказа, 4 строки)`; заказы и их строки удалены.
- `Restrict` на `Book → Author`: удаление автора с книгами даёт `DbUpdateException`, в базе по-прежнему 2 автора.
- `SetNull` на `Employee → Manager`: удаление начальника оставляет двух сотрудников без менеджера: `(2, 2)`.
- Каскад работает на уровне базы: даже если заказы не были загружены в контекст, после удаления клиента Linus его заказов нет (`0`).

```csharp
modelBuilder.Entity<Book>()
    .HasOne(b => b.Author).WithMany(a => a.Books)
    .HasForeignKey(b => b.AuthorId)
    .OnDelete(DeleteBehavior.Restrict);
```

## Один к одному

Зависимая сторона (`AuthorProfile`) хранит ключ `AuthorId`; на него создаётся уникальный индекс — `IsUnique == true`. Автор без профиля допустим (`Profile == null`).

Если зависимая сторона не очевидна (оба класса с навигациями и без ключей), укажите её явно: `HasOne(...).WithOne(...).HasForeignKey<AuthorProfile>(p => p.AuthorId)`.

## Многие ко многим

Две коллекции дают связь без явной соединительной сущности:

```csharp
public List<Tag> Tags { get; set; } = [];     // in Book
public List<Book> Books { get; set; } = [];   // in Tag
```

- Таблица называется `BookTag`, столбцы — `BooksId` и `TagsId`.
- Запрос идёт через навигацию, таблица не упоминается: `books.Where(b => b.Tags.Any(t => t.Name == "dotnet"))` → `C# in Depth`, `EF Core in Action`.
- `book.Tags.Add(tag)` вставляет одну строку соединения: `(5, 6)`.
- Удаление тега удаляет и его строки соединения: `(5, 3)` — две строки тега `data`.

Если в связи нужны собственные данные (дата, количество), делайте явную сущность и две связи «один ко многим» — как `OrderLine` между `Order` и `Product`.

## Самоссылка

`Employee.Manager` / `Employee.Reports` — связь сущности с собой. `ManagerId` типа `int?` позволяет корню (начальнику) не иметь менеджера. Запрос `Select(e => e.Name + ":" + (e.Manager == null ? "-" : e.Manager.Name))` даёт `Ann:Boss`, `Bob:Boss`, `Boss:-`: необязательная навигация транслируется в `LEFT JOIN`, и строки без менеджера не теряются.

## Чтение связанных данных

- Без `Include` коллекция пуста: `(0, 2)` — до и после `Include` у Ada.
- `Include(c => c.Orders.Where(o => o.Status != OrderStatus.New))` загружает только подходящие заказы: у Linus один.

## Частые ошибки

- ❌ Полагаться на каскад по умолчанию → ✅ для денег, заказов и аудита ставьте `Restrict`.
- ❌ Добавить вторую зависимую сторону в «один к одному» в том же контексте и ждать ошибки → ✅ см. подвохи в [экспертной теории](expert.ru.md).
- ❌ Моделировать связь с атрибутами неявным многие-ко-многим → ✅ нужна явная сущность.

## Связанные материалы

- [Обзор](overview.ru.md), [базовая](basics.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, продвинутая теория](../../../csharp/modules/15-ef-core/advanced.ru.md)

## Источники

- [Cascade Delete](https://learn.microsoft.com/en-us/ef/core/saving/cascade-delete)
- [One-to-one relationships](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/one-to-one)
- [Many-to-many relationships](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/many-to-many)
