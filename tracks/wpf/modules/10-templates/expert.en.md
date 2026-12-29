---
title: "Templates: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 10-templates
part: 2
tags: [wpf, control-template, data-template, visual-state]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Templates: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## When a template is applied

A template is expanded into a visual tree not in the constructor but at the first layout (or on `ApplyTemplate()`). Then `OnApplyTemplate` is called — where a control takes its parts with `GetTemplateChild`. Before that `FindName` returns `null`. One template object is used by many controls, but each gets its own tree.

```mermaid
flowchart LR
    A["element loaded"] --> B["measure"] --> C["ApplyTemplate"] --> D["OnApplyTemplate"] --> E["layout of the new tree"]
```

## Reference

| Tool | Purpose |
|---|---|
| `TemplateBinding X` | one-way binding to the templated control, lightweight |
| `{Binding X, RelativeSource={RelativeSource TemplatedParent}}` | the same with modes and converters |
| `ContentPresenter` | shows `Content` / `ContentTemplate` |
| `ItemsPresenter` | items of an `ItemsControl` |
| `ItemsControl.ItemTemplate`, `ItemTemplateSelector` | rows |
| `HierarchicalDataTemplate` | trees (`TreeView`, menus) |
| `ItemsPanelTemplate` | the panel holding items |

`TemplateBinding` does not support two-way transfer and conversion the way a regular binding does: for `TextBox.Text` inside your template use `RelativeSource TemplatedParent` with `Mode=TwoWay`.

## Pitfalls

1. A control property without `TemplateBinding` in the template affects nothing.
2. A missing `PART_` gives no error, the control just works partially.
3. `FindName` before the template is applied returns `null`.
4. An implicit `DataTemplate` applies by object type, including subclasses that have none of their own.
5. A selector is not re-evaluated when properties change.
6. A template trigger versus a local value on a template part: the local one is stronger.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| template triggers | short | no animated transitions |
| `VisualStateManager` | animations, tooling | verbose |
| own template | full control | theme updates are lost |

## Code review checklist

- Colors and paddings come through `TemplateBinding`.
- Hover, pressed, focus and disabled states exist.
- `PART_` names are kept.
- A data template holds no logic.
- Row templates are light: few levels.
- Keyboard operation is checked after replacing a template.

## Interview questions

**1. What does "lookless" mean?**

<details><summary>Answer</summary>

Behavior is separated from the look, which a template defines.

</details>

**2. `ControlTemplate` vs `DataTemplate`?**

<details><summary>Answer</summary>

The look of a control versus of data.

</details>

**3. What is `TemplateBinding`?**

<details><summary>Answer</summary>

A lightweight binding to a property of the templated control.

</details>

**4. What is `ContentPresenter` for?**

<details><summary>Answer</summary>

To show the content inside a template.

</details>

**5. Trick: the `TextBox` template was replaced and the text vanished. Why?**

<details><summary>Answer</summary>

No `PART_ContentHost`.

</details>

**6. How do you find an element inside a template?**

<details><summary>Answer</summary>

`Template.FindName` after application; inside a custom control `GetTemplateChild`.

</details>

**7. When is `OnApplyTemplate` called?**

<details><summary>Answer</summary>

After the tree is expanded, usually at the first layout.

</details>

**8. Triggers or visual states?**

<details><summary>Answer</summary>

Triggers for instant changes, states for animated transitions.

</details>

**9. Different looks for different types in one list?**

<details><summary>Answer</summary>

Implicit `DataTemplate`s with `DataType`.

</details>

**10. Trick: does a selector's template change when the total changes?**

<details><summary>Answer</summary>

No.

</details>

## Cheat sheet

```text
ControlTemplate: TargetType + TemplateBinding + ContentPresenter + triggers/states + PART_
DataTemplate: DataType (implicit) | x:Key | selector
```

## Related materials

- [15 · Custom controls: expert](../15-custom-controls/expert.en.md)

## Sources

- [FrameworkTemplate](https://learn.microsoft.com/en-us/dotnet/api/system.windows.frameworktemplate)
- [ControlTemplate](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.controltemplate)
