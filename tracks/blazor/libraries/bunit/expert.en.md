---
title: "bUnit — expert"
lang: en
track: blazor
kind: library
doc: expert
slug: bunit
part: 2
tags: [blazor, bunit, testing, test-doubles, semantic-comparison]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# bUnit — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

bUnit implements its own Blazor renderer. The result of each render is turned into HTML and parsed into a DOM tree, on which CSS selectors and semantic comparison work. Updates happen on the renderer's dispatcher, so asynchronous results are awaited with the `WaitFor…` methods.

## Semantic comparison

`MarkupMatches` does not treat whitespace and the order of attributes and classes as significant. The comparison is controlled by attributes in the expected markup:

| Technique | Effect |
|---|---|
| `id:ignore` | do not compare the attribute value |
| `diff:ignore` | skip the element entirely |
| `diff:ignoreChildren` | do not compare the content |
| `diff:ignoreAttributes` | do not compare the element's attributes |

## Reference table

| Tool | Purpose |
|---|---|
| `Render<T>`, `Render(RenderFragment)` | render a component or markup |
| `AddCascadingValue`, `AddChildContent`, `AddUnmatched` | parameters |
| `WaitForAssertion`, `WaitForElement(s)`, `WaitForState` | waiting |
| `JSInterop` | fake JavaScript and the list of calls |
| `AddAuthorization()` | user and permissions |
| `AddBunitPersistentComponentState()` | persisted state |
| `SetRendererInfo` | render mode |
| `ComponentFactories` | replacing child components |
| `DisposeComponentsAsync` | removing components |

## Gotchas

### Gotcha: `Instance` after removal

Accessing `cut.Instance` after `DisposeComponentsAsync` throws `ComponentDisposedException`; keep the reference beforehand.

### Gotcha: services after the first render

The container is fixed at the first access to it; a late registration is an exception.

### Gotcha: the key of `[PersistentState]`

The attribute computes the key itself, so from a test it is easier to check components that use `PersistentComponentState` with an explicit key.

### Gotcha: migrating from the first version

In bUnit 2 base classes and methods were renamed (`TestContext` → `BunitContext`, `RenderComponent` → `Render`): old examples from the net do not compile.

## Trade-offs and alternatives

- **bUnit or Playwright:** speed against a real browser; usually both are needed.
- **Tests in `.cs` or `.razor`:** the former are more familiar to tools, the latter read like markup.
- **Faking `HttpClient` or a service.** Replacing a service is simpler and more stable; a handler is needed when HTTP itself is checked.

## Interview questions

**1. What is `BunitContext`?**

<details><summary>Answer</summary>

An isolated test environment: DI, a renderer, JavaScript.

</details>

**2. How do you pass a cascading value?**

<details><summary>Answer</summary>

`p.AddCascadingValue(value)` or a `CascadingValue` in a Razor test.

</details>

**3. What does semantic comparison mean?**

<details><summary>Answer</summary>

Insignificant differences in markup are ignored.

</details>

**4. How do you skip a random `id`?**

<details><summary>Answer</summary>

`id:ignore` in the expected markup.

</details>

**5. How do you replace HTTP?**

<details><summary>Answer</summary>

Your own `HttpMessageHandler` or replacing the service above it.

</details>

**6. How do you check a JavaScript call?**

<details><summary>Answer</summary>

Through `JSInterop.Invocations` or `VerifyInvoke`.

</details>

**7. How do you check `Dispose`?**

<details><summary>Answer</summary>

Keep the instance, call `DisposeComponentsAsync`, check the effect.

</details>

**8. Is a separate context per test needed?**

<details><summary>Answer</summary>

Yes, so that tests do not affect each other.

</details>

**9. What will bUnit not check?**

<details><summary>Answer</summary>

Styles, layout and real JavaScript.

</details>

**10. Why does an internet example with `RenderComponent` not compile?**

<details><summary>Answer</summary>

It was written for bUnit 1.

</details>

## Related materials

- [14 · Testing](../../modules/14-testing-bunit/expert.en.md)
- [Roadmap](../../overview.en.md)

## Sources

- [Semantic HTML comparison](https://bunit.dev/docs/verification/semantic-html-comparison.html)
- [Migrations](https://bunit.dev/docs/migrations/)
