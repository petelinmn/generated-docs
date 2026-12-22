---
title: "Упражнения: справочник исключений .NET"
lang: ru
track: csharp
kind: module
doc: exercises
slug: 08a-exceptions-catalog
part: 1
tags: [exceptions, exception-dispatch-info, aggregate-exception, result-pattern, first-chance-exception]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Упражнения: справочник исключений .NET

🌐 **Русский** · [English](exercises.en.md)

> Решения и тесты: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~SolutionTests"` в папке `code/`.

## 1. 🟢 Повтор с учётом причины

**Задача:** `Retry.Run(action, attempts, isTransient)` вызывает `action(номерПопытки)` до `attempts` раз. Временный сбой (`isTransient` вернул `true`) приводит к новой попытке. Постоянный сбой бросается сразу, **со стеком исходного исключения**. Если все попытки закончились временными сбоями, бросьте `AggregateException` со всеми ошибками.

<details><summary>Подсказка</summary>

Два `catch` подряд: первый с фильтром `when (isTransient(e))`, второй — для остальных. Бросок без потери стека — `ExceptionDispatchInfo`.

</details>

<details><summary>Решение</summary>

```csharp
public static class Retry
{
    // Runs the action up to `attempts` times. A non-transient failure is rethrown at once with its
    // original stack; when every attempt fails with a transient error, all of them are reported.
    public static T Run<T>(Func<int, T> action, int attempts, Func<Exception, bool> isTransient)
    {
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(isTransient);
        ArgumentOutOfRangeException.ThrowIfLessThan(attempts, 1);

        var failures = new List<Exception>();
        for (var attempt = 1; attempt <= attempts; attempt++)
        {
            try { return action(attempt); }
            catch (Exception e) when (isTransient(e)) { failures.Add(e); }
            catch (Exception e) { ExceptionDispatchInfo.Capture(e).Throw(); }
        }
        throw new AggregateException($"All {attempts} attempts failed.", failures);
    }
}
```

Фильтр `when` вычисляется до раскрутки стека и не меняет исключение; для постоянного сбоя `ExceptionDispatchInfo` сохраняет исходный стек, а `catch` не обёртывает ошибку. Тест `Retry_rethrows_permanent_failure_at_once_with_its_stack` проверяет, что в стеке есть исходный метод.

</details>

## 2. 🟢 Описание цепочки

**Задача:** `ErrorText.Describe(e)` возвращает строку вида `Exception: outer -> InvalidOperationException: middle -> TimeoutException: root`. Для `AggregateException` дочерние исключения пишутся в квадратных скобках через ` | `.

<details><summary>Подсказка</summary>

Берите первую строку `Message` (у `ArgumentException` сообщение многострочное). Реализуйте рекурсивно, а `AggregateException` разбирайте отдельной веткой `switch`.

</details>

<details><summary>Решение</summary>

```csharp
public static class ErrorText
{
    // "Type: first line of the message", the inner exceptions after "->", aggregate children in [a | b].
    public static string Describe(Exception e)
    {
        var head = $"{e.GetType().Name}: {e.Message.Split('\n')[0].TrimEnd()}";
        return e switch
        {
            AggregateException { InnerExceptions.Count: > 0 } agg =>
                head + " -> [" + string.Join(" | ", agg.InnerExceptions.Select(Describe)) + "]",
            { InnerException: { } inner } => head + " -> " + Describe(inner),
            _ => head,
        };
    }
}
```

</details>

## 3. 🟡 DisposeAll

**Задача:** `Disposer.DisposeAll(items)` закрывает ресурсы в обратном порядке и **не останавливается** на сбое. Если упал один — бросьте его как есть; если несколько — `AggregateException`.

<details><summary>Подсказка</summary>

Складывайте ошибки в список (создайте его лениво), после цикла решайте, что бросать. Один сбой бросайте через `ExceptionDispatchInfo`.

</details>

<details><summary>Решение</summary>

```csharp
public static class Disposer
{
    // Disposes in reverse order and never stops at a failure. One failure is rethrown as it was,
    // several are combined into an AggregateException.
    public static void DisposeAll(IEnumerable<IDisposable> items)
    {
        List<Exception>? errors = null;
        foreach (var item in items.Reverse())
        {
            try { item.Dispose(); }
            catch (Exception e) { (errors ??= []).Add(e); }
        }

        if (errors is null) return;
        if (errors.Count == 1) ExceptionDispatchInfo.Capture(errors[0]).Throw();
        throw new AggregateException(errors);
    }
}
```

В отличие от вложенных `using`, где сбой `Dispose` замещает исключение тела, `DisposeAll` не теряет ни одной ошибки.

</details>

## 4. 🟡 Outcome

**Задача:** тип `Outcome<T>` со значением или исключением. `Try(func, accept)` превращает исключения, принятые фильтром, в значение (остальные пробрасываются); `Map`, `Bind`; `GetOrThrow()` возвращает значение или бросает исключение **с сохранением исходного стека**.

<details><summary>Подсказка</summary>

`Try` — это `try`/`catch (Exception e) when (...)`. `Map` должен сам превращать исключение из функции отображения в ошибку. Структура не может захватывать `this` в лямбде: скопируйте значение.

</details>

<details><summary>Решение</summary>

```csharp
public readonly struct Outcome<T>
{
    private readonly T? _value;
    private readonly Exception? _error;
    private Outcome(T? value, Exception? error) { _value = value; _error = error; }

    public bool IsSuccess => _error is null;
    public Exception? Error => _error;

    public static Outcome<T> Success(T value) => new(value, null);
    public static Outcome<T> Failure(Exception error) => new(default, error);

    // Runs the function and turns the exceptions accepted by the filter into a value.
    public static Outcome<T> Try(Func<T> func, Func<Exception, bool>? accept = null)
    {
        try { return Success(func()); }
        catch (Exception e) when (accept?.Invoke(e) ?? true) { return Failure(e); }
    }

    public Outcome<TOut> Map<TOut>(Func<T, TOut> map) =>
        _error is null ? Outcome<TOut>.Try(MapValue(map, _value!)) : Outcome<TOut>.Failure(_error);

    // A copy of the value for the lambda: structs cannot capture `this`.
    private static Func<TOut> MapValue<TOut>(Func<T, TOut> map, T value) => () => map(value);

    public Outcome<TOut> Bind<TOut>(Func<T, Outcome<TOut>> next) =>
        _error is null ? next(_value!) : Outcome<TOut>.Failure(_error);

    // Back to exceptions at the boundary: the original stack is kept.
    public T GetOrThrow()
    {
        if (_error is not null) ExceptionDispatchInfo.Capture(_error).Throw();
        return _value!;
    }
}
```

</details>

## 5. 🔴 ThrowRecorder

**Задача:** `ThrowRecorder` — `IDisposable`-область, которая записывает имена типов всех исключений, **брошенных на текущем потоке** с момента создания (включая перехваченные и повторные броски). После `Dispose` запись прекращается.

<details><summary>Подсказка</summary>

`AppDomain.CurrentDomain.FirstChanceException`; не забудьте отписаться и сравнить идентификатор потока.

</details>

<details><summary>Решение</summary>

```csharp
public sealed class ThrowRecorder : IDisposable
{
    private readonly int _thread = Environment.CurrentManagedThreadId;
    private readonly List<string> _types = [];

    public ThrowRecorder() => AppDomain.CurrentDomain.FirstChanceException += OnThrown;

    // Only the throws made on the thread that created the recorder: other threads and tests do not leak in.
    private void OnThrown(object? sender, FirstChanceExceptionEventArgs e)
    {
        if (Environment.CurrentManagedThreadId == _thread) _types.Add(e.Exception.GetType().Name);
    }

    public IReadOnlyList<string> Types => _types;
    public void Dispose() => AppDomain.CurrentDomain.FirstChanceException -= OnThrown;
}
```

В тесте для «другого потока» используется `Thread`, а не `Task.Run(...).Wait()`: ожидание может выполнить задачу на текущем потоке ([подвох](expert.ru.md#taskwait-может-выполнить-задачу-inline)).

</details>

## 6. 🔴 WhenAllOrThrow

**Задача:** `TaskExtras.WhenAllOrThrow(params Task[] tasks)` ждёт все задачи. Если упала одна — бросьте её исключение как есть; если несколько — `AggregateException` со всеми; если были только отмены — `OperationCanceledException`.

<details><summary>Подсказка</summary>

`await Task.WhenAll(...)` в `try`, в `catch` соберите ошибки из `Exception.InnerExceptions` каждой упавшей задачи. Если упавших нет, значит, это отмена: `throw;`.

</details>

<details><summary>Решение</summary>

```csharp
public static class TaskExtras
{
    // Waits for every task; reports all failures (WhenAll awaits only the first one).
    public static async Task WhenAllOrThrow(params Task[] tasks)
    {
        try { await Task.WhenAll(tasks); }
        catch
        {
            var errors = tasks.Where(t => t.IsFaulted).SelectMany(t => t.Exception!.InnerExceptions).ToList();
            if (errors.Count == 0) throw;                       // only cancellations: keep the cancellation
            if (errors.Count == 1) ExceptionDispatchInfo.Capture(errors[0]).Throw();
            throw new AggregateException(errors);
        }
    }
}
```

</details>
