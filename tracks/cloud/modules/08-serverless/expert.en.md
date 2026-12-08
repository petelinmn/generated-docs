---
title: "08 · Serverless: expert"
lang: en
track: cloud
kind: module
doc: expert
slug: 08-serverless
part: 2
tags: [serverless, azure-functions, durable-functions, triggers, idempotency]
versions: "Azure Functions 4.x, isolated worker 2.52.0; .NET 10 for functions; .NET 11 for models"
status: draft
updated: 2026-12-08
---

# 08 · Serverless: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Long processes and choosing boundaries.

## Durable Functions and replay

Durable Functions let you express a process's state as ordinary code: an **orchestrator** calls **activity** functions and waits, **entity** functions hold state. The orchestrator does not sleep in memory: after each wait it runs again from the start, and completed steps come from the history. A model:

```csharp
var history = new List<(string Name, string Result)>();
Console.WriteLine("first run:");
Run(() => Orchestrate(history, () => false), steps: 1); // the host stops after one activity
Console.WriteLine("replay:");
Run(() => Orchestrate(history, () => false), steps: 2);
Console.WriteLine("replay with a decision that changed:");
Run(() => Orchestrate(history, () => true), steps: 2);

void Run(Action orchestration, int steps)
{
    try { Budget.Left = steps; orchestration(); }
    catch (Suspend) { Console.WriteLine("  suspended"); }
    catch (InvalidOperationException e) { Console.WriteLine($"  {e.Message}"); }
}

static void Orchestrate(List<(string Name, string Result)> history, Func<bool> isNight)
{
    var step = 0;
    // isNight stands for DateTime.Now, Random or Guid.NewGuid inside an orchestrator.
    Call(isNight() ? "notify-later" : "charge");
    Call("ship");
    Console.WriteLine("  done");

    void Call(string name)
    {
        if (step < history.Count)
        {
            var recorded = history[step++];
            if (recorded.Name != name)
                throw new InvalidOperationException($"nondeterministic: history has {recorded.Name}, code asks {name}");
            Console.WriteLine($"  {name}: from history");
            return;
        }
        if (Budget.Left-- == 0) throw new Suspend();
        Console.WriteLine($"  {name}: executed");
        history.Add((name, "ok"));
        step++;
    }
}

static class Budget { public static int Left; }
sealed class Suspend : Exception;
```

```text
first run:
  charge: executed
  suspended
replay:
  charge: from history
  ship: executed
  done
replay with a decision that changed:
  nondeterministic: history has charge, code asks notify-later
```

Hence an orchestrator must not use the current time, random numbers or new GUIDs (the context has replacements), call the network or a database directly, read changing environment variables or use ordinary delays (there are durable timers). All of that goes into activities.

> ⚠️ Check: This is a simplified model of replay, not the Durable Task Framework.

## Patterns and versioning

| Pattern | Idea |
|---|---|
| Chaining | steps in order |
| Fan-out/fan-in | many parallel activities, then gather |
| Async HTTP | accept, return a status URL |
| Waiting for an event | such as a human approval, with a timeout |

Changing orchestrator code while instances are unfinished breaks their replay (as in the model above): plan versioning. Compensation after partial failure is a saga, see [distributed transactions](../../../system-design/modules/10-distributed-transactions/overview.en.md).

> ⚠️ Check: The pattern names follow common Durable Functions practice; the patterns were not run.

## Equivalents and boundaries

- A function should do one thing; a "monolith of functions" with chains of HTTP calls is fragile.
- Put queues or an orchestrator between steps.
- Observability is mandatory: without tracing an event's path cannot be reconstructed.

| Azure | AWS | Google Cloud |
|---|---|---|
| Azure Functions | Lambda | Cloud Functions |
| Durable Functions | Step Functions | Workflows |
| Event Grid triggers | EventBridge rules | Eventarc |

> ⚠️ Check: The mappings are approximate; Step Functions and Workflows describe processes declaratively rather than in code.

## Interview questions

<details><summary>1. How many triggers does a function have?</summary>

Exactly one.

→ [basics](basics.en.md#triggers-and-bindings)

</details>

<details><summary>2. Why queue work from an HTTP function?</summary>

A fast response and retries.

→ [basics](basics.en.md#a-function-in-net)

</details>

<details><summary>3. What is the isolated worker?</summary>

A .NET process separate from the host.

→ [basics](basics.en.md#net-models-and-plans)

</details>

<details><summary>4. What after five failures?</summary>

It goes to the poison queue.

→ [advanced](advanced.en.md#retries-and-poison-queues)

</details>

<details><summary>5. What is cold start?</summary>

Instance startup latency after idle time.

→ [advanced](advanced.en.md#scaling-and-cold-start)

</details>

<details><summary>6. Why create clients once?</summary>

To avoid exhausting connections.

→ [advanced](advanced.en.md#scaling-and-cold-start)

</details>

<details><summary>7. Why must an orchestrator be deterministic?</summary>

It is replayed from history.

→ [expert](expert.en.md#durable-functions-and-replay)

</details>

<details><summary>8. Where to query a database?</summary>

In an activity.

→ [expert](expert.en.md#durable-functions-and-replay)

</details>

<details><summary>9. Why is deploying during running orchestrations risky?</summary>

New code may not match history.

→ [expert](expert.en.md#patterns-and-versioning)

</details>

<details><summary>10. When is serverless wrong?</summary>

Steady high load or long computation.

→ [expert](expert.en.md#equivalents-and-boundaries)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [03 · Compute](../../modules/03-compute/overview.en.md)
- [07 · Messaging](../../modules/07-messaging/overview.en.md)
- [Background jobs in C#](../../../csharp/recipes/background-jobs/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)

## Sources

- [Triggers and bindings](https://learn.microsoft.com/en-us/azure/azure-functions/functions-triggers-bindings)
- [.NET isolated worker](https://learn.microsoft.com/en-us/azure/azure-functions/dotnet-isolated-process-guide)
- [Queue Storage trigger](https://learn.microsoft.com/en-us/azure/azure-functions/functions-bindings-storage-queue-trigger)
- [Durable Functions overview](https://learn.microsoft.com/en-us/azure/azure-functions/durable/durable-functions-overview)
- [Orchestrator code constraints](https://learn.microsoft.com/en-us/azure/azure-functions/durable/durable-functions-code-constraints)
- [Hosting plans](https://learn.microsoft.com/en-us/azure/azure-functions/functions-scale)
