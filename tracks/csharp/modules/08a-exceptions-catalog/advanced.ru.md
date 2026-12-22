---
title: "Справочник исключений .NET: продвинутая теория"
lang: ru
track: csharp
kind: module
doc: advanced
slug: 08a-exceptions-catalog
part: 1
tags: [exceptions, exception-filters, exception-dispatch-info, aggregate-exception, async-exceptions, custom-exceptions, result-pattern, try-pattern]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Справочник исключений .NET: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [10 · Async/await](../10-async-await/basics.ru.md) · **Время:** ~2,5 ч

Порядок обработки, устройство самого исключения, повторный бросок без потери стека, исключения в асинхронном коде, проектирование своих типов и альтернативы исключениям. Базовые правила `try`/`catch`/`finally` — в [модуле 08](../08-exceptions/advanced.ru.md); здесь они проверены запуском на .NET 11 и дополнены тем, чего там нет. Примеры — в [code/Examples](code/Examples/Ex03_Syntax.cs).

## Порядок catch и фильтры

Выполняется первый подходящий `catch` сверху вниз. Фильтр `when` — часть условия подбора: если он вернул `false`, обработчик считается неподходящим, и поиск идёт дальше.

```csharp
// The first matching catch wins; a filter that returns false is "no match".
public static string[] CatchOrder()
{
    static string Run(Exception e)
    {
        try { throw e; }
        catch (ArgumentNullException) { return "ArgumentNull"; }
        catch (ArgumentException ex) when (ex.ParamName == "id") { return "Argument(id)"; }
        catch (ArgumentException) { return "Argument"; }
        catch (Exception ex) when (ex is IOException or TimeoutException) { return "IO or timeout"; }
        catch { return "anything else"; }   // also non-CLS objects; here equal to catch (Exception)
    }

    return
    [
        Run(new ArgumentNullException("x")),
        Run(new ArgumentException("m", "id")),
        Run(new ArgumentException("m", "other")),
        Run(new FileNotFoundException()),
        Run(new TimeoutException()),
        Run(new InvalidCastException()),
    ];
}
```

Результат: `ArgumentNull`, `Argument(id)`, `Argument`, `IO or timeout`, `IO or timeout`, `anything else`. Правила:

- Конкретный тип выше общего; обратный порядок компилятор не пропустит (ошибка CS0160).
- `catch { }` без типа перехватывает всё, что бросили; в C# это то же, что `catch (Exception)`: исключения не-CLS объектов оборачиваются средой в `RuntimeWrappedException`.
- Несколько типов в одном обработчике записывают через `when (e is A or B)`.
- Фильтр не должен бросать исключений: исключение из фильтра подавляется, фильтр считается ложным, а в обработчики выше уходит исходное исключение (проверено запуском).

## Два прохода: фильтры до finally

Обработка идёт в два прохода. Сначала среда ищет подходящий обработчик вверх по стеку и вычисляет фильтры, и только потом разматывает стек, выполняя `finally`.

```csharp
// Pass 1 finds a handler and runs filters; pass 2 unwinds and runs finally blocks.
public static string TwoPass()
{
    var log = new List<string>();
    void Inner()
    {
        try { throw new InvalidOperationException(); }
        finally { log.Add("inner finally"); }
    }

    try
    {
        try { Inner(); }
        catch (InvalidOperationException) when (Log(log, "filter")) { log.Add("never"); }
    }
    catch (InvalidOperationException) { log.Add("outer catch"); }

    return string.Join(" > ", log);

    static bool Log(List<string> log, string text) { log.Add(text); return false; }   // false: keep searching
}
```

Результат: `filter > inner finally > outer catch`. Следствия:

- Фильтр видит состояние **до** разматывания: локальные переменные и стек ещё на месте. Поэтому `catch (Exception e) when (Log(e))` с `Log`, возвращающим `false`, пишет в лог, не перехватывая исключение и не меняя стек.
- Но `finally` внутренних блоков выполнится позже фильтра: фильтр не должен полагаться на то, что `finally` уже что-то освободил.

## Правила finally

```csharp
private static int ReturnBeforeFinally()
{
    var x = 1;
    try { return x; }          // the value 1 is saved here
    finally { x = 99; }        // changing the local does not change the result
}

private static string FinallyReplaces()
{
    try
    {
        try { throw new InvalidOperationException("original"); }
        finally { throw new TimeoutException("from finally"); }   // the original is lost
    }
    catch (Exception e) { return $"{e.GetType().Name}: {e.Message}, inner={(e.InnerException?.Message ?? "none")}"; }
}

private static string FinallyAfterReturnInCatch()
{
    var log = new List<string>();
    string Local()
    {
        try { throw new Exception(); }
        catch { log.Add("catch"); return "returned"; }
        finally { log.Add("finally"); }
    }
    return Local() + ": " + string.Join(",", log);
}

public static (int, string, string) FinallyRules() => (ReturnBeforeFinally(), FinallyReplaces(), FinallyAfterReturnInCatch());
```

Результат: `(1, "TimeoutException: from finally, inner=none", "returned: catch,finally")`.

- Возвращаемое значение вычисляется **до** `finally`; присваивание локальной переменной в `finally` его не меняет (кроме ссылочного типа, чьи поля можно менять).
- Исключение из `finally` заменяет текущее; исходное **теряется** и в `InnerException` не попадает (`inner=none`).
- `return` внутри `finally` запрещён (CS0157).
- `finally` выполняется и после `return` в `catch`.

## await и yield в блоках

Внутри `catch` и `finally` разрешён `await`:

```csharp
// await is allowed in catch and finally since C# 6.
public static async Task<string> AwaitInCatch()
{
    var log = new List<string>();
    try
    {
        await Task.Delay(1);
        throw new InvalidOperationException("boom");
    }
    catch (InvalidOperationException e)
    {
        await Task.Delay(1);
        log.Add("catch " + e.Message);
    }
    finally
    {
        await Task.Delay(1);
        log.Add("finally");
    }
    return string.Join(", ", log);
}
```

Результат: `catch boom, finally`. В итераторе (`yield return`) ограничения другие: `yield` нельзя в блоке `try` с `catch` (CS1626) и в самом `catch`/`finally`, но можно в `try`/`finally`:

```csharp
// yield return is allowed in try/finally, not in try with catch (compiler error CS1626).
private static IEnumerable<int> WithFinally(List<string> log)
{
    try { yield return 1; yield return 2; }
    finally { log.Add("iterator finally"); }
}

public static string YieldInTry()
{
    var log = new List<string>();
    foreach (var x in WithFinally(log)) { log.Add($"got {x}"); break; }   // Dispose runs the finally block
    return string.Join(", ", log);
}
```

Результат: `got 1, iterator finally`. `finally` итератора выполняется, когда `foreach` вызывает `Dispose` перечислителя после `break`: так устроено освобождение ресурсов в LINQ.

## using и исключение из Dispose

`using` — это `try`/`finally` с вызовом `Dispose`. Ресурсы закрываются в порядке, обратном объявлению, а исключение из `Dispose` замещает исключение из тела:

```csharp
private sealed class Res(string name, bool failOnDispose, List<string> log) : IDisposable
{
    public void Dispose()
    {
        log.Add("dispose " + name);
        if (failOnDispose) throw new InvalidOperationException("dispose " + name);
    }
}

// An exception from Dispose replaces the one from the body; the resources close in reverse order.
public static string UsingMasking()
{
    var log = new List<string>();
    try
    {
        using var a = new Res("a", false, log);
        using var b = new Res("b", true, log);
        throw new ArgumentException("body");
    }
    catch (Exception e) { log.Add($"caught {e.GetType().Name}: {e.Message}"); }
    return string.Join(" > ", log);
}
```

Результат: `dispose b > dispose a > caught InvalidOperationException: dispose b`. Исходный `ArgumentException("body")` потерян. Поэтому `Dispose` не должен бросать: ловите ожидаемые сбои внутри него или собирайте их ([упражнение 3](exercises.ru.md)). Подробнее об освобождении — [12 · Память и GC](../12-memory-and-gc/overview.ru.md).

## Устройство исключения

Исключение, которое создали, но не бросили, не имеет ни стека, ни точки броска:

```csharp
// An exception that was created but not thrown has no stack trace and no target site.
public static (bool, bool, string) NotThrown()
{
    var e = new InvalidOperationException("created only");
    return (e.StackTrace is null, e.TargetSite is null, e.ToString());
}
```

Результат: `(True, True, "System.InvalidOperationException: created only")`. Стек появляется в момент броска. Свойства брошенного исключения:

```csharp
private static void Thrower() => throw new ArgumentException("bad value", "arg", new KeyNotFoundException("inner"));

public static (string, string, string, int, string, bool) Properties()
{
    try { Thrower(); }
    catch (ArgumentException e)
    {
        e.Data["requestId"] = 42;                        // Data: free-form key/value pairs
        return (
            e.Message.Split('\n')[0],                    // the framework appends "(Parameter 'arg')" on a new line
            e.ParamName!,
            e.TargetSite!.Name,                          // the method that threw
            e.HResult,                                   // COR_E_ARGUMENT
            e.GetBaseException().Message,                // the innermost
            e.StackTrace!.Contains(nameof(Thrower)));
    }
    return default;
}
```

Результат: `("bad value (Parameter 'arg')", "arg", "Thrower", -2147024809, "inner", True)`.

| Свойство | Что это |
|---|---|
| `Message` | текст для человека; у `ArgumentException` в конце добавляется строка `(Parameter '…')` |
| `InnerException` | причина, обёрнутая в это исключение; `GetBaseException()` идёт вглубь до самой первой |
| `StackTrace` | кадры от точки броска до точки перехвата; `null` до броска |
| `TargetSite` | метод, бросивший исключение |
| `Data` | словарь для своего контекста |
| `HResult` | числовой код; для `ArgumentException` это `-2147024809` (`0x80070057`) |
| `Source` | имя сборки (по умолчанию) |
| `HelpLink` | необязательная ссылка на справку |

`ToString()` собирает всё: тип, сообщение, внутренние исключения после `--->` и кадры стека.

```csharp
public static string[] ToStringLines()
{
    try { Thrower(); }
    catch (Exception e)
    {
        // Lines of ToString(): type and message, the inner one after "--->", the stack frames.
        return e.ToString().Split('\n').Select(l => l.TrimEnd('\r')).Select(l => l.Contains(" in ") ? l[..l.IndexOf(" in ", StringComparison.Ordinal)] : l).ToArray();
    }
    return [];
}
```

```text
System.ArgumentException: bad value (Parameter 'arg')
 ---> System.Collections.Generic.KeyNotFoundException: inner
   --- End of inner exception stack trace ---
   at Examples.Anatomy.Thrower()
   at Examples.Anatomy.ToStringLines()
```

(В сборке с отладочной информацией к кадрам добавляется `in файл:line N`; пример их отрезает.) Логируйте `ex.ToString()` или передавайте само исключение логгеру, а не только `ex.Message`: иначе в логе нет стека и причины.

Атрибут `[StackTraceHidden]` убирает метод из стека исключения, не меняя поведение: так прячут вспомогательные методы броска.

```csharp
[StackTraceHidden]
private static void ThrowHelper() => throw new InvalidOperationException("from helper");

private static void Caller() => ThrowHelper();

// [StackTraceHidden] removes the helper from the trace; the caller stays.
public static (bool, bool) HiddenFrame()
{
    try { Caller(); }
    catch (Exception e) { return (e.StackTrace!.Contains(nameof(ThrowHelper)), e.StackTrace.Contains(nameof(Caller))); }
    return default;
}
```

Результат: `(False, True)` — вспомогательный метод скрыт, вызывающий виден. Стек без исключения даёт `new StackTrace()` и `Environment.StackTrace`:

```csharp
public static (bool, bool) Snapshots()
{
    var trace = new StackTrace();                       // the current stack, no exception needed
    var env = Environment.StackTrace;                   // the same as a string
    return (trace.GetFrame(0)!.GetMethod()!.Name == nameof(Snapshots), env.Contains(nameof(Snapshots)));
}
```

А цепочка `InnerException` обходится циклом:

```csharp
public static (int, string) Chain()
{
    var e = new Exception("outer", new InvalidOperationException("middle", new TimeoutException("root")));
    var depth = 0;
    for (Exception? x = e; x is not null; x = x.InnerException) depth++;
    return (depth, e.GetBaseException().GetType().Name);
}
```

Результат: `(3, "TimeoutException")`.

## Повторный бросок

Три способа бросить исключение из `catch` дают три разных результата.

```csharp
// Frames of the stack trace for each form of rethrowing (innermost first).
public static (string, string, string) Forms() => (
    string.Join(" < ", Frames(RethrowKeep).Take(3)),       // throw;       the origin is kept
    string.Join(" < ", Frames(RethrowEx).Take(3)),         // throw ex;    the trace restarts here
    string.Join(" < ", Frames(RethrowWrapped).Take(3)));   // wrapped:     a new exception, the old one is Inner
```

Результат: `("Origin < RethrowKeep", "RethrowEx", "RethrowWrapped")`.

| Запись | Стек | Когда |
|---|---|---|
| `throw;` | сохранён: `Origin` и `RethrowKeep` | перехватили, залогировали, отдали выше |
| `throw ex;` | **теряется**: начинается заново с `RethrowEx` | почти никогда; анализатор CA2200 предупреждает |
| `throw new E("…", ex);` | у нового исключения свой стек, у `ex` — прежний, он в `InnerException` | перевод на уровень абстракции выше |

Когда исключение нужно бросить позже или в другом месте (например, сохранили в поле и бросаете из другого потока), используйте `ExceptionDispatchInfo`:

```csharp
// ExceptionDispatchInfo keeps the original trace even when the exception is thrown later and elsewhere.
public static (bool, bool) Dispatch()
{
    ExceptionDispatchInfo? captured = null;
    try { Origin(); } catch (Exception e) { captured = ExceptionDispatchInfo.Capture(e); }

    try { captured!.Throw(); }
    catch (Exception e)
    {
        var trace = e.StackTrace!;
        return (trace.Contains(nameof(Origin)), trace.Contains("End of stack trace from previous location"));
    }
    return default;
}
```

Результат: `(True, True)`: исходный кадр сохранён, а между старой и новой частями стека стоит строка `--- End of stack trace from previous location ---`. Именно так `await` пробрасывает исключение из задачи.

Два вспомогательных метода (`System.Runtime.ExceptionServices`):

```csharp
// SetCurrentStackTrace gives a never-thrown exception the stack of the place where it is created.
public static (bool, bool, string) SetTrace()
{
    var created = new InvalidOperationException("created, not thrown");
    var before = created.StackTrace is null;
    ExceptionDispatchInfo.SetCurrentStackTrace(created);
    var after = created.StackTrace!.Contains(nameof(SetTrace));

    // SetRemoteStackTrace attaches text, for example a trace received from another process.
    var remote = ExceptionDispatchInfo.SetRemoteStackTrace(new TimeoutException("remote"), "   at Worker.Run()");
    try { throw remote; }
    catch (Exception e) { return (before, after, e.StackTrace!.Split('\n')[0].Trim()); }
}
```

Результат: `(True, True, "at Worker.Run()")`. `SetCurrentStackTrace` (.NET 5) даёт стек исключению, которое не бросали: например, при записи ошибки в `TaskCompletionSource`. `SetRemoteStackTrace` (.NET 6) подставляет текст стека, полученный извне (из другого процесса или по сети).

## Исключения в асинхронном коде

Подробности асинхронности — в [10a](../10a-async-catalog/overview.ru.md); здесь только то, что связано с ошибками.

### Wait и await

```csharp
// Wait() wraps the exception into AggregateException, await rethrows the original.
public static async Task<(string, string)> WaitVsAwait()
{
    var viaWait = "";
    try { Fail("boom", 1).Wait(); }
    catch (Exception e) { viaWait = $"{e.GetType().Name}({e.InnerException!.GetType().Name})"; }

    var viaAwait = "";
    try { await Fail("boom", 1); }
    catch (Exception e) { viaAwait = e.GetType().Name; }

    return (viaWait, viaAwait);
}
```

Результат: `("AggregateException(InvalidOperationException)", "InvalidOperationException")`. `Wait()` и `Result` оборачивают исключение в `AggregateException`; `await` и `GetAwaiter().GetResult()` бросают исходное. Поэтому `catch (InvalidOperationException)` вокруг `.Wait()` не сработает.

### WhenAll

```csharp
// await WhenAll throws only the first exception; the task keeps all of them.
public static async Task<(string, int, string)> WhenAll()
{
    var all = Task.WhenAll(Fail("first", 1), Fail("second", 30), Task.CompletedTask);
    string thrown;
    try { await all; thrown = "no exception"; }
    catch (Exception e) { thrown = e.Message; }
    return (thrown, all.Exception!.InnerExceptions.Count, all.Status.ToString());
}
```

Результат: `("first", 2, "Faulted")`. `await Task.WhenAll(...)` бросает только **первое** исключение, но у задачи сохранены все: `all.Exception.InnerExceptions`. Если нужен полный список, читайте это свойство ([упражнение 6](exercises.ru.md)).

### Отмена не является сбоем

```csharp
// Cancellation is not a failure: the task ends as Canceled, not Faulted - but only if the
// exception carries the token the task was started with.
public static async Task<(string, string, string, string, string)> Cancellation()
{
    using var cts = new CancellationTokenSource();
    var matching = Task.Run(() => { cts.Cancel(); cts.Token.ThrowIfCancellationRequested(); }, cts.Token);
    using var other = new CancellationTokenSource();
    using var mine = new CancellationTokenSource();
    var foreign = Task.Run((Action)(() => throw new OperationCanceledException(other.Token)), mine.Token);   // another token: a plain failure
    var asyncAny = Task.Run(async () => { await Task.Yield(); throw new OperationCanceledException(other.Token); });   // async: any OCE cancels
    var delay = Task.Delay(1000, cts.Token);
    var failed = Fail("x", 1);

    foreach (var t in new[] { matching, foreign, asyncAny, delay, failed })
    {
        try { await t; } catch (Exception) { }
    }
    return (matching.Status.ToString(), foreign.Status.ToString(), asyncAny.Status.ToString(), delay.Status.ToString(), failed.Status.ToString());
}
```

Результат: `("Canceled", "Faulted", "Canceled", "Canceled", "Faulted")` — по порядку `matching`, `foreign`, `asyncAny`, `delay`, `failed`.

- Задача, которая бросила `OperationCanceledException` с **тем же токеном**, которым запущена, получает статус `Canceled`, а не `Faulted`.
- `Task.Run(Action)`: чужой токен делает задачу `Faulted`. Для `async`-делегата любое `OperationCanceledException` даёт `Canceled` независимо от токена.
- `Task.Delay` с отменённым токеном бросает `TaskCanceledException` — потомка `OperationCanceledException`. Ловите базовый тип.

### Исключение приходит при await, а не при вызове

В `async`-методе исключение, в том числе при проверке аргументов, попадает в возвращаемую задачу:

```csharp
// An async method does not throw on the call: the exception lands in the returned task.
private static async Task<int> AsyncParse(string? text)
{
    ArgumentNullException.ThrowIfNull(text);
    await Task.Yield();
    return text.Length;
}

// Validating eagerly: check arguments in a plain method and delegate to a local async function.
private static Task<int> EagerParse(string? text)
{
    ArgumentNullException.ThrowIfNull(text);
    return Core(text);
    static async Task<int> Core(string text) { await Task.Yield(); return text.Length; }
}

public static (bool, bool) ThrowOnCall()
{
    bool Throws(Func<Task<int>> f) { try { f(); return false; } catch (ArgumentNullException) { return true; } }
    return (Throws(() => AsyncParse(null)), Throws(() => EagerParse(null)));
}
```

Результат: `(False, True)`. `AsyncParse(null)` при вызове **не** бросает: исключение появится при `await`. Хотите ошибку сразу — проверяйте аргументы в обычном методе и делегируйте работу локальной `async`-функции. Та же ловушка у итераторов ([экспертная теория](expert.ru.md#проверка-аргументов-в-итераторе)).

### AggregateException

```csharp
public static (string, string, string) AggregateOps()
{
    var inner = new AggregateException(new IOException("io"), new AggregateException(new TimeoutException("t"), new InvalidOperationException("op")));
    var flat = string.Join(",", inner.Flatten().InnerExceptions.Select(e => e.GetType().Name));

    // Handle: the predicate returns true for the ones that are handled; the rest are rethrown together.
    string left;
    try { inner.Flatten().Handle(e => e is IOException or TimeoutException); left = "all handled"; }
    catch (AggregateException e) { left = string.Join(",", e.InnerExceptions.Select(x => x.GetType().Name)); }

    return (flat, left, inner.GetBaseException().GetType().Name);
}
```

Результат: `("IOException,TimeoutException,InvalidOperationException", "InvalidOperationException", "AggregateException")`.

- `Flatten()` разворачивает вложенные `AggregateException` в один плоский список.
- `Handle(предикат)` вызывает предикат для каждого внутреннего исключения; необработанные (`false`) бросаются заново **вместе** в новом `AggregateException`.
- `GetBaseException()` у агрегата возвращает самое глубокое исключение только если внутреннее одно; при нескольких вернёт сам агрегат.

### Parallel и TaskCompletionSource

```csharp
// Parallel.For stops scheduling new iterations after a failure and collects what was thrown.
public static (string, bool) ParallelFor()
{
    try
    {
        Parallel.For(0, 4, new ParallelOptions { MaxDegreeOfParallelism = 1 }, i =>
        {
            if (i == 1) throw new InvalidOperationException("i=1");
        });
        return ("none", false);
    }
    catch (AggregateException e) { return (string.Join(",", e.InnerExceptions.Select(x => x.Message)), true); }
}
```

`Parallel.For`, `Parallel.ForEach` и `Parallel.Invoke` бросают `AggregateException`; после сбоя новые итерации перестают запускаться (в примере исключение пришло с `i=1`). `TaskCompletionSource` превращает ошибку из колбэка в задачу в состоянии `Faulted`:

```csharp
// A TaskCompletionSource turns a callback-style failure into a faulted task.
public static async Task<string> FromSource()
{
    var tcs = new TaskCompletionSource<int>();
    tcs.SetException(new TimeoutException("callback timed out"));
    try { return (await tcs.Task).ToString(); }
    catch (TimeoutException e) { return e.Message + " / " + Task.FromException(new Exception()).Status; }
}
```

Результат: `callback timed out / Faulted`.

## Свои исключения

Исключение — часть контракта метода. Правила проектирования:

- Заводите свой тип, только если вызывающий будет ловить его отдельно или нужны дополнительные данные. Иначе хватит стандартного ([`InvalidOperationException`, `ArgumentException`](basics.ru.md#иерархия)).
- Наследуйте от ближайшего стандартного типа с тем же смыслом: код, который ловит `ArgumentException`, поймает и ваш `InvalidIbanException`.
- Для набора родственных ошибок заведите абстрактный базовый тип области: `catch (BillingException)` ловит всё из биллинга и ничего лишнего.
- Имя заканчивается на `Exception`; тип по умолчанию `sealed`, если от него не наследуют.
- Данные — свойства с типизированными значениями, а сообщение формируйте в конструкторе.

```csharp
// A base type per area lets callers catch "anything from billing" without catching everything.
public abstract class BillingException : Exception
{
    protected BillingException(string message, Exception? inner = null) : base(message, inner) { }
}

public sealed class InsufficientFundsException(decimal balance, decimal required)
    : BillingException($"Balance {balance:0.00} is below the required {required:0.00}.")
{
    public decimal Balance { get; } = balance;
    public decimal Required { get; } = required;
    public decimal Missing => Required - Balance;
}

// Derive from the closest standard type when the meaning is the same: callers already handle it.
public sealed class InvalidIbanException(string value, string? paramName = null)
    : ArgumentException($"'{value}' is not a valid IBAN.", paramName);
```

```csharp
public static (string, decimal, bool, string) Usage()
{
    try { throw new InsufficientFundsException(10m, 25.5m); }
    catch (BillingException e) when (e is InsufficientFundsException f)
    {
        return (f.Message, f.Missing, e is Exception, e.GetType().BaseType!.Name);
    }
}

public static (string, string) StandardBase()
{
    try { throw new InvalidIbanException("XX00", "iban"); }
    catch (ArgumentException e) { return (e.ParamName!, e.Message.Split('\n')[0]); }   // caught as the standard type
}
```

Результат: `("Balance 10.00 is below the required 25.50.", 15.5, True, "BillingException")` и `("iban", "'XX00' is not a valid IBAN. (Parameter 'iban')")`. Атрибут `[Serializable]` и конструктор сериализации больше не нужны: API унаследованной сериализации помечены устаревшими (предупреждение `SYSLIB0051` для конструктора `(SerializationInfo, StreamingContext)` и `GetObjectData`).

`Data` хранит контекст без нового типа и переживает `throw;`:

```csharp
// Data carries context without a new type; keys should be strings or serializable values.
public static (object?, int) DataBag()
{
    try
    {
        try { throw new InvalidOperationException("db"); }
        catch (Exception e) { e.Data["orderId"] = 17; e.Data["attempt"] = 2; throw; }
    }
    catch (Exception e) { return (e.Data["orderId"], e.Data.Count); }
}
```

Результат: `(17, 2)`. В `Data` кладите простые значения и не секреты: словарь попадает в дампы и логи.

## Альтернативы исключениям

Исключение дорого стоит ([цена — в экспертной теории](expert.ru.md#стоимость)) и скрыто в сигнатуре. Для **ожидаемых** исходов используют значения.

### Шаблон Try

```csharp
// The Try pattern: bool result, value in out. The failure is an expected outcome, not an exception.
public static bool TryParsePercent(string? text, out int value)
{
    value = 0;
    if (text is null || !text.EndsWith('%')) return false;
    return int.TryParse(text.AsSpan(0, text.Length - 1), NumberStyles.None, CultureInfo.InvariantCulture, out value) && value <= 100;
}

public static (bool, int, bool, bool) TryDemo()
{
    var ok = TryParsePercent("42%", out var v);
    return (ok, v, TryParsePercent("142%", out _), TryParsePercent(null, out _));
}
```

Результат: `(True, 42, False, False)`. Метод возвращает `bool`, результат отдаёт через `out`, а входную ошибку (`null`, неверный формат, выход за диапазон) не превращает в исключение. Так устроены `int.TryParse`, `Dictionary.TryGetValue`, `Path.TryJoin`.

### Тип результата

```csharp
// A small result type: the failure is a value, the caller must look at it.
public readonly record struct Error(string Code, string Message);

public readonly struct Result<T>
{
    private readonly T? _value;
    private readonly Error? _error;
    private Result(T? value, Error? error) { _value = value; _error = error; }

    public bool IsSuccess => _error is null;
    public static Result<T> Ok(T value) => new(value, null);
    public static Result<T> Fail(string code, string message) => new(default, new Error(code, message));

    public TOut Match<TOut>(Func<T, TOut> ok, Func<Error, TOut> fail) => _error is { } e ? fail(e) : ok(_value!);
    public Result<TOut> Map<TOut>(Func<T, TOut> map) => _error is { } e ? Result<TOut>.Fail(e.Code, e.Message) : Result<TOut>.Ok(map(_value!));
}

public static Result<decimal> Divide(decimal a, decimal b) =>
    b == 0 ? Result<decimal>.Fail("div0", "Division by zero") : Result<decimal>.Ok(a / b);

public static (string, string) ResultDemo() => (
    Divide(10, 4).Map(x => x * 2).Match(x => $"ok {x}", e => $"fail {e.Code}"),
    Divide(1, 0).Map(x => x * 2).Match(x => $"ok {x}", e => $"fail {e.Code}"));
```

Результат: `("ok 5.0", "fail div0")`. Тип результата заставляет вызывающего посмотреть на ошибку и хорошо подходит для цепочек. Он не заменяет исключения: непредвиденные сбои (нет диска, нарушение инварианта) по-прежнему идут исключениями. Рабочий тип с границей «значение ↔ исключение» — в [упражнении 4](exercises.ru.md).

### UnreachableException

```csharp
public enum Light { Red, Yellow, Green }

// UnreachableException (.NET 7) marks a branch that must be impossible; it is a bug if it runs.
public static string Describe(Light light) => light switch
{
    Light.Red => "stop",
    Light.Yellow => "wait",
    Light.Green => "go",
    _ => throw new UnreachableException($"Unknown {light}"),
};

public static (string, string) UnreachableDemo()
{
    try { return (Describe(Light.Green), Describe((Light)7)); }
    catch (UnreachableException e) { return (Describe(Light.Red), e.Message); }
}
```

Результат: `("stop", "Unknown 7")`. `UnreachableException` (.NET 7) отмечает ветку, которую считают невозможной (`default` в `switch` по перечислению); срабатывание — это баг, и ловить его не нужно.

### Три «не доступно»

```csharp
// The three "not available" exceptions mean different things.
public static string[] NotAvailable()
{
    string Name(Action a) { try { a(); return "none"; } catch (Exception e) { return e.GetType().Name; } }
    var readOnly = new System.Collections.ObjectModel.ReadOnlyCollection<int>([1]);
    return
    [
        Name(() => ((IList<int>)readOnly).Add(2)),                    // NotSupportedException: by design, never
        Name(() => throw new NotImplementedException()),             // NotImplementedException: not written yet
        Name(() => new MemoryStream().Dispose()),                    // nothing
        Name(() => { using var s = new MemoryStream(); s.Dispose(); s.ReadByte(); }),   // ObjectDisposedException
    ];
}
```

Результат: `["NotSupportedException", "NotImplementedException", "none", "ObjectDisposedException"]`.

| Тип | Значение |
|---|---|
| `NotSupportedException` | операция не поддерживается **по замыслу**: запись в `ReadOnlyCollection`, `Seek` в потоке без позиционирования; проверяйте `CanSeek`, `IsReadOnly` |
| `NotImplementedException` | ещё не написано; не оставляйте в готовом коде |
| `ObjectDisposedException` | объект уже освобождён; потомок `InvalidOperationException` |

## Лучшие практики

- Проверяйте аргументы первыми строками публичного метода методами `ThrowIf…`.
- Ловите конкретные типы; `catch (Exception)` — только на границе (обработчик запроса, главный цикл) и с логированием.
- Для повторного броска — `throw;`; для откладывания — `ExceptionDispatchInfo`; при смене уровня абстракции — новое исключение с `InnerException`.
- Логируйте исключение целиком (`logger.LogError(ex, "…")`), а не `ex.Message`.
- Ожидаемые исходы (`не найдено`, `неверный ввод`) — через `Try…` или тип результата.
- Не бросайте из `finally`, `Dispose` и финализаторов.

## Частые ошибки

| Ошибка | Последствие | Исправление |
|---|---|---|
| `throw ex;` | теряется стек | `throw;` |
| `catch (Exception) { }` | ошибка проглочена | логируйте, перебрасывайте или ловите конкретный тип |
| `.Wait()` и `catch` исходного типа | ловится `AggregateException`, а не исходное | `await` |
| `await Task.WhenAll` и надежда на все ошибки | видно только первое | `task.Exception.InnerExceptions` |
| проверка аргументов внутри `async`/итератора | исключение при `await`/обходе, а не при вызове | проверка в обёртке |
| бросок в `Dispose` | замещает исключение тела | собирать ошибки, не бросать |
| `OperationCanceledException` в общем `catch` | отмена записана как сбой | `catch (OperationCanceledException)` выше общего |
| исключение для обычного исхода | цена броска, шум в логах | шаблон Try |

## Связанные материалы

- Назад: [базовая теория](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- Рядом: [10a · Справочник асинхронности](../10a-async-catalog/overview.ru.md), [18b · Синхронизация](../18b-synchronization-catalog/overview.ru.md), [12 · Память и GC](../12-memory-and-gc/overview.ru.md)
- ASP.NET Core: [Обработка ошибок](../../../aspnet-core/modules/08-error-handling/overview.ru.md)
- Те же приёмы в других языках: [Ошибки в Go](../../../golang/modules/05-errors/overview.ru.md), [Обработка ошибок в Rust](../../../rust/modules/05-error-handling/overview.ru.md)

## Источники

- [Best practices for exceptions](https://learn.microsoft.com/dotnet/standard/exceptions/best-practices-for-exceptions)
- [Exception-handling statements](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/exception-handling-statements)
- [ExceptionDispatchInfo](https://learn.microsoft.com/dotnet/api/system.runtime.exceptionservices.exceptiondispatchinfo)
- [Exception handling (Task Parallel Library)](https://learn.microsoft.com/dotnet/standard/parallel-programming/exception-handling-task-parallel-library)
- [Task-based asynchronous pattern: exceptions](https://learn.microsoft.com/dotnet/standard/asynchronous-programming-patterns/task-based-asynchronous-pattern-tap)
- [SYSLIB0051](https://learn.microsoft.com/dotnet/fundamentals/syslib-diagnostics/syslib0051)
- [UnreachableException](https://learn.microsoft.com/dotnet/api/system.diagnostics.unreachableexception)
- [CA2200: Rethrow to preserve stack details](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/quality-rules/ca2200)
