---
title: "Exercises: 09 · Containers in Azure"
lang: en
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

# Exercises: 09 · Containers in Azure

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. An immutable reference

**Task:** turn `registry/app:v1` and a digest into a digest reference.

**Expected result:** `registry/app@sha256:abc`.

<details><summary>Hint</summary>

Cut the tag after the last `:`.

</details>

<details><summary>Solution</summary>

```csharp
const string image = "registry/app:v1";
Console.WriteLine($"{image[..image.LastIndexOf(':')]}@sha256:abc");
```

```text
registry/app@sha256:abc
```

</details>

## 2. Probe decision

**Task:** from liveness and readiness results print the platform's action.

**Expected result:** `serve, wait, restart`.

<details><summary>Hint</summary>

Check liveness first.

</details>

<details><summary>Solution</summary>

```csharp
static string Act(bool live, bool ready) => !live ? "restart" : ready ? "serve" : "wait";
Console.WriteLine(string.Join(", ", Act(true, true), Act(true, false), Act(false, false)));
```

```text
serve, wait, restart
```

</details>

## 3. Shifting by weights

**Task:** print canary steps 10 → 50 → 100 for the new revision with the old one's share.

**Expected result:** `90/10 50/50 0/100`.

<details><summary>Hint</summary>

The sum is always 100.

</details>

<details><summary>Solution</summary>

```csharp
Console.WriteLine(string.Join(" ", new[] { 10, 50, 100 }.Select(next => $"{100 - next}/{next}")));
```

```text
90/10 50/50 0/100
```

</details>
