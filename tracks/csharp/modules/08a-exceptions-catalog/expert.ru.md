---
title: "Справочник исключений .NET: экспертная теория"
lang: ru
track: csharp
kind: module
doc: expert
slug: 08a-exceptions-catalog
part: 1
tags: [exceptions, first-chance-exception, unhandled-exception, performance, interview-questions, code-review]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Справочник исключений .NET: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md), [08 · экспертная](../08-exceptions/expert.ru.md) · **Время:** ~3 ч

Что видит среда и процесс при броске, особые случаи, цена, справочник типов и хуков, подвохи, code review, вопросы. Замеры — .NET 11.0.1, x64, Windows 11, Release. Устройство блоков обработки в IL и двухпроходную модель подробно описывает [экспертная теория модуля 08](../08-exceptions/expert.ru.md#под-капотом); здесь — то, чего там нет.

## Под капотом

### Первый шанс: FirstChanceException

Событие `AppDomain.FirstChanceException` наступает **при каждом броске**, ещё до поиска обработчика. Исключение, которое потом перехватят, всё равно им замечено.

```csharp
// FirstChanceException fires on every throw, before any catch decides anything.
public static (int, int, int) FirstChance()
{
    var count = 0;
    var thread = Environment.CurrentManagedThreadId;
    void OnFirstChance(object? s, System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs e)
    {
        if (Environment.CurrentManagedThreadId == thread) count++;
    }

    AppDomain.CurrentDomain.FirstChanceException += OnFirstChance;
    try
    {
        try { throw new Exception("a"); } catch { }                                      // one throw
        var afterOne = count;
        try { try { throw new Exception("b"); } catch { throw; } } catch { }             // throw + rethrow
        var afterRethrow = count;
        try { try { throw new Exception("c"); } catch (Exception e) { throw new InvalidOperationException("w", e); } } catch { }
        return (afterOne, afterRethrow - afterOne, count - afterRethrow);
    }
    finally { AppDomain.CurrentDomain.FirstChanceException -= OnFirstChance; }
}
```

Результат: `(1, 2, 2)`. Один бросок — одно событие; `throw;` в `catch` — ещё одно (всего два); оборачивание в новое исключение — тоже два (старое и новое). Следствия:

- Счётчик first-chance исключений в мониторинге не равен числу ошибок: он показывает **броски**, включая перехваченные внутри библиотек.
- Обработчик события вызывается на потоке, где бросили; пусть он работает быстро и сам не бросает исключений.
- Логировать здесь «ошибки» нельзя: вы получите шум от нормальной работы (внутренний `try`/`catch` фреймворка). Нужное — через фильтр `when` или границу обработки.

Тип `ThrowRecorder` из [упражнения 5](exercises.ru.md) оформляет это как `IDisposable`-область.

### Необработанное исключение

Исключение, которое никто не перехватил, завершает процесс. Перед этим вызывается `AppDomain.UnhandledException` — для логирования, а не спасения: процесс всё равно завершится (в примере `IsTerminating` равен `true`). Проверено запуском (file-based приложение, `dotnet run unhandled.cs`):

```csharp
AppDomain.CurrentDomain.UnhandledException += (s, e) =>
    Console.WriteLine($"UnhandledException: {((Exception)e.ExceptionObject).Message}, terminating={e.IsTerminating}");
AppDomain.CurrentDomain.ProcessExit += (s, e) => Console.WriteLine("ProcessExit");
try { throw new InvalidOperationException("caught one"); } catch { Console.WriteLine("caught"); }
Console.WriteLine("before");
var t = new Thread(() => throw new InvalidOperationException("from thread"));
t.Start(); t.Join();
Console.WriteLine("after (not reached)");
```

```text
caught
before
UnhandledException: from thread, terminating=True
Unhandled exception. System.InvalidOperationException: from thread
   at Program.<>c.<<Main>$>b__0_2() in …\unhandled.cs:line 6
   at System.Threading.Thread.StartCallback(Thread* pThread)
```

Необработанное исключение в побочном потоке, как в примере, убивает процесс так же, как в главном. `ProcessExit` при этом **не** вызывается. Две родственные ситуации:

| Вызов | `finally` | `ProcessExit` | Что в stderr |
|---|---|---|---|
| необработанное исключение | не выполняются | нет | `Unhandled exception.` и стек |
| `Environment.FailFast("fatal")` | нет | нет | `Process terminated.`, сообщение, стек |
| `Environment.Exit(3)` | нет | да | — |

`Environment.FailFast` нужен, когда состояние процесса испорчено и продолжать опасно: он не выполняет `finally` и финализаторы. `Environment.Exit` завершает процесс штатно, но `finally` в вызывающем коде тоже не выполняет.

### Незамеченные исключения задач

Задача, упавшая с исключением, которое никто не прочитал (не было `await`, `Wait`, `Result`), сообщает о нём при финализации задачи событием `TaskScheduler.UnobservedTaskException`. Начиная с .NET Framework 4.5 процесс из-за этого **не завершается**.

```csharp
// A faulted task nobody awaited reports its exception through TaskScheduler.UnobservedTaskException
// when the task is finalized. Since .NET 4.5 the process is not terminated.
public static async Task<string> Unobserved()
{
    string? seen = null;
    void Handler(object? s, UnobservedTaskExceptionEventArgs e) { if (e.Exception.InnerExceptions.Any(x => x.Message == "nobody looked")) seen = "nobody looked"; e.SetObserved(); }
    TaskScheduler.UnobservedTaskException += Handler;
    try
    {
        Forget();
        for (var i = 0; i < 20 && seen is null; i++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            await Task.Delay(10);
        }
        return seen ?? "not reported";
    }
    finally { TaskScheduler.UnobservedTaskException -= Handler; }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    static void Forget() => _ = Task.Run(() => throw new InvalidOperationException("nobody looked"));
}
```

Результат: `nobody looked`. Событие приходит не сразу и только после сборки мусора, поэтому полагаться на него для обработки ошибок нельзя; оно годится для логирования забытых задач. Вызов `e.SetObserved()` отмечает исключение как замеченное. Источник проблемы — `async void` и «выстрелил и забыл»: фоновую работу запускайте так, чтобы ошибка попала в лог внутри самой задачи ([Фоновые задачи](../../recipes/background-jobs/overview.ru.md)).

### Сбой статического конструктора

Если инициализатор типа бросил исключение, тип **испорчен до конца жизни процесса**: каждое обращение снова даёт `TypeInitializationException`, а исходная ошибка лежит в `InnerException`.

```csharp
private static class Broken
{
    public static readonly int Value = Compute();
    private static int Compute() => throw new InvalidOperationException("config missing");
    public static int Read() => Value;
}

// A failed static constructor poisons the type: every later use throws TypeInitializationException.
public static (string, string, string) TypeInitializer()
{
    string Run()
    {
        try { Broken.Read(); return "no exception"; }
        catch (TypeInitializationException e) { return $"{e.GetType().Name} <- {e.InnerException!.GetType().Name}: {e.InnerException.Message}"; }
    }
    return (Run(), Run(), Run().Contains("config missing") ? "inner kept" : "inner lost");
}
```

Результат: `("TypeInitializationException <- InvalidOperationException: config missing", "TypeInitializationException <- InvalidOperationException: config missing", "inner kept")`. Повторный запуск инициализатора не делается; исправить можно только перезапуском. Не читайте конфигурацию и не открывайте соединения в статических конструкторах и инициализаторах полей.

### Lazy и сбой фабрики

```csharp
// Lazy<T> caches an exception in the default mode, but not in PublicationOnly.
public static (int, int) LazyFailures()
{
    int Calls(LazyThreadSafetyMode mode)
    {
        var calls = 0;
        var lazy = new Lazy<int>(() => { calls++; if (calls < 3) throw new InvalidOperationException(); return 1; }, mode);
        for (var i = 0; i < 3; i++) { try { _ = lazy.Value; } catch (InvalidOperationException) { } }
        return calls;
    }
    return (Calls(LazyThreadSafetyMode.ExecutionAndPublication), Calls(LazyThreadSafetyMode.PublicationOnly));
}
```

Результат: `(1, 3)`. В режиме по умолчанию (`ExecutionAndPublication`) исключение фабрики **кэшируется**, и каждое обращение к `Value` бросает его снова без повторного вызова фабрики. В режиме `PublicationOnly` исключение не запоминается, и фабрика вызывается заново (в примере — три раза, третий успешный).

### Многоадресный делегат

```csharp
// One failing handler stops the rest of the multicast delegate; GetInvocationList isolates them.
public static (string, string) Multicast()
{
    var log = new List<string>();
    Action handlers = () => log.Add("h1");
    handlers += () => throw new InvalidOperationException("h2");
    handlers += () => log.Add("h3");

    try { handlers(); } catch (InvalidOperationException) { }
    var plain = string.Join(",", log);

    log.Clear();
    var errors = new List<Exception>();
    foreach (var h in handlers.GetInvocationList().Cast<Action>())
    {
        try { h(); } catch (Exception e) { errors.Add(e); }
    }
    return (plain, $"{string.Join(",", log)} + {errors.Count} error");
}
```

Результат: `("h1", "h1,h3 + 1 error")`. Исключение второго обработчика прервало вызов: `h3` не выполнился. `GetInvocationList()` позволяет вызывать подписчиков по одному и собирать ошибки. Для событий, чьи подписчики вам не принадлежат, это обязательно ([09 · Делегаты, события, лямбды](../09-delegates-events-lambdas/overview.ru.md)).

### lock и исключение

`lock` — это `try`/`finally` над `Monitor`: исключение внутри блока не оставляет блокировку захваченной.

```csharp
// lock is try/finally over Monitor: an exception inside does not leave the lock taken.
public static (bool, bool) LockReleased()
{
    var gate = new object();
    try { lock (gate) { throw new InvalidOperationException(); } } catch (InvalidOperationException) { }
    return (Monitor.IsEntered(gate), Task.Run(() => Monitor.TryEnter(gate, 0)).Result);
}
```

Результат: `(False, True)`: текущий поток не держит монитор, другой поток его сразу берёт. Но состояние, которое защищала блокировка, могло остаться **наполовину изменённым**: освободить блокировку недостаточно, нужно оставить объект согласованным ([18b · Механизмы синхронизации](../18b-synchronization-catalog/overview.ru.md)).

### Глубокая рекурсия

`StackOverflowException` перехватить нельзя: процесс завершается. Но `RuntimeHelpers.EnsureSufficientExecutionStack()` заранее превращает нехватку стека в обычное исключение.

```csharp
// EnsureSufficientExecutionStack converts a would-be stack overflow into a catchable exception.
private static int Depth(int n)
{
    RuntimeHelpers.EnsureSufficientExecutionStack();
    return Depth(n + 1) + 1;
}

public static string DeepRecursion()
{
    try { return Depth(0).ToString(); }
    catch (InsufficientExecutionStackException e) { return e.GetType().Name; }
}

// TryEnsureSufficientExecutionStack returns false instead of throwing.
public static bool CanRecurse() => RuntimeHelpers.TryEnsureSufficientExecutionStack();
```

Результат: `InsufficientExecutionStackException`. Проверку ставят в рекурсивные разборщики, принимающие чужие данные (JSON, выражения). `TryEnsureSufficientExecutionStack()` возвращает `bool`.

### Переполнение и контекст checked

```csharp
public static (int, string, int) Checked()
{
    var max = int.MaxValue;
    var wrapped = unchecked(max + 1);                                  // the default for ordinary code
    string error;
    try { error = checked(max + 1).ToString(); } catch (OverflowException e) { error = e.GetType().Name; }
    var converted = unchecked((int)3_000_000_000L);                    // conversions are unchecked by default too
    return (wrapped, error, converted);
}
```

Результат: `(-2147483648, "OverflowException", -1294967296)`. По умолчанию арифметика и преобразования `int` не проверяют переполнение; `checked` включает проверку, а `OverflowException` появляется только там. Подробнее — [02b · Числа и математика](../02b-numeric-types-and-math/overview.ru.md).

### Проверка аргументов в итераторе

Метод с `yield return` не выполняет ни строки при вызове: проверка аргументов сработает при первом `MoveNext`, а не там, где передали неверное значение.

```csharp
// An iterator method runs nothing at the call; argument checks inside it fire on the first MoveNext.
private static IEnumerable<int> Numbers(int count)
{
    ArgumentOutOfRangeException.ThrowIfNegative(count);
    for (var i = 0; i < count; i++) yield return i;
}

private static IEnumerable<int> NumbersEager(int count)
{
    ArgumentOutOfRangeException.ThrowIfNegative(count);
    return Core(count);
    static IEnumerable<int> Core(int count) { for (var i = 0; i < count; i++) yield return i; }
}

public static (string, string) IteratorValidation()
{
    string At(Func<IEnumerable<int>> make)
    {
        try { var q = make(); return "created"; } catch (ArgumentOutOfRangeException) { return "thrown at call"; }
    }
    return (At(() => Numbers(-1)), At(() => NumbersEager(-1)));
}
```

Результат: `("created", "thrown at call")`. Исправление — обёртка без `yield` и локальная функция-итератор, как у `NumbersEager`. Так же устроены операторы LINQ: их аргументы проверяются сразу, а лямбды выполняются при перечислении ([07a](../07a-linq-operators-catalog/expert.ru.md#проверки-сразу-работа-потом)).

### Рефлексия оборачивает исключения

```csharp
private static void Fails() => throw new InvalidOperationException("inside");

// Reflection wraps whatever the called method throws, unless asked not to.
public static (string, string, string) ReflectionWrapping()
{
    var method = typeof(Special).GetMethod(nameof(Fails), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!;
    string Name(Action a) { try { a(); return "none"; } catch (Exception e) { return e.GetType().Name; } }
    return (
        Name(() => method.Invoke(null, null)),                                                      // TargetInvocationException
        Name(() => method.Invoke(null, System.Reflection.BindingFlags.DoNotWrapExceptions, null, null, null)),   // the original
        Name(() => ((Action)Fails).DynamicInvoke()));                                               // wrapped as well
}
```

Результат: `("TargetInvocationException", "InvalidOperationException", "TargetInvocationException")`. `MethodInfo.Invoke` и `DynamicInvoke` оборачивают то, что бросил вызванный метод; флаг `BindingFlags.DoNotWrapExceptions` отдаёт исходное. То же случается у `Activator.CreateInstance` для исключений конструктора. См. [20 · Рефлексия](../20-reflection-and-source-generators/overview.ru.md).

## Стоимость

Лучший из пяти прогонов; смотрите на порядок величин. Замер выполнялся в file-based приложении с `#:property PublishAot=false`, `dotnet run -c Release`.

| Операция | Время |
|---|---|
| `int.TryParse("x")`: ошибка значением | 28 нс |
| `new InvalidOperationException()` без броска | 36 нс |
| `int.Parse("x")` + `catch (FormatException)` | 4,7 мкс |
| бросок и перехват в том же методе (глубина 0) | 5,1 мкс |
| то же, но стек в 10 кадров | 13,8 мкс |
| то же, но стек в 100 кадров | 84 мкс |
| бросок, `catch { throw; }`, перехват выше | 9,2 мкс |
| `catch` и `throw new …(inner)` выше | 10,2 мкс |
| фильтр `when` вернул `false`, перехват в обработчике выше | 5,5 мкс |
| бросок заранее созданного исключения | 3,7 мкс |

Выводы:

- Бросок стоит **микросекунды**, то есть на два–три порядка больше возврата ошибки значением. Для ожидаемых ошибок на горячем пути используйте `Try…`.
- Цена растёт с глубиной стека между броском и обработчиком: примерно линейно (13,8 мкс на 10 кадров против 84 мкс на 100).
- Каждый повторный бросок (`throw;`, обёртка) — ещё один полный проход; цепочка обёрток на каждом слое умножает цену.
- Создание исключения без броска дёшево; бросок заранее созданного объекта ненамного быстрее обычного (3,7 против 5,1 мкс): основная цена — в самой обработке.
- С .NET 9 среда по умолчанию использует новый управляемый обработчик исключений (документация обещает ускорение в 2–4 раза на микробенчмарках); переключатель `DOTNET_LegacyExceptionHandling=1` возвращает прежний. На этой машине замеры с переключателем и без него отличались несущественно, поэтому проверяйте свой сценарий.
- Блок `try` без броска в замере не отличался от тела цикла: около 5 нс на итерацию вместе с вызовом делегата.

## Справочник

### Исключения стандартной библиотеки

| Тип | Когда | Ловить? |
|---|---|---|
| `ArgumentNullException`, `ArgumentException`, `ArgumentOutOfRangeException` | недопустимый аргумент | нет: исправить вызов |
| `InvalidOperationException` | неподходящее состояние: пустая коллекция, изменение при обходе | нет, если это баг; да, если состояние зависит от внешнего мира |
| `ObjectDisposedException` | использование освобождённого объекта | нет: баг жизненного цикла |
| `NotSupportedException`, `PlatformNotSupportedException` | операция не поддерживается по замыслу или на платформе | редко |
| `NotImplementedException` | не написано | нет |
| `NullReferenceException`, `IndexOutOfRangeException`, `InvalidCastException`, `ArrayTypeMismatchException` | баги | нет |
| `KeyNotFoundException` | нет ключа в словаре | нет: `TryGetValue` |
| `FormatException`, `OverflowException`, `DivideByZeroException` | разбор строки, арифметика | `TryParse`/`checked` вместо ловли |
| `OutOfMemoryException` | нет памяти или массив больше допустимого | обычно нет; нужен только если отказ можно обработать |
| `InsufficientExecutionStackException` | `EnsureSufficientExecutionStack` | да, на границе разбора |
| `StackOverflowException` | переполнение стека | нельзя: процесс завершается |
| `TypeInitializationException` | сбой статического конструктора | нет: тип испорчен |
| `TargetInvocationException` | сбой в вызванном через рефлексию методе | смотрите `InnerException` |
| `AggregateException` | несколько ошибок: `Task.Wait`, `Parallel`, `WhenAll` | да, в `Wait`-коде |
| `OperationCanceledException`, `TaskCanceledException` | отмена | да, отдельно от сбоев |
| `TimeoutException` | вышло время ожидания | да |
| `IOException` и потомки (`FileNotFoundException`, `DirectoryNotFoundException`, `PathTooLongException`, `EndOfStreamException`) | ввод-вывод | да |
| `UnauthorizedAccessException` | нет прав; путь к папке вместо файла | да (не потомок `IOException`) |
| `InvalidDataException` | неверный формат данных (архив, сжатие, свои проверки) | да |
| `UriFormatException` | неверный URI | `Uri.TryCreate` |
| `UnreachableException` | недостижимая ветка | нет: баг |
| `SynchronizationLockException`, `SemaphoreFullException`, `LockRecursionException` | `Monitor.Exit`/`Wait` без блокировки; `Release` сверх максимума; рекурсивный вход, который блокировка не допускает | нет: баг синхронизации |
| `ThreadInterruptedException` | поток прервали через `Thread.Interrupt`, пока он ждал | редко |
| `InvalidEnumArgumentException` | в метод или свойство передано недопустимое значение перечисления | нет: исправьте вызов |
| `HttpRequestException` | сбой `HttpClient` (сеть, код статуса через `EnsureSuccessStatusCode`); есть `StatusCode` | да, на границе вызова |
| `ThreadAbortException` | не бросается никогда: `Thread.Abort` не поддерживается в .NET 5+ и бросает `PlatformNotSupportedException` | останавливайте потоки через `CancellationToken` |
| `ExecutionEngineException` | устарел: рантайм его больше не бросает; для неисправимого состояния — `Environment.FailFast` | — |

### Хуки и события

| Событие | Когда | Что можно |
|---|---|---|
| `AppDomain.FirstChanceException` | каждый бросок, до обработчика | наблюдать |
| `AppDomain.UnhandledException` | процесс завершится | залогировать |
| `TaskScheduler.UnobservedTaskException` | при финализации «забытой» задачи | залогировать, `SetObserved()` |
| `AppDomain.ProcessExit` | штатное завершение (`Exit`, конец `Main`) | освободить ресурсы; не вызывается при необработанном исключении и `FailFast` |
| `IExceptionHandler`, `UseExceptionHandler` (ASP.NET Core) | исключение вышло из запроса | превратить в ответ ([обработка ошибок](../../../aspnet-core/modules/08-error-handling/overview.ru.md)) |

## Подвохи

### throw ex; обрезает стек

Результат `Forms()`: `throw;` сохраняет `Origin < RethrowKeep`, `throw ex;` оставляет только `RethrowEx`. [Подробнее](advanced.ru.md#повторный-бросок).

### Повреждённое состояние процесса

Исключения, вызванные повреждённым состоянием процесса, в .NET Core и .NET 5+ не доставляются управляемому коду: `HandleProcessCorruptedStateExceptionsAttribute` игнорируется (и устарел, SYSLIB0032), восстановление из такого состояния не поддерживается. Если в состоянии процесса есть сомнения, завершайте его через `Environment.FailFast`, а не пытайтесь продолжать.

### finally затирает исходное исключение

`(…, "TimeoutException: from finally, inner=none", …)`: исходное не попало даже в `InnerException`. То же делает `Dispose` ([пример](advanced.ru.md#using-и-исключение-из-dispose)).

### Фильтр, который бросает, молчит

Исключение из фильтра `when` подавляется, фильтр считается ложным, и поиск идёт дальше; ошибка в самом фильтре не видна. Проверено запуском: вышестоящий обработчик получил исходное `InvalidOperationException`, а `ApplicationException` из фильтра пропало. Держите фильтры простыми.

### Вызов async-метода не бросает

`ThrowOnCall()`: `(False, True)`. Ошибка проверки аргументов приходит при `await`, а не при вызове. Если вызов без `await` потеряли, ошибки не будет вообще.

### Отмена не всегда Canceled

`Cancellation()`: `("Canceled", "Faulted", "Canceled", "Canceled", "Faulted")`. Для `Task.Run(Action)` чужой токен в `OperationCanceledException` даёт `Faulted`, для `async`-делегата — `Canceled`. Если обработка зависит от статуса, проверьте оба случая.

### Task.Wait может выполнить задачу inline

При написании теста для `ThrowRecorder` задача, запущенная в `Task.Run(...)` и ожидаемая через `Wait()`, выполнилась **на вызывающем потоке**: её исключение попало в счётчик потока, хотя ожидалась другая нить. Среда вправе выполнить ещё не стартовавшую задачу на ожидающем потоке. Для проверки потоков создавайте `Thread`.

### GetBaseException у агрегата

`AggregateOps()` вернул `AggregateException`: при нескольких внутренних исключениях «самого глубокого» нет, и метод возвращает сам агрегат.

### Lazy и тип запоминают сбой

`Lazy<T>` в режиме по умолчанию и тип с упавшим статическим конструктором отдают **одно и то же** исключение при каждом обращении: исправленные внешние условия (появился файл) не помогут.

### Отладчик и первый шанс

Отладчик, настроенный останавливаться на каждом броске, остановится и на перехваченных внутри фреймворка: он видит те же first-chance исключения, что и `FirstChanceException`. Останавливайтесь по типу исключения или только на необработанных.

## Чек-лист code review

1. Нет `throw ex;`, пустых `catch` и `catch (Exception)` без логирования или перебрасывания.
2. Исключение логируется целиком, с причиной, а не только `Message`.
3. Ожидаемые исходы не оформлены исключениями (`Try…`, значение результата); горячий путь не бросает.
4. Аргументы публичных методов проверены первыми строками, в `async` и итераторах — в обёртке.
5. Перевод на другой уровень абстракции сохраняет `InnerException`; `Dispose`/`finally` не бросают.
6. `OperationCanceledException` обработан отдельно от сбоев; `AggregateException` учтён там, где есть `Wait`/`Result`.
7. Нет `async void` и забытых задач; в `catch` не теряется отмена.

### Пример ревью

Задача: загрузить настройки из JSON-файла; если файла нет, использовать порт 80. Код из [Ex11_Review.cs](code/Examples/Ex11_Review.cs):

```csharp
// The version under review: errors are logged and rethrown wrongly, an unrelated case is swallowed.
public static Settings LoadBad(string path, List<string> log)
{
    try
    {
        var text = File.ReadAllText(path);
        return JsonSerializer.Deserialize<Settings>(text)!;
    }
    catch (Exception ex)
    {
        log.Add("error: " + ex.Message);
        if (ex is FileNotFoundException) return new Settings(80);   // silently falls back
        throw ex;                                                   // the stack restarts here
    }
}
```

Замечания ревьюера:

1. **`throw ex;`** — стек начинается заново с `LoadBad`; кадры `Deserialize` потеряны.
2. **`catch (Exception)` и проверка типа внутри** — одно ожидаемое исключение (`FileNotFoundException`) смешано со всем остальным; ловите его отдельным `catch`.
3. **Логирование и перебрасывание** — в лог пишется только `ex.Message`, и тот же сбой будет записан повторно выше. Либо логируйте на границе, либо переводите в понятное исключение.
4. **Нет контекста** — `JsonException` не говорит, какой файл испорчен.
5. **Аргумент не проверен** — `null` даёт неочевидную ошибку из `File`.

Исправление:

```csharp
public static Settings LoadFixed(string path)
{
    ArgumentException.ThrowIfNullOrWhiteSpace(path);
    string text;
    try { text = File.ReadAllText(path); }
    catch (FileNotFoundException) { return new Settings(80); }      // the one expected case, explicit
    try { return JsonSerializer.Deserialize<Settings>(text) ?? throw new InvalidDataException("Empty settings file."); }
    catch (JsonException e) { throw new InvalidDataException($"Settings file '{path}' is not valid JSON.", e); }
}
```

Результат запуска обоих вариантов на отсутствующем, испорченном и корректном файле:

```text
bad missing: ok 80
bad broken: JsonException, inner=JsonReaderException
bad good: ok 8080
fixed missing: ok 80
fixed broken: InvalidDataException, inner=JsonException
fixed good: ok 8080
fixed null: ArgumentNullException, inner=none
```

Поведение при нормальной работе одинаково; при ошибке исправленный вариант говорит, какой файл испорчен, и сохраняет причину.

## Компромиссы и альтернативы

| Выбор | За | Против |
|---|---|---|
| Исключения | не засоряют сигнатуры, нельзя забыть обработать | цена броска, скрытый поток управления |
| Шаблон `Try…` | дёшево, видно в сигнатуре | `out`-параметры, нет причины ошибки |
| Тип результата (`Result<T>`) | ошибка — значение, удобные цепочки | шаблонный код, не знает о системных исключениях |
| Коды ошибок | нет аллокаций | легко проигнорировать |
| `Environment.FailFast` | безопасно останавливает испорченный процесс | нет `finally`, нет шанса сохранить данные |
| Глобальный обработчик | единая точка | только логирование, не восстановление |

## Вопросы с собеседований

<details>
<summary>1. Чем `throw;` отличается от `throw ex;`?</summary>

`throw;` повторно бросает текущее исключение и сохраняет стек; `throw ex;` бросает его как новое и перезапускает стек с этого места. Для переноса во времени или между потоками — `ExceptionDispatchInfo.Capture(ex).Throw()`.

</details>

<details>
<summary>2. В каком порядке выполняются фильтры `when` и блоки `finally`?</summary>

Сначала фильтры (первый проход, поиск обработчика), потом `finally` внутренних блоков при раскрутке стека (второй проход). Фильтр видит состояние до раскрутки.

</details>

<details>
<summary>3. Что произойдёт, если `finally` бросит исключение, пока обрабатывается другое? (с подвохом)</summary>

Новое заменяет исходное, исходное теряется (в `InnerException` не попадает). То же с `Dispose` внутри `using`.

</details>

<details>
<summary>4. Почему `await` бросает исходное исключение, а `Wait()` — `AggregateException`?</summary>

`await` разворачивает первое внутреннее исключение задачи (и использует `ExceptionDispatchInfo`, чтобы сохранить стек); `Wait()` и `Result` отдают `AggregateException`, потому что задача может содержать несколько ошибок. `GetAwaiter().GetResult()` ведёт себя как `await`.

</details>

<details>
<summary>5. Какие ошибки видит `await Task.WhenAll(...)`, если упали две задачи?</summary>

Только первую; остальные доступны в `task.Exception.InnerExceptions`.

</details>

<details>
<summary>6. Задача бросила `OperationCanceledException`. Какой у неё статус? (с подвохом)</summary>

Зависит. Если это `async`-метод, то `Canceled` при любом токене. Если делегат `Task.Run(Action)`, то `Canceled` только при совпадении токена исключения с токеном задачи и отмене этого токена; иначе `Faulted`.

</details>

<details>
<summary>7. Можно ли перехватить `StackOverflowException`?</summary>

Нет, процесс завершается. Защищаются заранее: `RuntimeHelpers.EnsureSufficientExecutionStack()` бросает перехватываемое `InsufficientExecutionStackException`.

</details>

<details>
<summary>8. Что будет с типом, если его статический конструктор бросил исключение?</summary>

Среда запоминает сбой: каждое обращение к типу бросает `TypeInitializationException` с исходной ошибкой в `InnerException`. Повторного запуска нет.

</details>

<details>
<summary>9. Что делает `Lazy<T>`, если фабрика бросила исключение?</summary>

В режиме по умолчанию кэширует исключение и бросает его при каждом обращении; в `PublicationOnly` не кэширует, и фабрика вызывается заново.

</details>

<details>
<summary>10. Сколько раз сработает `FirstChanceException` при `throw` + `catch { throw; }`? (с подвохом)</summary>

Дважды: на первый бросок и на повторный.

</details>

<details>
<summary>11. Что произойдёт с процессом при необработанном исключении в фоновом потоке?</summary>

Процесс завершится после вызова `AppDomain.UnhandledException` (`IsTerminating == true`); `ProcessExit` и блоки `finally` не выполняются.

</details>

<details>
<summary>12. Завершает ли процесс не замеченное исключение задачи?</summary>

Нет (с .NET Framework 4.5): при финализации задачи срабатывает `UnobservedTaskException`, процесс продолжает работу.

</details>

<details>
<summary>13. Когда исключение дешевле возврата значения? (с подвохом)</summary>

Никогда по скорости самого сбоя: бросок стоит микросекунды, а возврат `false` — наносекунды. Исключение выигрывает по читаемости там, где ошибка действительно исключительная.

</details>

<details>
<summary>14. Что бросит `MethodInfo.Invoke`, если вызванный метод бросил `InvalidOperationException`?</summary>

`TargetInvocationException` с исходным в `InnerException`; флаг `BindingFlags.DoNotWrapExceptions` отдаёт исходное.

</details>

<details>
<summary>15. Чем `NotSupportedException` отличается от `NotImplementedException`?</summary>

Первое — «операция не предусмотрена по замыслу», второе — «ещё не написано».

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| проверить аргумент | `ArgumentNullException.ThrowIfNull`, `ArgumentOutOfRangeException.ThrowIf…` |
| повторно бросить | `throw;` |
| бросить позже или в другом месте | `ExceptionDispatchInfo.Capture(e).Throw()` |
| все ошибки `WhenAll` | `task.Exception.InnerExceptions` |
| плоский агрегат | `Flatten()`, `Handle(…)` |
| залогировать, не перехватывая | `catch (…) when (Log(e))` с `false` |
| ожидаемый сбой | `Try…` или тип результата |
| защита от глубокой рекурсии | `RuntimeHelpers.EnsureSufficientExecutionStack()` |
| скрыть вспомогательный метод в стеке | `[StackTraceHidden]` |
| ошибки подписчиков события | `GetInvocationList()` и `try` на каждого |

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md)
- Самопроверка: [квиз](quiz.ru.md), [упражнения](exercises.ru.md)
- Рядом: [08 · Исключения](../08-exceptions/expert.ru.md), [19 · Производительность](../19-performance/expert.ru.md), [22 · Наблюдаемость](../22-observability/overview.ru.md)

## Источники

- [What's new in the .NET 9 runtime](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-9/runtime)
- [AppDomain.FirstChanceException](https://learn.microsoft.com/dotnet/api/system.appdomain.firstchanceexception)
- [AppDomain.UnhandledException](https://learn.microsoft.com/dotnet/api/system.appdomain.unhandledexception)
- [TaskScheduler.UnobservedTaskException](https://learn.microsoft.com/dotnet/api/system.threading.tasks.taskscheduler.unobservedtaskexception)
- [Environment.FailFast](https://learn.microsoft.com/dotnet/api/system.environment.failfast)
- [RuntimeHelpers.EnsureSufficientExecutionStack](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.runtimehelpers.ensuresufficientexecutionstack)
- [Lazy&lt;T&gt; and exceptions](https://learn.microsoft.com/dotnet/framework/performance/lazy-initialization#ExceptionsInLazyObjects)
- [BindingFlags.DoNotWrapExceptions](https://learn.microsoft.com/dotnet/api/system.reflection.bindingflags)
- [Using standard exception types](https://learn.microsoft.com/dotnet/standard/design-guidelines/using-standard-exception-types)
- [HandleProcessCorruptedStateExceptionsAttribute](https://learn.microsoft.com/dotnet/api/system.runtime.exceptionservices.handleprocesscorruptedstateexceptionsattribute)
- [Thread.Abort](https://learn.microsoft.com/dotnet/api/system.threading.thread.abort)
