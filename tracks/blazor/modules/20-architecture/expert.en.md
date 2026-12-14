---
title: "Blazor: architecture — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 20-architecture
part: 3
tags: [blazor, architecture, mvvm, state-management, modularity, clean-architecture]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: architecture — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

All of the above rests on two platform mechanisms: the dependency container and rendering by type. `DynamicComponent` builds a component from a `Type`, so a shell can show what it did not know at compile time.

## A modular shell

A feature registers its own widget:

**Code:** [`Ex04_Features.cs`](code/Examples/Ex04_Features.cs), [`Ex04_Shell.razor`](code/Examples/Ex04_Shell.razor)

```csharp
using Microsoft.Extensions.DependencyInjection;

namespace Examples;

public sealed record Feature(string Title, Type Widget);

public static class FeatureRegistration
{
    public static IServiceCollection AddFeature<TWidget>(this IServiceCollection services, string title)
        where TWidget : Microsoft.AspNetCore.Components.IComponent =>
        services.AddSingleton(new Feature(title, typeof(TWidget)));
}
```

```razor
@inject IEnumerable<Feature> Features

@foreach (var feature in Features)
{
    <section @key="feature.Title">
        <h2>@feature.Title</h2>
        <ErrorBoundary>
            <DynamicComponent Type="feature.Widget" />
        </ErrorBoundary>
    </section>
}
```

```csharp
builder.Services.AddFeature<Ex01_OrderList>("Recent orders");
builder.Services.AddFeature<Ex03_Cart>("Cart");
```

An error boundary around each widget keeps one feature from bringing down the others. Pages from a separate library are connected through `AdditionalAssemblies` of the router and `AddAdditionalAssemblies` on the server.

## Architecture and render modes

- Components that work in two modes depend only on contracts from a shared project.
- A scoped service lives as long as the circuit on the server and as long as the whole application in WebAssembly: state must not assume "one request".
- Prerendering data is kept with `[PersistentState]` to avoid loading twice.
- Interactive islands do not share in-memory state with the static part: pass parameters or store on the server.

## Reference table

| Technique | Solves | Price |
|---|---|---|
| A data access interface | two modes, tests | one more layer |
| View model | testable screen logic | manual change notification |
| State container | shared state | subscribing and unsubscribing |
| Actions and a reducer | predictable changes | more code |
| Razor class library | reuse | separate assets and versions |
| Feature registry | independent modules | links invisible to the compiler |
| Vertical slices | changes in one place | possible duplication |

## Gotchas

### Gotcha: a static field as a store

A static field on the server is shared by all users.

### Gotcha: an application service available only on the server

A component that needs it directly cannot be switched to WebAssembly.

### Gotcha: a singleton with user state

On the server it is a data leak between people.

### Gotcha: DTOs equal entities

Extra fields go outside, and a form allows changing what it should not.

## Trade-offs and alternatives

- **Layers or vertical slices.** Layers are familiar, slices reduce the number of files one task touches.
- **MVVM or state in the component.** For a simple screen the second is more honest.
- **One project or several.** Several projects forbid extra references by the compiler's means.

## Interview questions

**1. Why should a component not access the database directly?**

<details><summary>Answer</summary>

Testability and the ability to change the render mode are lost.

</details>

**2. What is a view model?**

<details><summary>Answer</summary>

A class with the state and logic of a screen without markup.

</details>

**3. Why is a view model registered as transient?**

<details><summary>Answer</summary>

Scoped would live as long as the circuit.

</details>

**4. What does immutable state give?**

<details><summary>Answer</summary>

A change is detected by reference, old versions are not spoiled.

</details>

**5. How do you show a component whose type is known only at run time?**

<details><summary>Answer</summary>

`DynamicComponent`.

</details>

**6. Where do you declare contracts for Server and WebAssembly?**

<details><summary>Answer</summary>

In a shared project without server dependencies.

</details>

**7. Why are static fields dangerous?**

<details><summary>Answer</summary>

They are shared by all users of the server.

</details>

**8. How do you isolate the failure of one module?**

<details><summary>Answer</summary>

An `ErrorBoundary` around it.

</details>

**9. Is a Flux approach always needed?**

<details><summary>Answer</summary>

No: it pays off with many sources of change.

</details>

**10. How do you connect pages from a library?**

<details><summary>Answer</summary>

`AdditionalAssemblies` of the `Router` and `AddAdditionalAssemblies` on the server.

</details>

## Related materials

- Next: libraries, recipes and the project, in the [roadmap](../../overview.en.md)
- [C#: architecture](../../../csharp/modules/21-architecture/expert.en.md)

## Sources

- [Class libraries](https://learn.microsoft.com/aspnet/core/blazor/components/class-libraries?view=aspnetcore-11.0)
- [Dynamically-rendered components](https://learn.microsoft.com/aspnet/core/blazor/components/dynamiccomponent?view=aspnetcore-11.0)
