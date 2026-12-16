---
title: "E2E и UI-тесты: продвинутая теория"
lang: ru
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

# E2E и UI-тесты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Чтение без ожидания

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

`inner_text()` читает то, что есть сейчас. Используйте `expect`, а не `assert` по мгновенному значению.

## Выбор локаторов

| Локатор | Устойчивость |
|---|---|
| `get_by_role`, `get_by_label` | высокая, заодно проверяет доступность |
| `get_by_text` | средняя: текст меняют |
| `get_by_test_id` | высокая, но требует атрибута в коде |
| CSS вроде `.btn-7f3a`, XPath по структуре | низкая |

## Page Object

Страницу описывают классом с действиями (`login(email)`), тесты вызывают их. Локаторы меняются в одном месте.

## Скорость и изоляция

- Отдельный контекст на тест — чистые cookie и storage.
- Вход через API и сохранённое `storage_state` вместо прохождения формы в каждом тесте.
- Внешние сервисы подменяют через `page.route`.
- Данные создают через API, а не кликами.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Playwright for Python: Writing tests](https://playwright.dev/python/docs/writing-tests)
- [Playwright: Locators](https://playwright.dev/python/docs/locators)
- [Playwright: Auto-waiting](https://playwright.dev/python/docs/actionability)
- [Playwright: Trace viewer](https://playwright.dev/python/docs/trace-viewer)
