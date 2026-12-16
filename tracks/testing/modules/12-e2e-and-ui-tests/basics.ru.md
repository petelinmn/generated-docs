---
title: "E2E и UI-тесты: базовая теория"
lang: ru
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

# E2E и UI-тесты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Интеграционные тесты](../06-integration-tests/overview.ru.md) · **Время:** ~3 ч

Модуль о том, как писать немногочисленные, но надёжные сценарии в браузере. Вывод скопирован из запуска: Playwright 1.66 на Python 3.15 с установленным Microsoft Edge (`channel="msedge"`, без загрузки браузеров).

## Страница под тестом

`app.html` отвечает с задержкой, как настоящий сервер:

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

## Тест на Playwright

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

Локаторы ищут элементы так, как их видит пользователь: подпись `Email`, кнопка «Sign in», область `status`. Проверка `expect` повторяется, пока текст не появится или не выйдет таймаут (5 секунд по умолчанию).

Установка: `pip install pytest-playwright`, затем `playwright install chromium`. Пакет `pytest-playwright` даёт готовые фикстуры `page` и `browser`.

## Что запомнить

- Мало, но важные
- Локаторы как у пользователя
- Ожидание, а не `sleep`
- Изоляция контекстом
- Trace при падении

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Playwright for Python: Writing tests](https://playwright.dev/python/docs/writing-tests)
- [Playwright: Locators](https://playwright.dev/python/docs/locators)
- [Playwright: Auto-waiting](https://playwright.dev/python/docs/actionability)
- [Playwright: Trace viewer](https://playwright.dev/python/docs/trace-viewer)
