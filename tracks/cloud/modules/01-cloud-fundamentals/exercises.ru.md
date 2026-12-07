---
title: "Упражнения: 01 · Основы облаков и Azure"
lang: ru
track: cloud
kind: module
doc: exercises
slug: 01-cloud-fundamentals
part: 1
tags: [cloud, azure, resource-manager, shared-responsibility, availability-zones]
versions: "Azure Resource Manager; Azure CLI 2.90.0; Azure.ResourceManager 1.14.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Упражнения: 01 · Основы облаков и Azure

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Разбор идентификатора

**Задача:** из идентификатора подсети получите имя виртуальной сети.

**Ожидаемый результат:** `main`.

<details><summary>Подсказка</summary>

`ResourceIdentifier.Parent`.

</details>

<details><summary>Решение</summary>

```csharp
var subnet = new ResourceIdentifier(
    "/subscriptions/11111111-1111-1111-1111-111111111111/resourceGroups/net" +
    "/providers/Microsoft.Network/virtualNetworks/main/subnets/web");
Console.WriteLine(subnet.Parent!.Name);
```

```text
main
```

</details>

## 2. Эффективная блокировка

**Задача:** по блокировкам подписки, группы и ресурса определите действующую.

**Ожидаемый результат:** `ReadOnly`, `CanNotDelete`, `none`.

<details><summary>Подсказка</summary>

Самая строгая из цепочки.

</details>

<details><summary>Решение</summary>

```csharp
Console.WriteLine(Effective("CanNotDelete", null, "ReadOnly"));
Console.WriteLine(Effective(null, "CanNotDelete", null));
Console.WriteLine(Effective(null, null, null));

static string Effective(params string?[] chain) =>
    chain.Contains("ReadOnly") ? "ReadOnly" : chain.Contains("CanNotDelete") ? "CanNotDelete" : "none";
```

```text
ReadOnly
CanNotDelete
none
```

</details>

## 3. Проверка тегов

**Задача:** найдите ресурсы без обязательных тегов `owner` и `env` (имена без учёта регистра).

**Ожидаемый результат:** `queue: owner`.

<details><summary>Подсказка</summary>

`StringComparer.OrdinalIgnoreCase`.

</details>

<details><summary>Решение</summary>

```csharp
var resources = new Dictionary<string, string[]>
{
    ["storage"] = ["Owner", "Env"],
    ["queue"] = ["env"],
};
string[] required = ["owner", "env"];
foreach (var (name, tags) in resources)
{
    var missing = required.Except(tags, StringComparer.OrdinalIgnoreCase).ToArray();
    if (missing.Length > 0) Console.WriteLine($"{name}: {string.Join(", ", missing)}");
}
```

```text
queue: owner
```

</details>
