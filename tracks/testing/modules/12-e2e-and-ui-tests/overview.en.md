---
title: "E2E and UI tests"
lang: en
track: testing
kind: module
doc: overview
slug: 12-e2e-and-ui-tests
part: 3
levels: [1, 2, 3, 4]
tags: [e2e-testing, playwright, ui-testing, selectors, page-object]
versions: "Playwright 1.66, Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# E2E and UI tests

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An E2E test walks a user scenario in a real browser. It catches what other tests miss but is slow and fragile. **Playwright** waits for elements itself, and stable **locators** by role and label survive markup changes.

## Key ideas

- Few but important
- Locators as the user sees
- Wait, do not `sleep`
- Isolation by context
- A trace on failure

## Minimal example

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

## When you need this

- **Needed:** critical user scenarios.
- **Not needed:** checking rules and boundaries, that is unit tests.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a page and the first test |
| [2. Advanced](advanced.en.md) | waiting, locators, Page Object |
| [3. Expert](expert.en.md) | auto-waiting, trace, volume |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: load testing](../13-load-testing/overview.en.md)
- [Flaky tests](../10-flaky-and-deterministic-tests/overview.en.md)
- [React](../../../react/overview.en.md)
- [Blazor](../../../blazor/overview.en.md)
- [Track glossary](../../glossary.en.md)
