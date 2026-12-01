---
title: "Exercises: System.Text.Json"
lang: en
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

# Exercises: System.Text.Json

🌐 [Русский](exercises.ru.md) · **English**

> Solutions and tests: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solution"`.

## 1. 🟡 Hide secrets

**Task:** replace values of the named properties with `***` at any depth.

<details><summary>Hint</summary>

`JsonNode`, recursion; do not modify an object while enumerating it.

</details>

<details><summary>Solution</summary>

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

## 2. 🟢 Do not lose fields

**Task:** read and write JSON keeping unknown properties.

<details><summary>Hint</summary>

There is an attribute for "all other" properties.

</details>

<details><summary>Solution</summary>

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

## 3. 🟡 Unix time

**Task:** a converter between `DateTimeOffset` and Unix seconds. The offset and fractions of a second are lost.

<details><summary>Hint</summary>

`Utf8JsonReader.GetInt64` and `Utf8JsonWriter.WriteNumberValue`.

</details>

<details><summary>Solution</summary>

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
