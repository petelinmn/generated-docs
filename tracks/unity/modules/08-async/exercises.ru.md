---
title: "Упражнения: асинхронность"
lang: ru
track: unity
kind: module
doc: exercises
slug: 08-async
part: 2
tags: [unity, coroutine, awaitable, async-await, cancellation]
status: draft
updated: 2026-12-16
---

# Упражнения: асинхронность

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Задержка

Покажите сообщение через 3 секунды.

<details><summary>Подсказка</summary>

`WaitForSecondsAsync`.

</details>

<details><summary>Решение</summary>

```csharp
async Awaitable Show()
{
    await Awaitable.WaitForSecondsAsync(3f, destroyCancellationToken);
    label.text = "Ready";
}
```

</details>

## 2. Фон

Посчитайте в фоне и примените результат.

<details><summary>Подсказка</summary>

Два перехода.

</details>

<details><summary>Решение</summary>

```csharp
await Awaitable.BackgroundThreadAsync();
int sum = Compute();
await Awaitable.MainThreadAsync();
label.text = sum.ToString();
```

</details>

## 3. Замена цели

Отменяйте прежний поиск при новом.

<details><summary>Подсказка</summary>

`CancellationTokenSource`.

</details>

<details><summary>Решение</summary>

```csharp
_search?.Cancel();
_search = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
_ = SearchAsync(_search.Token);
```

</details>
