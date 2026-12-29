---
title: "Testing: expert"
lang: en
track: winforms
kind: module
doc: expert
slug: 15-testing
part: 3
tags: [winforms, testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Testing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Why STA and a message loop are needed

The clipboard, drag and drop, file dialogs and some controls use COM and OLE, which require a single-threaded apartment. `WindowsFormsSynchronizationContext` delivers continuations as window messages; without `Application.Run` nobody reads them.

## Reference

| What to check | How |
|---|---|
| click logic | `PerformClick` on a shown form |
| keyboard | `OnKeyPress` through a test subclass |
| painting | `DrawToBitmap` |
| validation | `ValidateChildren` |
| binding | `Show`, then compare values |
| find a control | `Controls.Find(name, true)` |

## Pitfalls

1. `PerformClick` on an invisible form silently does nothing.
2. Without a binding context values do not move.
3. An async test without a message loop hangs or continues on the wrong thread.
4. An exception in a handler under `Application.Run` goes to `ThreadException`, not to the test.
5. Parallel window tests interfere through focus.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| own STA helper | no dependencies | you maintain it |
| a package with STA attributes | shorter tests | a third-party dependency |

## Code review checklist

- Logic is covered by window-free tests.
- Window tests run on STA and dispose forms.
- No `Sleep` and no real dialogs.
- There is a timeout against hangs.
- A check cannot pass vacuously.

## Interview questions

**1. What do you test first in WinForms?**

<details><summary>Answer</summary>

Presenter or view model logic.

</details>

**2. Why does a test need STA?**

<details><summary>Answer</summary>

Windows and OLE require a single-threaded apartment.

</details>

**3. Trick: a click in a test did nothing. Why?**

<details><summary>Answer</summary>

The form is not shown.

</details>

**4. How do you wait for an `async void` handler?**

<details><summary>Answer</summary>

Not directly: keep the task or wait for an event.

</details>

**5. How do you avoid `Thread.Sleep`?**

<details><summary>Answer</summary>

`TaskCompletionSource`.

</details>

**6. What is UI Automation?**

<details><summary>Answer</summary>

A Windows interface giving programs access to window elements.

</details>

**7. How do you check painting?**

<details><summary>Answer</summary>

`DrawToBitmap`.

</details>

**8. What makes `MessageBox` hard to test?**

<details><summary>Answer</summary>

It blocks the thread; hide it behind an interface.

</details>

**9. Why keep end-to-end tests few?**

<details><summary>Answer</summary>

Slow, fragile, poor at locating errors.

</details>

**10. Trick: a test passed although the handler never ran. How to guard?**

<details><summary>Answer</summary>

Assert an observable effect, not the absence of errors.

</details>

## Cheat sheet

```text
thread.SetApartmentState(ApartmentState.STA)
using var form = new Form { ShowInTaskbar = false }; form.Show();
dotnet run   (xunit.v3 test project)
```

## Related materials

- [14 · Application architecture](../14-application-architecture/expert.en.md)

## Sources

- [xUnit v3](https://xunit.net/docs/getting-started/v3/getting-started)
- [STAThreadAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.stathreadattribute)
