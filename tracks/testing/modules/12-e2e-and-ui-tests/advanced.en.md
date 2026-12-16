---
title: "E2E and UI tests: advanced theory"
lang: en
track: testing
kind: module
doc: advanced
slug: 12-e2e-and-ui-tests
part: 3
tags: [e2e-testing, playwright, ui-testing, selectors, page-object]
versions: "Playwright 1.66, Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# E2E and UI tests: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Reading without waiting

```python
from pathlib import Path

from playwright.sync_api import sync_playwright


def test_reads_too_early():
    with sync_playwright() as p:
        browser = p.chromium.launch(channel="msedge")
        page = browser.new_page()
        page.goto(Path("app.html").resolve().as_uri())
        page.get_by_role("button", name="Sign in").click()
        assert page.get_by_role("status").inner_text() == "Email is required"  # no waiting
```

```text
F                                                                        [100%]
================================== FAILURES ===================================
____________________________ test_reads_too_early _____________________________
test_nowait.py:12: in test_reads_too_early
    assert page.get_by_role("status").inner_text() == "Email is required"  # no waiting
    ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
E   AssertionError: assert '' == 'Email is required'
E
E     - Email is required
=========================== short test summary info ===========================
FAILED test_nowait.py::test_reads_too_early - AssertionError: assert '' == 'E...
1 failed in 2.07s
```

`inner_text()` reads what is there now. Use `expect`, not `assert` on an instant value.

## Choosing locators

| Locator | Stability |
|---|---|
| `get_by_role`, `get_by_label` | high, and it checks accessibility too |
| `get_by_text` | medium: texts change |
| `get_by_test_id` | high, but needs an attribute in the code |
| CSS like `.btn-7f3a`, XPath by structure | low |

## Page Object

A page is described by a class with actions (`login(email)`), tests call them. Locators change in one place.

## Speed and isolation

- A separate context per test: clean cookies and storage.
- Log in through the API and reuse `storage_state` instead of filling the form in every test.
- External services are replaced with `page.route`.
- Data is created through the API, not by clicks.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Playwright for Python: Writing tests](https://playwright.dev/python/docs/writing-tests)
- [Playwright: Locators](https://playwright.dev/python/docs/locators)
- [Playwright: Auto-waiting](https://playwright.dev/python/docs/actionability)
- [Playwright: Trace viewer](https://playwright.dev/python/docs/trace-viewer)
