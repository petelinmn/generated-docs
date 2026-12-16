---
title: "E2E и UI-тесты"
lang: ru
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

# E2E и UI-тесты

🌐 **Русский** · [English](overview.en.md)

## Коротко

E2E-тест проходит сценарий пользователя в настоящем браузере. Он ловит то, что не видят другие тесты, но медленный и капризный. **Playwright** сам ждёт элементы, а устойчивые **локаторы** по роли и подписи переживают смену вёрстки.

## Ключевые идеи

- Мало, но важные
- Локаторы как у пользователя
- Ожидание, а не `sleep`
- Изоляция контекстом
- Trace при падении

## Минимальный пример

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

## Когда это нужно

- **Нужно:** критичные пользовательские сценарии.
- **Не нужно:** проверка правил и границ — это юнит-тесты.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | страница и первый тест |
| [2. Продвинутая](advanced.ru.md) | ожидания, локаторы, Page Object |
| [3. Экспертная](expert.ru.md) | авто-ожидание, trace, объём |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: нагрузочное тестирование](../13-load-testing/overview.ru.md)
- [Нестабильные тесты](../10-flaky-and-deterministic-tests/overview.ru.md)
- [React](../../../react/overview.ru.md)
- [Blazor](../../../blazor/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
