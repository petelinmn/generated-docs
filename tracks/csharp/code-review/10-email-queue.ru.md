---
title: "10 · Фоновая отправка писем"
lang: ru
track: csharp
kind: code-review
doc: task
slug: 10-email-queue
part: 3
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 10 · Фоновая отправка писем 🔴

🌐 **Русский** · [English](10-email-queue.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

PR выносит отправку писем из обработчиков запросов в фоновую очередь.

- В очереди не больше 100 писем. Если она заполнена, вызывающий код **ждёт** свободного места. Принятые письма не теряются.
- Неудачная отправка одного письма учитывается в `FailedCount` и не останавливает обработку остальных.
- `Start` вызывается один раз при запуске приложения, `StopAsync` — один раз при остановке, после `Start`.
- `StopAsync` возвращается, когда все принятые письма обработаны. Токен ограничивает время ожидания.
- Письмо, поданное после остановки, не должно исчезать молча.
- Обработчик один: письма отправляются по очереди.

## Код

`EmailQueue.cs`:

```csharp
using System.Threading.Channels;

namespace Shop.Email;

public sealed record EmailMessage(string To, string Subject);

public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken ct);
}

public sealed class EmailQueue(IEmailSender sender)
{
    private readonly Channel<EmailMessage> _channel =
        Channel.CreateBounded<EmailMessage>(new BoundedChannelOptions(100));

    private Task? _worker;

    public int FailedCount { get; private set; }

    public void Enqueue(EmailMessage message) => _channel.Writer.TryWrite(message);

    public void Start(CancellationToken stopping = default)
    {
        _worker = Task.Factory.StartNew(
            async () => await ProcessAsync(stopping),
            TaskCreationOptions.LongRunning);
    }

    public async Task StopAsync(CancellationToken ct = default)
    {
        _channel.Writer.Complete();
        await _worker!;
    }

    private async Task ProcessAsync(CancellationToken ct)
    {
        await foreach (var message in _channel.Reader.ReadAllAsync(ct))
        {
            await sender.SendAsync(message, ct);
        }
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 3 блокера, 1 важная и 1 мелочь. Ещё есть два места, которые выглядят подозрительно, но верны.

</details>

<details><summary>Проблема 1</summary>

**Строка 21 · блокер · письмо теряется, если очередь заполнена или закрыта**

`TryWrite` в заполненный ограниченный канал возвращает `false`, и результат игнорируется. Сто первое письмо исчезает без следа. То же после остановки.

Исправление: `public ValueTask EnqueueAsync(...) => _channel.Writer.WriteAsync(message, ct)`. Он ждёт свободного места, а после закрытия канала бросает `ChannelClosedException`.

**Комментарий к PR:** «Блокер: результат `TryWrite` игнорируется, под нагрузкой письма пропадают».

</details>

<details><summary>Проблема 2</summary>

**Строки 25–27 · блокер · `StartNew` с асинхронной лямбдой**

`Task.Factory.StartNew` возвращает `Task<Task>`. Внешняя задача завершается на первом `await` внутри цикла, а поле объявлено как `Task`, поэтому это не видно по типу. `StopAsync` возвращается, пока письма ещё отправляются, приложение завершается и теряет их.

Исправление: `Task.Run(() => ProcessAsync(stopping))` — он разворачивает вложенную задачу.

**Комментарий к PR:** «Блокер: `_worker` — это внешняя задача, `StopAsync` никого не ждёт. Нужен `Task.Run`».

</details>

<details><summary>Проблема 3</summary>

**Строка 27 · мелочь · `LongRunning` не имеет смысла**

Флаг выделяет отдельный поток, но на первом `await` метод освобождает его, и дальше работа идёт на потоках пула. Поток создаётся зря, а намерение читается неверно.

Исправление: убрать (уходит вместе с `Task.Run`).

**Комментарий к PR:** «`LongRunning` с async-кодом не работает: поток освободится на первом `await`».

</details>

<details><summary>Проблема 4</summary>

**Строка 33 · важно · токен `StopAsync` игнорируется**

Если отправка зависла, остановка приложения зависнет вместе с ней. Сейчас это скрыто проблемой с `StartNew` и проявится, как только её исправят.

Исправление: `await _worker.WaitAsync(ct)`.

**Комментарий к PR:** «`ct` принят, но не используется: нужен `WaitAsync(ct)`».

</details>

<details><summary>Проблема 5</summary>

**Строки 38–41 · блокер · первая ошибка останавливает очередь навсегда**

Исключение из `SendAsync` выходит из `await foreach`, и обработчик завершается. Очередь заполняется, письма больше не уходят, а приложение продолжает работать, как будто всё в порядке. `FailedCount` нигде не увеличивается.

Исправление: `try`/`catch` **внутри** цикла, учёт и логирование ошибки; отмену по `stopping` не перехватывать.

**Комментарий к PR:** «Блокер: одно плохое письмо убивает обработчик. `try` нужен внутри цикла».

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

- **Строка 32.** `Writer.Complete()` не выбрасывает то, что уже в очереди: `ReadAllAsync` дочитает все письма и только потом закончит цикл.
- **Строка 15.** У `BoundedChannelOptions` не задан `FullMode`. По умолчанию это `Wait`, то есть `WriteAsync` будет ждать места. Ничего не теряет сама настройка, а только выбор `TryWrite`.

</details>

<details><summary>Замечания вне счёта</summary>

В ASP.NET Core это должен быть `BackgroundService`: хост сам запускает и останавливает его. Очередь в памяти теряется при падении процесса; если письма важны, нужна надёжная очередь. Неудачные письма не повторяются — это вопрос к требованиям.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/EmailQueue.cs](code/Fixed/EmailQueue.cs), [code/Tests/QueueTests.cs](code/Tests/QueueTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~QueueTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [18 · Многопоточность](../modules/18-concurrency/overview.ru.md)
- [Фоновые задачи](../recipes/background-jobs/overview.ru.md)
- [10 · Async/await](../modules/10-async-await/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Channels](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels)
- [TaskFactory.StartNew](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskfactory.startnew)
- [Task.Run](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.run)

</details>
