---
title: "Blazor: DI and state — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 09-dependency-injection-and-state
part: 2
tags: [blazor, dependency-injection, state-management, persistent-state, prerendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: DI and state — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Keyed services

Several implementations of one interface are told apart by a key:

```csharp
builder.Services.AddKeyedScoped<IGreeter, CasualGreeter>("casual");
```

**Code:** [`Greeters.cs`](code/Examples/Greeters.cs), [`Ex05_Keyed.razor`](code/Examples/Ex05_Keyed.razor)

```csharp
namespace Examples;

public interface IGreeter
{
    string Greet(string name);
}

public sealed class FormalGreeter : IGreeter
{
    public string Greet(string name) => $"Good day, {name}";
}

public sealed class CasualGreeter : IGreeter
{
    public string Greet(string name) => $"Hi, {name}";
}
```

```razor
<p>@Greeter.Greet("Ann")</p>

@code {
    [Inject(Key = "casual")] private IGreeter Greeter { get; set; } = default!;
}
```

## Where to keep state

| Place | Survives a re-render | F5 | Another tab | Note |
|---|---|---|---|---|
| component field | yes | no | no | gone with the component |
| scoped service | yes | no | no | per circuit |
| page address | yes | yes | by link | non-secret only |
| `ProtectedLocalStorage`, `ProtectedSessionStorage` | yes | yes | local — yes | Interactive Server, through JS |
| `localStorage` through interop | yes | yes | yes | the user sees and changes it |
| session, TempData (static SSR, .NET 11) | yes | yes | yes | `[SupplyParameterFromSession]`, `ITempData` |
| database | yes | yes | yes | reliable |

Browser storage is unavailable during prerendering: access it from `OnAfterRenderAsync`.

## Gotchas

### Gotcha: singletons and statics are shared by everyone

A static field or a singleton on the server is visible to all users. Leaking data between users is the most expensive Blazor Server mistake.

### Gotcha: the circuit scope is not a request

The `HttpContext` that existed when the page opened is not available later. Take what you need (user, culture) from Blazor services, not from `IHttpContextAccessor`.

### Gotcha: a disposable transient

Such instances are held by the scope until its end: in a long-lived circuit they pile up.

### Gotcha: an event from another user

If a singleton notifies components of different circuits, the handler is called on a foreign thread — `InvokeAsync` is needed, as in `Ex01_CartBadge`.

## Trade-offs and alternatives

- **A container with an event or a cascading value.** A container is more explicit and does not depend on the tree.
- **Flux libraries (Fluxor, for example).** Useful with complex state transitions, excessive for small applications.

## Interview questions

**1. How long does a scoped service live in Blazor Server?**

<details><summary>Answer</summary>

For the whole circuit.

</details>

**2. What is dangerous about a singleton with user data?**

<details><summary>Answer</summary>

Everyone sees it.

</details>

**3. How do you re-render a component when a service changes?**

<details><summary>Answer</summary>

Subscribe to an event and call `InvokeAsync(StateHasChanged)`.

</details>

**4. Why `[PersistentState]`?**

<details><summary>Answer</summary>

So as not to load data again after prerendering.

</details>

**5. What does `OwningComponentBase` do?**

<details><summary>Answer</summary>

It creates a scope for the lifetime of the component.

</details>

**6. Why not a scoped `DbContext`?**

<details><summary>Answer</summary>

It lives too long and is not thread-safe.

</details>

**7. How do you survive a page reload?**

<details><summary>Answer</summary>

The address, browser storage, session or the server.

</details>

**8. When is browser storage unavailable?**

<details><summary>Answer</summary>

While there is no JS interop: prerendering and static rendering.

</details>

**9. What is a keyed service?**

<details><summary>Answer</summary>

A registration under a key; `[Inject(Key = …)]`.

</details>

**10. Where do `Scoped` and `Singleton` behave the same?**

<details><summary>Answer</summary>

In WebAssembly: one instance per tab.

</details>

## Related materials

- Next: 10 · Data and HTTP — see the [roadmap](../../overview.en.md)
- [Caching in ASP.NET Core](../../../csharp/recipes/caching/overview.en.md)

## Sources

- [State management](https://learn.microsoft.com/aspnet/core/blazor/state-management/?view=aspnetcore-11.0)
- [What's new in ASP.NET Core in .NET 11](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-11)
