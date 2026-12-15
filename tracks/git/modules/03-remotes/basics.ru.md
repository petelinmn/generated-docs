---
title: "Удалённые репозитории: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 03-remotes
part: 1
tags: [git, remote, push, pull, fetch, tracking-branch]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Удалённые репозитории: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Код:** [`examples/01-clone-and-push.sh`](code/examples/01-clone-and-push.sh), [`examples/02-diverged.sh`](code/examples/02-diverged.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

Примеры проверены на Git 2.53. Роль сервера играет локальный bare-репозиторий — репозиторий без рабочего каталога; с GitHub или GitLab команды те же, меняется только адрес.

## Клонирование и отправка

```console
$ git init -q --bare server.git        # plays the role of the server
$ git clone server.git ann
Cloning into 'ann'...
warning: You appear to have cloned an empty repository.
done.
$ cd ann; echo one > a.txt; git add .; git commit -qm "One"
$ git push
To /lab/g/server.git
 * [new branch]      main -> main
$ git remote -v
origin	/lab/g/server.git (fetch)
origin	/lab/g/server.git (push)
$ git branch -vv
* main bbc7f7c [origin/main] One
```

`[origin/main]` значит, что локальная `main` **отслеживает** ветку `main` на `origin`.

```mermaid
flowchart LR
    S[(сервер: main)] -- fetch --> T[origin/main]
    T -- merge / rebase --> M[main]
    M -- push --> S
```

## Отправка отклонена

```console
$ # Bob pushed a commit while Ann was working
$ git push
To /lab/g/server.git
 ! [rejected]        main -> main (fetch first)
error: failed to push some refs to '/lab/g/server.git'
hint: Updates were rejected because the remote contains work that you do not
hint: have locally. This is usually caused by another repository pushing to
hint: the same ref. If you want to integrate the remote changes, use
hint: 'git pull' before pushing again.
hint: See the 'Note about fast-forwards' in 'git push --help' for details.
```

Это защита: принять ваш `push` значило бы потерять коммит коллеги.

## Забрать изменения

```console
$ git fetch
From /lab/g/server
   bbc7f7c..78d0c5b  main       -> origin/main
$ git status -sb
## main...origin/main [ahead 1, behind 1]
$ git log --oneline main..origin/main
78d0c5b Two from Bob
$ git log --oneline origin/main..main
2746f62 Three from Ann
```

`A..B` — коммиты, которые есть в `B`, но не в `A`.

```console
$ git pull
hint: You have divergent branches and need to specify how to reconcile them.
...
fatal: Need to specify how to reconcile divergent branches.
$ git pull --rebase
Rebasing (1/1)Successfully rebased and updated refs/heads/main.
$ git log --oneline --graph
* 3ce86ce Three from Ann
* 78d0c5b Two from Bob
* bbc7f7c One
$ git push
To /lab/g/server.git
   78d0c5b..3ce86ce  main -> main
```

Когда истории разошлись, `git pull` просит выбрать способ. `--rebase` переносит ваши коммиты поверх чужих, `--no-rebase` создаёт коммит слияния. Выбор можно запомнить: `git config --global pull.rebase true`.

## Ошибки новичка

- ❌ `push --force`, чтобы «убрать ошибку» → ✅ сначала `fetch` и посмотрите, что там.
- ❌ Считать `origin/main` текущим состоянием сервера: это данные последнего `fetch`.
- ❌ Долго не забирать изменения: конфликты копятся.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Ветки и слияния](../02-branching-and-merging/basics.ru.md)

## Источники

- [Pro Git: Working with Remotes](https://git-scm.com/book/en/v2/Git-Basics-Working-with-Remotes)
- [git-push](https://git-scm.com/docs/git-push)
- [git-pull](https://git-scm.com/docs/git-pull)
