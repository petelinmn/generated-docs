---
title: "Упражнения: 09 · Контейнеры в Azure"
lang: ru
track: cloud
kind: module
doc: exercises
slug: 09-containers
part: 2
tags: [containers, container-registry, container-apps, aks, health-checks]
versions: "Azure Container Registry; Azure Container Apps; AKS; Docker; .NET 11"
status: draft
updated: 2026-12-07
---

# Упражнения: 09 · Контейнеры в Azure

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Неизменяемая ссылка

**Задача:** преобразуйте `registry/app:v1` и digest в ссылку по digest.

**Ожидаемый результат:** `registry/app@sha256:abc`.

<details><summary>Подсказка</summary>

Отрежьте тег после последнего `:`.

</details>

<details><summary>Решение</summary>

```csharp
const string image = "registry/app:v1";
Console.WriteLine($"{image[..image.LastIndexOf(':')]}@sha256:abc");
```

```text
registry/app@sha256:abc
```

</details>

## 2. Решение по пробам

**Задача:** по результатам liveness и readiness выведите действие платформы.

**Ожидаемый результат:** `serve, wait, restart`.

<details><summary>Подсказка</summary>

Сначала проверьте liveness.

</details>

<details><summary>Решение</summary>

```csharp
static string Act(bool live, bool ready) => !live ? "restart" : ready ? "serve" : "wait";
Console.WriteLine(string.Join(", ", Act(true, true), Act(true, false), Act(false, false)));
```

```text
serve, wait, restart
```

</details>

## 3. Продвижение по весам

**Задача:** выведите шаги канареечной выкладки 10 → 50 → 100 для новой ревизии с долей старой.

**Ожидаемый результат:** `90/10 50/50 0/100`.

<details><summary>Подсказка</summary>

Сумма всегда 100.

</details>

<details><summary>Решение</summary>

```csharp
Console.WriteLine(string.Join(" ", new[] { 10, 50, 100 }.Select(next => $"{100 - next}/{next}")));
```

```text
90/10 50/50 0/100
```

</details>
