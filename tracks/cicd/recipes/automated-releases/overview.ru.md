---
title: "Автоматические релизы"
lang: ru
track: cicd
kind: recipe
doc: overview
slug: automated-releases
part: 2
levels: [1, 2, 3, 4]
tags: [cicd, releases, semantic-versioning, conventional-commits, changelog, github-actions]
versions: "semantic-release 25.0.9, Node.js 24, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Автоматические релизы

🌐 **Русский** · [English](overview.en.md)

> Конвейер сам вычисляет следующую версию из сообщений коммитов, ставит тег и публикует заметки о релизе.

## Коротко

Договорённость о сообщениях (Conventional Commits) превращает историю git в данные: по ним выбирается patch, minor или major и собирается список изменений. Рецепт построен на semantic-release; расчёт версий выполнен настоящим `--dry-run` версии 25.0.9 на локальном репозитории. Публикация на GitHub и release-please не запускались.

## Ключевые идеи

- Версию определяют коммиты, а не человек в момент релиза.
- Источник правды о выпущенной версии — тег git.
- Нужна полная история: `fetch-depth: 0`.
- Пресет по умолчанию не понимает `!`.
- Тег от `GITHUB_TOKEN` не запускает другие workflow.

## Минимальный пример

```bash
git commit -m "feat(export): add CSV export"
npx semantic-release --dry-run --no-ci
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| Релиз на каждое слияние в `main` | semantic-release |
| Релиз по решению человека, с обзором changelog | release-please |
| Монорепозиторий с разными версиями пакетов | release-please (manifest) или инструменты монорепо |
| Редкие релизы | ручной тег и `gh release create --generate-notes` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | Conventional Commits и минимальный workflow |
| [2. Продвинутая теория](advanced.ru.md) | правила версий, ветки предрелизов, права и запуск публикации |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd automated-releases level 5` |
| 6. Тесты | пока не создан — `/learn cicd automated-releases level 6` |

## Связанные материалы

- [10 · Релизы и версии](../../modules/10-releases-and-versioning/overview.ru.md)
- [02 · Git workflows](../../modules/02-git-workflows/overview.ru.md)
- [pre-commit](../../tools/pre-commit/overview.ru.md)
- [GitHub CLI](../../tools/gh/overview.ru.md)
- [Образ в GHCR](../../recipes/docker-image-to-ghcr/overview.ru.md)
