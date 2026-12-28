---
title: "Удалённые репозитории: продвинутая теория"
lang: ru
track: git
kind: module
doc: advanced
slug: 03-remotes
part: 1
tags: [git, remote, push, pull, fetch, tracking-branch]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Удалённые репозитории: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Код:** [`examples/03-upstream-and-prune.sh`](code/examples/03-upstream-and-prune.sh), [`examples/05-tags.sh`](code/examples/05-tags.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

## Upstream новой ветки

```console
$ git switch -c feature
$ echo f > f.txt; git add .; git commit -qm "Feature"
$ git push
fatal: The current branch feature has no upstream branch.
...
$ git push -u origin feature
To /lab/g/server.git
 * [new branch]      feature -> feature
branch 'feature' set up to track 'origin/feature'.
```

`-u` запоминает связь, дальше достаточно `git push` и `git pull`. Настройка `push.autoSetupRemote=true` делает это автоматически.

## Ветки, удалённые на сервере

```console
$ # Bob deleted the branch on the server
$ git fetch
$ git branch -r
  origin/HEAD -> origin/main
  origin/feature
  origin/main
$ git fetch --prune
From /lab/g/server
 - [deleted]         (none)     -> origin/feature
$ git branch -vv
* feature a70a58c [origin/feature: gone] Feature
  main    3ce86ce [origin/main] Three from Ann
```

Обычный `fetch` не удаляет устаревшие `origin/…`; это делает `--prune` (или `git config --global fetch.prune true`). Локальную ветку с пометкой `gone` удаляют вручную. Удалить ветку на сервере: `git push origin --delete feature`.

## Принудительная отправка

```console
$ # Bob pushed "Bob work"; Ann amended her last commit and has not fetched
$ git push --force-with-lease
To /lab/g/server.git
 ! [rejected]        main -> main (stale info)
error: failed to push some refs to '/lab/g/server.git'
$ git fetch -q
$ git push --force-with-lease
To /lab/g/server.git
 + 8788866...cf53819 main -> main (forced update)
$ git log --oneline -3 origin/main
cf53819 Rewritten
78d0c5b Two from Bob
bbc7f7c One
```

`--force-with-lease` отправляет, только если ветка на сервере всё ещё там, где вы видели её в последний раз. Но после `git fetch` «увиденное» обновилось, и проверка пропустила переписывание: коммит Боба исчез из `main`. Добавляйте `--force-if-includes`: он требует, чтобы увиденные коммиты были учтены в вашей ветке.

## Теги

```console
$ git tag -a v1.0 -m "Release 1.0"
$ git push
Everything up-to-date
$ git ls-remote --tags origin
$ git push origin v1.0
To /lab/g/server.git
 * [new tag]         v1.0 -> v1.0
$ git ls-remote --tags origin
d2252d1e0fef7de73e42ec3055ee834f3f427882	refs/tags/v1.0
cf53819515be12dcf2903d2ea6b70401e8107a85	refs/tags/v1.0^{}
```

Обычный `push` теги не отправляет. `git push --follow-tags` отправит аннотированные теги вместе с коммитами.

## Лучшие практики

- Общие ветки защищайте на сервере от force push.
- `git fetch` перед началом работы.
- Релизы помечайте аннотированными тегами.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [CI/CD: релизы и версионирование](../../../cicd/modules/10-releases-and-versioning/overview.ru.md)

## Источники

- [git-push --force-with-lease](https://git-scm.com/docs/git-push#Documentation/git-push.txt---no-force-with-lease)
- [git-fetch](https://git-scm.com/docs/git-fetch)
- [Pro Git: Tagging](https://git-scm.com/book/en/v2/Git-Basics-Tagging)
