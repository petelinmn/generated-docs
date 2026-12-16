---
title: "Упражнения: переход на CoreCLR"
lang: ru
track: unity
kind: module
doc: exercises
slug: 18-coreclr-migration
part: 3
tags: [unity, coreclr, migration, domain-reload, static-state]
status: draft
updated: 2026-12-16
---

# Упражнения: переход на CoreCLR

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Сброс

Сбросьте статический список при запуске.

<details><summary>Подсказка</summary>

Атрибут загрузки.

</details>

<details><summary>Решение</summary>

```csharp
static readonly List<Enemy> All = new();

[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
static void Reset() => All.Clear();
```

</details>

## 2. Поток

Остановите фоновую задачу при выходе.

<details><summary>Подсказка</summary>

Токен.

</details>

<details><summary>Решение</summary>

```csharp
Application.quitting += () => _cts.Cancel();
```
В редакторе также реагируйте на выход из Play.

</details>

## 3. Аудит

Что искать в проекте первым?

<details><summary>Подсказка</summary>

Статика.

</details>

<details><summary>Решение</summary>

Изменяемые статические поля, статические события, singletons, фоновые потоки и таймеры.

</details>
