---
title: "Git для CI/CD: продвинутая теория"
lang: ru
track: cicd
kind: module
doc: advanced
slug: 02-git-workflows
part: 1
tags: [git,branching-strategy,pull-request,trunk-based-development,git-tags,semver,conventional-commits,branch-protection]
versions: "Git 2.53, GitHub (rulesets, branch protection)"
status: draft
updated: 2026-12-28
---

# Git для CI/CD: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Вывод получен в контейнере Ubuntu 26.04 с Git 2.53.0. Чтобы хеши коммитов совпадали при повторе, автор и дата коммитов зафиксированы переменными `GIT_AUTHOR_*`/`GIT_COMMITTER_*` (дата `2026-12-01T10:00:00Z`).

## Стратегии ветвления

| Стратегия | Как устроена | Когда подходит |
|---|---|---|
| Trunk-based development | короткие ветки или коммиты прямо в `main`, флаги для незаконченного | частые выпуски, сильный CI |
| GitHub Flow | ветка → PR → слияние в `main` → выкатка | большинство веб-сервисов |
| Release-ветки | `main` + `release/1.x` для исправлений старых версий | несколько поддерживаемых версий |
| GitFlow | `develop`, `feature/*`, `release/*`, `hotfix/*` | редкие плановые выпуски; для CD тяжеловесна |

Чем дольше живёт ветка, тем больше конфликтов и тем позже CI проверяет интеграцию — поэтому CI/CD тяготеет к trunk-based development (см. [01 · Что такое CI/CD](../01-what-is-cicd/advanced.ru.md#trunk-based-development-и-feature-flags)).

## Способы слияния на GitHub

| Способ | Что попадает в целевую ветку | Аналог в Git |
|---|---|---|
| Create a merge commit | все коммиты ветки + коммит слияния | `git merge --no-ff` |
| Squash and merge | один новый коммит со всеми изменениями | `git merge --squash` + `git commit` |
| Rebase and merge | коммиты ветки, переписанные поверх цели | `git rebase` + fast-forward |

Squash:

```console
$ git merge --squash feature/search
Updating 1d182d1..f2b3879
Fast-forward
Squash commit -- not updating HEAD
 search.txt | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 search.txt
$ git commit -qm "feat: search (#12)"; git log --oneline -1
1c3de26 feat: search (#12)
$ git branch --merged main
  docs
  feature/login
* main
$ git branch -d feature/search
error: the branch 'feature/search' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D feature/search'
```

После squash Git не считает ветку слитой: в `main` новый коммит, а исходные коммиты ветки в историю не попали. Удалять такую ветку — `git branch -D`. GitHub удаляет ветки PR сам, если включено автоудаление.

Rebase переписывает коммиты ветки поверх свежей `main` — история линейная, но хеши новые:

```console
$ git rebase main
Successfully rebased and updated refs/heads/feature/profile.
$ git log --oneline -3
909142c feat: profile
e91c4c5 chore: bump
1c3de26 feat: search (#12)
```

## Защита веток

На GitHub основную ветку защищают правилами защиты (branch protection rules) или наборами правил (rulesets):

| Правило | Что даёт |
|---|---|
| Require a pull request before merging | изменения только через PR, можно требовать одобрения |
| Require status checks to pass before merging | нельзя слить PR с красными или незавершёнными обязательными проверками |
| Require branches to be up to date | ветка PR должна содержать свежую целевую ветку |
| Require linear history | запрещает коммиты слияния |
| Merge queue | GitHub сам проверяет и сливает PR по очереди |
| Запрет force push и удаления | историю основной ветки нельзя переписать |

Rulesets работают вместе с правилами защиты: на одну ветку может действовать несколько rulesets, но только одно правило защиты; при конфликте действует самое строгое. Для merge queue workflow должны слушать событие `merge_group`.

## Conventional Commits и semver

Соглашение **Conventional Commits** делает сообщения коммитов машиночитаемыми:

```text
feat(auth): add login with passkeys
fix: handle empty cart
docs: describe release process
feat!: drop support for API v1

BREAKING CHANGE: clients must use /api/v2
```

**Семантическое версионирование** (semver) `MAJOR.MINOR.PATCH`: `fix` → PATCH, `feat` → MINOR, `!` или `BREAKING CHANGE` → MAJOR. Инструменты выпусков читают коммиты, считают версию и пишут changelog ([10 · Релизы и версии](../10-releases-and-versioning/overview.ru.md)).

## Безопасный force push

После `rebase` или `commit --amend` ветку приходится отправлять с перезаписью. `--force-with-lease` проверяет, что на сервере всё ещё то, что вы видели при последнем `fetch`:

```console
$ git clone -q --bare app remote.git; git clone -q remote.git dev1; git clone -q remote.git dev2
$ cd dev2; echo d2 > d2.txt; git add .; git commit -qm "dev2 work"; git push -q origin main; cd ..
$ cd dev1; git commit -q --amend -m "feat: rewritten"; git push --force-with-lease origin main; cd ..
To /lab/remote.git
 ! [rejected]        main -> main (stale info)
error: failed to push some refs to '/lab/remote.git'
$ cd dev1; git push --force origin main 2>&1 | tail -1; cd ..
 + b6ce9c5...37b2545 main -> main (forced update)
$ git --git-dir=remote.git log --oneline -2 main
37b2545 feat: rewritten
e91c4c5 chore: bump
```

`--force-with-lease` отказал (`stale info`): на сервере появился чужой коммит. `--force` перезаписал ветку, и коммит `dev2 work` пропал из `main`. На защищённых ветках force push запрещают правилами.

## Лучшие практики

- Короткие PR (сотни строк, не тысячи), один PR — одна задача.
- Обязательные проверки CI и хотя бы одно одобрение на `main`.
- Единый способ слияния для репозитория; squash — для «грязной» истории веток.
- Аннотированные теги `vX.Y.Z` на коммитах из `main`.
- `--force-with-lease` вместо `--force`, и только в своих ветках.

## Частые ошибки

- ❌ GitFlow «потому что так принято» при ежедневных выпусках → ✅ GitHub Flow или trunk-based.
- ❌ Обязательные проверки не настроены → ✅ без них красный PR сливается одной кнопкой.
- ❌ `git push --force` в общую ветку → ✅ `--force-with-lease`, защита ветки.
- ❌ Сообщения «fix», «wip» в истории `main` → ✅ squash или Conventional Commits.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- Обязательные проверки запускает: [03 · Основы GitHub Actions](../03-github-actions-basics/overview.ru.md)

## Источники

- [GitHub Docs: About merge methods on GitHub](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/configuring-pull-request-merges/about-merge-methods-on-github)
- [GitHub Docs: About protected branches](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches)
- [GitHub Docs: About rulesets](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/about-rulesets)
- [Conventional Commits 1.0.0](https://www.conventionalcommits.org/en/v1.0.0/)
- [Semantic Versioning 2.0.0](https://semver.org/)
- [git-push: --force-with-lease](https://git-scm.com/docs/git-push#Documentation/git-push.txt---force-with-leaseltrefnamegt)
