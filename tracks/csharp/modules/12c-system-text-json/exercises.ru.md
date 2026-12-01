---
title: "Упражнения: System.Text.Json"
lang: ru
track: csharp
kind: module
doc: exercises
slug: 12c-system-text-json
part: 2
tags: [json,serialization,system-text-json,source-generators]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Упражнения: System.Text.Json

🌐 **Русский** · [English](exercises.en.md)

> Решения и тесты: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solution"`.

## 1. 🟡 Скрыть секреты

**Задача:** замените значения свойств с заданными именами на `***` на любой глубине.

<details><summary>Подсказка</summary>

`JsonNode`, рекурсия; не меняйте объект во время перечисления.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 1: hide values of sensitive properties at any depth.
public static class Redactor
{
    public static string Redact(string json, params string[] names)
    {
        var root = JsonNode.Parse(json);
        Walk(root, names);
        return root?.ToJsonString() ?? "null";
    }

    private static void Walk(JsonNode? node, string[] names)
    {
        if (node is JsonObject obj)
            foreach (var (name, child) in obj.ToList())
            {
                if (names.Contains(name, StringComparer.OrdinalIgnoreCase)) obj[name] = "***";
                else Walk(child, names);
            }
        else if (node is JsonArray array)
            foreach (var child in array) Walk(child, names);
    }
}
```

[Solutions.cs](code/Solutions/Solutions.cs)

</details>

## 2. 🟢 Не потерять поля

**Задача:** прочитать и записать JSON, сохранив неизвестные свойства.

<details><summary>Подсказка</summary>

Есть атрибут для «всех остальных» свойств.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 2: keep properties the model does not know about.
public sealed class Envelope
{
    public string Type { get; set; } = "";

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Extra { get; set; }
}
```

[Solutions.cs](code/Solutions/Solutions.cs)

</details>

## 3. 🟡 Unix-время

**Задача:** конвертер `DateTimeOffset` ↔ секунды Unix. Смещение и доли секунды при этом теряются.

<details><summary>Подсказка</summary>

`Utf8JsonReader.GetInt64` и `Utf8JsonWriter.WriteNumberValue`.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 3: a converter between DateTimeOffset and Unix seconds.
public sealed class UnixSecondsConverter : JsonConverter<DateTimeOffset>
{
    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        DateTimeOffset.FromUnixTimeSeconds(reader.GetInt64());

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options) =>
        writer.WriteNumberValue(value.ToUnixTimeSeconds());
}
```

[Solutions.cs](code/Solutions/Solutions.cs)

</details>
