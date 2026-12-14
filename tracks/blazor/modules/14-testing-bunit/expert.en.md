---
title: "Blazor: testing — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 14-testing-bunit
part: 2
tags: [blazor, testing, bunit, xunit, playwright, test-doubles]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# Blazor: testing — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

bUnit has its own renderer: it builds the same component tree and the same change batches as Blazor, but instead of a DOM it gets the markup as an AngleSharp tree. A `Click()` event is a direct call of the handler through the renderer. Hence the limits: no browser, CSS, layout, JavaScript or network.

## An end-to-end test

To check what bUnit does not see, the application is started on a real port and the browser is driven through Playwright. In .NET 10 and later `WebApplicationFactory` can start Kestrel:

```csharp
public sealed class CounterE2ETests
{
    [Fact]
    public async Task Counter_reacts_in_a_real_browser()
    {
        using var factory = new WebApplicationFactory<Program>();
        factory.UseKestrel(0);
        factory.StartServer();

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "msedge" });
        var page = await browser.NewPageAsync();
        await page.GotoAsync(new Uri(factory.ClientOptions.BaseAddress, "counter").ToString());
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await page.ClickAsync("#count");

        await Assertions.Expect(page.Locator("#count")).ToHaveTextAsync("1");
    }
}
```

`Program` is the entry point of the application under test; you need the `Microsoft.AspNetCore.Mvc.Testing` and `Microsoft.Playwright` packages, and on the `/counter` page a `#count` button with a counter. `Channel = "msedge"` uses the installed Edge; without it browsers are downloaded with the `playwright.ps1 install` script. Waiting for the load before the click is needed because after prerendering the button is visible before it works.

| | bUnit | Playwright |
|---|---|---|
| Speed | milliseconds | seconds |
| CSS, JavaScript, focus | no | yes |
| Render modes | imitated | real |
| Replacing dependencies | complete | on the server side |

## Reference table

| Tool | Purpose |
|---|---|
| `BunitContext` | test context |
| `Render<T>`, `cut.Render(…)` | rendering and new parameters |
| `Find`, `FindAll`, `FindComponent<T>` | search |
| `Click`, `Change`, `Input`, `Submit`, `KeyDown` | events |
| `MarkupMatches` | semantic markup comparison |
| `WaitForAssertion`, `WaitForElement`, `WaitForState` | waiting |
| `Services` | DI |
| `JSInterop.Setup`, `SetupVoid`, `SetupModule`, `Mode` | fake JavaScript |
| `AddAuthorization()` | fake user |
| `ComponentFactories.AddStub<T>()` | component stub |
| `BunitNavigationManager` | navigation checks |
| `SetRendererInfo(…)` | render mode for `RendererInfo` |

## Gotchas

### Gotcha: a disabled button can be clicked

```razor
<button disabled @onclick="() => count++">+</button>
```

`cut.Find("button").Click()` calls the handler and `count` becomes 1: there is no browser to forbid the click. Check the `disabled` attribute itself.

### Gotcha: `FindAll` results do not update

An element from `Find` shows the new content after a render. Elements from `FindAll` stay a snapshot: call `FindAll` again after a click.

### Gotcha: `RendererInfo` is not set

A component that reads `RendererInfo` fails with `MissingRendererInfoException` until the test calls `SetRendererInfo(new RendererInfo("Server", isInteractive: true))`.

### Gotcha: `AuthorizeView` without `AddAuthorization`

Without it the test fails because `IAuthorizationPolicyProvider` is not registered, instead of showing the guest markup.

### Gotcha: an event without a handler

`Click()` on an element without `@onclick` throws `MissingEventHandlerException`.

## Trade-offs and alternatives

- **Many bUnit tests, few end-to-end ones.** End-to-end tests are slower and break more often because of the environment.
- **A stub or the real child component.** A stub isolates but stops checking the combination.
- **Markup snapshots.** Quick to write, but they fail on any edit and are soon approved without looking.

## Interview questions

**1. How does bUnit differ from Playwright?**

<details><summary>Answer</summary>

bUnit renders a component in memory without a browser, Playwright drives a real browser.

</details>

**2. How do you pass a service to a component?**

<details><summary>Answer</summary>

Register it in `Services` before the first `Render`.

</details>

**3. How do you check the loading state?**

<details><summary>Answer</summary>

With a fake using `TaskCompletionSource` that the test completes later.

</details>

**4. Why `WaitForAssertion`?**

<details><summary>Answer</summary>

An asynchronous render happens after the click; the method repeats the check after renders.

</details>

**5. What is the `Strict` mode of JSInterop?**

<details><summary>Answer</summary>

An unplanned JavaScript call is an error.

</details>

**6. How do you check navigation?**

<details><summary>Answer</summary>

Read `Uri` of `BunitNavigationManager`.

</details>

**7. How do you isolate a heavy child component?**

<details><summary>Answer</summary>

`ComponentFactories.AddStub<T>()`.

</details>

**8. Will bUnit catch a CSS error?**

<details><summary>Answer</summary>

No: styles are not applied.

</details>

**9. How do you test a debounce without waiting?**

<details><summary>Answer</summary>

Inject `TimeProvider` and replace it with `FakeTimeProvider`.

</details>

**10. Why does an end-to-end test sometimes click "into the void"?**

<details><summary>Answer</summary>

The button has already been prerendered, but interactivity is not connected yet.

</details>

## Related materials

- Next: [15 · Rendering performance](../15-rendering-performance/expert.en.md)
- [Integration testing in C#](../../../csharp/modules/17-testing-integration/expert.en.md)

## Sources

- [Test Razor components](https://learn.microsoft.com/aspnet/core/blazor/test?view=aspnetcore-11.0)
- [Integration tests in ASP.NET Core](https://learn.microsoft.com/aspnet/core/test/integration-tests?view=aspnetcore-11.0)
- [Playwright for .NET](https://playwright.dev/dotnet/docs/intro)
