---
title: "Процессы работы: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 08-workflows
part: 2
tags: [git, workflow, trunk-based, release-branch, cherry-pick, squash-merge, pull-request]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Процессы работы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены на Git 2.53 в контейнере Ubuntu 26.04. Хеши у вас будут другими. Pull request — функция хостинга (GitHub, GitLab), а не Git; здесь разбираются команды, которые за ним стоят.

## Ветка на задачу

Базовый цикл почти любого процесса:

```bash
git switch main && git pull --ff-only
git switch -c feature/login        # короткая ветка на одну задачу
# работа, коммиты
git push -u origin feature/login   # затем pull request
```

Правила, которые делают этот цикл безопасным:

- ветка живёт **коротко**: чем дольше, тем больнее слияние;
- ветка отвечает за **одну** цель: проще ревью и откат;
- `main` всегда рабочая: проверки обязательны до слияния.

## Три способа слить pull request

| Способ | Команда | Результат |
|---|---|---|
| Merge commit | `git merge --no-ff` | граф с ответвлением, все коммиты сохранены |
| Squash | `git merge --squash` | один коммит вместо ветки |
| Rebase | `git rebase` + `merge --ff-only` | линейная история, коммиты сохранены (с новыми хешами) |

```console
$ git merge --no-ff t3 -m "Merge t3"  # a merge commit even when a fast-forward is possible
Merge made by the 'ort' strategy.
$ git log --oneline --graph -4
*   8d5de8f Merge t3
|\
| * 10a9452 T3
|/
* 95b72e6 Add topic (squashed)
```

`--no-ff` создаёт коммит слияния даже тогда, когда достаточно перемотки: на графе видно, что ветка была.

```console
$ git merge --squash topic            # topic has two commits
Updating 19dab95..6014546
Fast-forward
Squash commit -- not updating HEAD
 2 files changed, 2 insertions(+)
$ git status -s                       # staged, not committed
A  t1
A  t2
$ git commit -m "Add topic (squashed)"
$ git branch --merged main            # topic is not listed: Git does not see it as merged
* main
$ git branch -d topic
error: the branch 'topic' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D topic'
```

Squash склеивает ветку в один коммит. История `main` короче, но Git теряет связь: ветка `topic` для него **не слита**, поэтому `git branch -d` отказывается её удалять (нужен `-D`). Хостинги удаляют такие ветки сами.

## Какие ветки уже слиты

```console
$ git branch --merged                 # fully merged into the current branch
* main
  t3
$ git branch --no-merged
  release/1.0
  topic
```

`--merged` помогает убрать старые ветки; для веток, слитых squash-ом, он не работает.

## Ошибки новичка

- ❌ Долгоживущая «моя» ветка → ✅ чаще забирайте `main` (`rebase` или `merge`) и дробите задачу.
- ❌ Коммитить прямо в `main` в команде → ✅ защита ветки и PR.
- ❌ Огромный PR → ✅ небольшие изменения, ревью за час.
- ❌ Удалять ветку после squash-слияния через `-d` и пугаться → ✅ так и должно быть, используйте `-D` или удаление на хостинге.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Ветки и слияния](../02-branching-and-merging/basics.ru.md)

## Источники

- [Pro Git: Branching Workflows](https://git-scm.com/book/en/v2/Git-Branching-Branching-Workflows)
- [Pro Git: Distributed Workflows](https://git-scm.com/book/en/v2/Distributed-Git-Distributed-Workflows)
- [git-merge](https://git-scm.com/docs/git-merge)
