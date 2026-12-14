---
title: "07 · Exporting orders to a file"
lang: en
track: csharp
kind: code-review
doc: task
slug: 07-order-export
part: 2
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 07 · Exporting orders to a file 🟡

🌐 [Русский](07-order-export.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The PR adds export of orders to CSV from a web application.

- The file name comes from the user's request. The file must be inside the export folder `directory`.
- Format: `;` as the separator, the first line is a header, numbers use a decimal dot. Values with `;`, quotes or a line break are put in quotes, and quotes inside are doubled.
- When the method returns, the file is completely written and closed.
- If the export fails, the previous file with this name stays intact.
- The method is called from a request handler and must not keep a thread busy waiting.
- There are a few thousand orders, they fit in memory.

## Code

`OrderExport.cs`:

```csharp
namespace Shop.Export;

public sealed record OrderRow(int Id, string Customer, decimal Total);

public interface IOrderSource
{
    Task<IReadOnlyList<OrderRow>> LoadAsync(CancellationToken ct);
}

public sealed class OrderExporter(IOrderSource source, string directory)
{
    public async Task<string> ExportAsync(string fileName, CancellationToken ct = default)
    {
        var path = Path.Combine(directory, fileName);
        var writer = new StreamWriter(path);

        await writer.WriteLineAsync("id;customer;total");

        var orders = source.LoadAsync(ct).Result;

        foreach (var order in orders)
        {
            await writer.WriteLineAsync($"{order.Id};{order.Customer};{order.Total}");
        }

        return path;
    }
}
```

## How to work through it

Write your comments as you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Open the walkthrough only after that.

## Walkthrough

<details><summary>How many problems are here</summary>

**6 problems:** 2 blockers and 4 important ones. There are also two places that look suspicious but are correct.

</details>

<details><summary>Problem 1</summary>

**Line 14 · blocker · the file name leads out of the folder**

`Path.Combine` just joins the parts. A name like `../appsettings.json` or an absolute path writes anywhere the process can reach.

Fix: accept only a name without directories (`fileName == Path.GetFileName(fileName)`, not `.` and not `..`), or better, generate the name on the server.

**PR comment:** "Blocker: path traversal. A user can overwrite any file of the application."

</details>

<details><summary>Problem 2</summary>

**Line 15 · blocker · the `StreamWriter` is never closed**

There is no `using` and no `Dispose`. The rest of the buffer never reaches the disk: a small file stays empty, a large one is truncated, and the file stays open until garbage collection. A finalizer will not save the buffer: `StreamWriter` has none.

Fix: `await using var writer = …`, and the writing must finish before `return`.

**PR comment:** "Blocker: the writer is not disposed, the file will be truncated."

</details>

<details><summary>Problem 3</summary>

**Line 15 · important · writing straight into the target file**

The `StreamWriter` constructor truncates an existing file before the data is loaded. If the database is unavailable, the user loses the previous export and gets an empty file.

Fix: load the data first, write to a temporary file in the same folder and replace the target with `File.Move(..., overwrite: true)`.

**PR comment:** "The previous file is destroyed before we have the data. Write through a temporary file."

</details>

<details><summary>Problem 4</summary>

**Line 19 · important · `.Result` instead of `await`**

A pool thread is blocked for the whole database query. Under load this exhausts the pool, and exceptions arrive wrapped in an `AggregateException`. In environments with a synchronization context such code also deadlocks.

Fix: `await source.LoadAsync(ct)`.

**PR comment:** "`.Result` in an async method blocks a pool thread. Use `await`."

</details>

<details><summary>Problem 5</summary>

**Line 23 · important · values are not escaped**

The customer `Smith; John` produces a line with four columns instead of three, and a name with a line break produces an extra record.

Fix: put such values in quotes and double the quotes inside, or use a CSV library.

**PR comment:** "A name with `;` breaks the file. Escaping is needed."

</details>

<details><summary>Problem 6</summary>

**Line 23 · important · the number is formatted with the server culture**

Interpolation uses the current culture: in `de-DE` the amount is written as `10,5`, although the format requires a dot.

Fix: `order.Total.ToString(CultureInfo.InvariantCulture)` or `string.Create(CultureInfo.InvariantCulture, $"…")`.

**PR comment:** "The number format depends on the server locale. Use `InvariantCulture`."

</details>

<details><summary>Traps: what is fine here</summary>

- **Line 19.** All orders are loaded into memory as a list. By the requirements there are a few thousand, so streaming is not needed.
- **Line 23.** Writing line by line does not mean a disk access for each: the `StreamWriter` buffers.

</details>

<details><summary>Remarks that do not count</summary>

The cancellation token is not passed to the writing. A spreadsheet may run values starting with `=`, `+`, `-` or `@` as formulas (CSV injection): if the file is opened in Excel, this is worth discussing.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/OrderExport.cs](code/Fixed/OrderExport.cs), [code/Tests/ExportTests.cs](code/Tests/ExportTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~ExportTests"
```

</details>

<details><summary>Related materials</summary>

- [12b · Files and streams](../modules/12b-files-and-streams/overview.en.md)
- [12 · Memory and GC](../modules/12-memory-and-gc/overview.en.md)
- [10 · Async/await](../modules/10-async-await/overview.en.md)

</details>

<details><summary>Sources</summary>

- [StreamWriter](https://learn.microsoft.com/en-us/dotnet/api/system.io.streamwriter)
- [Path.Combine](https://learn.microsoft.com/en-us/dotnet/api/system.io.path.combine)
- [File.Move](https://learn.microsoft.com/en-us/dotnet/api/system.io.file.move)

</details>
