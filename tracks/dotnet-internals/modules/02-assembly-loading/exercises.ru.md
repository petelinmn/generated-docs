---
title: "Упражнения: 02 · Загрузка сборок"
lang: ru
track: dotnet-internals
kind: module
doc: exercises
slug: 02-assembly-loading
part: 1
tags: [dotnet, clr, assemblies, assembly-load-context, plugins]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Упражнения: 02 · Загрузка сборок

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Предсказать порядок

**Задача:** в [примере из обзора](overview.ru.md) перенесите строку с `XElement` прямо в основную программу, после `after the call`. Когда загрузится `System.Xml.XDocument`?

<details>
<summary>Подсказка</summary>


Какой метод теперь использует `XElement`?


</details>

<details>
<summary>Решение</summary>

До строки `before the call`… и даже до подписки на событие, поэтому в выводе её не будет: основная программа — тоже метод и компилируется целиком до первой строки. Чтобы увидеть загрузку, код с библиотекой выносят в отдельный метод.

</details>

## 2. Найти, что держит плагин

**Задача:** объясните вывод и исправьте, не меняя плагин.

<details>
<summary>Подсказка</summary>


На что подписана программа?


</details>

<details>
<summary>Решение</summary>


`app.cs`:

```csharp
#:property PublishAot=false
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;

string path = Assembly.GetExecutingAssembly().Location;
Console.WriteLine($"clean: {Unloaded(Load(path, keep: false))}");
Console.WriteLine($"with an event subscription: {Unloaded(Load(path, keep: true))}");

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Load(string path, bool keep)
{
    var context = new AssemblyLoadContext("plugin", isCollectible: true);
    Type type = context.LoadFromAssemblyPath(path).GetType("Plugin")!;
    if (keep)
        AppDomain.CurrentDomain.ProcessExit += type.GetMethod("OnExit")!.CreateDelegate<EventHandler>();
    context.Unload();
    return new WeakReference(context);
}

static bool Unloaded(WeakReference context)
{
    for (var i = 0; context.IsAlive && i < 10; i++) { GC.Collect(); GC.WaitForPendingFinalizers(); }
    return !context.IsAlive;
}

public static class Plugin
{
    public static void OnExit(object? sender, EventArgs e) { }
}
```

```text
clean: True
with an event subscription: False
```

Событие `ProcessExit` хранит делегат, делегат — метод, метод — тип и весь контекст. Исправление: программа запоминает делегат и перед `Unload` отписывается. Лучше, если контракт содержит `IDisposable` и плагин убирает за собой сам.


</details>

## 3. Конфликт версий

**Задача:** плагину «Зима» нужна `Newtonsoft.Json` 12, программе — 13. Опишите, что произойдёт при загрузке плагина через `PluginContext` из [продвинутой части](advanced.ru.md) и через `Assembly.LoadFrom`.

<details>
<summary>Подсказка</summary>


Кого спрашивает каждый из способов первым?


</details>

<details>
<summary>Решение</summary>

- `PluginContext`: `Load` находит версию 12 в папке плагина. В процессе живут обе версии, каждая в своём контексте. Передавать `JObject` через контракт нельзя: типы разные.
- `Assembly.LoadFrom`: плагин попадает в основной контекст, где уже есть 13. Версия не ниже запрошенной, поэтому он получит 13. Чаще всего это работает; если метода больше нет — `MissingMethodException`.

</details>
