---
title: "Exercises: 11 · Interceptors and scripting"
lang: en
track: roslyn
kind: module
doc: exercises
slug: 11-interceptors-and-scripting
part: 3
tags: [roslyn, interceptors, scripting, runtime-compilation, source-generators]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp.Scripting 5.13"
status: draft
updated: 2027-01-01
---

# Exercises: 11 · Interceptors and scripting

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. A store of formulas

**Task:** write a class that runs a formula by its text but compiles every text once, even with simultaneous calls.

<details>
<summary>Hint</summary>

`ConcurrentDictionary` may call the factory twice; `Lazy<T>` does not.

</details>

<details>
<summary>Solution</summary>

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Scripting@5.13.0
#:property PublishAot=false
using System.Collections.Concurrent;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

var rules = new RuleCache();
decimal sum = 0;
for (int i = 1; i <= 1000; i++) sum += await rules.Run(i % 2 == 0 ? "Total * 0.1m" : "Items * 5", new Order(i, 2));
Console.WriteLine($"{sum}, compiled: {rules.Compiled}");

public record Order(decimal Total, int Items);

class RuleCache
{
    private readonly ConcurrentDictionary<string, Lazy<ScriptRunner<decimal>>> cache = new();
    public int Compiled;

    public Task<decimal> Run(string rule, Order order) => cache.GetOrAdd(rule, text => new(() =>
    {
        Interlocked.Increment(ref Compiled);
        return CSharpScript.Create<decimal>(text, ScriptOptions.Default.AddReferences(typeof(Order).Assembly), typeof(Order)).CreateDelegate();
    })).Value(order);
}
```

```text
30050.0, compiled: 2
```

In a real system the dictionary is limited in size: the assemblies of old formulas stay in memory anyway, so the texts must not change with every request.

</details>

## 2. A script, a generator or settings

**Task:** choose a means: a) a discount percentage by days of the week; b) delivery rules written by an analyst once a week; c) a formula in a customer's table; d) a fast `Parse` for constants.

<details>
<summary>Hint</summary>

Who writes it? How often? How much are they trusted?

</details>

<details>
<summary>Solution</summary>

- a) a table in settings;
- b) the Scripting API with a check on saving and a log of changes;
- c) an expression evaluator or an allow-list of nodes;
- d) an interceptor if the calls are already written; an ordinary constant is simpler.

</details>

## 3. Isolation

**Task:** a learning site runs code of students. Describe the design.

<details>
<summary>Hint</summary>

What happens with `while (true)`, reading files, allocating 10 GB?

</details>

<details>
<summary>Solution</summary>

1. The web server does not compile but puts a job into a queue.
2. The executor is a one-off container: no network, a read-only file system, an unprivileged user.
3. Limits on memory, processor, the number of processes and the total time; when it expires, the container is destroyed.
4. The output is limited in length.
5. A container is not reused for another student.

</details>
