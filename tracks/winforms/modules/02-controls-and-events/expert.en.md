---
title: "Controls and events: expert"
lang: en
track: winforms
kind: module
doc: expert
slug: 02-controls-and-events
part: 1
tags: [winforms, controls, events, event-handler, designer]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Controls and events: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How events are stored

`Control` does not keep a field per event: subscribers live in a shared `Events` list (`EventHandlerList`) inherited from `Component`. So a hundred unused events take no memory. A virtual `OnXxx` method raises the event: a subclass overrides it instead of subscribing to itself.

```mermaid
flowchart LR
    W["WndProc"] --> O["OnClick"] --> L["Events list"] --> H1["handler 1"] --> H2["handler 2"]
```

Subscribers are called in subscription order, synchronously, on the UI thread. An exception in one stops the rest.

## Reference

| Sequence | Events |
|---|---|
| focus | `Enter` → `GotFocus` → `Leave` → `Validating` → `Validated` → `LostFocus` |
| mouse click | `MouseDown` → `Click` → `MouseClick` → `MouseUp` |
| key | `KeyDown` → `KeyPress` → `KeyUp` |

| Technique | When |
|---|---|
| `PerformClick()` | run the click logic of a visible, enabled button |
| `Tag` | attach data to a control |
| `Controls.Find(name, true)` | find a control by `Name` |
| `ProcessCmdKey` | intercept shortcuts in a form |
| `[DefaultEvent]` | which handler a double click in the designer creates |

## Pitfalls

1. `PerformClick` on an invisible or disabled button does nothing.
2. Changing a value from code raises the event too: two-way synchronization needs a flag, or it loops.
3. A handler subscribed twice runs twice.
4. Subscribing to an event of a long-lived object keeps the form in memory.
5. Enter and `AcceptButton`: a multiline box with `AcceptsReturn` takes the key.
6. A control removed from `Controls` is not disposed.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| lambda | short, next to the control | hard to unsubscribe, captures variables |
| method | named, reusable | jumps around the file |
| designer | fast, visual | merge conflicts in `Designer.cs` |

## Code review checklist

- Handlers are thin, logic is separate.
- No double subscriptions.
- Subscriptions to long-lived objects are removed.
- Dynamic controls are disposed.
- No hand-written logic in `Designer.cs`.
- Controls have meaningful names.

## Interview questions

**1. What is `sender`?**

<details><summary>Answer</summary>

The object that raised the event.

</details>

**2. Where does the designer keep the layout?**

<details><summary>Answer</summary>

In `InitializeComponent` code and resource files.

</details>

**3. Subscribe or override `OnClick`?**

<details><summary>Answer</summary>

Inside a subclass override.

</details>

**4. The order of keyboard events?**

<details><summary>Answer</summary>

`KeyDown`, `KeyPress`, `KeyUp`.

</details>

**5. What does `KeyPreview` do?**

<details><summary>Answer</summary>

Gives keys to the form before the control.

</details>

**6. Trick: does `TextChanged` fire on assignment from code?**

<details><summary>Answer</summary>

Yes, if the text changed.

</details>

**7. Who disposes the controls of a form?**

<details><summary>Answer</summary>

The form, those in `Controls`.

</details>

**8. Trick: lambdas in a `for` loop print one number. Why?**

<details><summary>Answer</summary>

One loop variable is captured.

</details>

**9. How do you unsubscribe a lambda?**

<details><summary>Answer</summary>

Keep the delegate and use `-=`.

</details>

**10. What is `EventHandlerList`?**

<details><summary>Answer</summary>

A component's shared list of subscribers.

</details>

## Cheat sheet

```text
control.Event += Handler(object? sender, EventArgs e)
for custom: public event EventHandler<TArgs>? Name; Name?.Invoke(this, args)
```

## Related materials

- [C#: delegates and events](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md)

## Sources

- [Order of events in Windows Forms](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/order-of-events-in-windows-forms)
- [Component.Events](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.component.events)
