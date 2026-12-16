---
title: "Exercises: e2E and UI tests"
lang: en
track: testing
kind: module
doc: exercises
slug: 12-e2e-and-ui-tests
part: 3
tags: [e2e-testing, playwright, ui-testing, selectors, page-object]
status: draft
updated: 2026-12-16
---

# Exercises: e2E and UI tests

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Retry

Add a test: after the error, entering an email gives a greeting.

<details><summary>Hint</summary>

Two clicks.

</details>

<details><summary>Solution</summary>

```python
def test_retry(page):
    page.goto(PAGE)
    button = page.get_by_role("button", name="Sign in")
    button.click()
    expect(page.get_by_role("status")).to_have_text("Email is required")
    page.get_by_label("Email").fill("a@example.com")
    button.click()
    expect(page.get_by_role("status")).to_contain_text("Welcome")
```

</details>

## 2. Page Object

Describe the sign-in page with a class.

<details><summary>Hint</summary>

A `sign_in(email)` method.

</details>

<details><summary>Solution</summary>

```python
class LoginPage:
    def __init__(self, page):
        self.page = page
        self.status = page.get_by_role("status")

    def sign_in(self, email):
        self.page.get_by_label("Email").fill(email)
        self.page.get_by_role("button", name="Sign in").click()
```

</details>

## 3. A locator

Replace `page.locator(".btn-7f3a")` with a stable one.

<details><summary>Hint</summary>

By role.

</details>

<details><summary>Solution</summary>

```python
page.get_by_role("button", name="Sign in")
```

</details>
