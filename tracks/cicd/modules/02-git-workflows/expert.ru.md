---
title: "Git для CI/CD: экспертная теория"
lang: ru
track: cicd
kind: module
doc: expert
slug: 02-git-workflows
part: 1
tags: [git,branching-strategy,pull-request,trunk-based-development,git-tags,semver,conventional-commits,branch-protection]
versions: "Git 2.53, GitHub (rulesets, branch protection)"
status: draft
updated: 2026-12-04
---

# Git для CI/CD: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Вывод получен в контейнере Ubuntu 26.04 с Git 2.53.0. Чтобы хеши коммитов совпадали при повторе, автор и дата коммитов зафиксированы переменными `GIT_AUTHOR_*`/`GIT_COMMITTER_*` (дата `2026-12-01T10:00:00Z`).

## Справочник

### Команды

| Команда | Назначение |
|---|---|
| `git switch -c ветка` | создать ветку и перейти в неё |
| `git merge [--no-ff \| --ff-only \| --squash] ветка` | слияние: всегда коммит слияния / только fast-forward / один коммит |
| `git rebase цель`, `git rebase --continue \| --abort` | перенести коммиты поверх цели |
| `git merge --abort` | отменить незавершённое слияние |
| `git tag -a vX.Y.Z -m …`, `git push origin vX.Y.Z` | аннотированный тег и его отправка |
| `git describe [--tags]` | имя коммита относительно ближайшего тега |
| `git branch --merged`, `git branch -d \| -D` | слитые ветки, удаление безопасное / принудительное |
| `git push --force-with-lease` | перезапись ветки с проверкой |
| `git clone --depth N`, `git fetch --unshallow --tags` | неглубокий клон и его дозагрузка |

### `actions/checkout@v7`: история и теги

| Параметр | По умолчанию | Смысл |
|---|---|---|
| `fetch-depth` | `1` | сколько коммитов скачать; `0` — вся история, все ветки и теги |
| `fetch-tags` | `false` | скачивать теги при `fetch-depth` > 0 |
| `ref` | ref события | какую ветку, тег или SHA получить |
| `persist-credentials` | `true` | оставить токен для последующих `git push` |

### Правила для основной ветки (rulesets / branch protection)

| Правило | Комментарий |
|---|---|
| Require a pull request before merging | число одобрений, повторное ревью после новых коммитов |
| Require status checks to pass | список обязательных проверок (имена jobs) |
| Require branches to be up to date | строгий режим, больше перезапусков CI |
| Require linear history | только squash или rebase |
| Require merge queue | событие `merge_group` в workflow |
| Block force pushes, restrict deletions | защита истории |

## Внутреннее устройство

- **Коммиты образуют граф** (DAG): у обычного коммита один родитель, у коммита слияния — два. Ветки и теги — **ссылки** (refs) на коммиты: `refs/heads/main`, `refs/tags/v1.0.0`.
- **Fast-forward** — сдвиг ссылки вперёд по графу; новых коммитов нет.
- **Rebase** создаёт новые коммиты с теми же изменениями, но другими родителями — поэтому хеши меняются.
- **Pull request на GitHub** хранится в ссылках `refs/pull/N/head` (ветка PR) и `refs/pull/N/merge` (тестовое слияние с целью). Для события `pull_request` `GITHUB_REF` — `refs/pull/N/merge`, а `GITHUB_SHA` — последний коммит этого тестового слияния. Так CI проверяет результат будущего слияния, а не ветку в отрыве от `main`.
- **Аннотированный тег** — объект типа `tag` (`git cat-file -t v1.0.0` → `tag`), лёгкий указывает прямо на коммит (`commit`).

## Подвохи

### Неглубокий клон в CI

`actions/checkout` по умолчанию скачивает один коммит без тегов. Всё, что смотрит в историю, ломается:

```console
$ git clone -q --depth 1 file:///lab/app shallow; cd shallow
$ git rev-list --count HEAD; git describe
1
fatal: No names found, cannot describe anything.
$ git fetch -q --unshallow --tags; git rev-list --count HEAD; git describe
9
v1.0.0-1-g055e575
```

В workflow — полная история:

```yaml
      - uses: actions/checkout@v7
        with:
          fetch-depth: 0   # full history and tags
```

### Лёгкие теги и `git describe`

`git describe` без `--tags` игнорирует лёгкие теги и падает, если других нет (см. [основы](basics.ru.md#теги)). Инструменты версий, основанные на `describe`, внезапно выдают не ту версию.

### Squash и «неслитые» ветки

`git branch --merged` и `git branch -d` не узнают ветку, слитую squash-ом (см. [продвинутую теорию](advanced.ru.md#способы-слияния-на-github)): чистить такие ветки приходится через `-D` или автоудаление на GitHub.

### Два зелёных PR дают красный `main`

PR A переименовал функцию, PR B добавил её новый вызов по старому имени. Каждый зелёный по отдельности, вместе — нет. Защита: «Require branches to be up to date» или merge queue, которая проверяет PR вместе с уже стоящими в очереди.

### PR с конфликтом не запускает CI

По документации GitHub, workflow на событие `pull_request` не запускаются, если в PR есть конфликт слияния: тестовый коммит слияния нельзя построить. Сначала разрешите конфликт.

## Компромиссы и альтернативы

- **Merge commit или squash:** merge сохраняет подробную историю, squash даёт чистый `main` по одному коммиту на PR.
- **Rebase или merge при обновлении ветки:** rebase — линейная история, но переписывание и force push; merge — без переписывания, но с лишними коммитами слияния.
- **Строгий режим (up to date) или merge queue:** строгий режим прост, но заставляет постоянно обновлять ветки; очередь автоматизирует это.
- **Монорепозиторий или много репозиториев:** одна история и атомарные изменения против независимых выпусков ([17 · Скорость и монорепозитории](../17-performance-and-monorepos/overview.ru.md)).

## Вопросы с собеседований

<details><summary>1. Чем merge commit, squash и rebase отличаются для истории?</summary>

Merge сохраняет коммиты ветки и добавляет коммит слияния; squash — один новый коммит; rebase переписывает коммиты ветки поверх цели, история линейная.

→ [Продвинутый](advanced.ru.md#способы-слияния-на-github)

</details>

<details><summary>2. Почему после squash-слияния `git branch -d` отказывается удалять ветку?</summary>

Коммиты ветки не попали в `main` — там новый коммит с тем же содержимым; Git сравнивает коммиты, а не содержимое.

→ [Продвинутый](advanced.ru.md#способы-слияния-на-github)

</details>

<details><summary>3. Чем `--force-with-lease` безопаснее `--force`?</summary>

Перезаписывает ветку, только если на сервере всё ещё то, что вы видели при последнем fetch; иначе отказ `stale info`.

→ [Продвинутый](advanced.ru.md#безопасный-force-push)

</details>

<details><summary>4. На каком коммите запускаются проверки PR?</summary>

На тестовом коммите слияния PR с целевой веткой (`refs/pull/N/merge`); `GITHUB_SHA` — его хеш.

→ [Экспертный](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>5. Почему в CI `git describe` пишет `No names found`?</summary>

`actions/checkout` по умолчанию клонирует один коммит без тегов; нужен `fetch-depth: 0` или дозагрузка тегов.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>6. Чем аннотированный тег отличается от лёгкого?</summary>

Аннотированный — отдельный объект с автором, датой, сообщением (можно подписать); лёгкий — просто ссылка на коммит. `git describe` по умолчанию видит только аннотированные.

→ [Основы](basics.ru.md#теги)

</details>

<details><summary>7. Что такое Conventional Commits и зачем они CI?</summary>

Формат `type(scope)!: описание`; по типам коммитов инструменты вычисляют semver-версию и changelog.

→ [Продвинутый](advanced.ru.md#conventional-commits-и-semver)

</details>

<details><summary>8. Какие правила защиты основной ветки вы бы включили?</summary>

Обязательный PR с одобрением, обязательные проверки, запрет force push и удаления; при большом потоке — merge queue.

→ [Продвинутый](advanced.ru.md#защита-веток)

</details>

<details><summary>9. Зачем merge queue?</summary>

При большом потоке PR каждый проверяется вместе с уже стоящими в очереди изменениями, поэтому `main` не ломается от комбинации двух зелёных PR.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>10. GitFlow или trunk-based для команды с ежедневными выкатками?</summary>

Trunk-based/GitHub Flow: короткие ветки, частая интеграция; GitFlow добавляет долгоживущие ветки и задержки.

→ [Продвинутый](advanced.ru.md#стратегии-ветвления)

</details>

<details><summary>11. Почему workflow не запустился на PR?</summary>

Например, в PR конфликт слияния: на `pull_request` workflow при конфликте не запускаются; также фильтры веток и путей.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>12. Что значит `v1.0.0-1-g055e575`?</summary>

Ближайший тег `v1.0.0`, один коммит после него, хеш `055e575` (префикс `g` — git).

→ [Основы](basics.ru.md#теги)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- Дальше: [03 · Основы GitHub Actions](../03-github-actions-basics/overview.ru.md)

## Источники

- [actions/checkout — README](https://github.com/actions/checkout)
- [GitHub Docs: Events that trigger workflows — pull_request](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows#pull_request)
- [GitHub Docs: Available rules for rulesets](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/available-rules-for-rulesets)
- [GitHub Docs: Managing a merge queue](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/configuring-pull-request-merges/managing-a-merge-queue)
- [Pro Git: Git Internals — Git References](https://git-scm.com/book/en/v2/Git-Internals-Git-References)
