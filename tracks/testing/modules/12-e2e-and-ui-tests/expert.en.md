---
title: "E2E and UI tests: expert theory"
lang: en
track: testing
kind: module
doc: expert
slug: 12-e2e-and-ui-tests
part: 3
tags: [e2e-testing, playwright, ui-testing, selectors, page-object]
versions: "Playwright 1.66, Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# E2E and UI tests: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Auto-waiting

Before an action Playwright checks that the element is visible, stable (not animating), receives events and is enabled; `click` waits for these conditions. Contexts are isolated at the browser level and are cheap to create, so tests can run in parallel.

## What to collect on a failure

The **trace viewer** keeps DOM snapshots, network and console step by step: `--tracing retain-on-failure` in `pytest-playwright`. It replaces attempts to reproduce the failure locally.

## How many E2E

Few: sign-in, purchase, the main scenario. The rest is checked lower in the pyramid. For services without a UI, E2E means scenarios through the public API.

## Reference

| Action | Playwright (Python) |
|---|---|
| navigate | `page.goto` |
| type | `locator.fill` |
| click | `locator.click` |
| check | `expect(locator).to_have_text / to_be_visible` |
| network | `page.route`, `page.wait_for_response` |
| authorization | `context.storage_state` |
| debugging | `PWDEBUG=1`, `page.pause()`, codegen |
| .NET | the `Microsoft.Playwright` package |

## Gotchas

### Gotcha 1. `sleep` between steps

Slow and still unstable; `expect` and waiting for events are needed.

### Gotcha 2. A locator finds two elements

The action fails because of strict mode; make the locator more precise.

### Gotcha 3. Tests depend on each other

"Register first, then sign in" breaks on a parallel run.

## Code review checklist

- [ ] Only key scenarios
- [ ] Locators by role, label or test id
- [ ] Waiting through `expect`, no `sleep`
- [ ] A clean context and own data
- [ ] A trace or screenshot on failure
- [ ] External dependencies are controllable

## Interview questions

**1. What is an E2E test?**

<details><summary>Answer</summary>

A check of a scenario through the whole system.

</details>

**2. Why are there few of them?**

<details><summary>Answer</summary>

Slow, costly to maintain and unstable.

</details>

**3. What does auto-waiting do?**

<details><summary>Answer</summary>

Waits until the element is ready for the action.

</details>

**4. Which locators are preferred?**

<details><summary>Answer</summary>

Role, label, test id.

</details>

**5. Trick: does `is_visible()` wait?**

<details><summary>Answer</summary>

No, it returns the current state.

</details>

**6. What is a Page Object?**

<details><summary>Answer</summary>

A class with the actions and locators of a page.

</details>

**7. How to speed up sign-in?**

<details><summary>Answer</summary>

Save `storage_state` after an API login.

</details>

**8. How to analyse failures in CI?**

<details><summary>Answer</summary>

Trace viewer, screenshots, video.

</details>

**9. How does E2E differ from an integration test?**

<details><summary>Answer</summary>

It goes through the UI and the whole deployed system.

</details>

**10. Is headless needed?**

<details><summary>Answer</summary>

In CI yes; locally a window makes debugging easier.

</details>

## Cheat sheet

```text
locators: get_by_role > get_by_label > get_by_test_id > css
expect(...) retries; assert on a value does not
new context per test, login via API + storage_state
--tracing retain-on-failure
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Playwright for Python: Writing tests](https://playwright.dev/python/docs/writing-tests)
- [Playwright: Locators](https://playwright.dev/python/docs/locators)
- [Playwright: Auto-waiting](https://playwright.dev/python/docs/actionability)
- [Playwright: Trace viewer](https://playwright.dev/python/docs/trace-viewer)
