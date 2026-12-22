---
title: "Справочник исключений .NET: базовая теория"
lang: ru
track: csharp
kind: module
doc: basics
slug: 08a-exceptions-catalog
part: 1
tags: [exceptions, exception-hierarchy, argument-validation, throw-helpers, throw-expression]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Справочник исключений .NET: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [08 · Исключения](../08-exceptions/basics.ru.md) — `try`/`catch`/`finally` · **Время:** ~1,5 ч

[Модуль 08](../08-exceptions/overview.ru.md) объясняет, как работают `try`, `catch` и `finally`. Здесь — **справочник**: какие исключения бросает стандартная библиотека и почему, как устроена иерархия, какими вспомогательными методами проверять аргументы и как бросать исключения выражением. Синтаксис, повторный бросок, асинхронный код и свои типы — в [продвинутой теории](advanced.ru.md), события, особые случаи, стоимость и полная таблица типов — в [экспертной](expert.ru.md). Примеры лежат в [code/Examples](code/Examples/Ex01_Catalog.cs), тесты запускаются `dotnet test` в `code/`.

## Карта темы

| Вопрос | Где ответ |
|---|---|
| Что за исключение и откуда оно? | [иерархия](#иерархия), [типичные причины](#типичные-причины) |
| Как проверить аргументы? | [методы `ThrowIf…`](#проверка-аргументов-методами-throwif) |
| Как бросить исключение в выражении? | [throw-выражение](#throw-выражение) |
| Как ловить и повторно бросать? | [продвинутая теория](advanced.ru.md) |
| Что бросает файловая система? | [ошибки ввода-вывода](#ошибки-ввода-вывода) |

## Иерархия

Все исключения наследуют от `System.Exception`. Почти все типы стандартной библиотеки — потомки `SystemException`; свои исключения наследуют напрямую от `Exception` ([почему](advanced.ru.md#свои-исключения)). Цепочку базовых типов можно получить рефлексией:

```csharp
// The chain of base types, from the exception up to System.Exception.
public static string Chain(Type type)
{
    var names = new List<string>();
    for (var t = type; t is not null; t = t.BaseType) names.Add(t.Name);
    return string.Join(" > ", names.TakeWhile(n => n != "Object"));
}

public static string[] Hierarchies() =>
[
    Chain(typeof(ArgumentNullException)),
    Chain(typeof(FileNotFoundException)),
    Chain(typeof(ObjectDisposedException)),
    Chain(typeof(TaskCanceledException)),
    Chain(typeof(KeyNotFoundException)),
    Chain(typeof(OverflowException)),
];
```

Результат:

```text
ArgumentNullException > ArgumentException > SystemException > Exception
FileNotFoundException > IOException > SystemException > Exception
ObjectDisposedException > InvalidOperationException > SystemException > Exception
TaskCanceledException > OperationCanceledException > SystemException > Exception
KeyNotFoundException > SystemException > Exception
OverflowException > ArithmeticException > SystemException > Exception
```

Из иерархии следуют правила перехвата: `catch (ArgumentException)` поймает и `ArgumentNullException`; `catch (IOException)` — и `FileNotFoundException`; `catch (OperationCanceledException)` — и `TaskCanceledException`; `catch (InvalidOperationException)` — и `ObjectDisposedException`. Конкретные типы ставят выше общих.

| Группа | Базовый тип | Смысл |
|---|---|---|
| Ошибки аргументов | `ArgumentException` | метод получил недопустимое значение: `ArgumentNullException`, `ArgumentOutOfRangeException` |
| Ошибки состояния | `InvalidOperationException` | вызов не подходит текущему состоянию объекта: `ObjectDisposedException` |
| Арифметика | `ArithmeticException` | `OverflowException`, `DivideByZeroException`, `NotFiniteNumberException` |
| Ввод-вывод | `IOException` | файлы, потоки, сеть: `FileNotFoundException`, `DirectoryNotFoundException`, `EndOfStreamException` |
| Отмена | `OperationCanceledException` | отмена — не сбой: `TaskCanceledException` |
| Формат | `FormatException` | строка не соответствует формату |

## Типичные причины

Таблица ниже — результат запуска: ошибка и тип исключения, которое она на самом деле даёт.

```csharp
// What really throws: the exception type name for each everyday mistake.
public static (string Mistake, string Type)[] Causes()
{
    string? text = null;
    int[] array = new int[2];
    var list = new List<int> { 1 };
    var dict = new Dictionary<string, int>();
    object boxed = "text";
    int zero = 0, index = 5;
    object[] strings = new string[1];
    int? none = null;

    return
    [
        Throws("text.Length on null", () => text!.Length),
        Throws("array[5]", () => array[index]),
        Throws("list[5]", () => list[index]),
        Throws("dict[\"x\"]", () => dict["x"]),
        Throws("int.Parse(\"x\")", () => int.Parse("x", CultureInfo.InvariantCulture)),
        Throws("int.Parse(\"99999999999\")", () => int.Parse("99999999999", CultureInfo.InvariantCulture)),
        Throws("(int)boxed string", () => (int)boxed),
        Throws("1 / zero", () => 1 / zero),
        Throws("checked(int.MaxValue + 1)", () => checked(int.MaxValue + index - 4)),
        Throws("new int[-1]", () => new int[index - 6].Length),
        Throws("strings[0] = 1", () => { strings[0] = 1; return 0; }),
        Throws("none.Value", () => none!.Value),
        Throws("Enumerable.Empty<int>().First()", () => Enumerable.Empty<int>().First()),
        Throws("Stack<int>().Pop()", () => new Stack<int>().Pop()),
        Throws("\"abc\".Substring(5)", () => "abc".Substring(index).Length),
        Throws("Guid.Parse(\"x\")", () => Guid.Parse("x").GetHashCode()),
        Throws("Enum.Parse<DayOfWeek>(\"Funday\")", () => (int)Enum.Parse<DayOfWeek>("Funday")),
        Throws("new Uri(\"not a uri\")", () => new Uri("not a uri").Port),
        Throws("foreach + list.Add", () => { foreach (var x in list) list.Add(x); return 0; }),
        Throws("new byte[int.MaxValue]", () => new byte[int.MaxValue].Length),
    ];

    static (string, string) Throws<T>(string mistake, Func<T> action)
    {
        try { action(); return (mistake, "no exception"); }
        catch (Exception e) { return (mistake, e.GetType().Name); }
    }
}
```

| Ошибка | Исключение |
|---|---|
| `text.Length` при `text == null` | `NullReferenceException` |
| `array[5]` при длине 2 | `IndexOutOfRangeException` |
| `list[5]` при одном элементе | `ArgumentOutOfRangeException` |
| `dict["x"]`, ключа нет | `KeyNotFoundException` |
| `int.Parse("x")` | `FormatException` |
| `int.Parse("99999999999")` | `OverflowException` |
| `(int)boxed` при строке в `object` | `InvalidCastException` |
| `1 / zero` для `int` | `DivideByZeroException` |
| `checked(int.MaxValue + 1)` | `OverflowException` |
| `new int[-1]` | `OverflowException` |
| `strings[0] = 1` для `object[]`, созданного как `string[]` | `ArrayTypeMismatchException` |
| `Nullable<int>.Value` при `null` | `InvalidOperationException` |
| `Enumerable.Empty<int>().First()` | `InvalidOperationException` |
| `new Stack<int>().Pop()` | `InvalidOperationException` |
| `"abc".Substring(5)` | `ArgumentOutOfRangeException` |
| `Guid.Parse("x")` | `FormatException` |
| `Enum.Parse<DayOfWeek>("Funday")` | `ArgumentException` |
| `new Uri("not a uri")` | `UriFormatException` |
| `list.Add` внутри `foreach` по этому списку | `InvalidOperationException` |
| `new byte[int.MaxValue]` | `OutOfMemoryException` |

Две подсказки для чтения таблицы. Индексатор массива (`IndexOutOfRangeException`) и индексатор `List<T>` (`ArgumentOutOfRangeException`) — разные типы. `InvalidOperationException` — «мусорная корзина» для нарушений состояния: пустая коллекция, изменение при обходе, пустой `Nullable`.

## Ошибки ввода-вывода

```csharp
// File system failures: which type for which situation.
public static string[] IoFailures()
{
    var missing = Path.Combine(Path.GetTempPath(), "learn-08a-" + Guid.NewGuid().ToString("N"));
    string Name(Action a)
    {
        try { a(); return "no exception"; }
        catch (Exception e) { return e.GetType().Name; }
    }

    var folder = Directory.CreateDirectory(missing);
    try
    {
        return
        [
            Name(() => File.ReadAllText(Path.Combine(missing, "a.txt"))),                     // file absent
            Name(() => File.ReadAllText(Path.Combine(missing, "no-dir", "a.txt"))),           // folder absent
            Name(() => File.ReadAllText(missing)),                                            // a directory, not a file
            Name(() => File.ReadAllText("bad\0name")),                                        // invalid path
            Name(() => { var p = Path.Combine(missing, "x"); File.WriteAllText(p, ""); new FileStream(p, FileMode.CreateNew).Dispose(); }),   // already exists
        ];
    }
    finally { folder.Delete(true); }
}
```

Результат (одинаковый на Windows 11 и Ubuntu 24.04):

```text
FileNotFoundException            файла нет
DirectoryNotFoundException       нет папки по пути
UnauthorizedAccessException      путь указывает на папку, а не на файл
ArgumentException                недопустимый символ в пути
IOException                      FileMode.CreateNew, а файл уже есть
```

Отдельного типа «доступ запрещён» у `IOException` нет: нехватка прав и путь к папке дают `UnauthorizedAccessException`, который **не** потомок `IOException`. Ловите оба, если нужна общая реакция: `catch (Exception e) when (e is IOException or UnauthorizedAccessException)`. Больше про файлы — в [модуле 12b](../12b-files-and-streams/overview.ru.md).

## Проверка аргументов методами ThrowIf

Публичный метод проверяет аргументы первым делом. Вместо ручных `if (x is null) throw …` в стандартной библиотеке есть статические методы. Они сами подставляют имя параметра: его берёт атрибут `CallerArgumentExpression`.

```csharp
// Every static helper reports the type, the parameter name and the first line of the message.
public static string[] Argument()
{
    string? name = null;
    var empty = "";
    var blank = "  ";
    var zero = 0;
    var count = -1;
    return
    [
        Describe(() => ArgumentNullException.ThrowIfNull(name)),
        Describe(() => ArgumentException.ThrowIfNullOrEmpty(empty)),
        Describe(() => ArgumentException.ThrowIfNullOrWhiteSpace(blank)),
        Describe(() => ArgumentOutOfRangeException.ThrowIfNegative(count)),
        Describe(() => ArgumentOutOfRangeException.ThrowIfZero(zero)),
        Describe(() => ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count)),
        Describe(() => ArgumentOutOfRangeException.ThrowIfGreaterThan(count, -5)),
        Describe(() => ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(count, -1)),
        Describe(() => ArgumentOutOfRangeException.ThrowIfEqual(count, -1)),
        Describe(() => ArgumentOutOfRangeException.ThrowIfNotEqual(count, 0)),
    ];
}

private static string Describe(Action action)
{
    try { action(); return "no exception"; }
    catch (ArgumentException e) { return $"{e.GetType().Name}({e.ParamName}): {e.Message.Split('\n')[0].Trim()}"; }
}
```

Результат:

```text
ArgumentNullException(name): Value cannot be null. (Parameter 'name')
ArgumentException(empty): The value cannot be an empty string. (Parameter 'empty')
ArgumentException(blank): The value cannot be an empty string or composed entirely of whitespace. (Parameter 'blank')
ArgumentOutOfRangeException(count): count ('-1') must be a non-negative value. (Parameter 'count')
ArgumentOutOfRangeException(zero): zero ('0') must be a non-zero value. (Parameter 'zero')
ArgumentOutOfRangeException(count): count ('-1') must be a non-negative and non-zero value. (Parameter 'count')
ArgumentOutOfRangeException(count): count ('-1') must be less than or equal to '-5'. (Parameter 'count')
ArgumentOutOfRangeException(count): count ('-1') must be greater than '-1'. (Parameter 'count')
ArgumentOutOfRangeException(count): count ('-1') must not be equal to '-1'. (Parameter 'count')
ArgumentOutOfRangeException(count): count ('-1') must be equal to '0'. (Parameter 'count')
```

| Метод | Бросает, если | С версии |
|---|---|---|
| `ArgumentNullException.ThrowIfNull(x)` | `x` равен `null` | .NET 6 |
| `ArgumentException.ThrowIfNullOrEmpty(s)` | `null` или `""` | .NET 7 |
| `ArgumentException.ThrowIfNullOrWhiteSpace(s)` | `null`, `""` или только пробелы | .NET 8 |
| `ArgumentOutOfRangeException.ThrowIfNegative(v)` | `v < 0` | .NET 8 |
| `…ThrowIfZero(v)`, `…ThrowIfNegativeOrZero(v)` | `v == 0`; `v <= 0` | .NET 8 |
| `…ThrowIfGreaterThan(v, max)`, `…ThrowIfGreaterThanOrEqual(v, max)` | `v > max`; `v >= max` | .NET 8 |
| `…ThrowIfLessThan(v, min)`, `…ThrowIfLessThanOrEqual(v, min)` | `v < min`; `v <= min` | .NET 8 |
| `…ThrowIfEqual(v, x)`, `…ThrowIfNotEqual(v, x)` | `v == x`; `v != x` | .NET 8 |
| `ObjectDisposedException.ThrowIf(cond, obj)` | `cond` истинно: объект уже освобождён | .NET 7 |

Все эти методы обобщённые, но ограничения у них разные (проверено рефлексией). `ThrowIfNegative`, `ThrowIfZero` и `ThrowIfNegativeOrZero` требуют числовой тип (`INumberBase<T>`: `int`, `long`, `double`, `decimal`). `ThrowIfGreaterThan…` и `ThrowIfLessThan…` принимают любой `IComparable<T>`, в том числе `TimeSpan` и `DateTime`. У `ThrowIfEqual` и `ThrowIfNotEqual` ограничений нет.

Если выражение аргумента сложное, имя параметра в сообщении — это **текст выражения**, а не имя параметра метода. Поэтому в примере выше сообщение называет `empty`, а не `""`: проверяйте именно параметры и локальные переменные, а не литералы.

### Объект уже освобождён

```csharp
private sealed class Connection : IDisposable
{
    private bool _disposed;
    public void Dispose() => _disposed = true;
    public void Send() { ObjectDisposedException.ThrowIf(_disposed, this); }
}

public static string Disposed()
{
    var c = new Connection();
    c.Dispose();
    try { c.Send(); return "no exception"; }
    catch (ObjectDisposedException e) { return $"{e.ObjectName.Split('+')[^1]}: {e.Message.Split('\n')[0].TrimEnd()}"; }
}
```

Результат: `Connection: Cannot access a disposed object.` Первым аргументом в `ThrowIf` идёт условие (поле `_disposed`), вторым — сам объект; имя берётся из его типа.

## Своя проверка условий

Если готового метода нет, оформите проверку как метод с двумя атрибутами: `[DoesNotReturn]` сообщает компилятору, что ветка заканчивается броском, а `[CallerArgumentExpression]` подставляет текст условия в сообщение.

```csharp
// [DoesNotReturn] tells the compiler that the branch ends; the expression text becomes the message.
[DoesNotReturn]
private static void Fail(string message) => throw new InvalidOperationException(message);

public static void Require([DoesNotReturnIf(false)] bool condition,
    [CallerArgumentExpression(nameof(condition))] string? expression = null)
{
    if (!condition) Fail($"Requirement failed: {expression}");
}

public static string Guard()
{
    var items = new List<int>();
    try { Require(items.Count > 0); return "no exception"; }
    catch (InvalidOperationException e) { return e.Message; }
}
```

Результат: `Requirement failed: items.Count > 0`. Атрибут `[DoesNotReturnIf(false)]` на параметре `condition` учит анализатор nullable: после `Require(x is not null)` компилятор считает `x` ненулевым.

## Throw-выражение

С C# 7 `throw` — выражение: его можно писать справа от `??`, в ветках `?:` и в ветках `switch`.

```csharp
// A throw expression fits into ??, ?: and switch arms.
public static string Parse(string? text, int kind) =>
    (text ?? throw new ArgumentNullException(nameof(text))).Trim() + kind switch
    {
        0 => "!",
        1 => "?",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "kind must be 0 or 1"),
    };

public static (string, string, string) ThrowExpression()
{
    var ok = Parse(" a ", 1);
    string Try(Func<string> f)
    {
        try { return f(); }
        catch (ArgumentException e) { return e.GetType().Name + ":" + e.ParamName; }
    }
    return (ok, Try(() => Parse(null, 0)), Try(() => Parse("x", 7)));
}
```

Результат: `("a?", "ArgumentNullException:text", "ArgumentOutOfRangeException:kind")`. Обратите внимание на аргументы `ArgumentOutOfRangeException`: имя параметра, фактическое значение и сообщение передаются конструктору явно, а ручной бросок, в отличие от `ThrowIf…`, не подставляет их сам.

## Ошибки новичка

- `catch (Exception)` там, где можно проверить условие заранее или использовать [шаблон Try](advanced.ru.md#альтернативы-исключениям).
- `NullReferenceException`, `IndexOutOfRangeException`, `InvalidCastException` — **баги в коде**, а не ошибки, которые надо ловить. Их исправляют.
- Проверка аргументов после начала работы: исключение должно прийти сразу, до побочных эффектов.
- `NotImplementedException` в «готовом» коде и `NotSupportedException` там, где нужен `InvalidOperationException` ([различия](advanced.ru.md#три-не-доступно)).
- Сообщение без данных: «Неверное значение» не помогает; укажите, что получили и что ожидали.

## Связанные материалы

- Назад: [08 · Исключения](../08-exceptions/basics.ru.md), [обзор модуля](overview.ru.md)
- Дальше: [продвинутая теория](advanced.ru.md)
- Рядом: [02b · Числа и математика](../02b-numeric-types-and-math/overview.ru.md) (`OverflowException`, `checked`), [06a · Коллекции](../06a-collections-catalog/overview.ru.md), [12b · Файлы и потоки](../12b-files-and-streams/overview.ru.md)

## Источники

- [Exception class](https://learn.microsoft.com/dotnet/api/system.exception)
- [Exception class and properties](https://learn.microsoft.com/dotnet/standard/exceptions/exception-class-and-properties)
- [ArgumentNullException.ThrowIfNull](https://learn.microsoft.com/dotnet/api/system.argumentnullexception.throwifnull)
- [ArgumentOutOfRangeException](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception)
- [ObjectDisposedException.ThrowIf](https://learn.microsoft.com/dotnet/api/system.objectdisposedexception.throwif)
- [throw expression](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/exception-handling-statements#the-throw-expression)
