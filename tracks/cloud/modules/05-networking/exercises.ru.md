---
title: "Упражнения: 05 · Сети"
lang: ru
track: cloud
kind: module
doc: exercises
slug: 05-networking
part: 1
tags: [networking, vnet, network-security-group, private-endpoint, load-balancing]
versions: "Azure Virtual Network; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Упражнения: 05 · Сети

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Размер подсети

**Задача:** найдите наименьший префикс, вмещающий 50 машин в Azure.

**Ожидаемый результат:** `/26`.

<details><summary>Подсказка</summary>

Не забудьте пять служебных адресов.

</details>

<details><summary>Решение</summary>

```csharp
var prefix = Enumerable.Range(16, 14).Last(p => (1 << (32 - p)) - 5 >= 50);
Console.WriteLine($"/{prefix}");
```

```text
/26
```

</details>

## 2. Пересечение сетей

**Задача:** проверьте, можно ли связать `10.0.0.0/16` с `10.0.128.0/24` и с `10.1.0.0/16`.

**Ожидаемый результат:** `no yes`.

<details><summary>Подсказка</summary>

Сети пересекаются, если одна содержит начало другой.

</details>

<details><summary>Решение</summary>

```csharp
var main = IPNetwork.Parse("10.0.0.0/16");
var answers = new[] { "10.0.128.0/24", "10.1.0.0/16" }.Select(IPNetwork.Parse)
    .Select(other => main.Contains(other.BaseAddress) || other.Contains(main.BaseAddress) ? "no" : "yes");
Console.WriteLine(string.Join(" ", answers));
```

```text
no yes
```

</details>

## 3. Порядок правил

**Задача:** добавьте правило, чтобы диапазон `203.0.113.0/24` действительно блокировался на 443.

**Ожидаемый результат:** `deny`.

<details><summary>Подсказка</summary>

Число меньше, чем у разрешающего.

</details>

<details><summary>Решение</summary>

```csharp
var rules = new List<(int Priority, string Source, bool Allow)> { (100, "0.0.0.0/0", true), (200, "203.0.113.0/24", false) };
rules.Add((90, "203.0.113.0/24", false));
var address = IPAddress.Parse("203.0.113.9");
var match = rules.OrderBy(r => r.Priority).First(r => IPNetwork.Parse(r.Source).Contains(address));
Console.WriteLine(match.Allow ? "allow" : "deny");
```

```text
deny
```

</details>
