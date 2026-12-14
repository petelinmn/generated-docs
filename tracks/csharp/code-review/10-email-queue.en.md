---
title: "10 · Sending email in the background"
lang: en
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


# 10 · Sending email in the background 🔴

🌐 [Русский](10-email-queue.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The PR moves sending of email out of request handlers into a background queue.

- The queue holds no more than 100 messages. When it is full, the caller **waits** for free space. Accepted messages are not lost.
- A failed delivery of one message is counted in `FailedCount` and does not stop the processing of the rest.
- `Start` is called once at application startup, `StopAsync` once at shutdown, after `Start`.
- `StopAsync` returns when all accepted messages are processed. The token limits the waiting time.
- A message submitted after the stop must not disappear silently.
- There is one consumer: messages are sent one by one.

## Code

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

## How to work through it

Write your comments as you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Open the walkthrough only after that.

## Walkthrough

<details><summary>How many problems are here</summary>

**5 problems:** 3 blockers, 1 important one and 1 minor. There are also two places that look suspicious but are correct.

</details>

<details><summary>Problem 1</summary>

**Line 21 · blocker · a message is lost when the queue is full or closed**

`TryWrite` into a full bounded channel returns `false`, and the result is ignored. The 101st message disappears without a trace. The same happens after the stop.

Fix: `public ValueTask EnqueueAsync(...) => _channel.Writer.WriteAsync(message, ct)`. It waits for free space and throws `ChannelClosedException` once the channel is closed.

**PR comment:** "Blocker: the result of `TryWrite` is ignored, under load messages get lost."

</details>

<details><summary>Problem 2</summary>

**Lines 25–27 · blocker · `StartNew` with an async lambda**

`Task.Factory.StartNew` returns `Task<Task>`. The outer task completes at the first `await` inside the loop, and the field is declared as `Task`, so the type does not show it. `StopAsync` returns while messages are still being sent, the application exits and loses them.

Fix: `Task.Run(() => ProcessAsync(stopping))` — it unwraps the nested task.

**PR comment:** "Blocker: `_worker` is the outer task, `StopAsync` waits for nothing. Use `Task.Run`."

</details>

<details><summary>Problem 3</summary>

**Line 27 · minor · `LongRunning` is meaningless here**

The flag allocates a dedicated thread, but the method gives it up at the first `await`, and the work continues on pool threads. The thread is created for nothing, and the intent reads wrong.

Fix: remove it (it goes away with `Task.Run`).

**PR comment:** "`LongRunning` does not work with async code: the thread is released at the first `await`."

</details>

<details><summary>Problem 4</summary>

**Line 33 · important · the token of `StopAsync` is ignored**

If a send hangs, the application shutdown hangs with it. For now this is hidden by the `StartNew` problem and will show up as soon as that is fixed.

Fix: `await _worker.WaitAsync(ct)`.

**PR comment:** "`ct` is accepted but not used: `WaitAsync(ct)` is needed."

</details>

<details><summary>Problem 5</summary>

**Lines 38–41 · blocker · the first error stops the queue for good**

An exception from `SendAsync` leaves the `await foreach`, and the consumer ends. The queue fills up, no more messages are sent, and the application keeps running as if all were well. `FailedCount` is never increased.

Fix: `try`/`catch` **inside** the loop, count and log the error; do not catch cancellation by `stopping`.

**PR comment:** "Blocker: one bad message kills the consumer. The `try` belongs inside the loop."

</details>

<details><summary>Traps: what is fine here</summary>

- **Line 32.** `Writer.Complete()` does not discard what is already queued: `ReadAllAsync` reads all the messages and only then ends the loop.
- **Line 15.** `FullMode` is not set in `BoundedChannelOptions`. The default is `Wait`, so `WriteAsync` will wait for space. The setting loses nothing, only the choice of `TryWrite` does.

</details>

<details><summary>Remarks that do not count</summary>

In ASP.NET Core this should be a `BackgroundService`: the host starts and stops it. An in-memory queue is lost when the process crashes; if the messages matter, a durable queue is needed. Failed messages are not retried — a question about the requirements.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/EmailQueue.cs](code/Fixed/EmailQueue.cs), [code/Tests/QueueTests.cs](code/Tests/QueueTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~QueueTests"
```

</details>

<details><summary>Related materials</summary>

- [18 · Concurrency](../modules/18-concurrency/overview.en.md)
- [Background jobs](../recipes/background-jobs/overview.en.md)
- [10 · Async/await](../modules/10-async-await/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Channels](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels)
- [TaskFactory.StartNew](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.taskfactory.startnew)
- [Task.Run](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.run)

</details>
