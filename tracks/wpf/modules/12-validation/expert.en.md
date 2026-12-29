---
title: "Validation: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 12-validation
part: 2
tags: [wpf, validation, data-binding, error-handling]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Validation: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## The validation pipeline

A rule has a `ValidationStep`: at which point of the source update it runs.

| Step | What the rule receives |
|---|---|
| `RawProposedValue` (default) | the text from the control, before the converter |
| `ConvertedProposedValue` | the value after conversion |
| `UpdatedValue` | the binding expression after the source is written |
| `CommittedValue` | the binding expression after commit |

`BindingGroup.ValidationRules` receive the group itself. The first failed check stops the chain. `INotifyDataErrorInfo` and `IDataErrorInfo` are read after the write; a property may have several errors, and error objects may be of any type, not only strings.

## Reference

| Tool | What it does |
|---|---|
| `ValidatesOnExceptions` | setter exceptions become errors |
| `ValidatesOnDataErrors` | `IDataErrorInfo` |
| `ValidatesOnNotifyDataErrors` | `INotifyDataErrorInfo`, `True` by default |
| `NotifyOnValidationError` | raises the `Validation.Error` routed event |
| `Validation.HasError`, `Validation.Errors` | state of an element |
| `Validation.ErrorTemplate` | adorner look |
| `UpdateSourceExceptionFilter` | custom error object for an exception |

## Pitfalls

1. A conversion error does not reach the view model's `HasErrors`.
2. `INotifyDataErrorInfo` does not forbid writing the value.
3. A rule does not run until the user changes the value.
4. A custom window template without an `AdornerDecorator` hides error borders.
5. A source change from code does not run rules without `ValidatesOnTargetUpdated`.
6. Reading `Validation.Errors[0]` when there are none produces binding output messages; bind it only under `HasError`.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| binding rules | the model stays clean | not tested with the view model |
| `INotifyDataErrorInfo` | testable, async | the model holds invalid values |
| exceptions | little code | control flow by exceptions |

## Code review checklist

- Saving is blocked on conversion errors too.
- Messages are understandable.
- `ErrorsChanged` is raised on the UI thread.
- Stale async answers are discarded.
- Server-side validation exists.
- View model rules are tested.

## Interview questions

**1. What validation mechanisms does WPF have?**

<details><summary>Answer</summary>

`ValidationRule`, exceptions, `IDataErrorInfo`, `INotifyDataErrorInfo`, `BindingGroup`.

</details>

**2. `IDataErrorInfo` vs `INotifyDataErrorInfo`?**

<details><summary>Answer</summary>

The latter is asynchronous, with several errors and an event.

</details>

**3. Does the value reach the model when a rule fails?**

<details><summary>Answer</summary>

No.

</details>

**4. What is `ErrorTemplate`?**

<details><summary>Answer</summary>

The adorner template over a control with an error.

</details>

**5. What is `BindingGroup` for?**

<details><summary>Answer</summary>

To check several fields and write them together.

</details>

**6. Trick: `HasErrors` is `false` but the field is red. Why?**

<details><summary>Answer</summary>

A conversion or binding rule error the view model does not know about.

</details>

**7. When does a rule run?**

<details><summary>Answer</summary>

On source update, according to `UpdateSourceTrigger`.

</details>

**8. How do you check two related fields in a view model?**

<details><summary>Answer</summary>

Recompute errors in both setters and raise `ErrorsChanged` for each.

</details>

**9. What does `ValidatesOnExceptions` do?**

<details><summary>Answer</summary>

Makes a setter exception a validation error.

</details>

**10. Trick: why is there no error on an empty field when a form opens?**

<details><summary>Answer</summary>

The rule has not run yet; use `ValidatesOnTargetUpdated` or validate in the view model.

</details>

## Cheat sheet

```text
ValidationRule → keeps model clean
INotifyDataErrorInfo → HasErrors, GetErrors, ErrorsChanged
BindingGroup → BeginEdit / CommitEdit
```

## Related materials

- [18 · Testing](../18-testing/expert.en.md)

## Sources

- [ValidationStep](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.validationstep)
- [Binding.ValidatesOnNotifyDataErrors](https://learn.microsoft.com/en-us/dotnet/api/system.windows.data.binding.validatesonnotifydataerrors)
