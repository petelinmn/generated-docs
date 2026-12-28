---
title: "Git для CI/CD"
lang: ru
track: cicd
kind: module
doc: overview
slug: 02-git-workflows
part: 1
levels: [1, 2, 3, 4]
tags: [git,branching-strategy,pull-request,trunk-based-development,git-tags,semver,conventional-commits,branch-protection]
versions: "Git 2.53, GitHub (rulesets, branch protection)"
status: draft
updated: 2026-12-28
---

# Git для CI/CD

🌐 **Русский** · [English](overview.en.md)

> Как организовать ветки, pull request, слияния и теги так, чтобы CI проверял каждое изменение, а основная ветка всегда оставалась рабочей.

## Коротко

CI/CD живёт на событиях Git: push, pull request, тег. Изменение делается в короткой ветке, открывается **pull request** (PR), CI его проверяет, ревьюер одобряет, и изменение сливается в основную ветку. **Защита веток** не даёт слить PR с красными проверками. **Теги** отмечают выпуски и запускают конвейер релиза.

## Ключевые идеи

- **Короткие ветки** — часы или дни, а не недели: меньше конфликтов, быстрее обратная связь.
- **Три способа слияния:** merge commit, squash, rebase — разная история, одинаковый код.
- **Обязательные проверки** и обязательный PR на основной ветке — через правила защиты или rulesets.
- **Аннотированные теги** (`git tag -a`) — для выпусков; их видит `git describe`.
- **CI клонирует неглубоко:** по умолчанию `actions/checkout` берёт один коммит, без тегов и истории.
- **`--force-with-lease`** вместо `--force`: не затирает чужую работу.

## Минимальный пример

```console
$ git switch -c feature/login
$ git commit -qam "feat: add login"
$ git push -u origin feature/login     # then open a pull request
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Подход |
|---|---|
| Команда, частые выпуски | trunk-based development, короткие PR |
| Несколько поддерживаемых версий | release-ветки `release/1.x` |
| Личный проект | можно коммитить в `main`, но CI всё равно полезен |
| Открытый проект с внешними участниками | PR из форков, обязательные проверки и ревью |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | ветки, слияние, конфликты, pull request, теги |
| [2. Продвинутая теория](advanced.ru.md) | стратегии ветвления, способы слияния, защита веток, Conventional Commits, force push |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd 02-git-workflows level 5` |
| 6. Тесты | пока не создан — `/learn cicd 02-git-workflows level 6` |

## Связанные материалы

- Раньше: [01 · Что такое CI/CD](../01-what-is-cicd/overview.ru.md)
- Дальше: [03 · Основы GitHub Actions](../03-github-actions-basics/overview.ru.md)
- Теги образов: [Docker: реестры и CI](../../../docker/modules/11-registries-and-ci/overview.ru.md)
- Релизы по тегам: [10 · Релизы и версии](../10-releases-and-versioning/overview.ru.md)
- CI в монорепозитории: [17 · Скорость и монорепозитории](../17-performance-and-monorepos/overview.ru.md)
- [pre-commit](../../tools/pre-commit/overview.ru.md)
- [GitHub CLI (gh)](../../tools/gh/overview.ru.md)
- [Автоматические релизы](../../recipes/automated-releases/overview.ru.md)
- Трек: [Git](../../../git/overview.ru.md) — [основы](../../../git/modules/01-basics/overview.ru.md), [ветки и слияния](../../../git/modules/02-branching-and-merging/overview.ru.md), [удалённые репозитории](../../../git/modules/03-remotes/overview.ru.md)
- Команды Git подробно: [Git: 08 · Процессы работы](../../../git/modules/08-workflows/overview.ru.md)
- Быстрое клонирование в CI: [Git: 13 · Большие репозитории](../../../git/modules/13-large-repositories/overview.ru.md)
