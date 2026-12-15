---
title: "Rebase: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 06-rebase
part: 2
tags: [git, rebase, interactive-rebase, autosquash, history-rewriting]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Rebase: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены на Git 2.53 в контейнере Ubuntu 26.04. Хеши у вас будут другими.

## Идея

Ветка `feature` ответвилась от `Base`, а `main` ушла вперёд на коммит `M1`. Слияние добавило бы коммит слияния. Rebase вместо этого «пересаживает» `F1` и `F2` на кончик `main`.

```mermaid
flowchart LR
    subgraph до
    B1((Base)) --> M1a((M1))
    B1 --> F1a((F1)) --> F2a((F2))
    end
    subgraph после
    B2((Base)) --> M2((M1)) --> F1b(("F1′")) --> F2b(("F2′"))
    end
```

## Перенос ветки

```console
$ git log --oneline --graph --all
* 4b68bed M1
| * 8366b8f F2
| * e7336ef F1
|/
* 163d7c2 Base
$ git switch feature
$ git rebase main
Rebasing (1/2)Rebasing (2/2)Successfully rebased and updated refs/heads/feature.
$ git log --oneline --graph --all
* 7db17ca F2
* de2bf1f F1
* 4b68bed M1
* 163d7c2 Base
```

Хеши `F1` и `F2` изменились (`e7336ef` → `de2bf1f`): это уже другие коммиты с тем же содержимым. Старые никуда не делись:

```console
$ git reflog -3
7db17ca HEAD@{0}: rebase (finish): returning to refs/heads/feature
7db17ca HEAD@{1}: rebase (pick): F2
de2bf1f HEAD@{2}: rebase (pick): F1
```

После rebase `main` можно подтянуть простой перемоткой:

```console
$ git switch main
$ git merge --ff-only feature       # now a plain fast-forward
Updating 4b68bed..7db17ca
Fast-forward
$ git log --oneline
7db17ca F2
de2bf1f F1
4b68bed M1
163d7c2 Base
```

## Конфликты

Rebase применяет коммиты по одному и останавливается там, где не получается:

```console
$ git rebase main
hint: "git add/rm <conflicted_files>", then run "git rebase --continue".
hint: You can instead skip this commit: run "git rebase --skip".
hint: To abort and get back to the state before "git rebase", run "git rebase --abort".
Could not apply 61ef57d... # T1
$ git status -sb | head -2
## HEAD (no branch)
AA c.txt
$ echo merged > c.txt && git add c.txt
$ git rebase --continue
Successfully rebased and updated refs/heads/topic.
```

- В конфликтном состоянии вы «вне ветки» (`HEAD (no branch)`).
- Решите конфликт, `git add`, затем `git rebase --continue`.
- `git rebase --skip` отбросит текущий коммит; `--abort` вернёт всё как было.

## Отмена

```console
$ git rebase main
Could not apply cb0a825... # T2
$ git rebase --abort                # back to the state before the rebase
$ git status -sb | head -1
## t2
```

`--abort` безопасен в любой момент до завершения: ветка вернётся ровно к прежнему состоянию.

## Золотое правило

**Не делайте rebase коммитов, которые уже у других.** Их копии у коллег остаются со старыми хешами, и история разъедется. Свои ещё не отправленные коммиты — переписывайте сколько угодно.

## Ошибки новичка

- ❌ `git rebase` на общей ветке `main` → ✅ rebase только своей рабочей ветки.
- ❌ Паника при конфликте → ✅ `git rebase --abort` и разбор спокойно.
- ❌ Решать конфликт и забыть `git add` → ✅ `git rebase --continue` скажет, что осталось.
- ❌ Ждать, что `--ours` и `--theirs` означают то же, что при merge → ✅ при rebase стороны **поменяны** (подробнее в экспертном уровне).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Ветки и слияния](../02-branching-and-merging/basics.ru.md)

## Источники

- [Pro Git: Rebasing](https://git-scm.com/book/en/v2/Git-Branching-Rebasing)
- [git-rebase](https://git-scm.com/docs/git-rebase)
