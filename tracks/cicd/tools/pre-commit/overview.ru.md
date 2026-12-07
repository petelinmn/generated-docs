---
title: "pre-commit"
lang: ru
track: cicd
kind: library
doc: overview
slug: pre-commit
part: 2
levels: [1, 2, 3, 4]
tags: [cicd, pre-commit, git-hooks, linting, quality-gates]
versions: "pre-commit 4.7.0, pre-commit-hooks 6.0.0"
status: draft
updated: 2026-12-07
---

# pre-commit

🌐 **Русский** · [English](overview.en.md)

> Менеджер git-хуков: проверки из одного файла конфигурации запускаются перед коммитом на изменённых файлах.

## Коротко

pre-commit ставит в `.git/hooks` один скрипт, а набор проверок берёт из `.pre-commit-config.yaml`. Каждый источник hooks закреплён за ревизией и получает изолированное окружение. Хуки локальны и обходятся флагом `--no-verify`, поэтому те же проверки повторяют в CI. Все запуски ниже выполнены pre-commit 4.7.0.

## Ключевые идеи

- Конфигурация лежит в репозитории, значит проверки общие.
- Обычный запуск смотрит только на файлы в индексе.
- Hook, изменивший файл, считается проваленным.
- `rev` закрепляет версию проверок.
- Локальный hook — подсказка, а не защита.

## Минимальный пример

```bash
pip install pre-commit
pre-commit install
pre-commit run --all-files
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Быстрые проверки перед коммитом | pre-commit |
| Обязательные проверки для всех | CI и защита ветки |
| Долгие тесты | CI, не hook |
| Проверка workflow | [actionlint](../actionlint/overview.ru.md) как hook или шаг |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | конфигурация, install, run |
| [2. Продвинутая теория](advanced.ru.md) | свои hooks, фильтры, стадии, CI |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd pre-commit level 5` |
| 6. Тесты | пока не создан — `/learn cicd pre-commit level 6` |

## Связанные материалы

- [02 · Git workflows](../../modules/02-git-workflows/overview.ru.md)
- [09 · Проверки качества](../../modules/09-quality-gates/overview.ru.md)
- [15 · Цепочка поставок](../../modules/15-supply-chain/overview.ru.md)
- [actionlint](../../tools/actionlint/overview.ru.md)
- [Основы shell в Linux](../../../linux/modules/03-shell-basics/overview.ru.md)
