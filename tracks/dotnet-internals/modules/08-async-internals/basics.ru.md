---
title: "08 · Устройство async: базовая теория"
lang: ru
track: dotnet-internals
kind: module
doc: basics
slug: 08-async-internals
part: 2
tags: [dotnet, clr, async-await, task, value-task, execution-context]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 08 · Устройство async: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [async/await](../../../csharp/modules/10-async-await/overview.ru.md), [пул потоков](../07-threads-and-thread-pool/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Сервис заказов ждёт базу, и поток в это время свободен. Но где лежат переменные метода, который ждёт? Кто его продолжит? После модуля читатель умеет:

- рассказать по шагам, что происходит на `await`;
- написать конечный автомат сам и узнать его в чужом коде;
- объяснить, когда выбрасывается исключение из `async`-метода.

## Модель: закладка в книге

Вы читаете книгу и дошли до слов «подождите письма». Можно сидеть с раскрытой книгой — так делает `.Result`. А можно вложить закладку, записать на ней важное и отдать книгу библиотекарю: «письмо придёт — пусть любой свободный читает дальше с этой страницы». Это `await`.

```mermaid
sequenceDiagram
  participant M as поток 1
  participant T as таймер или сеть
  participant P as поток пула
  M->>M: Load() до await
  M->>T: «сообщи, когда готово»
  M-->>M: возвращает Task, занят другим
  T->>P: готово
  P->>P: Load() после await
```

Закладка — **продолжение** (continuation): номер места и сохранённые переменные.

## Путь вызова

Вернёмся к [примеру из обзора](overview.ru.md):

1. `Load()` вызван и идёт в главном потоке до `Task.Delay`.
2. Задача не готова: `Load` оставляет закладку и **возвращает** незавершённую `Task<int>`.
3. Вызвавший код тоже дошёл до `await` и тоже оставил закладку.
4. Сработал таймер. Поток пула берёт закладку `Load` и печатает строку 3.
5. `Load` закончился, его задача завершена, и по следующей закладке продолжается вызвавший код.

Поток на время ожидания не нужен никому.

## Автомат своими руками

Этот код делает то же, что `await Task.Delay(50); return order + 1;`:

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

Console.WriteLine(await Load(1001));

static Task<int> Load(int order)
{
    var machine = new LoadMachine { Order = order, Builder = AsyncTaskMethodBuilder<int>.Create() };
    machine.Builder.Start(ref machine);
    return machine.Builder.Task;
}

struct LoadMachine : IAsyncStateMachine
{
    public AsyncTaskMethodBuilder<int> Builder;
    public int Order;
    private int _step;
    private TaskAwaiter _awaiter;

    public void MoveNext()
    {
        Console.WriteLine($"MoveNext, step {_step}");
        try
        {
            if (_step == 0)
            {
                _awaiter = Task.Delay(50).GetAwaiter();
                _step = 1;
                if (!_awaiter.IsCompleted)
                {
                    Builder.AwaitUnsafeOnCompleted(ref _awaiter, ref this);   // call MoveNext later
                    return;
                }
            }
            _awaiter.GetResult();                                             // throws if the task failed
            Builder.SetResult(Order + 1);
        }
        catch (Exception error) { Builder.SetException(error); }
    }

    public void SetStateMachine(IAsyncStateMachine machine) => Builder.SetStateMachine(machine);
}
```

```text
MoveNext, step 0
MoveNext, step 1
1002
```

- `_step` — номер страницы. `Order` и `_awaiter` — записи на закладке.
- `MoveNext` вызван дважды: до ожидания и после.
- `IsCompleted` проверяется до остановки: если задача уже готова, метод идёт дальше без перерыва.
- `GetResult` возвращает значение или бросает исключение задачи.
- Исключение попадает в `SetException`: вызвавший увидит его, когда напишет `await`.

Именно такую структуру создаёт компилятор; сравнение — в [продвинутой части](advanced.ru.md).

## Когда появляется исключение

`app.cs`:

```csharp
Task<int> lazy = Fail();
Console.WriteLine($"the call did not throw, status {lazy.Status}");
try { await lazy; } catch (InvalidOperationException error) { Console.WriteLine($"await: {error.Message}"); }
try { _ = FailAtOnce(0); } catch (ArgumentOutOfRangeException) { Console.WriteLine("the check ran at the call"); }

static async Task<int> Fail() { await Task.CompletedTask; throw new InvalidOperationException("no price"); }

static Task<int> FailAtOnce(int id)
{
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
    return Core(id);
    static async Task<int> Core(int id) { await Task.Delay(1); return id; }
}
```

```text
the call did not throw, status Faulted
await: no price
the check ran at the call
```

- Из `Fail()` исключение не вылетело при вызове: оно в задаче, и его видно на `await`. Забытый `await` — потерянная ошибка.
- `FailAtOnce` — обычный метод с `async` внутри: проверка аргумента срабатывает сразу.

## Когда использовать

| Вариант | Подходит | Не подходит |
|---|---|---|
| `async Task<T>` | почти всегда | |
| вернуть `Task` без `async` | метод только передаёт вызов | внутри `using` или `try`: они закончатся раньше |
| `async void` | обработчик события окна | всё остальное: ошибка завершит процесс |
| `Task.FromResult` | ответ уже есть | |

Аналоги: в JavaScript и Python устройство похожее, но всё идёт в одном потоке ([asyncio](../../../python/overview.ru.md)); в Go закладку хранит сама среда, и слова `await` нет ([горутины](../../../go-concurrency/overview.ru.md)).

## Попробуйте сами

<details>
<summary>Замените `Task.Delay(50)` в самодельном автомате на `Task.CompletedTask`. Сколько раз вызовется `MoveNext`?</summary>


Один: `IsCompleted` сразу `true`.


</details>

<details>
<summary>Что напечатает `Console.WriteLine(Load())` без `await`?</summary>


Имя типа задачи, а не 900. Строка 3 появится, только если программа ещё работает.


</details>

<details>
<summary>Добавьте в `Load` перед `await` строку `Thread.Sleep(2000)`. Кто будет ждать?</summary>


Вызвавший поток: до первого `await` всё обычное.


</details>

## Ошибки новичка

- ❌ «`async` запускает новый поток» → ✅ метод идёт в текущем, пока есть что делать.
- ❌ Вызов без `await` → ✅ ошибка потеряется; предупреждение CS4014 не глушить.
- ❌ `async void` → ✅ `async Task`.
- ❌ `await` по очереди для независимых запросов → ✅ `Task.WhenAll`.

## Итоги

- `await` = готово? идём дальше; не готово? закладка и возврат.
- Переменные метода переезжают в автомат.
- Продолжает любой свободный поток.
- Исключение хранится в задаче до `await`.

**Дальше:** исключения бывают дорогими, а некоторые поймать нельзя — [модуль 09](../09-exceptions-and-stacks/overview.ru.md).

## Связанные материалы

- [Потоки и пул потоков](../07-threads-and-thread-pool/overview.ru.md)
- [Среда выполнения и IL](../01-runtime-and-il/overview.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [Python: asyncio](../../../python/overview.ru.md)
- [Параллельность в Go](../../../go-concurrency/overview.ru.md)

## Источники

- [How async/await really works in C#](https://devblogs.microsoft.com/dotnet/how-async-await-really-works/)
- [Task asynchronous programming model](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/task-asynchronous-programming-model)
- [Async return types](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/async-return-types)
