---
title: "01 · A user card"
lang: en
track: blazor
kind: code-review
doc: task
slug: 01-user-card
part: 1
tags: [code-review]
versions: ".NET 11, bUnit 2, xUnit v3"
status: draft
updated: 2026-12-16
---


# 01 · A user card 🟢

🌐 [Русский](01-user-card.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A component shows a user card for `UserId`. The project's services (not part of the change):

```csharp
public sealed record User(int Id, string Name, string Bio);

public interface IUserApi
{
    Task<User> GetAsync(int id, CancellationToken cancellationToken = default);
}
```

Requirements:

- The name and the biography are shown as **plain text**; the biography is typed by the user.
- While loading: "Loading…"; on a failure: "Failed to load".
- The page with the card stays in place while `UserId` changes (navigation between users): the card loads the new user and does not show the previous one.

## Code

`UserCard.razor`:

```razor
@inject IUserApi Api

@if (_user is null)
{
    <p class="loading">Loading…</p>
}
else
{
    <h2>@_user.Name</h2>
    <div class="bio">@((MarkupString)_user.Bio)</div>
}

@code {
    private User? _user;

    [Parameter]
    public int UserId { get; set; }

    protected override async Task OnInitializedAsync()
    {
        _user = await Api.GetAsync(UserId);
    }
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 2 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 10 · blocker · user text is rendered as markup (XSS)**

`MarkupString` turns escaping off: a biography `<img src=x onerror=…>` becomes a live element and the script runs in the visitor's browser. A plain `@_user.Bio` is escaped automatically. `MarkupString` is acceptable only for trusted or sanitized HTML.

**PR comment:** "Blocker: XSS through `MarkupString`"

</details>

<details><summary>Problem 2</summary>

**Line 19 · blocker · the data is loaded only when the component is created**

`OnInitializedAsync` runs once. When the page changes `UserId`, Blazor keeps the same instance and only calls `SetParametersAsync`/`OnParametersSetAsync`: the previous user stays on the screen. Loading on a parameter change belongs in `OnParametersSetAsync`, remembering for which value it was done. A reply to a stale request must not overwrite the current one.

**PR comment:** "Blocker: use `OnParametersSetAsync`"

</details>

<details><summary>Problem 3</summary>

**Line 21 · important · a failed request is not handled**

An exception from `GetAsync` goes into the renderer: on the server that is a circuit termination, in WebAssembly an application error. Catch it and keep an "error" state.

**PR comment:** "An error state is needed"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 16.** An auto-property with `[Parameter]` and `{ get; set; }` is the usual way to declare a parameter. The component must not assign it itself, and here it is only read.

</details>

<details><summary>Comments that do not count</summary>

For requests that must be cancelled, tie a `CancellationToken` to the component's lifetime (`IDisposable` and a `CancellationTokenSource`).

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/UserCard.razor](code/Fixed/UserCard.razor), [code/Tests/UserCardTests.cs](code/Tests/UserCardTests.cs).

```bash
cd tracks/blazor/code-review/code
dotnet test --filter "FullyQualifiedName~UserCardTests"
```

</details>

<details><summary>Related materials</summary>

- [Blazor: component lifecycle](../modules/05-lifecycle/overview.en.md)
- [Blazor: security](../modules/18-security/overview.en.md)
- [Blazor: error handling and logging](../modules/13-error-handling-and-logging/overview.en.md)

</details>

<details><summary>Sources</summary>

- [ASP.NET Core Razor component lifecycle](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/lifecycle)
- [Prevent cross-site scripting (XSS)](https://learn.microsoft.com/en-us/aspnet/core/blazor/security/server/interactive-server-side-rendering)
- [MarkupString](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.components.markupstring)

</details>
