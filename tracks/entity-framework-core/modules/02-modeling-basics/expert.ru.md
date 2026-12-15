---
title: "Основы моделирования: экспертная теория"
lang: ru
track: entity-framework-core
kind: module
doc: expert
slug: 02-modeling-basics
part: 1
tags: [ef-core, model, conventions, fluent-api, data-annotations, interview]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Основы моделирования: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Модель строится один раз для типа контекста (см. [модуль 01](../01-orm-and-dbcontext/expert.ru.md#под-капотом)) в несколько проходов:

```mermaid
flowchart LR
    A["Обнаружение<br/>DbSet и навигации"] --> B["Соглашения<br/>ключи, имена, nullable"]
    B --> C["Атрибуты<br/>data annotations"]
    C --> D["Fluent API<br/>OnModelCreating"]
    D --> E["Финализация<br/>проверки и IModel"]
```

- **Соглашения** — набор классов `IConvention`, которые реагируют на события построителя модели («добавлена сущность», «добавлено свойство»). Они же читают атрибуты.
- Каждое значение в модели помнит свой **источник конфигурации** (convention, data annotation, explicit). Более сильный источник перезаписывает более слабый, а слабый не может перезаписать сильный — отсюда приоритет «соглашение → атрибут → Fluent API».
- На финализации модель проверяется (например, у сущности есть ключ) и превращается в неизменяемую `IModel`, которая кэшируется.
- Для отладки: `context.GetService<IDesignTimeModel>().Model.ToDebugString()` выводит модель вместе со всеми настройками.

## Справочник

### Что выводят соглашения

| Что | Правило |
|---|---|
| Ключ | свойство `Id` или `<Тип>Id`, без учёта регистра |
| Таблица | имя свойства `DbSet`, иначе имя класса |
| Столбец | имя свойства |
| Обязательность | `string` без `?` и типы значений — `NOT NULL`; `string?`, `int?` — `NULL` (при включённых nullable-типах) |
| Внешний ключ | `<Навигация>Id`, `<Тип>Id` или `<Навигация><Ключ>` |
| Тип столбца | по CLR-типу и провайдеру |
| Свойства | публичные с `get` и `set`; без `set` — не отображаются |
| Каскадное удаление | включено для обязательных связей |

### Атрибуты

| Атрибут | Эффект |
|---|---|
| `[Key]` | ключ |
| `[Required]` | `NOT NULL` |
| `[MaxLength(n)]`, `[StringLength(n)]` | максимальная длина |
| `[Column("name", TypeName = "...")]` | имя и тип столбца |
| `[Table("name")]` | имя таблицы |
| `[NotMapped]` | исключить свойство или тип |
| `[Precision(p, s)]` | точность `decimal` |
| `[DatabaseGenerated(...)]` | кто генерирует значение |
| `[Index(...)]`, `[Owned]`, `[Keyless]`, `[ForeignKey]`, `[InverseProperty]` | индексы, owned-типы, без ключа, связи |

### Основные методы Fluent API

| Метод | Назначение |
|---|---|
| `Entity<T>()`, `ApplyConfiguration`, `ApplyConfigurationsFromAssembly` | выбор сущности и подключение конфигураций |
| `ToTable`, `ToView`, `HasNoKey` | таблица, представление, сущность без ключа |
| `HasKey`, `HasAlternateKey` | ключи |
| `Property(...).HasMaxLength / IsRequired / HasPrecision / HasColumnName / HasColumnType` | свойства |
| `HasDefaultValue`, `HasDefaultValueSql`, `HasComputedColumnSql` | значения, генерируемые базой |
| `ValueGeneratedOnAdd / OnAddOrUpdate / Never` | источник значения |
| `HasIndex(...).IsUnique().HasFilter(...)` | индексы |
| `Ignore` | исключить свойство или тип |
| `HasConversion` | преобразование значения (модуль 11) |
| `HasOne / HasMany / WithOne / WithMany` | связи (модуль 05) |

## Подвохи

### Подвох 1. Fluent API перекрывает атрибут

```csharp
[Required, MaxLength(200)] public string Title { get; set; } = "";
// OnModelCreating: modelBuilder.Entity<Book>().Property(b => b.Title).HasMaxLength(50);
```

Результат (из запуска): `(200, 50)` — длина по атрибуту и длина после Fluent API. Победил Fluent API; атрибут молча проигнорирован.

### Подвох 2. Имя таблицы зависит от наличия `DbSet`

Результат запуска для `ConventionsContext`: таблицы `Category,Products`. У `Product` есть `DbSet<Product> Products`, поэтому таблица множественная; `Category` достигнута только по навигации, поэтому её таблица названа по классу — в единственном числе.

### Подвох 3. Точность `decimal` в SQLite не видна

`HasPrecision(18, 2)` попадает в метаданные модели, но в скрипте SQLite столбец остаётся `TEXT NOT NULL DEFAULT '100.0'`: SQLite хранит `decimal` как текст. Точность действует на SQL Server и PostgreSQL (`decimal(18,2)`/`numeric(18,2)`) — проверяйте на реальной СУБД, а не на SQLite.

### Подвох 4. Значение по умолчанию и `bool`

```csharp
modelBuilder.Entity<Feat>().Property(x => x.Enabled).HasDefaultValue(true);
var f = new Feat { Name = "x", Enabled = false };   // false is the CLR default for bool
```

В старых версиях EF Core явное `false` терялось: оно совпадало со значением по умолчанию CLR, и подставлялся `true` из базы. В современных версиях EF Core в качестве «сентинела» берёт само значение по умолчанию из модели. Результат запуска на EF Core 11: после `SaveChanges` и после перезагрузки `Enabled == False`. Для `bool?` результат тот же.

### Подвох 5. Сущность без ключа

Результат: `InvalidOperationException: The entity type 'A' requires a primary key to be defined. If you intended to use a keyless entity type, call 'HasNoKey' in 'OnModelCreating'...`. Ошибка бросается при первом обращении к модели, а не при `SaveChanges`.

### Подвох 6. Дубликат составного ключа ловится по-разному

В одном контексте — `InvalidOperationException` уже на `Add` (трекер видит конфликт). В другом — `DbUpdateException` на `SaveChanges`. Проверка «такой строки нет» перед `Add` не защитит от гонки; единственная надёжная защита — ограничение в базе.

## Чек-лист code review

- [ ] У каждой сущности явный ключ; составные и альтернативные ключи настроены намеренно.
- [ ] Обязательность, длины строк и точность `decimal` заданы, а не оставлены по умолчанию.
- [ ] Настройки собраны в `IEntityTypeConfiguration<T>`, а не разбросаны по `OnModelCreating`.
- [ ] Индексы и уникальность выражены в модели, а не только в базе.
- [ ] Нет «магии» соглашений там, где результат неочевиден: имя таблицы и столбца проверено по `ToDebugString()`.

## Компромиссы и альтернативы

| Решение | Плюс | Минус |
|---|---|---|
| Только соглашения | минимум кода | неявная схема, легко пропустить `NULL` и длины |
| Атрибуты | настройка рядом со свойством | домен знает про EF/DataAnnotations |
| Fluent API | вся настройка в одном месте, максимум возможностей | дальше от класса |
| Compiled model | быстрый старт (AOT) | нужна перегенерация при изменении модели |

## Вопросы с собеседований

**1. Какие три способа настройки модели есть в EF Core и как они соотносятся?**

<details><summary>Ответ</summary>

Соглашения, атрибуты (data annotations) и Fluent API. Приоритет растёт в этом порядке: Fluent API переопределяет атрибуты, атрибуты — соглашения (проверено: `(200, 50)`).

</details>

**2. Как EF Core выбирает первичный ключ?**

<details><summary>Ответ</summary>

По соглашению это свойство `Id` или `<Тип>Id` (регистр не учитывается). Иначе — `[Key]` или `HasKey`. Без ключа модель не строится: `The entity type 'A' requires a primary key to be defined`.

</details>

**3. Чем определяется, `NOT NULL` столбец или `NULL`?**

<details><summary>Ответ</summary>

Типом CLR при включённых nullable-типах: `string` и типы значений — `NOT NULL`, `string?` и `int?` — `NULL`. Переопределяется `IsRequired` или `[Required]`.

</details>

**4. Как называется таблица сущности, у которой нет своего `DbSet`?**

<details><summary>Ответ</summary>

По имени класса, в единственном числе. Для сущностей с `DbSet` — по имени свойства (`Products`). Проверено: `Category,Products`.

</details>

**5. Что делает `ApplyConfigurationsFromAssembly`?**

<details><summary>Ответ</summary>

Находит в сборке все классы `IEntityTypeConfiguration<T>` и применяет их. Принимает необязательный предикат для отбора.

</details>

**6. Когда EF Core подставит значение по умолчанию из базы?**

<details><summary>Ответ</summary>

Когда свойство при добавлении содержит значение по умолчанию CLR-типа (для `decimal` — `0`). После `SaveChanges` сгенерированное значение читается обратно в объект (проверено: `(0, 100, 100)`).

</details>

**7. (Подвох) Почему `HasPrecision(18, 2)` не видно в скрипте SQLite?**

<details><summary>Ответ</summary>

SQLite хранит `decimal` как `TEXT`, и в скрипте тип столбца не меняется. Точность попадёт в схему SQL Server и PostgreSQL.

</details>

**8. (Подвох) Что произойдёт при `Add` двух сущностей с одинаковым составным ключом?**

<details><summary>Ответ</summary>

В одном контексте — `InvalidOperationException` сразу на `Add`. В разных — `DbUpdateException` на `SaveChanges` от базы. Защита — ограничение `PRIMARY KEY` в самой базе.

</details>

**9. Когда `Guid`-ключ получает значение?**

<details><summary>Ответ</summary>

При `Add`, на клиенте, до `SaveChanges` (проверено: `(True, True)`). `int`-ключ получает значение только после `SaveChanges` (`0 → 1`).

</details>

**10. Чем альтернативный ключ отличается от уникального индекса?**

<details><summary>Ответ</summary>

Альтернативный ключ (`HasAlternateKey`) — это уникальное ограничение, которое EF Core считает ключом: на него можно настроить внешний ключ (`HasPrincipalKey`). Уникальный индекс такой роли не играет. В схеме это `UNIQUE`-ограничение (`AK_Devices_Serial`).

</details>

**11. Какое свойство не отобразится в модели по соглашению?**

<details><summary>Ответ</summary>

Свойство без `set` (в том числе вычисляемое только с `get`), а также статическое; их же исключают `[NotMapped]` и `Ignore`.

</details>

**12. Зачем выносить настройку в классы `IEntityTypeConfiguration<T>`?**

<details><summary>Ответ</summary>

Чтобы `OnModelCreating` не разрастался, настройка лежала рядом с сущностью и подключалась одной строкой. Ещё это позволяет держать настройку вне доменных классов.

</details>

## Шпаргалка

```text
Приоритет      соглашение < атрибут < Fluent API
Ключ           Id | <Тип>Id | [Key] | HasKey | HasAlternateKey
NULL?          string? / int? → NULL; string / int → NOT NULL
Таблица        имя DbSet, иначе имя класса
Значение       HasDefaultValue / HasDefaultValueSql; читается обратно после SaveChanges
Guid           создаётся при Add; int — после SaveChanges
Посмотреть     GenerateCreateScript(), context.Model, ToDebugString()
```

## Связанные материалы

- [Обзор модуля](overview.ru.md), [базовая](basics.ru.md), [продвинутая](advanced.ru.md)
- [C# · EF Core, экспертная теория](../../../csharp/modules/15-ef-core/expert.ru.md)
- [01 · ORM и DbContext, экспертная теория](../01-orm-and-dbcontext/expert.ru.md)

## Источники

- [Creating and Configuring a Model](https://learn.microsoft.com/en-us/ef/core/modeling/)
- [Model building conventions](https://learn.microsoft.com/en-us/ef/core/modeling/bulk-configuration)
- [Generated Values](https://learn.microsoft.com/en-us/ef/core/modeling/generated-properties)
- [Keyless Entity Types](https://learn.microsoft.com/en-us/ef/core/modeling/keyless-entity-types)
