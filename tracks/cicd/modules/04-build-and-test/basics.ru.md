---
title: "Сборка и тесты в CI: базовая теория"
lang: ru
track: cicd
kind: module
doc: basics
slug: 04-build-and-test
part: 1
tags: [ci,github-actions,matrix,caching,artifacts,test-reports,pytest]
versions: "GitHub Actions (setup-python@v7, cache@v6, upload-artifact@v7, download-artifact@v8), Python 3.12–3.14, pytest 9.2, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Сборка и тесты в CI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [03 · Основы GitHub Actions](../03-github-actions-basics/basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Проект для примеров

Небольшой Python-проект с функцией расчёта суммы заказа и тестами на pytest:

```text
shop/
├── .github/workflows/build.yml
├── price.py
├── pytest.ini              # [pytest] pythonpath = .
├── requirements-dev.txt    # pytest, pytest-cov
└── tests/test_price.py
```

```python
# price.py
def total(items, discount=0.0):
    """Sum price * qty for (price, qty) pairs and apply a discount."""
    subtotal = sum(price * qty for price, qty in items)
    return round(subtotal * (1 - discount), 2)
```

```python
# tests/test_price.py
import pytest
from price import total


@pytest.mark.parametrize("items, discount, expected", [
    ([(10.0, 2)], 0.0, 20.0),
    ([(10.0, 2), (5.5, 1)], 0.1, 22.95),
    ([], 0.0, 0.0),
])
def test_total(items, discount, expected):
    assert total(items, discount) == expected
```

## Типовой CI-job

```yaml
name: Build and test
on:
  push:
    branches: [main]
  pull_request:
defaults:
  run:
    shell: bash
jobs:
  test:
    runs-on: ubuntu-latest
    timeout-minutes: 15
    strategy:
      fail-fast: false
      matrix:
        python: ["3.12", "3.13"]
        include:
          - python: "3.13"
            coverage: true
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: ${{ matrix.python }}
          cache: pip
          cache-dependency-path: requirements-dev.txt
      - run: pip install -r requirements-dev.txt
      - run: pytest -q --junitxml=report-${{ matrix.python }}.xml
      - if: matrix.coverage
        run: pytest -q --cov=price --cov-report=term
      - if: always()
        uses: actions/upload-artifact@v7
        with:
          name: report-${{ matrix.python }}
          path: report-${{ matrix.python }}.xml
          retention-days: 7
```

| Шаг | Зачем |
|---|---|
| `actions/checkout@v7` | код репозитория в рабочей папке |
| `actions/setup-python@v7` | нужная версия Python; `cache: pip` кэширует загруженные пакеты по хешу `cache-dependency-path` |
| `pip install -r requirements-dev.txt` | зависимости — из файла в репозитории, а не «что стоит на машине» |
| `pytest -q --junitxml=…` | тесты и отчёт в формате JUnit XML |
| `if: matrix.coverage` | покрытие считаем только в одной комбинации матрицы |
| `if: always()` + `upload-artifact` | отчёт сохраняется и при упавших тестах |

Ещё две настройки уровня job:

- `timeout-minutes: 15` — зависший тест не будет держать раннер 6 часов (лимит по умолчанию — 360 минут).
- `defaults.run.shell: bash` — включает `pipefail` (см. [03 · Основы GitHub Actions](../03-github-actions-basics/expert.ru.md#подвохи)).

```console
$ act push -W .github/workflows/build.yml --artifact-server-path ../artifacts
[Build and test/test-2]   | Successfully set up CPython (3.13.18)
[Build and test/test-2]   | Cache restored from key: setup-python-linux-x64-26.04-ubuntu-python-3.13.18-pip-5529…
[Build and test/test-2]   | 3 passed in 0.02s
[Build and test/test-2]   ✅  Success - Main pytest -q --junitxml=report-3.13.xml
[Build and test/test-2]   | Name       Stmts   Miss  Cover
[Build and test/test-2]   | ------------------------------
[Build and test/test-2]   | price.py       3      0   100%
[Build and test/test-2]   | ------------------------------
[Build and test/test-2]   | TOTAL          3      0   100%
[Build and test/test-2]   | Artifact report-3.13 has been successfully uploaded! Final size is 377 bytes. …
[Build and test/test-1]   | Successfully set up CPython (3.12.16)
[Build and test/test-1]   | 3 passed in 0.02s
[Build and test/test-1] 🏁  Job succeeded
[Build and test/test-2] 🏁  Job succeeded
```

В логе: версия 3.12 скачана, 3.13 взята из кэша инструментов, pip-кэш восстановлен, тесты прошли, покрытие посчитано только для 3.13. Для запуска в act `upload-artifact@v7` заменён на `@v4` с флагом `--artifact-server-path`: новые версии в act 0.2.99 не работают (см. [01 · Что такое CI/CD](../01-what-is-cicd/expert.ru.md#подвохи)).

## Матрица версий

```yaml
strategy:
  matrix:
    python: ["3.12", "3.13"]
```

- Каждое значение создаёт отдельный job: `test (3.12)` и `test (3.13)` в интерфейсе.
- Значение доступно как `${{ matrix.python }}` в `with`, `run`, `if`, имени артефакта.
- Несколько ключей дают декартово произведение: 2 версии × 2 ОС = 4 jobs.
- Версии — строками: `3.10` без кавычек YAML превратит в `3.1` (см. [03 · Основы GitHub Actions](../03-github-actions-basics/expert.ru.md#310-превращается-в-31)).

## Кэш зависимостей

Самый простой способ — встроенный в `setup-*` кэш:

| Action | Параметр | Что кэшируется |
|---|---|---|
| `actions/setup-python@v7` | `cache: pip` (или `pipenv`, `poetry`) | кэш загрузок pip |
| `actions/setup-node@v7` | `cache: npm` (или `yarn`, `pnpm`) | кэш пакетного менеджера |
| `actions/setup-dotnet@v6` | `cache: true` | пакеты NuGet |

Первый запуск сообщает `pip cache is not found` и сохраняет кэш в конце job, следующие — `Cache restored from key: …`. Ключ включает ОС, версию Python и хеш файла зависимостей: изменили `requirements-dev.txt` — получили новый кэш.

## Артефакты

Артефакт — файлы, сохранённые запуском: отчёты тестов, собранный пакет, логи. Их скачивают со страницы запуска или передают в следующий job.

| Параметр `upload-artifact@v7` | Смысл |
|---|---|
| `name` | имя артефакта; уникально в рамках запуска |
| `path` | файлы, папка или glob-шаблоны |
| `retention-days` | сколько дней хранить (1–90, по умолчанию 90) |
| `if-no-files-found` | `warn` (по умолчанию), `error` или `ignore` |

Кэш и артефакт легко перепутать:

| | Кэш | Артефакт |
|---|---|---|
| Для чего | ускорить будущие запуски | сохранить результат этого запуска |
| Что внутри | зависимости, промежуточные файлы | сборки, отчёты, логи |
| Гарантия | нет: может быть вытеснен | хранится заданный срок |
| Кто читает | следующие запуски | люди и другие jobs |

## Воспроизводимая установка зависимостей

- Python: `pip install -r requirements.txt` с закреплёнными версиями или lock-файл (`uv.lock`, `poetry.lock`).
- Node.js: `npm ci` — строго по `package-lock.json`, падает при расхождении с `package.json`.
- .NET: `dotnet restore` с `packages.lock.json` и `--locked-mode`.

Без закреплённых версий сегодняшний зелёный запуск завтра может стать красным без единого изменения в коде.

## Типичные ошибки новичков

- ❌ Матрица на версиях без кавычек `[3.10, 3.11]` → ✅ `["3.10", "3.11"]`.
- ❌ Загрузка отчёта без `if: always()` → ✅ отчёт пропадает именно при падении.
- ❌ Одно имя артефакта во всех jobs матрицы → ✅ `report-${{ matrix.python }}`.
- ❌ Кэшировать `node_modules`/`.venv` целиком под ключом без хеша lock-файла → ✅ кэш пакетного менеджера с хешем в ключе.
- ❌ Нет `timeout-minutes` → ✅ зависание стоит до 6 часов минут раннера.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [03 · Основы GitHub Actions](../03-github-actions-basics/overview.ru.md)

## Источники

- [GitHub Docs: Building and testing Python](https://docs.github.com/en/actions/tutorials/build-and-test-code/python)
- [GitHub Docs: Running variations of jobs in a workflow](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/run-job-variations)
- [GitHub Docs: Workflow artifacts](https://docs.github.com/en/actions/concepts/workflows-and-actions/workflow-artifacts)
- [actions/setup-python: caching packages](https://github.com/actions/setup-python#caching-packages-dependencies)
- [actions/upload-artifact](https://github.com/actions/upload-artifact)
