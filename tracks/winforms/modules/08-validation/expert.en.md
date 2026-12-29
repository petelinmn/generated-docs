---
title: "Validation: expert"
lang: en
track: winforms
kind: module
doc: expert
slug: 08-validation
part: 2
tags: [winforms, validation, errorprovider, causesvalidation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Validation: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Event order

When focus leaves by keyboard: `Leave` → `Validating` → `Validated`. Cancelling in `Validating` returns focus (in the default mode). Closing the form also validates the active field, and the cancellation reaches `FormClosing` as `e.Cancel = true`.

```mermaid
sequenceDiagram
    participant F as field
    participant Fo as Form
    Fo->>F: Validating
    F-->>Fo: e.Cancel = true
    Fo->>Fo: FormClosing with Cancel = true
```

## Reference

| `AutoValidate` | Behavior |
|---|---|
| `Inherit` | as in the parent container |
| `Disable` | no automatic validation |
| `EnablePreventFocusChange` | default for a form: focus stays in an invalid control |
| `EnableAllowFocusChange` | validated, focus moves on |

| Member | Meaning |
|---|---|
| `ValidateChildren(ValidationConstraints)` | validate only visible, enabled or tab-stop controls |
| `Validate()` | validate the current field |
| `errors.SetIconAlignment` | where the icon goes |

## Pitfalls

1. A bad field keeps the form from closing with X.
2. A click with `ValidateChildren` validates the focused field twice: the handler must have no side effects.
3. The `ErrorProvider` icon is drawn to the right of the control: leave room at the form edge.
4. Menu items and `ToolStrip` buttons do not take focus, so `Validating` does not arrive: call `Validate()` before the action.
5. A field that never had focus is not validated by itself.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| hold focus | the error cannot be missed | annoying, hinders cancel |
| release focus | free input | validation at save is required |

## Code review checklist

- `ValidateChildren` runs before saving.
- Cancel has `CausesValidation = false`.
- `Validating` has no side effects or slow queries.
- Messages are specific.
- The same rules are checked in the model or on the server.

## Interview questions

**1. When does `Validating` arrive?**

<details><summary>Answer</summary>

When focus leaves for a control with `CausesValidation = true`.

</details>

**2. What does `e.Cancel = true` mean?**

<details><summary>Answer</summary>

The value failed validation.

</details>

**3. How do you validate the whole form?**

<details><summary>Answer</summary>

`ValidateChildren()`.

</details>

**4. Why `CausesValidation = false`?**

<details><summary>Answer</summary>

So the control works while a field is invalid.

</details>

**5. Trick: the form does not close with X. Why?**

<details><summary>Answer</summary>

The focused field fails validation.

</details>

**6. How do you show an error without a box?**

<details><summary>Answer</summary>

`ErrorProvider.SetError`.

</details>

**7. Trick: saving from a menu skips validating the focused field. Why?**

<details><summary>Answer</summary>

A menu does not take focus.

</details>

**8. Where do business rules belong?**

<details><summary>Answer</summary>

In the model or a service; the form only shows the result.

</details>

**9. How do you tie `ErrorProvider` to a model?**

<details><summary>Answer</summary>

`IDataErrorInfo` / `INotifyDataErrorInfo` + `DataSource`.

</details>

**10. What does `AutoValidate.Disable` do?**

<details><summary>Answer</summary>

Turns automatic validation off; explicit calls remain.

</details>

## Cheat sheet

```text
Validating: e.Cancel = !ok; errors.SetError(control, ok ? "" : msg)
Save: if (!ValidateChildren()) return;
Cancel.CausesValidation = false; AutoValidate = AutoValidate.EnableAllowFocusChange
```

## Related materials

- [02 · Controls and events](../02-controls-and-events/expert.en.md)

## Sources

- [User input validation](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/input-keyboard/validation)
- [AutoValidate enum](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.autovalidate)
