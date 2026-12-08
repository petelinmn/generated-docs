---
title: "CI для Python-проекта: экспертная теория"
lang: ru
track: cicd
kind: recipe
doc: expert
slug: ci-for-python-app
part: 2
tags: [cicd, github-actions, python, uv, pytest, ruff]
versions: "uv 0.13.13, Python 3.15 and 3.14, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# CI для Python-проекта: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Другая версия Python локально

```console
$ uv run --python 3.14 python -c "import sys; print(sys.version_info[:2])"
(3, 14)
$ uv run --python 3.14 pytest -q
2 passed in 0.01s
```

uv скачивает недостающий интерпретатор сам. Окружение проекта при этом пересоздаётся под выбранную версию.

## Ни одного теста

```console
$ uv run pytest -q -k nothing
2 deselected in 0.01s
$ echo $?
5
```

pytest возвращает 5, и job падает. Это защищает от опечатки в фильтре или переименованной папки тестов. Не подавляйте код 5 без причины.

## Интеграционные тесты с PostgreSQL

`.github/workflows/integration.yml`:

```yaml
name: integration
on: pull_request
jobs:
  db:
    runs-on: ubuntu-latest
    services:
      postgres:
        image: postgres:17-alpine
        env:
          POSTGRES_PASSWORD: ci-only-password
        ports: ['5432:5432']
        options: >-
          --health-cmd pg_isready --health-interval 5s
          --health-timeout 3s --health-retries 10
    steps:
      - uses: actions/checkout@v7
      - uses: astral-sh/setup-uv@v10.4.2
      - run: uv run --locked pytest -m integration
        env:
          DATABASE_URL: postgresql://postgres:ci-only-password@localhost:5432/postgres
```

`--health-cmd` задерживает шаги, пока база не готова. Пароль здесь одноразовый и существует только внутри job; для настоящих серверов нужны секреты. Маркер `integration` объявите в `pyproject.toml`, иначе `--strict-markers` остановит запуск.

## Сборка и публикация

```console
$ uv build
Successfully built dist/pricing-0.1.0.tar.gz
Successfully built dist/pricing-0.1.0-py3-none-any.whl
```

`.github/workflows/publish.yml`:

```yaml
name: publish
on:
  release:
    types: [published]
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: astral-sh/setup-uv@v10.4.2
      - run: uv build
      - uses: actions/upload-artifact@v7
        with:
          name: dist
          path: dist/
  pypi:
    needs: build
    runs-on: ubuntu-latest
    environment: pypi
    permissions:
      id-token: write
    steps:
      - uses: actions/download-artifact@v8
        with:
          name: dist
          path: dist
      - uses: astral-sh/setup-uv@v10.4.2
      - run: uv publish
```

Job публикации получает только `id-token: write`, не берёт код репозитория и загружает именно то, что собрано в `build`. На PyPI должен быть настроен Trusted Publisher для этого репозитория, workflow и окружения.

## Альтернативы и компромиссы

| Решение | Плюс | Минус |
|---|---|---|
| uv | одна команда, быстрый lock | ещё один инструмент |
| pip + `setup-python` | стандартный набор | нет lock-файла из коробки |
| tox или nox | матрица одинакова локально и в CI | дополнительный слой |
| Матрица версий | ранняя находка несовместимости | кратно больше минут |
| mypy в отдельном job | быстрее видна причина | повторная установка окружения |

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Зачем коммитить `uv.lock`?</summary>

Для одинаковых версий везде.

→ [основы](basics.ru.md#сначала-локально)

</details>

<details><summary>2. Почему не `setup-uv@v10`?</summary>

Такого тега нет.

→ [основы](basics.ru.md#workflow)

</details>

<details><summary>3. Чем `--locked` отличается от `--frozen`?</summary>

`--locked` проверяет актуальность.

→ [продвинутая](advanced.ru.md#устаревший-lock-файл)

</details>

<details><summary>4. Что делает `--cov-fail-under`?</summary>

Роняет запуск при низком покрытии.

→ [продвинутая](advanced.ru.md#покрытие-и-отчёты)

</details>

<details><summary>5. Что значит код 5 у pytest?</summary>

Тесты не найдены.

→ [эксперт](expert.ru.md#ни-одного-теста)

</details>

<details><summary>6. Зачем `--health-cmd`?</summary>

Дождаться готовности службы.

→ [эксперт](expert.ru.md#интеграционные-тесты-с-postgresql)

</details>

<details><summary>7. Почему job публикации не делает checkout?</summary>

Он загружает готовые артефакты.

→ [эксперт](expert.ru.md#сборка-и-публикация)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [04 · Сборка и тесты](../../modules/04-build-and-test/overview.ru.md)
- [09 · Проверки качества](../../modules/09-quality-gates/overview.ru.md)
- [Упаковка и uv в Python](../../../python/modules/16-packaging/overview.ru.md)
- [pytest](../../../python/modules/12-testing-pytest/overview.ru.md)
- [pre-commit](../../tools/pre-commit/overview.ru.md)

## Источники

- [uv in GitHub Actions](https://docs.astral.sh/uv/guides/integration/github/)
- [uv locking and syncing](https://docs.astral.sh/uv/concepts/projects/sync/)
- [setup-uv](https://github.com/astral-sh/setup-uv/blob/v10.4.2/README.md)
- [pytest exit codes](https://docs.pytest.org/en/stable/reference/exit-codes.html)
- [PostgreSQL service containers](https://docs.github.com/en/actions/tutorials/use-containerized-services/create-postgresql-service-containers)
- [PyPI Trusted Publishers](https://docs.pypi.org/trusted-publishers/using-a-publisher/)
