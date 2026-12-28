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
updated: 2026-12-28
---

# Удалённые репозитории: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Код:** [`examples/01-clone-and-push.sh`](code/examples/01-clone-and-push.sh), [`examples/02-diverged.sh`](code/examples/02-diverged.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

## О чём этот модуль

Ветки из [модуля 02](../02-branching-and-merging/basics.ru.md) жили в одном репозитории. Командная работа требует обмена коммитами между репозиториями: у каждого разработчика своя копия, а общая точка встречи — сервер (GitHub, GitLab, сервер компании). К концу модуля читатель умеет:

- клонировать репозиторий и отправлять коммиты через `push`;
- объяснять, что такое `origin/main` и ветка отслеживания;
- разбирать отклонённый `push`: `fetch`, сравнение, `pull --rebase`;
- безопасно отправлять переписанные коммиты через `--force-with-lease`.

## Модель: свой стол и общая доска объявлений

У каждого разработчика полная копия истории. **Удалённый репозиторий (remote)** — другая копия, обычно на сервере; имя `origin` — стандартное имя того, откуда вы клонировали. **Ветка отслеживания (remote-tracking branch)**, например `origin/main`, — ваша запись о том, где была ветка на сервере в момент последнего `fetch`. Это не «живое» состояние сервера. `git fetch` обновляет записи, `git push` отправляет ваши коммиты, `git pull` — это `fetch` плюс объединение (merge или rebase).

```mermaid
flowchart LR
  S[("server: main")] -->|"fetch"| T["origin/main (your record)"]
  T -->|"merge / rebase"| M["main (local)"]
  M -->|"push"| S
```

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

## Сценарий: переписанный коммит и безопасная принудительная отправка

Аня перенесла (`rebase`) свои ветки на обновлённый `main`. Хеши коммитов изменились, и обычный `push` отклоняется: история переписана. Принудительная отправка нужна, но простой `--force` затёр бы чужие коммиты. `--force-with-lease` проверяет, что на сервере именно то, что Аня видела при последнем `fetch`. На ветке `alone` работала только она; в `shared` Боб успел добавить свой коммит.

```bash
git init -q --bare server.git
git clone -q server.git ann 2>/dev/null
git clone -q server.git bob 2>/dev/null
cd ann && echo base > base.txt && git add . && git commit -qm "Base" && git push -q origin main
git switch -qc alone && echo a > a.txt && git add . && git commit -qm "Alone: feature" && git push -q -u origin alone
git switch -qc shared main && echo s > s.txt && git add . && git commit -qm "Shared: Ann" && git push -q -u origin shared
cd ..
cd bob && git pull -q && git switch -q shared && echo b > b.txt && git add . && git commit -qm "Shared: Bob" && git push -q && cd ..

echo "--- main moves on; Ann rebases both branches onto it"
cd ann && git switch -q main && echo more >> base.txt && git commit -qam "Main moves on" && git push -q origin main
git switch -q alone && git rebase -q main
echo "--- plain push is rejected: the history was rewritten"
git push 2>&1 | head -2
echo "--- nobody else touched the branch: the lease holds"
git push --force-with-lease 2>&1 | head -3
git switch -q shared && git rebase -q main
echo "--- Bob pushed to this branch meanwhile (Ann has not fetched)"
git push --force-with-lease 2>&1 | head -3
echo "--- look at what Bob added"
git fetch -q
git log --oneline origin/shared
```

```text
--- main moves on; Ann rebases both branches onto it
--- plain push is rejected: the history was rewritten
To /lab/server.git
 ! [rejected]        alone -> alone (non-fast-forward)
--- nobody else touched the branch: the lease holds
To /lab/server.git
 + 36c22c3...cb9c35a alone -> alone (forced update)
--- Bob pushed to this branch meanwhile (Ann has not fetched)
To /lab/server.git
 ! [rejected]        shared -> shared (stale info)
error: failed to push some refs to '/lab/server.git'
--- look at what Bob added
7645d3b Shared: Bob
95c2706 Shared: Ann
b8c0691 Base
```

### Разбор

- Обычный `git push` после `rebase` отклонён: у сервера и у Ани разные коммиты с теми же изменениями.
- Для `alone` `--force-with-lease` проходит (`forced update`): на сервере именно тот коммит, который Аня получала в последний раз.
- Для `shared` та же команда отказывает (`stale info`): на сервере есть коммит Боба, которого у Ани нет; обычный `--force` его бы стёр. После `git fetch` в `origin/shared` виден `Shared: Bob`; дальше его нужно включить в свою ветку, а не перезаписывать.
- Ограничение: «аренда» сверяется с последним `fetch`. Если сначала сделать `git fetch`, а затем `--force-with-lease` без интеграции, проверка пройдёт, и коммит Боба будет затёрт. Поэтому после `fetch` сначала смотрят на `origin/shared`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| получить проект | `git clone` | копирование архива |
| посмотреть, что нового, ничего не меняя | `git fetch` + `git log main..origin/main` | сразу `git pull` |
| `push` отклонён | `fetch`, затем `pull --rebase` или merge | `push --force` |
| отправить переписанную свою ветку | `--force-with-lease` | `--force` |
| регулярная работа в команде | короткие ветки и частая синхронизация ([модуль 08](../08-workflows/basics.ru.md)) | долгая работа без `pull` |

Сравнение с аналогами: В централизованной системе (SVN) коммит сразу попадает на сервер; в Git `commit` локален, а обмен — отдельные команды `push` и `fetch`, поэтому можно работать без сети. Хостинги (GitHub, GitLab) добавляют pull request'ы, но это функция хостинга, а не Git. Выбор `merge` или `rebase` при `pull` — командное соглашение. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что покажет `git status -sb` после `fetch`, если на сервере появился один коммит, а у вас один локальный?
2. Почему `--force-with-lease` безопаснее `--force`?
3. Чем `git pull --rebase` отличается от `git pull --no-rebase`?

<details>
<summary>Ответы</summary>

1. `## main...origin/main [ahead 1, behind 1]`: ветки разошлись, нужен merge или rebase.
2. `--force-with-lease` отправляет принудительно только если сервер всё ещё указывает на коммит, который вы видели при последнем `fetch`; иначе отказ (`stale info`) и чужая работа не теряется.
3. `--rebase` переносит ваши локальные коммиты поверх чужих (линейная история); `--no-rebase` создаёт коммит слияния.

</details>

## Ошибки новичка

- ❌ `push --force`, чтобы «убрать ошибку» → ✅ сначала `fetch` и посмотрите, что там.
- ❌ Считать `origin/main` текущим состоянием сервера: это данные последнего `fetch`.
- ❌ Долго не забирать изменения: конфликты копятся.

## Итоги

- `git clone` создаёт копию и настраивает `origin`; `git push` отправляет коммиты.
- `origin/main` — запись о состоянии сервера на момент последнего `fetch`, а не живое состояние.
- Отклонённый `push` защищает чужую работу: сначала `fetch` и просмотр, потом `pull --rebase` или merge.
- `A..B` — коммиты, которые есть в `B`, но нет в `A`.
- Принудительная отправка — только `--force-with-lease` и только для собственных ветвей.

**Дальше:** как отменять изменения — `restore`, `reset`, `revert` — в [модуле 04](../04-undoing-changes/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Ветки и слияния](../02-branching-and-merging/basics.ru.md)

## Источники

- [Pro Git: Working with Remotes](https://git-scm.com/book/en/v2/Git-Basics-Working-with-Remotes)
- [git-push](https://git-scm.com/docs/git-push)
- [git-pull](https://git-scm.com/docs/git-pull)
