---
title: "Упражнения: основы моделирования"
lang: ru
track: entity-framework-core
kind: module
doc: exercises
slug: 02-modeling-basics
part: 1
tags: [ef-core, model, conventions]
status: draft
updated: 2026-12-15
---

# Упражнения: основы моделирования

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами; они же запускаются из [code/Solutions/](code/Solutions/), а тесты к ним лежат в [code/Tests/](code/Tests/).

## 1. 🟢 Автор с атрибутами

**Задача:** опишите сущность `Author` (`Id`, `Name`, `Bio`) так, чтобы `Name` был обязательным и не длиннее 80 символов, а `Bio` допускала `NULL`. Используйте атрибуты.

**Ожидаемый результат:** в схеме `"Name" TEXT NOT NULL`, `"Bio" TEXT NULL`; модель сообщает `(False, 80)` для `Name` и `(True, null)` для `Bio`.

<details><summary>Подсказка</summary>

`[Required, MaxLength(80)]` на `Name`; `string?` у `Bio`.

</details>

<details><summary>Решение</summary>

```csharp
public class Author
{
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string Name { get; set; } = "";

    public string? Bio { get; set; }
}
```

</details>

## 2. 🟡 Издатель через Fluent API

**Задача:** для `Publisher` (`PublisherId`, `Name`, `Country`, `Website`) настройте в классе `IEntityTypeConfiguration`: таблица `publishers`, `Name` до 120, `Country` — фиксированные 2 символа, уникальная пара `(Name, Country)`, `Website` в таблицу не попадает.

**Ожидаемый результат:** в скрипте таблица `"publishers"` и `CREATE UNIQUE INDEX "IX_publishers_Name_Country"`, столбца `Website` нет.

<details><summary>Подсказка</summary>

`ToTable`, `HasMaxLength`, `IsFixedLength`, `HasIndex(p => new { p.Name, p.Country }).IsUnique()`, `Ignore`.

</details>

<details><summary>Решение</summary>

```csharp
public class PublisherConfiguration : IEntityTypeConfiguration<Publisher>
{
    public void Configure(EntityTypeBuilder<Publisher> builder)
    {
        builder.ToTable("publishers");
        builder.Property(p => p.Name).HasMaxLength(120);
        builder.Property(p => p.Country).HasMaxLength(2).IsFixedLength();
        builder.HasIndex(p => new { p.Name, p.Country }).IsUnique();
        builder.Ignore(p => p.Website);
    }
}
```

Подключение: `modelBuilder.ApplyConfiguration(new PublisherConfiguration())`.

</details>

## 3. 🟡 Таблица связи с составным ключом

**Задача:** описано зачисление студента на курс: `Enrollment` (`StudentId`, `CourseId`, `EnrolledOn`). Сделайте пару `(StudentId, CourseId)` первичным ключом.

**Ожидаемый результат:** в скрипте `CONSTRAINT "PK_Enrollments" PRIMARY KEY ("StudentId", "CourseId")`.

<details><summary>Подсказка</summary>

`modelBuilder.Entity<Enrollment>().HasKey(e => new { e.StudentId, e.CourseId })`: соглашение составной ключ само не выводит.

</details>

<details><summary>Решение</summary>

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.ApplyConfiguration(new PublisherConfiguration());
    modelBuilder.Entity<Enrollment>().HasKey(e => new { e.StudentId, e.CourseId });
}
```

</details>

## 4. 🔴 Прочитать модель

**Задача:** напишите метод `Describe(string entity, string property)`, который возвращает из модели `(IsNullable, MaxLength)` свойства.

**Ожидаемый результат:** `Describe("Author", "Name")` → `(False, 80)`; `Describe("Author", "Bio")` → `(True, null)`.

<details><summary>Подсказка</summary>

`context.Model.GetEntityTypes().Single(e => e.ClrType.Name == entity).FindProperty(property)`, затем `IsNullable` и `GetMaxLength()`.

</details>

<details><summary>Решение</summary>

```csharp
public static (bool nullable, int? maxLength) Describe(string entity, string property)
{
    using var connection = new SqliteConnection("DataSource=:memory:");
    connection.Open();
    using SchoolContext context = Create(connection);
    var p = context.Model.GetEntityTypes().Single(e => e.ClrType.Name == entity).FindProperty(property)!;
    return (p.IsNullable, p.GetMaxLength());
}
```

Файл: [Solutions.cs](code/Solutions/Solutions.cs).

</details>
