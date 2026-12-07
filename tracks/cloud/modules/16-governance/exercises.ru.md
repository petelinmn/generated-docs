---
title: "Упражнения: 16 · Управление и стандарты"
lang: ru
track: cloud
kind: module
doc: exercises
slug: 16-governance
part: 3
tags: [governance, azure-policy, management-groups, tags, landing-zone]
versions: "Azure Policy; Azure Resource Manager; .NET 11"
status: draft
updated: 2026-12-07
---

# Упражнения: 16 · Управление и стандарты

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Обязательные теги

**Задача:** найдите у ресурса отсутствующие теги из `owner`, `env`, сравнивая имена без учёта регистра.

**Ожидаемый результат:** `missing: env`.

<details><summary>Подсказка</summary>

Словарь с `OrdinalIgnoreCase`.

</details>

<details><summary>Решение</summary>

```csharp
var tags = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["Owner"] = "shop" };
var missing = new[] { "owner", "env" }.Where(t => !tags.ContainsKey(t));
Console.WriteLine($"missing: {string.Join(", ", missing)}");
```

```text
missing: env
```

</details>

## 2. Наследование назначений

**Задача:** по пути от корня соберите все политики, действующие на узел.

**Ожидаемый результат:** `allowed-regions, require-https`.

<details><summary>Подсказка</summary>

Поднимайтесь по родителям.

</details>

<details><summary>Решение</summary>

```csharp
var parent = new Dictionary<string, string?> { ["root"] = null, ["online"] = "root", ["shop-sub"] = "online" };
var assigned = new Dictionary<string, string[]> { ["root"] = ["allowed-regions"], ["online"] = ["require-https"] };

var effective = new List<string>();
for (var node = "shop-sub"; node is not null; node = parent[node])
    if (assigned.TryGetValue(node, out var policies)) effective.InsertRange(0, policies);
Console.WriteLine(string.Join(", ", effective));
```

```text
allowed-regions, require-https
```

</details>

## 3. Порядок эффектов

**Задача:** модель: `modify` добавляет тег `env`, затем `deny` отклоняет запрос без него. Покажите результат с `modify` и без.

**Ожидаемый результат:** `with modify: accepted`, `without: denied`.

<details><summary>Подсказка</summary>

Сначала изменить, потом проверить.

</details>

<details><summary>Решение</summary>

```csharp
string Evaluate(bool modify)
{
    var request = new Dictionary<string, string>();
    if (modify) request.TryAdd("env", "dev");
    return request.ContainsKey("env") ? "accepted" : "denied";
}

Console.WriteLine($"with modify: {Evaluate(true)}");
Console.WriteLine($"without: {Evaluate(false)}");
```

```text
with modify: accepted
without: denied
```

</details>
