---
title: "System.Text.Json: basics"
lang: en
track: csharp
kind: module
doc: basics
slug: 12c-system-text-json
part: 2
tags: [json,serialization,system-text-json,source-generators]
versions: ".NET 11, C# 15 (code verified by running on .NET 10 SDK, C# 14)"
status: verified
updated: 2026-12-30
---

# System.Text.Json: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [records](../05-interfaces-structs-records/basics.en.md), [collections](../06-collections-and-generics/basics.en.md) · **Time:** ~1.5 h

## What this module is about

Programs exchange data in the text format **JSON** (JavaScript Object Notation): an object is written as `{"id":7,"customer":"Ada"}`. Web APIs accept and return JSON, and configuration and message queues often store it too. A C# object has to be turned into such text (**serialization**) and back (**deserialization**).

Two things from earlier modules are needed: [records](../05-interfaces-structs-records/basics.en.md) (a short way to describe an immutable data type) and [collections](../06-collections-and-generics/basics.en.md). The `System.Text.Json` library is built into .NET and is what [ASP.NET Core](../14-aspnet-core-minimal-api/overview.en.md) uses.

By the end of the module the reader can:

- serialize and deserialize an object in one line of code;
- configure property names, enums and letter case;
- predict what happens to extra, missing and `null` values;
- tell a JSON format error from a "silent" substitution of a default value.

## Mapping between JSON and C# types

JSON knows only six kinds of values: an object (a set of "key: value" pairs), an array, a string, a number, `true`/`false` and `null`. It has no "date", "enum" or "decimal" types, so the serializer agrees on a representation by itself. That is the source of most surprises.

| C# | JSON | Note |
|---|---|---|
| class, record | object | keys are the public property names |
| `List<T>`, array | array | order is preserved |
| `Dictionary<string, T>` | object | dictionary keys become object keys |
| `string` | string | non-ASCII characters are escaped |
| `int`, `decimal`, `double` | number | `double` precision is limited, store money as `decimal` |
| `bool` | `true`/`false` | |
| `DateTime`, `Guid` | string | ISO 8601 format and the textual form of the identifier |
| `enum` | number (or a string with a converter) | see the defaults section |
| reference type `null` | `null` | |

Reading follows the same mapping in reverse: a JSON object becomes an instance of the type named in `Deserialize<T>`. If the JSON has no value for a property, it keeps its default; if the JSON has a key the type lacks, it is dropped. The type `T` defines the shape and JSON only fills it, so required checks (mandatory fields, ranges) are written by the developer or enabled in options, as the [advanced level](advanced.en.md) explains.

## How it works

An analogy: translating text between languages. The serializer knows the rules ("the property `CustomerName` is `customerName` in JSON"), and if the two sides use different rules the translation still happens, but meaning is lost without any error. That is why the key topic of this module is the settings, the translation dictionary.

```mermaid
flowchart LR
    O["C# object<br/>Order(7, Ada, Paid)"] -- "Serialize" --> J["JSON text<br/>{id:7,...}"]
    J -- "Deserialize" --> O2["new object<br/>Order"]
    S["JsonSerializerOptions<br/>translation rules"] -.-> O
    S -.-> J
```

The rules live in a `JsonSerializerOptions` object. On first use the library builds and caches type metadata (which properties exist, how to read them), so options are created **once** and reused rather than created for every call.

## First example

`Order` is a record with an enumeration (`enum`, a set of named constants). The `Json` class holds the shared options: the `JsonSerializerDefaults.Web` set enables the usual web-API rules (camelCase names, case-insensitive reading, numbers allowed inside strings), and `JsonStringEnumConverter` writes enums as strings.

```csharp
// Example: one shared options instance for serialization and deserialization.
// Module: csharp/12c-system-text-json (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Basics"
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Examples;

#region basics
public sealed record Order(int Id, string Customer, OrderStatus Status);

public enum OrderStatus { New, Paid }

public static class Json
{
    // Options cache type metadata: create once and reuse.
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public static string Write(Order order) => JsonSerializer.Serialize(order, Options);

    public static Order? Read(string json) => JsonSerializer.Deserialize<Order>(json, Options);
}
#endregion
```

To see the result, add the file to a console project and run the program below. It also shows the default behavior, extra and missing properties, format errors and frozen options.

```csharp
using System.Text.Json;
using Examples;

var order = new Order(7, "Ада", OrderStatus.Paid);

// 1. Round trip with the shared options
var json = Json.Write(order);
Console.WriteLine(json);
Console.WriteLine(Json.Read(json) == order);

// 2. Defaults without options
Console.WriteLine(JsonSerializer.Serialize(order));
var plain = JsonSerializer.Serialize(new Plain { Id = 1, Name = "Ada", Status = OrderStatus.Paid, Note = "x" });
Console.WriteLine(plain);

// 3. Case sensitivity on read
var lower = """{"id":1,"customer":"Ada","status":0}""";
try { Console.WriteLine(JsonSerializer.Deserialize<PlainRecord>(lower)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
Console.WriteLine(JsonSerializer.Deserialize<PlainRecord>(lower, new JsonSerializerOptions(JsonSerializerDefaults.Web)));

// 4. Unknown and missing properties, null
Console.WriteLine(Json.Read("""{"id":1,"customer":"Ada","status":"new","extra":true}"""));
Console.WriteLine(Json.Read("""{"id":2}"""));
Console.WriteLine(Json.Read("null") is null);

// 5. Numbers in strings
Console.WriteLine(Json.Read("""{"id":"5","customer":"Ada","status":"paid"}"""));

// 6. Invalid JSON
try { Json.Read("""{"id":1,"customer":"Ada",}"""); } catch (JsonException e) { Console.WriteLine("JsonException " + e.Message.Split('.')[0]); }

// 7. Unknown enum text
try { Json.Read("""{"id":1,"customer":"Ada","status":"shipped"}"""); } catch (JsonException e) { Console.WriteLine("JsonException enum"); }

// 8. Fields and indentation, escaping
Console.WriteLine(JsonSerializer.Serialize(new WithField { Name = "n", Hidden = "h" }));
Console.WriteLine(JsonSerializer.Serialize(new { Greeting = "привет" }));
Console.WriteLine(JsonSerializer.Serialize(new { A = 1, B = new[] { 1, 2 } }, new JsonSerializerOptions { WriteIndented = true }));

// 9. Options frozen after first use
var o = new JsonSerializerOptions();
JsonSerializer.Serialize(1, o);
try { o.WriteIndented = true; } catch (InvalidOperationException) { Console.WriteLine("InvalidOperationException"); }

class Plain { public int Id { get; set; } public string Name { get; set; } = ""; public OrderStatus Status { get; set; } public string? Note; }
class WithField { public string Name { get; set; } = ""; public string Hidden = ""; }
record PlainRecord(int Id, string Customer, OrderStatus Status);
```

Output:

```text
{"id":7,"customer":"\u0410\u0434\u0430","status":"paid"}
True
{"Id":7,"Customer":"\u0410\u0434\u0430","Status":1}
{"Id":1,"Name":"Ada","Status":1}
PlainRecord { Id = 0, Customer = , Status = New }
PlainRecord { Id = 1, Customer = Ada, Status = New }
Order { Id = 1, Customer = Ada, Status = New }
Order { Id = 2, Customer = , Status = New }
True
Order { Id = 5, Customer = Ada, Status = Paid }
JsonException The JSON object contains a trailing comma at the end which is not supported in this mode
JsonException enum
{"Name":"n"}
{"Greeting":"\u043F\u0440\u0438\u0432\u0435\u0442"}
{
  "A": 1,
  "B": [
    1,
    2
  ]
}
InvalidOperationException
```

### Walk-through

- Line 1: `{"id":7,"customer":"\u0410\u0434\u0430","status":"paid"}` — camelCase names, the enum as a string (`paid`), and Cyrillic escaped (`\u0410\u0434\u0430` is "Ада"). This is valid JSON and any parser returns the original word.
- Line 2 `True`: records compare by value, so the deserialized object equals the original.
- Line 3: without options the names stayed as in C# (`Id`, `Customer`) and the enum was written as a number (`1`). A peer expecting camelCase and strings will not understand this JSON.
- Line 4: the public **field** `Note` did not reach the JSON: by default only properties are serialized.
- Line 5: the lowercase key `id` did not match the property `Id` under default settings. There is no exception: the result is `Id = 0` and an empty `Customer`. This is silent data loss; line 6, with `Web` settings, reads the same data correctly.
- Lines 7–9: the extra property `extra` is ignored; the missing `customer` became `null` (in a non-nullable `string`, and the compiler does not warn); the text `null` produced a `null` object, so the result of `Read` must be checked.
- Line 10: `"id":"5"` was accepted as the number `5` because `Web` options allow numbers in strings.
- Lines 11–12: a syntax error (trailing comma) and an unknown enum value produce `JsonException`. *Format* errors are loud, *mismatch* errors (case, extra, missing) are silent.
- `{"Name":"n"}` — the field `Hidden` is skipped, the property is written.
- The object is written on a single line; `WriteIndented = true` gives a readable indented form.
- Last line: after the first serializer call the options are frozen, and changing them throws `InvalidOperationException`.

## Reading an error

`JsonException` points to the place of the problem. For example, reading `PlainRecord` from the text `"status":"new"` without an enum converter produced this message: `The JSON value could not be converted to PlainRecord. Path: $.status | LineNumber: 0 | BytePositionInLine: 39.` Here `$` is the document root, `$.status` is the path to the property, and the numbers give the line and byte. An API usually turns such an exception into a `400 Bad Request` response that names the path, so the client can fix the request instead of hunting for the error. The exception text does not include the whole request body, so it can be logged, but personal data from values is better kept out of it.

## Defaults

| Behavior | `JsonSerializer` with no options | `JsonSerializerDefaults.Web` |
|---|---|---|
| property names | as in C# | camelCase |
| case on read | case-sensitive | case-insensitive |
| numbers from strings | no | yes |

In both cases:

- enums are written as **numbers** (as strings with `JsonStringEnumConverter`);
- fields are skipped unless `IncludeFields` is enabled;
- unknown properties are silently ignored;
- a missing property gets the default value, even `null` in a non-nullable `string`;
- non-ASCII characters are escaped as `\uXXXX`.

ASP.NET Core applies web settings, so console code and an API may behave differently unless the options are set explicitly.

## Common settings

| Goal | Setting | Result (verified) |
|---|---|---|
| readable output | `WriteIndented = true` | JSON with line breaks and indentation |
| serialize fields | `IncludeFields = true` | `{"Name":"n","Hidden":"h"}` |
| omit `null` | `DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull` | `{"Id":1}` instead of `{"Id":1,"Status":null}` |
| do not escape Cyrillic | `Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping` | `{"Greeting":"привет"}` |

The last setting is called "unsafe" for a reason: it is acceptable for an API whose response is not embedded in HTML. For JSON inside a web page, keep the escaping.

## When to use

| Situation | Approach |
|---|---|
| a web API on ASP.NET Core | `System.Text.Json`: it is already wired and configured |
| JSON in configuration, a file or a queue | `JsonSerializer` with shared options |
| a very large document without loading it into memory | streaming read, see the [advanced level](advanced.en.md) |
| not suitable: a non-standard contract (complex polymorphism, `JsonPath` queries over an arbitrary tree) | custom converters or `JsonNode`; see the [advanced level](advanced.en.md) |

| Criterion | `System.Text.Json` | Newtonsoft.Json | Python `json` |
|---|---|---|---|
| shipping | built into .NET | NuGet package | standard library |
| speed and memory | higher, works on UTF-8 directly | lower | its own implementation |
| defaults | strict, case-sensitive | lenient, case-insensitive | dictionaries, no types |
| typed objects | yes, classes and records | yes | manual or `dataclasses` |

A Python analogue: [`json` and `dataclasses`](../../../python/modules/11-files-and-io/basics.en.md) — there is no automatic binding to types, the structure stays a dictionary.

## Try it yourself

1. Remove `JsonStringEnumConverter` from `Json.Options`. What does `status` look like in `Json.Write`?
2. What does `Json.Read("""{"id":"5x","customer":"Ada","status":"new"}""")` return?
3. Set `IncludeFields = true` and serialize the object from line 4 of the output. Does `Note` appear?

<details><summary>Answers</summary>

1. `"status":1`: the enum is written as a number. Line 3 of the output shows it: no options are set there. The reader on the other side has to know the order of the constants.
2. `JsonException`: `5x` cannot be parsed as a number; allowing numbers in strings does not switch off format validation.
3. Yes: the field `Note` appears in the JSON. The `IncludeFields` example confirms the behavior (`{"Name":"n","Hidden":"h"}`).

</details>

## Common beginner mistakes

- ❌ `new JsonSerializerOptions` on every call: metadata is rebuilt each time. ✅ One static instance.
- ❌ Changing options after first use: `InvalidOperationException`.
- ❌ Not checking the result of `Deserialize` for `null`: the text `null` gives `null`.
- ❌ Expecting a missing property to cause an error: it silently gets the default value.
- ❌ Expecting `id` and `Id` to match without `Web` options.

## Summary

- `JsonSerializer.Serialize` and `Deserialize<T>` turn objects into JSON and back.
- The translation rules live in `JsonSerializerOptions`: create them once.
- With no options names are as in C#, enums are numbers and case matters; the `Web` set gives the usual API rules.
- Extra and missing properties are not errors; an invalid format and unknown enum values are.
- Check the result of `Deserialize` for `null`.

**Next:** how to make the contract strict (required fields, no extras), write custom converters and handle polymorphism and large streams — at the [advanced level](advanced.en.md).

## Related materials

- [Minimal API](../14-aspnet-core-minimal-api/overview.en.md)
- [Files and streams](../12b-files-and-streams/basics.en.md)
- [Records](../05-interfaces-structs-records/basics.en.md)

## Sources

- [How to serialize and deserialize JSON](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/how-to)
- [Instantiate JsonSerializerOptions](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/configure-options)
