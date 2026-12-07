---
title: "Упражнения: 03 · Вычисления"
lang: ru
track: cloud
kind: module
doc: exercises
slug: 03-compute
part: 1
tags: [compute, virtual-machines, app-service, container-apps, autoscaling]
versions: "Azure VMs, App Service, Container Apps, Functions; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Упражнения: 03 · Вычисления

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Расчёт реплик

**Задача:** цель 50 запросов на реплику, от 2 до 8 реплик; посчитайте для 10, 260 и 900.

**Ожидаемый результат:** `2 6 8`.

<details><summary>Подсказка</summary>

`Math.Clamp`.

</details>

<details><summary>Решение</summary>

```csharp
var replicas = new[] { 10, 260, 900 }.Select(load => Math.Clamp((int)Math.Ceiling(load / 50.0), 2, 8));
Console.WriteLine(string.Join(" ", replicas));
```

```text
2 6 8
```

</details>

## 2. Часы простоя

**Задача:** тестовая VM нужна 10 часов в 22 рабочих дня. Какую долю месяца (730 часов) можно не оплачивать?

**Ожидаемый результат:** `69%` (целые проценты).

<details><summary>Подсказка</summary>

Освобождайте вне этих часов.

</details>

<details><summary>Решение</summary>

```csharp
var used = 10 * 22;
Console.WriteLine($"{(730 - used) * 100 / 730}%");
```

```text
69%
```

</details>

## 3. Прерываемая задача

**Задача:** обрабатывайте 5 элементов с контрольной точкой; после «вытеснения» на третьем продолжите.

**Ожидаемый результат:** `1 2 | 3 4 5`.

<details><summary>Подсказка</summary>

Сохраняйте номер после обработки.

</details>

<details><summary>Решение</summary>

```csharp
var checkpoint = 0;
var log = new List<string>();
Run(evictAt: 3);
log.Add("|");
Run(evictAt: null);
Console.WriteLine(string.Join(" ", log));

void Run(int? evictAt)
{
    for (var item = checkpoint + 1; item <= 5; item++)
    {
        if (item == evictAt) return;
        log.Add(item.ToString());
        checkpoint = item;
    }
}
```

```text
1 2 | 3 4 5
```

</details>
