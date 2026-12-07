---
title: "CI для Python-проекта"
lang: ru
track: cicd
kind: recipe
doc: overview
slug: ci-for-python-app
part: 2
levels: [1, 2, 3, 4]
tags: [cicd, github-actions, python, uv, pytest, ruff]
versions: "uv 0.13.13, Python 3.15 and 3.14, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# CI для Python-проекта

🌐 **Русский** · [English](overview.en.md)

> Конвейер для Python-проекта на uv: воспроизводимое окружение, линтер, типы, тесты с покрытием на нескольких версиях Python.

## Коротко

Всё окружение описано в `pyproject.toml` и `uv.lock`, поэтому CI и разработчик выполняют одни и те же команды. Команды ниже выполнены на небольшом проекте с uv 0.13.13, workflow проверены actionlint; на GitHub они не запускались.

## Ключевые идеи

- `uv sync --locked` падает, если lock-файл устарел.
- Инструменты разработки — группа `dev`, а не зависимости пакета.
- Линтер и типы — быстрый отдельный job.
- Матрица проверяет все поддерживаемые версии Python.
- Публикация без долгоживущего токена — через OIDC.

## Минимальный пример

```bash
uv sync --locked
uv run ruff check
uv run pytest
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| Проект на uv | этот workflow |
| Проект на pip и requirements | `actions/setup-python` с `cache: pip` |
| Нужна база данных | service container |
| Нужен образ приложения | образ в GHCR |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | минимальный workflow с uv и pytest |
| [2. Продвинутая теория](advanced.ru.md) | lock-файл, ruff, типы, покрытие, отчёты, матрица версий |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd ci-for-python-app level 5` |
| 6. Тесты | пока не создан — `/learn cicd ci-for-python-app level 6` |

## Связанные материалы

- [04 · Сборка и тесты](../../modules/04-build-and-test/overview.ru.md)
- [09 · Проверки качества](../../modules/09-quality-gates/overview.ru.md)
- [Упаковка и uv в Python](../../../python/modules/16-packaging/overview.ru.md)
- [pytest](../../../python/modules/12-testing-pytest/overview.ru.md)
- [pre-commit](../../tools/pre-commit/overview.ru.md)
