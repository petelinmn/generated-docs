---
title: "Упражнения: 06 · Проблемы с памятью"
lang: ru
track: dotnet-internals
kind: module
doc: exercises
slug: 06-memory-problems
part: 2
tags: [dotnet, clr, memory-leaks, diagnostics, finalizers, garbage-collection]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Упражнения: 06 · Проблемы с памятью

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Отмена, которая не отпускает

**Задача:** объясните вывод и найдите, что держит буферы.

<details>
<summary>Подсказка</summary>


Сколько живёт `CancellationTokenSource` остановки сервиса?


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
using var stop = new CancellationTokenSource();
Console.WriteLine($"before: {Megabytes()} MB");
for (var i = 0; i < 1000; i++) Handle(stop.Token, dispose: false);
Console.WriteLine($"without Dispose: {Megabytes()} MB");
for (var i = 0; i < 1000; i++) Handle(stop.Token, dispose: true);
Console.WriteLine($"with Dispose: {Megabytes()} MB");

static void Handle(CancellationToken stop, bool dispose)
{
    var buffer = new byte[50_000];
    CancellationTokenRegistration registration = stop.Register(() => buffer[0] = 0);
    if (dispose) registration.Dispose();
}
static long Megabytes() => GC.GetTotalMemory(true) / 1024 / 1024;
```

```text
before: 0 MB
without Dispose: 47 MB
with Dispose: 47 MB
```

Источник отмены хранит список регистраций, регистрация — лямбду, лямбда — буфер. Токен остановки сервиса живёт до конца, поэтому каждая регистрация снимается через `using`.


</details>

## 2. Прочитать путь

**Задача:** `gcroot` показал (сверху корень): `static RateCache.Instance` → `Timer` → `TimerCallback` → `RateCache` → `List<Order>` → `Order`. Где ошибка — в таймере?

<details>
<summary>Подсказка</summary>


Кто должен был забыть о заказе?


</details>

<details>
<summary>Решение</summary>

Таймер держит `RateCache`, и это нормально: оба нужны всё время. Странно другое — почему кэш курсов хранит список заказов. Скорее всего, в него складывают заказы «для пересчёта» и не убирают. Исправление — в месте добавления: хранить номера, ограничить список или очищать его после пересчёта.

</details>

## 3. Тест на утечку

**Задача:** напишите порядок теста, который падает, если закрытая страница остаётся в памяти. Почему создание страницы выносят в отдельный метод?

<details>
<summary>Подсказка</summary>


Используйте `WeakReference`.


</details>

<details>
<summary>Решение</summary>

1. В отдельном методе с `NoInlining` создать страницу, показать, закрыть, вернуть `WeakReference`.
2. `GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();`
3. Проверить `IsAlive == false`.

Отдельный метод нужен, чтобы ни переменная, ни временное значение в регистре теста не были корнем. Запускать в Release. Пример такого метода — `Create` в [продвинутой части](advanced.ru.md).

</details>
