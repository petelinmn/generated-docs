---
title: "Mapperly: advanced"
lang: en
track: csharp
kind: library
doc: advanced
slug: mapperly
part: 2
tags: [mapperly, enum-mapping, queryable-projection, nullable, ef-core]
versions: ".NET 11, C# 15; Riok.Mapperly 4.3.1"
status: verified
updated: 2026-12-30
---

# Mapperly: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md). **Time:** ~45 min.

## Enums

For enums Mapperly maps **by value** by default:

```csharp
public partial StatusText StatusToText(Status s);
// generated: return (StatusText)s;
```

Verified: it was generated as the cast `(StatusText)s`. If the order/numbers of the values in two enums differ, the result will be wrong with no error. To map by name:

```csharp
[MapEnum(EnumMappingStrategy.ByName)]
public partial StatusText StatusToText(Status s);
```

With `ByName` the generator builds a `switch` over the names and throws `ArgumentOutOfRangeException` for an unknown value. `ByValueCheckDefined` copies the number but checks that the target enum declares it: `(Status)7` gives the same exception. Name matching is case-sensitive by default (`IgnoreCase = false`).

## Projections for `IQueryable`

```csharp
public partial IQueryable<OrderDto> Project(IQueryable<Order> q);
```

The generator builds a `Select` expression with an object initializer — the provider (EF Core) translates it to SQL, selecting only the needed columns:

```csharp
q => q.Select(x => new OrderDto { Id = x.Id, CustomerName = x.Customer.Name, Status = x.Status, Total = x.Total })
```

Verified: the projection works (`Customer.Name` → `CustomerName`), and the nested-path settings were taken from the existing method `ToDto`. **A gotcha:** hanging `[MapProperty]`/`[MapperIgnore…]` directly on the projection method gives the warning `RMG065` ("Cannot configure an object mapping on a queryable projection mapping, apply the configurations to an object mapping method instead") — configure the object method, and the projection uses it.

With EF Core and SQLite such a projection is translated into one query that reads only the needed columns:

```sql
SELECT "o"."Id", "c"."Name" AS "CustomerName", "o"."Status", "o"."Total"
FROM "Orders" AS "o"
INNER JOIN "Customer" AS "c" ON "o"."CustomerId" = "c"."Id"
```

## Reverse mapping and `null`

```csharp
public partial Order FromDto(OrderDto d);                 // reverse mapping needs its own method
public partial OrderDto? ToDtoOrNull(Order? o);           // nullable source -> null result
```

Verified: a `null` source returns `null`. The reverse direction is a separate method with its own ignores (`CustomerName` and others are marked `MapperIgnoreSource`/`MapperIgnoreTarget`).

## Custom conversions

A method in the mapper with a suitable signature (from `A` to `B`) is used by Mapperly automatically for all properties of those types. This is how non-standard rules (formats, value objects) are plugged in.

```csharp
[MapProperty(nameof(Price.Code), nameof(PriceDto.Code), Use = nameof(Up))]
public partial PriceDto Map(Price p);

[UserMapping(Default = false)]                        // only where Use names it
private string Up(string s) => s.ToUpperInvariant();

private string Money(decimal d) => $"${d}";           // picked up for every decimal -> string
```

For `Price { Amount = 5, Code = "a" }` the result is `Amount = "$5"`, `Code = "A"`.

## Mapper configuration

`[Mapper]` accepts settings: the enum strategy, `PropertyNameMappingStrategy` (name case), `UseDeepCloning`, `RequiredMappingStrategy`. The "severity" of diagnostics can be raised to errors in `.editorconfig` — for example turn `RMG020` into a build error.

The line `dotnet_diagnostic.RMG020.severity = error` in `.editorconfig` makes a build with an unmapped member fail.

## Dependency injection

A mapper is an ordinary stateless class: register it as a singleton (`AddSingleton<OrderMapper>()`) or create it statically.

## Best practices

| Rule | Why |
|---|---|
| A mapper without logic and side effects | predictability |
| Warnings as errors | do not forget fields |
| Projections for reading from the DB | only the needed columns are selected |
| enum — an explicit strategy | by value silently breaks |
| Separate methods there/back | different rules and ignores |
| The generated-code folder outside compilation | no CS0757 |

## Related materials

- Back: [basics](basics.en.md). Next: [expert](expert.en.md).
- [15 · EF Core](../../modules/15-ef-core/overview.en.md) — translating projections.
- [Pagination and filtering](../../recipes/pagination-filtering/overview.en.md) — projections in an API.
- [Dapper](../dapper/overview.en.md) — a query result into objects.

## Sources

- [Mapperly: Enum mapping](https://mapperly.riok.app/docs/configuration/enum/)
- [Mapperly: Queryable projections](https://mapperly.riok.app/docs/configuration/queryable-projections/)
- [Mapperly: User implemented mappings](https://mapperly.riok.app/docs/configuration/user-implemented-methods/)
