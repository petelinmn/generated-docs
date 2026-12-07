---
title: "Упражнения: 17 · Мультиоблако и миграция"
lang: ru
track: cloud
kind: module
doc: exercises
slug: 17-multicloud-and-migration
part: 3
tags: [multicloud, migration, portability, aws, gcp]
versions: "Azure Catalyst (formerly Azure Migrate); Azure.Storage.Blobs 12.30.2; Azurite 3.38.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Упражнения: 17 · Мультиоблако и миграция

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Выбор стратегии

**Задача:** функция по признакам «используется», «есть SaaS», «можно менять код» возвращает retire, replace, replatform или rehost.

**Ожидаемый результат:** `retire replace replatform rehost`.

<details><summary>Подсказка</summary>

Порядок проверок важен.

</details>

<details><summary>Решение</summary>

```csharp
string Decide(bool used, bool saas, bool canChange) =>
    !used ? "retire" : saas ? "replace" : canChange ? "replatform" : "rehost";

Console.WriteLine(string.Join(" ",
    Decide(false, true, true), Decide(true, true, false), Decide(true, false, true), Decide(true, false, false)));
```

```text
retire replace replatform rehost
```

</details>

## 2. Найти удалённое

**Задача:** найдите объекты, оставшиеся в приёмнике после удаления в источнике.

**Ожидаемый результат:** `stale: b`.

<details><summary>Подсказка</summary>

Разность множеств в обратную сторону.

</details>

<details><summary>Решение</summary>

```csharp
string[] source = ["a", "c"];
string[] target = ["a", "b", "c"];
Console.WriteLine($"stale: {string.Join(", ", target.Except(source))}");
```

```text
stale: b
```

</details>

## 3. Волны миграции

**Задача:** разбейте приложения на волны так, чтобы приложение переезжало не раньше своих зависимостей.

**Ожидаемый результат:** `db | api | web`.

<details><summary>Подсказка</summary>

Берите те, чьи зависимости уже перенесены.

</details>

<details><summary>Решение</summary>

```csharp
var depends = new Dictionary<string, string[]> { ["web"] = ["api"], ["api"] = ["db"], ["db"] = [] };
var moved = new HashSet<string>();
var waves = new List<string>();
while (moved.Count < depends.Count)
{
    var wave = depends.Where(p => !moved.Contains(p.Key) && p.Value.All(moved.Contains)).Select(p => p.Key).ToArray();
    if (wave.Length == 0) throw new InvalidOperationException("cycle: move these together");
    moved.UnionWith(wave);
    waves.Add(string.Join(", ", wave));
}
Console.WriteLine(string.Join(" | ", waves));
```

```text
db | api | web
```

</details>
