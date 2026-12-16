---
title: "E2E and UI tests: basics"
lang: en
track: testing
kind: module
doc: basics
slug: 12-e2e-and-ui-tests
part: 3
tags: [e2e-testing, playwright, ui-testing, selectors, page-object]
versions: "Playwright 1.66, Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# E2E and UI tests: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Integration tests](../06-integration-tests/overview.en.md) · **Time:** ~3 h

The module is about writing few but reliable browser scenarios. The output is copied from a run: Playwright 1.66 on Python 3.15 with the installed Microsoft Edge (`channel="msedge"`, no browser download).

## The page under test

`app.html` answers with a delay, like a real server:

```text
<!doctype html>
<title>Sign in</title>
<form>
  <label>Email <input id="email" type="email"></label>
  <button type="button" class="btn btn-7f3a">Sign in</button>
  <p role="status"></p>
</form>
<script>
  document.querySelector("button").onclick = () => setTimeout(() => {
    const email = document.querySelector("#email").value;
    document.querySelector("[role=status]").textContent =
      email ? "Welcome, " + email : "Email is required";
  }, 300);  // a slow backend
</script>
```

## A Playwright test

```python
from pathlib import Path

import pytest
from playwright.sync_api import expect, sync_playwright

PAGE = Path("app.html").resolve().as_uri()


@pytest.fixture(scope="module")
def browser():
    with sync_playwright() as p:
        browser = p.chromium.launch(channel="msedge")  # headless by default
        yield browser
        browser.close()


@pytest.fixture
def page(browser):
    context = browser.new_context()  # fresh cookies and storage for every test
    yield context.new_page()
    context.close()


def test_sign_in(page):
    page.goto(PAGE)
    page.get_by_label("Email").fill("a@example.com")
    page.get_by_role("button", name="Sign in").click()
    expect(page.get_by_role("status")).to_have_text("Welcome, a@example.com")


def test_email_is_required(page):
    page.goto(PAGE)
    page.get_by_role("button", name="Sign in").click()
    expect(page.get_by_role("status")).to_have_text("Email is required")
```

```text
..                                                                       [100%]
2 passed in 2.73s
```

Locators find elements the way the user sees them: the `Email` label, the "Sign in" button, the `status` region. The `expect` check retries until the text appears or the timeout passes (5 seconds by default).

Installation: `pip install pytest-playwright`, then `playwright install chromium`. The `pytest-playwright` package gives ready `page` and `browser` fixtures.

## What to remember

- Few but important
- Locators as the user sees
- Wait, do not `sleep`
- Isolation by context
- A trace on failure

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Playwright for Python: Writing tests](https://playwright.dev/python/docs/writing-tests)
- [Playwright: Locators](https://playwright.dev/python/docs/locators)
- [Playwright: Auto-waiting](https://playwright.dev/python/docs/actionability)
- [Playwright: Trace viewer](https://playwright.dev/python/docs/trace-viewer)
