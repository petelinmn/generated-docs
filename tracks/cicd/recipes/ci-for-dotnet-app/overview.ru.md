---
title: "CI для .NET-приложения"
lang: ru
track: cicd
kind: recipe
doc: overview
slug: ci-for-dotnet-app
part: 2
levels: [1, 2, 3, 4]
tags: [cicd, github-actions, dotnet, testing, code-coverage, nuget]
versions: ".NET SDK 11.0.100, xunit.v3 4.0.3, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# CI для .NET-приложения

🌐 **Русский** · [English](overview.en.md)

> Конвейер для .NET-решения: воспроизводимый restore, сборка, тесты с отчётом и покрытием, публикация пакета.

## Коротко

Рецепт идёт от четырёх команд до конвейера, пригодного для команды: lock-файлы, проверка формата, предупреждения как ошибки, артефакты тестов и порог покрытия. Команды `dotnet` выполнены на небольшом решении с SDK 11.0.100, workflow проверены actionlint; сами workflow на GitHub не запускались.

## Ключевые идеи

- CI выполняет те же команды, что и разработчик.
- `restore` → `build --no-restore` → `test --no-build`: каждая работа делается один раз.
- Lock-файл не даёт зависимостям меняться молча.
- Результаты тестов сохраняются даже при провале.
- Публикация — отдельный workflow с отдельными правами.

## Минимальный пример

```bash
dotnet restore --locked-mode
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| Один сервис или библиотека | этот workflow |
| Много репозиториев | переиспользуемый workflow |
| Тесты с базой данных | service containers или Testcontainers |
| Развёртывание после сборки | образ в GHCR и выкатка |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | минимальный workflow: restore, build, test |
| [2. Продвинутая теория](advanced.ru.md) | lock-файлы, формат, предупреждения, отчёты, покрытие, кэш |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd ci-for-dotnet-app level 5` |
| 6. Тесты | пока не создан — `/learn cicd ci-for-dotnet-app level 6` |

## Связанные материалы

- [04 · Сборка и тесты](../../modules/04-build-and-test/overview.ru.md)
- [07 · Переиспользование](../../modules/07-reusable-workflows-and-actions/overview.ru.md)
- [09 · Проверки качества](../../modules/09-quality-gates/overview.ru.md)
- [Юнит-тестирование в C#](../../../csharp/modules/16-testing-unit/overview.ru.md)
- [actionlint](../../tools/actionlint/overview.ru.md)
