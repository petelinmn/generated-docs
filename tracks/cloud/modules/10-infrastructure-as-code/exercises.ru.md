---
title: "Упражнения: 10 · Инфраструктура как код"
lang: ru
track: cloud
kind: module
doc: exercises
slug: 10-infrastructure-as-code
part: 2
tags: [infrastructure-as-code, bicep, arm-templates, terraform, idempotency]
versions: "Bicep; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Упражнения: 10 · Инфраструктура как код

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Порядок удаления

**Задача:** получите порядок удаления, обратный порядку создания, для `plan → app → alert`.

**Ожидаемый результат:** `alert app plan`.

<details><summary>Подсказка</summary>

`Reverse`.

</details>

<details><summary>Решение</summary>

```csharp
var creation = new[] { "plan", "app", "alert" };
Console.WriteLine(string.Join(" ", creation.AsEnumerable().Reverse()));
```

```text
alert app plan
```

</details>

## 2. Цикл зависимостей

**Задача:** обнаружьте, что `a → b → a` развернуть нельзя.

**Ожидаемый результат:** `circular`.

<details><summary>Подсказка</summary>

Нет ни одного готового ресурса.

</details>

<details><summary>Решение</summary>

```csharp
var graph = new Dictionary<string, string[]> { ["a"] = ["b"], ["b"] = ["a"] };
var done = new HashSet<string>();
while (done.Count < graph.Count)
{
    var ready = graph.Keys.Where(k => !done.Contains(k) && graph[k].All(done.Contains)).ToList();
    if (ready.Count == 0) { Console.WriteLine("circular"); return; }
    done.UnionWith(ready);
}
Console.WriteLine("ok");
```

```text
circular
```

</details>

## 3. Стабильное имя

**Задача:** постройте имя из префикса и хэша идентификатора группы: одинаковое при каждом запуске.

**Ожидаемый результат:** `True 12`.

<details><summary>Подсказка</summary>

Не `GetHashCode`: он меняется между запусками.

</details>

<details><summary>Решение</summary>

```csharp
static string Name(string prefix, string groupId) =>
    prefix + Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(
        System.Text.Encoding.UTF8.GetBytes(groupId)))[..8];
var first = Name("shop", "/subscriptions/s1/resourceGroups/prod");
Console.WriteLine($"{first == Name("shop", "/subscriptions/s1/resourceGroups/prod")} {first.Length}");
```

```text
True 12
```

</details>
