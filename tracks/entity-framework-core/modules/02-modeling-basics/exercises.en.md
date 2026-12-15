---
title: "Exercises: modelling basics"
lang: en
track: entity-framework-core
kind: module
doc: exercises
slug: 02-modeling-basics
part: 1
tags: [ef-core, model, conventions]
status: draft
updated: 2026-12-15
---

# Exercises: modelling basics

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers; they are also runnable in [code/Solutions/](code/Solutions/), and their tests are in [code/Tests/](code/Tests/).

## 1. 🟢 An author with attributes

**Task:** describe an `Author` entity (`Id`, `Name`, `Bio`) so that `Name` is required and at most 80 characters, and `Bio` allows `NULL`. Use attributes.

**Expected result:** the schema has `"Name" TEXT NOT NULL`, `"Bio" TEXT NULL`; the model reports `(False, 80)` for `Name` and `(True, null)` for `Bio`.

<details><summary>Hint</summary>

`[Required, MaxLength(80)]` on `Name`; `string?` on `Bio`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 A publisher with the Fluent API

**Task:** for `Publisher` (`PublisherId`, `Name`, `Country`, `Website`) configure in an `IEntityTypeConfiguration` class: the table `publishers`, `Name` up to 120, `Country` fixed at 2 characters, a unique pair `(Name, Country)`, `Website` is not stored.

**Expected result:** the script has the table `"publishers"` and `CREATE UNIQUE INDEX "IX_publishers_Name_Country"`, with no `Website` column.

<details><summary>Hint</summary>

`ToTable`, `HasMaxLength`, `IsFixedLength`, `HasIndex(p => new { p.Name, p.Country }).IsUnique()`, `Ignore`.

</details>

<details><summary>Solution</summary>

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

Plugging in: `modelBuilder.ApplyConfiguration(new PublisherConfiguration())`.

</details>

## 3. 🟡 A link table with a composite key

**Task:** a student's enrolment in a course is described: `Enrollment` (`StudentId`, `CourseId`, `EnrolledOn`). Make the pair `(StudentId, CourseId)` the primary key.

**Expected result:** the script has `CONSTRAINT "PK_Enrollments" PRIMARY KEY ("StudentId", "CourseId")`.

<details><summary>Hint</summary>

`modelBuilder.Entity<Enrollment>().HasKey(e => new { e.StudentId, e.CourseId })`: the convention does not infer a composite key itself.

</details>

<details><summary>Solution</summary>

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.ApplyConfiguration(new PublisherConfiguration());
    modelBuilder.Entity<Enrollment>().HasKey(e => new { e.StudentId, e.CourseId });
}
```

</details>

## 4. 🔴 Reading the model

**Task:** write a method `Describe(string entity, string property)` that returns `(IsNullable, MaxLength)` of a property from the model.

**Expected result:** `Describe("Author", "Name")` → `(False, 80)`; `Describe("Author", "Bio")` → `(True, null)`.

<details><summary>Hint</summary>

`context.Model.GetEntityTypes().Single(e => e.ClrType.Name == entity).FindProperty(property)`, then `IsNullable` and `GetMaxLength()`.

</details>

<details><summary>Solution</summary>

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

File: [Solutions.cs](code/Solutions/Solutions.cs).

</details>
