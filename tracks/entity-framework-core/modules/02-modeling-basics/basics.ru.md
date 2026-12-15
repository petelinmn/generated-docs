---
title: "Основы моделирования: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 02-modeling-basics
part: 1
tags: [ef-core, model, conventions, fluent-api, data-annotations]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Основы моделирования: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · ORM и DbContext](../01-orm-and-dbcontext/overview.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Модель определяет, какие таблицы, столбцы, ключи и связи создаст EF Core и как он будет читать данные. Если модель описана неточно, ошибки всплывают поздно: столбец оказывается `NULL` вместо `NOT NULL`, строка получает неограниченную длину, а нужный индекс не создан. Поэтому полезно видеть результат: метод `GenerateCreateScript()` печатает схему по модели.

## Соглашения: модель без настройки

```csharp
public class Product
{
    public int Id { get; set; }                  // primary key by convention: "Id" or "<Type>Id"

    public required string Name { get; set; }    // non-nullable reference type -> NOT NULL

    public string? Description { get; set; }     // nullable reference type -> NULL

    public decimal Price { get; set; }           // value type -> NOT NULL

    public int? StockLevel { get; set; }         // nullable value type -> NULL

    public Category Category { get; set; } = null!;   // navigation, not a column

    public int CategoryId { get; set; }               // foreign key by convention: "<Navigation>Id"
}
```

На этом классе без единой настройки EF Core создаёт (фрагмент сгенерированного скрипта для SQLite):

```text
CREATE TABLE "Products" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Products" PRIMARY KEY AUTOINCREMENT,
    "Name" TEXT NOT NULL,
    "Description" TEXT NULL,
    "Price" TEXT NOT NULL,
    "StockLevel" INTEGER NULL,
    ...
    "CategoryId" INTEGER NOT NULL,
    CONSTRAINT "FK_Products_Category_CategoryId" FOREIGN KEY ("CategoryId") REFERENCES "Category" ("CategoryId") ON DELETE CASCADE
);
```

Что здесь сработало:

- **Ключ:** свойство `Id` (или `<Тип>Id`, как `CategoryId` в `Category`) становится первичным; `int` получает автоинкремент.
- **Обязательность** берётся из типа: `string` без `?` и типы значений — `NOT NULL`, `string?` и `int?` — `NULL`. Для этого в проекте должен быть включён `<Nullable>enable</Nullable>`.
- **Навигация + `CategoryId`** — внешний ключ. Обязательная связь по умолчанию каскадно удаляет зависимые строки (`ON DELETE CASCADE`).
- **Найденные сущности:** у `Category` нет своего `DbSet`, но она достижима из `Product`, поэтому попала в модель. Таблицы: `Category` (имя класса) и `Products` (имя свойства `DbSet`).

Код: [Ex01_Conventions.cs](code/Examples/Ex01_Conventions.cs).

## Атрибуты (data annotations)

Когда соглашения не подходят, настройку можно написать прямо на классе:

```csharp
[Table("books")]
public class Book
{
    [Key]
    public int BookNumber { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    [Column("isbn13", TypeName = "TEXT"), StringLength(13, MinimumLength = 13)]
    public string? Isbn { get; set; }

    [NotMapped]
    public string Label => $"{Title} ({Isbn})";
}
```

Основное: `[Key]`, `[Required]`, `[MaxLength]`, `[Table]`, `[Column]`, `[NotMapped]`. Минус атрибутов — домен зависит от пространств имён `System.ComponentModel.DataAnnotations`. Код: [Ex03_DataAnnotations.cs](code/Examples/Ex03_DataAnnotations.cs).

## Fluent API

Fluent API — вызовы `ModelBuilder` в методе `OnModelCreating`. Он умеет всё, что умеют атрибуты, и больше:

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Book>(book =>
    {
        book.ToTable("books");
        book.HasKey(b => b.BookNumber);
        book.Property(b => b.Title).HasMaxLength(200).IsRequired();
        book.HasIndex(b => b.Isbn).IsUnique();
    });
}
```

Для большого числа сущностей настройку выносят в классы конфигурации — см. [продвинутую теорию](advanced.ru.md#классы-конфигурации).

## Что выбрать

| Способ | Когда |
|---|---|
| Соглашения | всё, что они делают правильно |
| Атрибуты | простые случаи, когда зависимость домена от пространства имён не мешает |
| Fluent API | индексы, составные ключи, точность, значения по умолчанию, всё нестандартное |

## Ошибки новичка

- ❌ Забыть ключ у сущности → ✅ `InvalidOperationException: The entity type 'A' requires a primary key to be defined...`; добавьте свойство `Id` или `HasKey`, а для сущности без ключа — `HasNoKey` (отдельная тема).
- ❌ Не включить nullable-контекст → ✅ без `<Nullable>enable</Nullable>` все ссылочные типы считаются допускающими `null`, и `string` даст столбец `NULL`.
- ❌ Настраивать то, что делает соглашение → ✅ смотрите `GenerateCreateScript()`, прежде чем добавлять настройку.
- ❌ Ожидать, что `[MaxLength]` проверит ввод → ✅ он влияет на схему и на `SaveChanges` не валидирует значения; проверка вводимых данных — отдельный слой.

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [C# · Типы и переменные](../../../csharp/modules/02-types-and-variables/overview.ru.md)
- [SQL: схема и ограничения](../../../sql/overview.ru.md)

## Источники

- [Creating and Configuring a Model](https://learn.microsoft.com/en-us/ef/core/modeling/)
- [Entity Properties](https://learn.microsoft.com/en-us/ef/core/modeling/entity-properties)
- [Keys](https://learn.microsoft.com/en-us/ef/core/modeling/keys)
