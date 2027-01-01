---
title: "01 · Среда выполнения и IL: продвинутая теория"
lang: ru
track: dotnet-internals
kind: module
doc: advanced
slug: 01-runtime-and-il
part: 1
tags: [dotnet, clr, il, metadata, assemblies]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 01 · Среда выполнения и IL: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Что скрывает синтаксис

Пять коротких методов и их IL. Одинаковый на вид C# даёт разные инструкции.

`app.cs`:

```csharp
Console.WriteLine(Samples.Describe("tea", 3));

public static class Samples
{
    public static string Describe(string name, int count) => $"{name} x{count}";
    public static object Box(int value) => value;
    public static int Length(string text) => text.Length;
    public static int LengthOrZero(string? text) => text?.Length ?? 0;
    public static string Text<T>(T value) where T : notnull => value.ToString()!;
}
```

```bash
dotnet build app.cs -c Release -o out > build.txt
ilspycmd -il -t Samples out/app.dll | grep -E 'IL_|static' | sed -E 's/^\s+//; s/\[System\.Runtime\]//g'
```

```text
.method public hidebysig static
IL_0000: ldloca.s 0
IL_0002: ldc.i4.2
IL_0003: ldc.i4.2
IL_0004: call instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::.ctor(int32, int32)
IL_0009: ldloca.s 0
IL_000b: ldarg.0
IL_000c: call instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(string)
IL_0011: ldloca.s 0
IL_0013: ldstr " x"
IL_0018: call instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendLiteral(string)
IL_001d: ldloca.s 0
IL_001f: ldarg.1
IL_0020: call instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted<int32>(!!0)
IL_0025: ldloca.s 0
IL_0027: call instance string System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::ToStringAndClear()
IL_002c: ret
.method public hidebysig static
IL_0000: ldarg.0
IL_0001: box System.Int32
IL_0006: ret
.method public hidebysig static
IL_0000: ldarg.0
IL_0001: callvirt instance int32 System.String::get_Length()
IL_0006: ret
.method public hidebysig static
IL_0000: ldarg.0
IL_0001: brtrue.s IL_0005
IL_0003: ldc.i4.0
IL_0004: ret
IL_0005: ldarg.0
IL_0006: call instance int32 System.String::get_Length()
IL_000b: ret
.method public hidebysig static
IL_0000: ldarga.s 'value'
IL_0002: constrained. !!T
IL_0008: callvirt instance string System.Object::ToString()
IL_000d: ret
```

- **`Describe`**: интерполяция — не `string.Format`, а обработчик-структура. Число вставлено через `AppendFormatted<int32>` без упаковки.
- **`Box`**: `box System.Int32` — здесь появится новый объект в куче. Поиск `box` в IL — самый быстрый способ найти скрытую [упаковку](../03-type-system-and-layout/overview.ru.md).
- **`Length`**: `callvirt` вызывает метод и заодно проверяет ссылку на `null`.
- **`LengthOrZero`**: `?.` превратился в ветвление `brtrue.s`. После него компилятор уже знает, что ссылка не пуста, и пишет `call`.
- **`Text`**: `constrained.` перед `callvirt` разрешает среде вызвать `ToString` у структуры напрямую, без упаковки.

## Инструкции, которые стоит узнавать

| Инструкция | Значит | На что обратить внимание |
|---|---|---|
| `newobj` | новый объект или значение структуры | выделение, если это класс |
| `newarr` | новый массив | скрытый `params` |
| `box`, `unbox.any` | упаковка и обратно | выделение на каждом проходе цикла |
| `ldftn` + `newobj` | создание делегата | захват переменных в лямбде |
| `callvirt` | вызов с выбором метода или проверкой `null` | |
| `ldsfld`, `stsfld` | статическое поле | возможен запуск статического конструктора |
| `isinst`, `castclass` | `as`/`is` и приведение | |
| `leave`, `endfinally` | выход из `try` и `finally` | |
| `switch` | таблица переходов | |

## Свой метод во время работы

Пример из [обзора](overview.ru.md) собирает метод из инструкций. Так работают сериализаторы и ORM: один раз создают быстрый метод вместо рефлексии на каждый вызов. Писать IL руками приходится редко: деревья выражений дают то же с проверкой типов.

`app.cs`:

```csharp
#:property PublishAot=false
using System.Linq.Expressions;
using System.Reflection;

var order = new Order { Number = 1001, City = "Omsk" };
foreach (var (name, get) in Readers<Order>())
    Console.WriteLine($"{name} = {get(order)}");

static Dictionary<string, Func<T, object?>> Readers<T>() => typeof(T).GetProperties().ToDictionary(p => p.Name, p =>
{
    var item = Expression.Parameter(typeof(T));
    return Expression.Lambda<Func<T, object?>>(Expression.Convert(Expression.Property(item, p), typeof(object)), item).Compile();
});

class Order { public int Number { get; init; } public string City { get; init; } = ""; }
```

```text
Number = 1001
City = Omsk
```

В [Native AOT](../11-native-aot-and-trimming/overview.ru.md) машинный код создать во время работы нельзя, поэтому новые библиотеки переходят на [генераторы исходного кода](../../../roslyn/modules/07-source-generators/overview.ru.md).

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| компилировать выражение на каждый вызов | миллисекунды вместо наносекунд | кэшировать делегат |
| смотреть IL сборки Debug | выводы о лишних командах | только Release |
| `object` в сигнатуре «для удобства» | упаковка у каждого вызова | обобщённый параметр |
| сравнивать варианты по числу инструкций | неверный выбор | измерить [BenchmarkDotNet](../../../csharp/modules/19-performance/overview.ru.md) |

## Связанные материалы

- [Загрузка сборок](../02-assembly-loading/overview.ru.md)
- [JIT-компиляция](../04-jit/overview.ru.md)
- [Компилятор как библиотека](../../../roslyn/modules/01-compiler-pipeline/overview.ru.md)
- [Компиляторы](../../../compilers/overview.ru.md)
- [Платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)

## Источники

- [OpCodes](https://learn.microsoft.com/dotnet/api/system.reflection.emit.opcodes)
- [Expression trees](https://learn.microsoft.com/dotnet/csharp/advanced-topics/expression-trees/)
- [DynamicMethod](https://learn.microsoft.com/dotnet/api/system.reflection.emit.dynamicmethod)
