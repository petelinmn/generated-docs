---
title: "Квиз: основы моделирования"
lang: ru
track: entity-framework-core
kind: module
doc: quiz
slug: 02-modeling-basics
part: 1
tags: [ef-core, model, conventions]
status: draft
updated: 2026-12-15
---

# Квиз: основы моделирования

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой столбец получит `NULL`?

```csharp
public required string Name { get; set; }
public string? Description { get; set; }
public decimal Price { get; set; }
public int? StockLevel { get; set; }
```

- A) `Name` и `Price`
- B) `Description` и `StockLevel`
- C) только `Description`
- D) все четыре

<details><summary>Ответ</summary>

**B.** При включённых nullable-типах `string?` и `int?` дают `NULL`, а `string` и `decimal` — `NOT NULL`.
→ [Базовая теория](basics.ru.md#соглашения-модель-без-настройки)

</details>

## 2. 🟢 Что бросит EF Core, если у сущности нет ключа?

- A) `NullReferenceException` при `SaveChanges`
- B) `InvalidOperationException` при построении модели
- C) ничего: ключ создастся автоматически
- D) `DbUpdateException`

<details><summary>Ответ</summary>

**B.** `The entity type 'A' requires a primary key to be defined...` — при первом обращении к модели. Для сущностей без ключа есть `HasNoKey`.
→ [Базовая теория](basics.ru.md#типичные-ошибки-новичков)

</details>

## 3. 🟢 Какие свойства считаются ключом по соглашению?

- [ ] A) `Id`
- [ ] B) `ProductId` в классе `Product`
- [ ] C) `Key`
- [ ] D) `PK`

<details><summary>Ответ</summary>

**A, B.** Соглашение — `Id` или `<Тип>Id` без учёта регистра. `Key` и `PK` нужно помечать `[Key]` или `HasKey`.
→ [Базовая теория](basics.ru.md#соглашения-модель-без-настройки)

</details>

## 4. 🟢 Как называется таблица сущности `Category`, у которой нет `DbSet`?

- A) `Categories`
- B) `Category`
- C) `Categorys`
- D) таблицы не будет

<details><summary>Ответ</summary>

**B.** Сущность достижима по навигации и попадает в модель; без `DbSet` таблица называется по имени класса.
→ [Базовая теория](basics.ru.md#соглашения-модель-без-настройки)

</details>

## 5. 🟡 Что окажется в модели?

```csharp
[Required, MaxLength(200)] public string Title { get; set; } = "";
// OnModelCreating:
modelBuilder.Entity<Book>().Property(b => b.Title).HasMaxLength(50);
```

- A) 200
- B) 50
- C) ошибка: конфликт настроек
- D) без ограничения

<details><summary>Ответ</summary>

**B.** Fluent API сильнее атрибута. Проверено запуском: `(200, 50)` — до и после Fluent API.
→ [Продвинутая теория](advanced.ru.md#кто-главнее-соглашение-атрибут-или-fluent-api)

</details>

## 6. 🟡 Что выведет код?

```csharp
var device = new Device { Serial = "SN-1" };      // Guid Id
bool emptyBefore = device.Id == Guid.Empty;
context.Devices.Add(device);
Console.WriteLine((emptyBefore, device.Id != Guid.Empty));
```

<details><summary>Ответ</summary>

```text
(True, True)
```

`Guid`-ключ EF Core создаёт при `Add`, ещё до `SaveChanges`. У `int`-ключа значение появится только после `SaveChanges`.
→ [Продвинутая теория](advanced.ru.md#виды-ключей)

</details>

## 7. 🟡 Выберите верные утверждения о значениях по умолчанию

- [ ] A) `HasDefaultValue(100m)` создаёт `DEFAULT` в схеме
- [ ] B) значение применяется, если свойство содержит CLR-default
- [ ] C) после `SaveChanges` объект остаётся со старым значением `0`
- [ ] D) `HasDefaultValueSql` задаёт выражение на стороне базы

<details><summary>Ответ</summary>

**A, B, D.** C неверно: EF Core читает сгенерированное значение обратно (`(0, 100, 100)`).
→ [Продвинутая теория](advanced.ru.md#значения-по-умолчанию)

</details>

## 8. 🟡 Что произойдёт?

```csharp
context.OrderLines.Add(new OrderLine { OrderId = 1, LineNumber = 1, Sku = "A" });
context.SaveChanges();
context.OrderLines.Add(new OrderLine { OrderId = 1, LineNumber = 1, Sku = "C" });
```

- A) `DbUpdateException` на `Add`
- B) `InvalidOperationException` на `Add`
- C) строка обновится
- D) ничего, ошибка будет на `SaveChanges`

<details><summary>Ответ</summary>

**B.** Первая строка всё ещё отслеживается этим контекстом; трекер видит второй экземпляр с тем же составным ключом и бросает исключение сразу. `DbUpdateException` был бы в другом контексте, на `SaveChanges`.
→ [Продвинутая теория](advanced.ru.md#виды-ключей)

</details>

## 9. 🔴 Найдите проблему

```csharp
modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
// Tests run on SQLite and pass; production runs on SQL Server.
```

<details><summary>Ответ</summary>

SQLite хранит `decimal` как `TEXT` и не показывает точность в скрипте. Поведение округления и ограничения `decimal(18,2)` проявятся только на SQL Server. Нужны проверки на реальной СУБД (Testcontainers) или хотя бы просмотр сгенерированной миграции для боевого провайдера.
→ [Экспертная теория](expert.ru.md#подвох-3-точность-decimal-в-sqlite-не-видна)

</details>

## 10. 🔴 Открытый вопрос

Когда выбирать атрибуты, а когда Fluent API?

<details><summary>Ключевые пункты ответа</summary>

- Атрибуты проще и стоят рядом со свойством, но привязывают домен к `System.ComponentModel.DataAnnotations`.
- Fluent API умеет больше (индексы, составные ключи, значения по умолчанию, точность, конвертеры) и держит настройку вне домена.
- Приоритет: Fluent API перекрывает атрибут, который перекрывает соглашение.
- Практика: соглашения по умолчанию, настройки в `IEntityTypeConfiguration<T>`; атрибуты — если команда выбрала такой стиль.

→ [Экспертная теория](expert.ru.md#компромиссы-и-альтернативы)

</details>
