---
title: "Remoting and parallelism: expert"
lang: en
track: powershell
kind: module
doc: expert
slug: 08-remoting-and-parallelism
part: 3
tags: [powershell, remoting, parallel, jobs, ssh]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Remoting and parallelism: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Serialisation

Results from a remote machine and from `Start-Job` pass through CLIXML: the type gets a `Deserialized.` prefix and methods disappear.

## The second hop

A remote session cannot by default pass credentials on to a third machine.

## Gotchas

- An object via `$using:` in `-Parallel` is the same reference, not a copy: changes are concurrent.
- Modules load anew in new runspaces.
- `-Parallel` costs more than a plain loop on small tasks.
- WinRM is by default Windows only.

## Trade-offs

Speed against load on targets and harder debugging.

## Code review

Bad:

```powershell
$result = @()
1..100 | ForEach-Object -Parallel { $result += $_ }
```

Comments: `$result` inside the block is different: the outer array stays empty.

Better: `$result = 1..100 | ForEach-Object -Parallel { $_ }`.

## Code review checklist

- Is parallelism needed?
- Is `$using:` there?
- Is shared state thread-safe?
- Are load and time limited?

## Interview questions

**1. Default `-ThrottleLimit`?**

<details><summary>Answer</summary>

5.

</details>

**2. Why `$using:`?**

<details><summary>Answer</summary>

To pass an outer variable.

</details>

**3. `Start-Job` versus `Start-ThreadJob`?**

<details><summary>Answer</summary>

A process versus a thread.

</details>

**4. Methods of a remote object?**

<details><summary>Answer</summary>

None.

</details>

**5. Remoting transports?**

<details><summary>Answer</summary>

WSMan and SSH.

</details>

**6. What is the second hop?**

<details><summary>Answer</summary>

Passing credentials further.

</details>

**7. How to get a job result?**

<details><summary>Answer</summary>

`Receive-Job`.

</details>

**8. Is a hashtable safe for writes from threads?**

<details><summary>Answer</summary>

No.

</details>

**9. When does parallelism hurt?**

<details><summary>Answer</summary>

Small tasks.

</details>

**10. What is a PSSession?**

<details><summary>Answer</summary>

A persistent session.

</details>

## Cheat sheet

- `-Parallel` + `$using:` + `-ThrottleLimit`.

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [about_Remote_Output](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_remote_output)
- [about_Scopes: using](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_remote_variables)
