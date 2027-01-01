---
title: "08 · Устройство async: экспертная теория"
lang: ru
track: dotnet-internals
kind: module
doc: expert
slug: 08-async-internals
part: 2
tags: [dotnet, clr, async-await, task, value-task, execution-context]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 08 · Устройство async: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~50 мин

## Async внутри среды, .NET 11

Раньше среда об `async` ничего не знала: компилятор строил автомат, а среда видела обычные методы. В .NET 11 остановкой и продолжением может заниматься она сама.

`app.cs`:

```csharp
#:property Features=runtime-async=on
#:property PublishAot=false
using System.Diagnostics;

await Outer();

static async Task Outer() => await Inner();
static async Task Inner()
{
    await Task.CompletedTask;
    Console.WriteLine($"frames on the stack: {new StackTrace().FrameCount}");
}
```

```bash
dotnet build app.cs -c Release -o new > build.txt
echo "runtime-async: $(dotnet new/app.dll), state machines: $(ilspycmd -il new/app.dll | grep -c 'IAsyncStateMachine::MoveNext')"
sed -i '/runtime-async/d' app.cs
dotnet build app.cs -c Release -o old > build.txt
echo "compiler:      $(dotnet old/app.dll), state machines: $(ilspycmd -il old/app.dll | grep -c 'IAsyncStateMachine::MoveNext')"
```

```text
runtime-async: frames on the stack: 4, state machines: 0
compiler:      frames on the stack: 13, state machines: 3
```

Тот же код, собранный двумя способами: автоматов нет, и в стеке 4 кадра вместо 13. В IL остался один метод с вызовом `AsyncHelpers.Await`.

| | Автомат компилятора | Среда |
|---|---|---|
| Включение | по умолчанию для вашего кода | `<Features>runtime-async=on</Features>` |
| Библиотеки .NET 11 | — | собраны так |
| Где переменные | поля структуры | среда сохраняет живые при остановке |
| Вызов async из async | через объект `Task` | напрямую, если ответ готов, без выделения |
| Стек во время работы | служебные кадры | настоящие методы |

В C# ничего не меняется: те же `Task`, `await`, контексты и исключения.

> ⚠️ Проверить: документация .NET 11 называет режим предварительным для своего кода; состояние и способ включения сверяйте с вашей версией SDK.

## Что можно ждать

`await` работает не с `Task`, а с образцом: метод `GetAwaiter()`, у результата — `IsCompleted`, `GetResult()` и `OnCompleted`.

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

await TimeSpan.FromMilliseconds(20);
Console.WriteLine("waited for a TimeSpan");
string name = await new Ready("sencha");
Console.WriteLine(name);

static class Extensions
{
    public static TaskAwaiter GetAwaiter(this TimeSpan time) => Task.Delay(time).GetAwaiter();
}
readonly struct Ready(string value) : INotifyCompletion
{
    public Ready GetAwaiter() => this;
    public bool IsCompleted => true;               // no suspension at all
    public string GetResult() => value;
    public void OnCompleted(Action continuation) => continuation();
}
```

```text
waited for a TimeSpan
sencha
```

Так же устроены `Task.Yield()`, `ConfigureAwait`, `YieldAwaitable`. Свой тип нужен редко: чтение из очереди, переход в поток окна.

## Один объект на много ожиданий

Сокет ждёт миллионы раз. Чтобы не создавать задачу на каждое чтение, `ValueTask` может указывать на **источник** (`IValueTaskSource`), который используют повторно.

`app.cs`:

```csharp
using System.Threading.Tasks.Sources;

var source = new Source();
ValueTask<int> first = source.Start(1);
source.Finish(900);
Console.WriteLine(await first);
ValueTask<int> second = source.Start(2);          // the same object serves a new operation
source.Finish(300);
try { Console.WriteLine(await first); }
catch (InvalidOperationException) { Console.WriteLine("the first ValueTask is out of date"); }
Console.WriteLine(await second);

sealed class Source : IValueTaskSource<int>
{
    private ManualResetValueTaskSourceCore<int> _core;
    public ValueTask<int> Start(int id) { _core.Reset(); return new(this, _core.Version); }
    public void Finish(int result) => _core.SetResult(result);
    public int GetResult(short token) => _core.GetResult(token);
    public ValueTaskSourceStatus GetStatus(short token) => _core.GetStatus(token);
    public void OnCompleted(Action<object?> continuation, object? state, short token, ValueTaskSourceOnCompletedFlags flags) =>
        _core.OnCompleted(continuation, state, token, flags);
}
```

```text
900
the first ValueTask is out of date
300
```

Номер версии (`token`) отличает новое ожидание от старого. Поэтому второй `await` одного `ValueTask` и опасен: без проверки вы получили бы ответ чужой операции. Готовые источники лежат в `Socket`, `Channel<T>`, `PipeReader`. Для своих методов есть `[AsyncMethodBuilder(typeof(PoolingAsyncValueTaskMethodBuilder<>))]`.

## Кто выполняет продолжение

`app.cs`:

```csharp
var plain = new TaskCompletionSource();
var safe = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
await Show("plain", plain);
await Show("asynchronous", safe);

static async Task Show(string title, TaskCompletionSource source)
{
    int? setter = null, continuation = null;
    Task waiting = Wait();
    var thread = new Thread(() => { setter = Environment.CurrentManagedThreadId; source.SetResult(); });
    thread.Start();
    thread.Join();
    await waiting;
    Console.WriteLine($"{title}: the continuation ran inside SetResult: {setter == continuation}");

    async Task Wait() { await source.Task.ConfigureAwait(false); continuation = Environment.CurrentManagedThreadId; }
}
```

```text
plain: the continuation ran inside SetResult: True
asynchronous: the continuation ran inside SetResult: False
```

Обычный `SetResult` выполнил чужое продолжение **внутри себя**, в том же потоке. Если `SetResult` вызван под блокировкой или в потоке сети, чужой код займёт его. Поэтому `TaskCompletionSource` создают с `RunContinuationsAsynchronously`.

## Справочник

| Понятие | Роль |
|---|---|
| `AsyncTaskMethodBuilder<T>` | создаёт задачу, переносит автомат в кучу |
| `IAsyncStateMachine` | `MoveNext` |
| `INotifyCompletion`, `ICriticalNotifyCompletion` | подписка на готовность |
| `ExecutionContext` | данные логической цепочки |
| `SynchronizationContext` | куда вернуться |
| `TaskScheduler` | где выполнять задачи |
| `ConfigureAwaitOptions.ForceYielding` | остановиться, даже если готово |
| `ConfigureAwaitOptions.SuppressThrowing` | не бросать исключение |

## Подвохи

- **Первые строки метода синхронны**: тяжёлая работа до `await` держит вызвавшего.
- **`await` готовой задачи не отдаёт поток.** Длинный цикл по готовым данным никого не пустит; есть `Task.Yield()`.
- **`Task.WhenAll`** на `await` бросает первое исключение; остальные — в `task.Exception`.
- **`finally` после отмены** выполняется, но незавершённая навсегда задача не выполнит его никогда.
- **`async`-лямбда в `Action`** становится `async void`.
- **`IAsyncEnumerable` без `await foreach`** не начнёт работу.

## Вопросы с собеседований

<details>
<summary>Создаёт ли `async` новый поток?</summary>


Нет. Метод идёт в текущем до остановки, продолжает поток пула или контекст.


</details>

<details>
<summary>Где хранятся локальные переменные между остановками?</summary>


В полях автомата, который при первой остановке попал в кучу.


</details>

<details>
<summary>Сколько выделений у метода с тремя настоящими ожиданиями?</summary>


Один объект-автомат, он же задача, не считая самих ожидаемых операций.


</details>

<details>
<summary>Когда `ValueTask` хуже `Task`?</summary>


Если его ждут дважды, хранят, комбинируют; и когда метод почти всегда останавливается.


</details>

<details>
<summary>Зачем `ConfigureAwait(false)`?</summary>


Не возвращаться в захваченный контекст: быстрее и без зависаний у блокирующих вызовов.


</details>

<details>
<summary>Почему `AsyncLocal` не изменился у вызвавшего?</summary>


Контекст копируется при изменении, дочерний метод меняет свою копию.


</details>

<details>
<summary>Почему `.Result` зависает в WPF и не зависает в консоли?</summary>


В консоли нет контекста синхронизации: продолжение идёт в пул.


</details>

<details>
<summary>Что такое runtime async?</summary>


Остановкой и продолжением управляет среда, а не код компилятора.


</details>

<details>
<summary>Чем опасен `SetResult` у `TaskCompletionSource`?</summary>


Продолжения выполняются внутри вызова.


</details>

<details>
<summary>Почему трасса исключения выглядит нормально, хотя методы разорваны?</summary>


Среда склеивает части трассы и скрывает служебные кадры.


</details>

## Чек-лист code review

- Нет `async void`, кроме обработчиков.
- Каждая задача дождалась `await` или явно передана наблюдателю.
- `ValueTask` ждут один раз.
- `TaskCompletionSource` — с `RunContinuationsAsynchronously`.
- В библиотеке — `ConfigureAwait(false)`.
- До первого `await` нет тяжёлой работы.
- `CancellationToken` передан дальше.

## Связанные материалы

- [Потоки и пул потоков](../07-threads-and-thread-pool/overview.ru.md)
- [Среда выполнения и IL](../01-runtime-and-il/overview.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [Python: asyncio](../../../python/overview.ru.md)
- [Параллельность в Go](../../../go-concurrency/overview.ru.md)

## Источники

- [Runtime async](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/runtime-async)
- [What's new in the .NET 11 runtime](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/runtime)
- [ManualResetValueTaskSourceCore](https://learn.microsoft.com/dotnet/api/system.threading.tasks.sources.manualresetvaluetasksourcecore-1)
