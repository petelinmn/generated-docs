---
title: "Упражнения: 02 · Идентичность и доступ"
lang: ru
track: cloud
kind: module
doc: exercises
slug: 02-identity-and-access
part: 1
tags: [identity, rbac, entra-id, managed-identity, workload-identity]
versions: "Azure RBAC; Azure.Identity 1.21.0; Azure.Storage.Blobs 12.30.2; Azure.Security.KeyVault.Secrets 4.12.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Упражнения: 02 · Идентичность и доступ

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Права `Reader`

**Задача:** опишите роль `Reader` (`*/read`) и проверьте чтение и запись машины.

**Ожидаемый результат:** `True False`.

<details><summary>Подсказка</summary>

Один шаблон в `Actions`.

</details>

<details><summary>Решение</summary>

```csharp
string[] reader = ["*/read"];
bool Allowed(string action) => reader.Any(p =>
    Regex.IsMatch(action, "^" + Regex.Escape(p).Replace("\\*", ".*") + "$", RegexOptions.IgnoreCase));
Console.WriteLine($"{Allowed("Microsoft.Compute/virtualMachines/read")} {Allowed("Microsoft.Compute/virtualMachines/write")}");
```

```text
True False
```

</details>

## 2. Наследование области

**Задача:** по пути ресурса определите, действует ли назначение на заданной области.

**Ожидаемый результат:** `True True False`.

<details><summary>Подсказка</summary>

Область — префикс по целым сегментам.

</details>

<details><summary>Решение</summary>

```csharp
const string resource = "/subscriptions/s1/resourceGroups/shop/providers/Microsoft.Storage/storageAccounts/files";
bool Applies(string scope) =>
    resource.Equals(scope, StringComparison.OrdinalIgnoreCase) ||
    resource.StartsWith(scope + "/", StringComparison.OrdinalIgnoreCase);
Console.WriteLine($"{Applies("/subscriptions/s1")} {Applies("/subscriptions/s1/resourceGroups/shop")} {Applies("/subscriptions/s1/resourceGroups/sho")}");
```

```text
True True False
```

</details>

## 3. Условие федерации

**Задача:** проверьте, что субъект токена разрешён только для ветки `main` своего репозитория.

**Ожидаемый результат:** `True False False`.

<details><summary>Подсказка</summary>

Точное равенство, а не `StartsWith`.

</details>

<details><summary>Решение</summary>

```csharp
const string allowed = "repo:contoso/shop:ref:refs/heads/main";
string[] subjects =
[
    "repo:contoso/shop:ref:refs/heads/main",
    "repo:contoso/shop:ref:refs/heads/main-test",
    "repo:attacker/shop:ref:refs/heads/main",
];
Console.WriteLine(string.Join(" ", subjects.Select(s => s == allowed)));
```

```text
True False False
```

</details>
