---
title: "Упражнения: e2E и UI-тесты"
lang: ru
track: testing
kind: module
doc: exercises
slug: 12-e2e-and-ui-tests
part: 3
tags: [e2e-testing, playwright, ui-testing, selectors, page-object]
status: draft
updated: 2026-12-16
---

# Упражнения: e2E и UI-тесты

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Очистка

Добавьте тест: после ошибки ввод email даёт приветствие.

<details><summary>Подсказка</summary>

Два клика.

</details>

<details><summary>Решение</summary>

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

Опишите страницу входа классом.

<details><summary>Подсказка</summary>

Метод `sign_in(email)`.

</details>

<details><summary>Решение</summary>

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

## 3. Локатор

Замените `page.locator(".btn-7f3a")` на устойчивый.

<details><summary>Подсказка</summary>

По роли.

</details>

<details><summary>Решение</summary>

```python
page.get_by_role("button", name="Sign in")
```

</details>
