---
title: "actionlint"
lang: ru
track: cicd
kind: library
doc: overview
slug: actionlint
part: 2
levels: [1, 2, 3, 4]
tags: [cicd, actionlint, github-actions, static-analysis, linting]
versions: "actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# actionlint

🌐 **Русский** · [English](overview.en.md)

> Статический анализатор workflow GitHub Actions: находит ошибки до того, как вы запушите коммит.

## Коротко

actionlint проверяет синтаксис и схему workflow, типы выражений `${{ }}`, связи `needs` и входы действий, а также типичные уязвимости. Это один бинарник без обращения к GitHub, поэтому его удобно запускать локально и в CI. Все сообщения получены версией 1.7.12; интеграции с shellcheck и pyflakes не запускались.

## Ключевые идеи

- Ошибка находится за секунду, а не после пуша.
- Выражения типизированы: опечатка в свойстве видна.
- Недоверенный ввод в `run` помечается как опасный.
- Свои метки runner объявляются в конфигурации.
- Чистый отчёт не значит, что workflow делает нужное.

## Минимальный пример

```bash
go install github.com/rhysd/actionlint/cmd/actionlint@latest
actionlint
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Проверить синтаксис и выражения | actionlint |
| Аудит безопасности настроек | специализированные анализаторы (например, zizmor), CodeQL |
| Увидеть, что действительно выполнится | [act](../act/overview.ru.md) или тестовый репозиторий |
| GitLab CI | встроенный CI Lint GitLab |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | установка, запуск и чтение сообщений |
| [2. Продвинутая теория](advanced.ru.md) | выражения, типы, matrix, needs, инъекции, конфигурация и CI |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd actionlint level 5` |
| 6. Тесты | пока не создан — `/learn cicd actionlint level 6` |

## Связанные материалы

- [05 · Синтаксис workflow](../../modules/05-workflow-syntax/overview.ru.md)
- [09 · Проверки качества](../../modules/09-quality-gates/overview.ru.md)
- [14 · Безопасность конвейера](../../modules/14-pipeline-security/overview.ru.md)
- [act](../../tools/act/overview.ru.md)
- [pre-commit](../../tools/pre-commit/overview.ru.md)
