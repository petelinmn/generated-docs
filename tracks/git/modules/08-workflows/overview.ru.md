---
title: "Процессы работы"
lang: ru
track: git
kind: module
doc: overview
slug: 08-workflows
part: 2
levels: [1, 2, 3, 4]
tags: [git, workflow, trunk-based, release-branch, cherry-pick, squash-merge, pull-request]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Процессы работы

🌐 **Русский** · [English](overview.en.md)

> Модуль: как команда организует работу с ветками — trunk-based, GitHub flow, ветки релизов, форки и способы слияния.

## Коротко

Git не задаёт процесс: он даёт ветки, слияния и теги. **Рабочий процесс** (workflow) — договорённость команды о том, откуда ветвиться, как проверять и куда сливать. Чем короче живут ветки и чем чаще интеграция, тем меньше конфликтов; чем строже требования к релизам, тем больше нужно долгоживущих веток.

## Ключевые идеи

- **Trunk-based:** одна основная ветка, короткие ветки (часы–дни), быстрые ревью, фичи под флагами.
- **GitHub flow:** ветка от `main` → pull request → ревью и проверки → слияние → выкладка.
- **Git flow:** `develop`, `feature/*`, `release/*`, `hotfix/*`: для поставляемого ПО с версиями.
- **Релизная ветка** получает только исправления; их переносят `cherry-pick -x`.
- Способ слияния — решение команды: merge commit, squash, rebase.
- **Fork и pull request:** внешний вкладчик работает в своей копии и предлагает изменения.
- Теги отмечают выпуски, `git describe` даёт версию из истории.

## Минимальный пример

```console
$ git log --oneline --graph --all     # main has two new commits, release/1.0 is at the tag
* eb3c1f3 Fix crash
* 691e5b2 Add feature
* 21f9083 Initial
$ git switch release/1.0
$ git cherry-pick -x eb3c1f3          # copy only the fix
[release/1.0 2e29f05] Fix crash
 1 file changed, 1 insertion(+)
$ git log --oneline --graph --all
* eb3c1f3 Fix crash
* 691e5b2 Add feature
| * 2e29f05 Fix crash
|/
* 21f9083 Initial
$ git log -1 --format=%B
Fix crash

(cherry picked from commit eb3c1f325032e66bc5ed70770765e5097591455f)
```

## Когда использовать и когда нет

| Процесс | Подходит | Не подходит |
|---|---|---|
| Trunk-based | веб-сервисы, непрерывная поставка | долгие несовместимые изменения без флагов |
| GitHub flow | команды с PR и CI | несколько поддерживаемых версий |
| Git flow | библиотеки, версии с поддержкой | непрерывная выкладка: слишком тяжёл |
| Fork + PR | открытые проекты | закрытые команды |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | feature-ветки, pull request, способы слияния |
| [2. Продвинутая теория](advanced.ru.md) | релизные ветки, `cherry-pick`, теги, патчи |
| [3. Экспертная теория](expert.ru.md) | сравнение процессов, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не созданы — `/learn git 08-workflows level 5` |
| 6. Тесты | пока не созданы — `/learn git 08-workflows level 6` |

## Связанные материалы

- Раньше: [02 · Ветки и слияния](../02-branching-and-merging/overview.ru.md), [03 · Удалённые репозитории](../03-remotes/overview.ru.md), [06 · Rebase](../06-rebase/overview.ru.md)
- Конвейеры, PR и защита веток: [CI/CD: Git для CI/CD](../../../cicd/modules/02-git-workflows/overview.ru.md)
- Релизы и версии: [CI/CD: релизы и версионирование](../../../cicd/modules/10-releases-and-versioning/overview.ru.md)
