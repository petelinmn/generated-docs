---
title: "Pipeline and objects: expert"
lang: en
track: powershell
kind: module
doc: expert
slug: 02-pipeline-and-objects
part: 1
tags: [powershell, pipeline, objects, where-object, select-object]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Pipeline and objects: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Enumeration

The pipeline unrolls a collection into items. But some commands emit an array as one object, for example `Invoke-RestMethod` with a JSON array:

```powershell
$server = Start-ThreadJob {
    $listener = [System.Net.HttpListener]::new()
    $listener.Prefixes.Add('http://localhost:47125/')
    $listener.Start()
    foreach ($n in 1..2) {
        $context = $listener.GetContext()
        $bytes = [System.Text.Encoding]::UTF8.GetBytes('[{"id":1},{"id":2}]')
        $context.Response.ContentType = 'application/json'
        $context.Response.OutputStream.Write($bytes, 0, $bytes.Length)
        $context.Response.Close()
    }
    Start-Sleep 1
    $listener.Stop()
}
Start-Sleep -Milliseconds 800
"direct: $((Invoke-RestMethod 'http://localhost:47125/' | Measure-Object).Count)"
"in parentheses: $(((Invoke-RestMethod 'http://localhost:47125/') | Measure-Object).Count)"
$server | Wait-Job | Remove-Job
```

```text
direct: 1
in parentheses: 2
```

Parentheses make the result obtained first and unrolled after.

## Gotchas

- `$_` in a `catch` is the error, not a pipeline item.
- `return` inside `ForEach-Object` ends the iteration, not the function.
- `break` there can stop the whole script.
- `-eq` with an array on the left filters.

## Trade-offs

A readable pipeline against loop speed.

## Code review

Bad:

```powershell
$orders | Format-Table | Export-Csv report.csv
```

Comments: formatting service objects go into the file.

Better: `$orders | Export-Csv report.csv`.

## Code review checklist

- No `Format-*` before the end?
- Filtering at the source?
- Are 0 and 1 results handled?

## Interview questions

**1. What passes down the pipeline?**

<details><summary>Answer</summary>

.NET objects.

</details>

**2. `Where` versus `Select`?**

<details><summary>Answer</summary>

Filter versus shape.

</details>

**3. What is `$_`?**

<details><summary>Answer</summary>

The current object.

</details>

**4. Does `Sort-Object` stream?**

<details><summary>Answer</summary>

No.

</details>

**5. Why no `Format-Table` before export?**

<details><summary>Answer</summary>

Data is lost.

</details>

**6. `-ExpandProperty`?**

<details><summary>Answer</summary>

The value instead of an object.

</details>

**7. How to learn an object's type?**

<details><summary>Answer</summary>

`Get-Member` or `.GetType()`.

</details>

**8. Which is faster: `foreach` or `ForEach-Object`?**

<details><summary>Answer</summary>

Usually `foreach`.

</details>

**9. Why is `+=` slow?**

<details><summary>Answer</summary>

A new array every step.

</details>

**10. What is special about `Invoke-RestMethod`?**

<details><summary>Answer</summary>

An array as one object.

</details>

## Cheat sheet

- Filter → select → sort → format.

## Related materials

- [C#](../../../csharp/overview.en.md)

## Sources

- [ForEach-Object](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/foreach-object)
- [Select-Object](https://learn.microsoft.com/powershell/module/microsoft.powershell.utility/select-object)
