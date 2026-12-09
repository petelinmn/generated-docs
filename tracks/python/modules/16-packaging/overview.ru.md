---
title: "Упаковка и публикация"
lang: ru
track: python
kind: module
doc: overview
slug: 16-packaging
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [packaging,pyproject,wheel,uv,dependencies,pypi,semver]
versions: "Python 3.12+, uv 0.13 (examples: Python 3.15)"
status: draft
updated: 2026-12-09
---

# Упаковка и публикация

🌐 **Русский** · [English](overview.en.md)

> Как превратить код на Python в устанавливаемый пакет: `pyproject.toml`, сборка wheel и sdist, зависимости, версии и публикация — на примере uv.

## Коротко

**Пакет** (distribution) — это архив, который ставят через `pip install` или `uv add`. Его описывает `pyproject.toml`: имя, версия, зависимости, точки входа и бэкенд сборки. Сборка даёт **wheel** (готовый к установке архив) и **sdist** (исходники). Lock-файл фиксирует точные версии для воспроизводимой среды, а публикация отправляет архивы в PyPI.

## Ключевые идеи

- Метаданные проекта — в таблице `[project]` (PEP 621), бэкенд — в `[build-system]`.
- `uv build` → `dist/*.whl` и `dist/*.tar.gz`.
- `[project.scripts]` создаёт консольные команды.
- Диапазоны зависимостей — в `dependencies`, точные версии — в `uv.lock`.
- Extras — для пользователей, группы зависимостей — для разработки.
- Версия на PyPI неизменяема.

## Минимальный пример

```toml
[project]
name = "greet"
version = "0.1.0"
description = "Add your description here"
readme = "README.md"
requires-python = ">=3.15"
dependencies = []

[project.scripts]
greet = "greet:main"

[build-system]
requires = ["uv_build>=0.13.12,<0.14.0"]
build-backend = "uv_build"
```

```console
$ uv build
Building source distribution...
Building wheel from source distribution...
Successfully built dist\greet-0.1.0.tar.gz
Successfully built dist\greet-0.1.0-py3-none-any.whl
```

## Когда применять и когда нет

| Ситуация | Что нужно |
|---|---|
| Библиотека для других проектов | пакет с `pyproject.toml`, публикация в PyPI или внутренний индекс |
| Приложение или сервис | `pyproject.toml` + `uv.lock`; публиковать не обязательно — часто это образ Docker |
| Одноразовый скрипт с зависимостями | метаданные в скрипте (PEP 723) |
| Код внутри одного репозитория | достаточно модулей и пакетов ([04](../04-modules-and-packages/overview.ru.md)) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `pyproject.toml`, wheel и sdist, сборка через uv, установка и точки входа, версия пакета |
| [2. Продвинутая теория](advanced.ru.md) | спецификаторы версий, extras и группы зависимостей, lock-файл, данные пакета, версионирование, публикация |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- Раньше: [04 · Модули и пакеты](../04-modules-and-packages/overview.ru.md), [01 · Окружение](../01-environment/overview.ru.md)
- Дальше: [17 · Модель данных и внутренности](../17-data-model-internals/overview.ru.md)
- Аналоги: [C#: NuGet и сборки](../../../csharp/modules/01-dotnet-platform/overview.ru.md), [JavaScript: модули](../../../javascript/modules/09-modules/overview.ru.md)
- [Пакеты и модули Go](../../../golang/modules/06-packages-and-modules/overview.ru.md)
