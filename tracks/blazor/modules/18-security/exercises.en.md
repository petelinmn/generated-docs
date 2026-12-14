---
title: "Exercises: Blazor security"
lang: en
track: blazor
kind: module
doc: exercises
slug: 18-security
part: 3
tags: [blazor, security, xss, csrf, content-security-policy, authorization]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: Blazor security

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟢 A local return address

**Task:** a method returns the given address only if it leads inside the application, otherwise `/`.

**Expected result:** `/orders?page=2` is kept; `//evil.example` and `https://evil.example` give `/`.

<details><summary>Hint</summary>

The second character must not be `/` or `\`.

</details>

<details><summary>Solution</summary>

```csharp
namespace Solutions;

public static class S01_ReturnUrl
{
    public static string Local(string? returnUrl)
    {
        // A local path starts with exactly one slash: "//host" and "/\host" lead elsewhere.
        var local = returnUrl is ['/', ..]
                    && !(returnUrl is [_, '/' or '\\', ..])
                    && !returnUrl.Any(char.IsControl);
        return local ? returnUrl! : "/";
    }
}
```

File: [`S01_ReturnUrl.cs`](code/Solutions/S01_ReturnUrl.cs).

</details>

## 2. 🟡 A rate limit

**Task:** no more than N calls within a given period inside a circuit.

**Expected result:** with a limit of 2 the third call is rejected.

<details><summary>Hint</summary>

A queue of call times and `TimeProvider`.

</details>

<details><summary>Solution</summary>

```csharp
namespace Solutions;

// Register as scoped: one counter per circuit.
public sealed class S02_ActionLimit(TimeProvider time, int limit, TimeSpan window)
{
    private readonly Queue<DateTimeOffset> calls = new();

    public bool TryAcquire()
    {
        var now = time.GetUtcNow();
        while (calls.TryPeek(out var first) && now - first >= window)
        {
            calls.Dequeue();
        }
        if (calls.Count >= limit)
        {
            return false;
        }
        calls.Enqueue(now);
        return true;
    }
}
```

File: [`S02_ActionLimit.cs`](code/Solutions/S02_ActionLimit.cs).

</details>

## 3. 🟡 Delete only your own

**Task:** a list of documents with delete buttons; someone else's document is not deleted.

**Expected result:** for the user `alice` deleting `bob`'s document gives `not allowed`.

<details><summary>Hint</summary>

Take the user from the cascading `Task<AuthenticationState>` and leave the check in the service.

</details>

<details><summary>Solution</summary>

```razor
@inject Examples.Ex03_DocumentService Service

<ul>
    @foreach (var document in Service.All)
    {
        <li @key="document.Id">
            @document.Title
            <button id="delete-@document.Id" @onclick="() => DeleteAsync(document.Id)">delete</button>
        </li>
    }
</ul>
<p id="message">@message</p>

@code {
    [CascadingParameter] private Task<AuthenticationState> Authentication { get; set; } = default!;

    private string message = "";

    private async Task DeleteAsync(int id)
    {
        var state = await Authentication;
        message = Service.Delete(id, state.User) ? "deleted" : "not allowed";
    }
}
```

File: [`S03_Documents.razor`](code/Solutions/S03_Documents.razor).

</details>
