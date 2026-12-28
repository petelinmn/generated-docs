---
title: "Quality gates"
lang: ru
track: cicd
kind: module
doc: overview
slug: 09-quality-gates
part: 2
levels: [1, 2, 3, 4]
tags: [ci,quality-gates,linting,code-coverage,sast,codeql,dependabot,dependency-scanning]
versions: "GitHub Actions, ruff 0.17.6, pytest-cov 7.1, codeql-action@v4, dependency-review-action@v5, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Quality gates

🌐 **Русский** · [English](overview.en.md)

> Автоматические проверки, которые не пускают в основную ветку код с ошибками стиля, недостаточным покрытием, уязвимостями и устаревшими зависимостями.

## Коротко

**Quality gate** — проверка в CI, без прохождения которой PR не сливается. Обычный набор: линтер и форматтер, тесты с порогом покрытия, статический анализ безопасности (SAST, например CodeQL), проверка зависимостей (dependency review, аудит уязвимостей) и автоматические обновления зависимостей (Dependabot, Renovate). Блокирующими их делают обязательные проверки в защите ветки.

## Ключевые идеи

- Гейт блокирует, только если его проверка обязательна в защите ветки.
- Линтер, форматтер, тесты — быстрые и на каждом PR; тяжёлые анализы — ещё и по расписанию.
- Порог покрытия защищает от снижения, а не доказывает качество.
- Вывод в формате аннотаций (`--output-format=github`) показывает ошибки прямо в diff PR.
- CodeQL ищет уязвимые потоки данных; dependency review — уязвимые и запрещённые по лицензии зависимости в PR.
- Dependabot и Renovate сами открывают PR с обновлениями — включая actions.

## Минимальный пример

```yaml
name: Quality gates
on:
  push:
    branches: [main]
  pull_request:
permissions:
  contents: read
jobs:
  lint:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: pip install ruff==0.17.6
      - run: ruff check --output-format=github .
      - run: ruff format --check .
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: pip install -r requirements-dev.txt
      - run: pytest -q --cov=price --cov-report=term-missing --cov-fail-under=90
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Проверка | Когда |
|---|---|
| Линтер, форматтер | всегда: дёшево и убирает споры о стиле |
| Порог покрытия | когда тесты уже есть; порог — чуть ниже текущего уровня |
| CodeQL | код на поддерживаемом языке, особенно с вводом пользователя |
| Dependency review | публичный репозиторий или лицензия Advanced Security |
| Dependabot / Renovate | любой проект с зависимостями |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | линтер, форматтер, порог покрытия, обязательные проверки |
| [2. Продвинутая теория](advanced.ru.md) | SAST с CodeQL, проверка зависимостей в PR, Dependabot и Renovate |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd 09-quality-gates level 5` |
| 6. Тесты | пока не создан — `/learn cicd 09-quality-gates level 6` |

## Связанные материалы

- Раньше: [04 · Сборка и тесты в CI](../04-build-and-test/overview.ru.md), [08 · Контейнеры в CI](../08-containers-in-ci/overview.ru.md)
- Обязательные проверки: [02 · Git для CI/CD](../02-git-workflows/overview.ru.md)
- Безопасность образов: [Docker: оптимизация и безопасность образа](../../../docker/modules/08-image-optimization-and-security/overview.ru.md)
- Дальше: [10 · Релизы и версии](../10-releases-and-versioning/overview.ru.md)
- [actionlint](../../tools/actionlint/overview.ru.md)
- [pre-commit](../../tools/pre-commit/overview.ru.md)
- [CI для .NET-приложения](../../recipes/ci-for-dotnet-app/overview.ru.md)
- [CI для Python-проекта](../../recipes/ci-for-python-app/overview.ru.md)
- Безопасность приложений: [Безопасная разработка](../../../application-security/modules/14-secure-sdlc/overview.ru.md)
