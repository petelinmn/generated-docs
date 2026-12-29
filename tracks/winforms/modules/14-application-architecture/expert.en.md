---
title: "Application architecture: expert"
lang: en
track: winforms
kind: module
doc: expert
slug: 14-application-architecture
part: 3
tags: [winforms, mvp, mvvm, dependency-injection, generic-host]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Application architecture: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## MVP variants

In **Passive View** the form knows nothing of the model and the presenter moves everything. In **Supervising Controller** binding does simple display and the presenter takes only the complex logic — usually more practical in WinForms.

```mermaid
flowchart TD
    subgraph Passive
      V1["View"] <--> P1["Presenter"] --> M1["Model"]
    end
    subgraph Supervising
      V2["View"] <--> P2["Presenter"] --> M2["Model"]
      V2 -. binding .-> M2
    end
```

## Reference

| Task | Solution |
|---|---|
| open a dialog from a presenter | an `IDialogService` interface |
| communication between forms | events or a shared service |
| settings | `IOptions<T>` from the host |
| unhandled errors | `Application.ThreadException`, `AppDomain.UnhandledException` |
| a single instance | a named `Mutex` |

## Pitfalls

1. A singleton service's event subscription keeps a form in memory.
2. Transient `IDisposable`s from the root container accumulate.
3. A scoped service resolved from the root acts as a singleton.
4. A View interface mirroring controls gives no real independence.
5. `async void` in a presenter hides exceptions from the caller.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| MVP | explicit flow, easy to introduce piecemeal | much interface code |
| MVVM | little code in the form | bindings fail silently or at run time |
| a DI container | swappable dependencies, a common approach | indirection, resolution errors at run time |

## Code review checklist

- No `System.Windows.Forms` types in presenters and models.
- Form handlers are one or two lines.
- Dependencies are in the constructor.
- Forms from the container are disposed.
- Subscriptions to singletons are removed.

## Interview questions

**1. Why separate a form from logic?**

<details><summary>Answer</summary>

Testability, reuse, changeability.

</details>

**2. MVP versus MVVM?**

<details><summary>Answer</summary>

A presenter calls View methods; a view model does not know the View and is connected by bindings.

</details>

**3. What is Passive View?**

<details><summary>Answer</summary>

A View with no logic and no knowledge of the model.

</details>

**4. How do you open a dialog without depending on WinForms?**

<details><summary>Answer</summary>

Through a dialog service interface.

</details>

**5. Trick: a singleton with an event and a form — what goes wrong?**

<details><summary>Answer</summary>

The form is not collected while subscribed.

</details>

**6. Which lifetimes does DI have?**

<details><summary>Answer</summary>

`Singleton`, `Scoped`, `Transient`.

</details>

**7. Where is the main form created?**

<details><summary>Answer</summary>

At the composition root — `Program.Main`.

</details>

**8. Trick: are there request scopes in WinForms?**

<details><summary>Answer</summary>

No, you create them yourself, for example per dialog.

</details>

**9. How do you introduce MVP into an old application?**

<details><summary>Answer</summary>

One form at a time, starting with the most changed.

</details>

**10. What does the compiler check in bindings?**

<details><summary>Answer</summary>

Only names written with `nameof`; types are not checked.

</details>

## Cheat sheet

```text
MVP: IView { values; events; Show...() }  +  Presenter(view, services)
MVVM: ViewModel(INPC, ICommand) <- DataBindings / Command
DI: Host.CreateApplicationBuilder(); Services.Add...; GetRequiredService<MainForm>()
```

## Related materials

- [06 · Data binding](../06-data-binding/expert.en.md)

## Sources

- [Dependency injection guidelines](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines)
- [GUI Architectures (Martin Fowler)](https://martinfowler.com/eaaDev/uiArchs.html)
