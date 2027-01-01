---
title: "11 · Перехватчики и скрипты: продвинутая теория"
lang: ru
track: roslyn
kind: module
doc: advanced
slug: 11-interceptors-and-scripting
part: 3
tags: [roslyn, interceptors, scripting, runtime-compilation, source-generators]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp.Scripting 5.13"
status: draft
updated: 2027-01-01
---

# 11 · Перехватчики и скрипты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~40 мин

## Продолжение скрипта

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Scripting@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

ScriptState<object> state = await CSharpScript.RunAsync("int count = 2;");
state = await state.ContinueWithAsync("int Price(int id) => id * 100;");
state = await state.ContinueWithAsync("count * Price(3)");
Console.WriteLine(state.ReturnValue);
Console.WriteLine(string.Join(", ", state.Variables.Select(variable => $"{variable.Type.Name} {variable.Name} = {variable.Value}")));
```

```text
600
Int32 count = 2
```

Каждый шаг видит объявления прошлых: так работают интерактивные консоли C#. `ScriptState` хранит переменные и результат. Он неизменяем: от одного состояния можно продолжить двумя разными путями, но сами объекты в переменных общие.

## Цена запуска

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Scripting@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis.CSharp.Scripting;

int Loaded() => AppDomain.CurrentDomain.GetAssemblies().Count(assembly => assembly.FullName!.StartsWith('ℛ'));

for (int i = 0; i < 20; i++) await CSharpScript.EvaluateAsync<int>("1 + 2");
Console.WriteLine($"20 EvaluateAsync: {Loaded()} script assemblies");

var run = CSharpScript.Create<int>("1 + 2").CreateDelegate();
for (int i = 0; i < 20; i++) await run();
Console.WriteLine($"20 calls of a delegate: +{Loaded() - 20}");
```

```text
20 EvaluateAsync: 20 script assemblies
20 calls of a delegate: +1
```

Каждый `EvaluateAsync` создаёт и загружает новую сборку, даже если текст тот же. Сборки скриптов не выгружаются, пока живёт процесс: сервер с `EvaluateAsync` на каждый запрос постепенно съедает память. Делегат — одна сборка на любое число вызовов.

## Сборка в памяти с выгрузкой

Если код меняется часто или нужны классы, скрипт не подходит. Тогда компилируют сборку и загружают её в собственный контекст.

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property PublishAot=false
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

WeakReference old = Run("public static class Plugin { public static string Hello(string name) => $\"Hello, {name}\"; }");
for (int i = 0; old.IsAlive && i < 10; i++) { GC.Collect(); GC.WaitForPendingFinalizers(); }
Console.WriteLine($"unloaded: {!old.IsAlive}");

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Run(string source)
{
    var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
    var compilation = CSharpCompilation.Create("Plugin", [CSharpSyntaxTree.ParseText(source)], references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, optimizationLevel: OptimizationLevel.Release));

    using var stream = new MemoryStream();
    var result = compilation.Emit(stream);
    if (!result.Success) throw new InvalidOperationException(string.Join("\n", result.Diagnostics));

    stream.Position = 0;
    var context = new AssemblyLoadContext("plugin", isCollectible: true);
    Assembly assembly = context.LoadFromStream(stream);
    var hello = assembly.GetType("Plugin")!.GetMethod("Hello")!.CreateDelegate<Func<string, string>>();
    Console.WriteLine($"{hello("Shop")} ({stream.Length > 0}, {assembly.GetName().Name})");
    context.Unload();
    return new WeakReference(context);
}
```

```text
Hello, Shop (True, Plugin)
unloaded: True
```

- `isCollectible: true` разрешает выгрузку.
- `Unload()` только просит: контекст исчезнет, когда на его типы, объекты и делегаты никто не ссылается. Проверка через `WeakReference` это подтверждает.
- `NoInlining` отделяет метод, чтобы его локальные переменные не держали сборку.
- Одна забытая подписка на событие или статический кэш (например, сериализатора) удержит всё.

Подробнее о контекстах загрузки — в документации из источников.

## Ссылки и платформа

`TRUSTED_PLATFORM_ASSEMBLIES` содержит пути ко всем сборкам приложения. В программе, изданной одним файлом, путей нет: сборки внутри неё. Там берут пакет `Basic.Reference.Assemblies` или поставляют ссылочные сборки рядом.

## Когда что выбрать

| Нужно | Средство |
|---|---|
| одно выражение с данными | `CSharpScript` и делегат |
| интерактивная консоль | `ContinueWithAsync` |
| классы, выгрузка, отладочные символы | `Emit` и `AssemblyLoadContext` |
| выражение без Roslyn | деревья выражений, `Expression.Compile()` |

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `EvaluateAsync` в цикле | утечка сборок, медленно | делегат в словаре |
| тип `globals` не `public` | ошибка доступа | открытый тип |
| одновременная первая компиляция | лишняя работа | `Lazy<T>` |
| ожидание немедленной выгрузки | «утечка» в тесте | слабая ссылка и сборка мусора |
| отмена через `CancellationToken` | бесконечный цикл не остановится | отдельный процесс |

## Связанные материалы

- [01 · Компилятор как библиотека](../01-compiler-pipeline/overview.ru.md)
- [07 · Инкрементальные генераторы](../07-source-generators/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [Scripting API samples](https://github.com/dotnet/roslyn/blob/main/docs/wiki/Scripting-API-Samples.md)
- [Assembly unloadability](https://learn.microsoft.com/dotnet/standard/assembly/unloadability)
