---
title: "Remoting and parallelism: basics"
lang: en
track: powershell
kind: module
doc: basics
slug: 08-remoting-and-parallelism
part: 3
tags: [powershell, remoting, parallel, jobs, ssh]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Remoting and parallelism: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-scripts-and-functions/overview.en.md) · **Time:** ~3 h

## What this module is about

Twenty Tea Shop servers must be checked. One after another it is minutes of waiting.

By the end you can run tasks in parallel and know how remote execution differs.

## The model

Several tills instead of one: the queue moves faster but a till does not see another's wallet.

```mermaid
flowchart LR
  M["main runspace"] -->|"$using:"| A["runspace 1"]
  M --> B["runspace 2"]
  A --> R["output"]
  B --> R
```

## Key concepts

**A runspace** is a separate execution environment in the process.

**`-ThrottleLimit`** is how many tasks run at once (5 by default).

**A job** is background work whose result is taken with `Receive-Job`.

**Remoting** is execution on another machine over WSMan or SSH.

## Setup

PowerShell 7 is needed. Examples are run from a file: `pwsh -NoProfile -File ./name.ps1`; outputs show the examples folder as `C:\shop`.

## Parallel iteration, jobs, splatting

```powershell
$prefix = 'order'
'--- sequential vs parallel (3 tasks of 1 s):'
$s = Measure-Command { 1..3 | ForEach-Object { Start-Sleep 1 } }
$p = Measure-Command { 1..3 | ForEach-Object -Parallel { Start-Sleep 1 } }
"sequential about $([math]::Round($s.TotalSeconds)) s, parallel about $([math]::Round($p.TotalSeconds)) s"
'--- variables need $using:'
1..2 | ForEach-Object -Parallel { "[$prefix] $_" } | Sort-Object
1..2 | ForEach-Object -Parallel { "[$using:prefix] $_" } | Sort-Object
'--- shared state:'
$bag = [System.Collections.Concurrent.ConcurrentDictionary[int, int]]::new()
1..50 | ForEach-Object -Parallel { $d = $using:bag; $d[$_] = $_ * 2 } -ThrottleLimit 8
$bag.Count
'--- jobs:'
$job = Start-ThreadJob { param($n) $n * 10 } -ArgumentList 4
$job | Wait-Job | Receive-Job
$job.State
$job | Remove-Job
'--- splatting:'
$params = @{ Path = '.'; Filter = '*.psm1'; Recurse = $true }
Get-ChildItem @params | ForEach-Object Name
```

```text
--- sequential vs parallel (3 tasks of 1 s):
sequential about 3 s, parallel about 1 s
--- variables need $using:
[] 1
[] 2
[order] 1
[order] 2
--- shared state:
50
--- jobs:
40
Completed
--- splatting:
ShopTools.psm1
```

Reading it:

- Three one-second pauses: about 3 s in turn, about 1 s in parallel.
- Inside `-Parallel` there is no `$prefix`: empty brackets came out. With `$using:prefix` the value was passed.
- 50 tasks wrote into one `ConcurrentDictionary`; a plain hashtable is unsafe for concurrent writes.
- `Start-ThreadJob` started a background task; the result was taken after `Wait-Job`.
- Splatting passed parameters as a table.

The output order of parallel tasks is not guaranteed, so the example sorts it.

## Other machines

```powershell
# over SSH, PowerShell 7
Invoke-Command -HostName web01 -UserName deploy -ScriptBlock { Get-Process pwsh }

$session = New-PSSession -HostName web01 -UserName deploy
Invoke-Command -Session $session -ScriptBlock { param($n) "hello $n" } -ArgumentList 'tea'
Remove-PSSession $session
```

> ⚠️ Check: remote execution was not run here: it needs configured SSH or WinRM.

## When to use it

| Means | When |
|---|---|
| a plain loop | fast operations |
| `ForEach-Object -Parallel` | many independent waits |
| `Start-ThreadJob` | a background task in the same process |
| `Start-Job` | isolation in a separate process is needed |
| `Invoke-Command` | work on other machines |
| Ansible and the like | fleet configuration management |

## Try it yourself

<details>
<summary>Set <code>-ThrottleLimit 1</code> in the timing.</summary>

About 3 s: tasks run one at a time.

</details>

<details>
<summary>Try to increment <code>$using:n</code> in the parallel block.</summary>

A parse error: a <code>$using:</code> variable cannot be assigned.

</details>

<details>
<summary>Remove <code>Sort-Object</code> and run several times.</summary>

The line order may change.

</details>

## Beginner mistakes

- ❌ Parallelising fast operations.
- ❌ Forgetting `$using:`.
- ❌ Writing a shared hashtable from threads.
- ❌ Not closing sessions and jobs.

## Summary

- Parallelism is for waiting.
- Variables explicit, state thread-safe.
- Remote objects are copies without methods.

**Next:** how to do no harm and leak no secrets — [module 09](../09-security/overview.en.md).

## Related materials

- [Linux](../../../linux/overview.en.md), [operating systems](../../../operating-systems/overview.en.md)

## Sources

- [ForEach-Object -Parallel](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/foreach-object)
- [about_Jobs](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_jobs)
- [Remoting over SSH](https://learn.microsoft.com/powershell/scripting/security/remoting/ssh-remoting-in-powershell)
