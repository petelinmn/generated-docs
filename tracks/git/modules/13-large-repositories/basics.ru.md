---
title: "Большие репозитории: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 13-large-repositories
part: 3
tags: [git, partial-clone, shallow-clone, sparse-checkout, monorepo, commit-graph, maintenance, lfs]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Большие репозитории: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены на Git 2.53 (контейнер Ubuntu 26.04) на локальном «сервере» (`file:///…` с `uploadpack.allowFilter=true`, это нужно для частичных клонов; крупные хостинги включают фильтры сами).

## Поверхностный клон

`--depth N` скачивает только последние N коммитов:

```console
$ git clone -q --depth 1 file:///tmp/srv shallow && cd shallow
$ git log --oneline
8cf111a c10
$ git rev-list --count HEAD
1
$ git rev-parse --is-shallow-repository
true
$ git fetch -q --unshallow                 # get the rest of the history
$ git rev-list --count HEAD
10
$ git rev-parse --is-shallow-repository
false
```

- `log` видит один коммит, `rev-list --count` — 1.
- `git fetch --unshallow` докачивает остальную историю.
- Ограничения: нельзя клонировать из такого репозитория по умолчанию «как из полного», `blame` и `merge-base` работают неполно.

Подходит для CI: нужен последний снимок, история не нужна.

## Частичный клон

`--filter=blob:none` скачивает все коммиты и деревья, но не содержимое файлов:

```console
$ git clone -q --filter=blob:none --no-checkout file:///tmp/srv blobless && cd blobless
$ git config remote.origin.promisor
true
$ git config remote.origin.partialclonefilter
blob:none
$ git cat-file --batch-all-objects --batch-check='%(objecttype)' | sort | uniq -c
     10 commit
     50 tree
$ git checkout -q main                     # blobs of the current commit are fetched now
$ git cat-file --batch-all-objects --batch-check='%(objecttype)' | sort | uniq -c
     40 blob
     10 commit
     50 tree
```

- Remote получает пометку `promisor`, фильтр запоминается.
- Команды, которым нужен отсутствующий объект (`checkout`, `show`, `blame`), докачивают его автоматически.
- История и `log` работают без сети, пока не нужно содержимое.

Другие фильтры: `tree:0` (даже деревья докачиваются, только коммиты), `blob:limit=1k` (без больших файлов).

## sparse-checkout

Ограничивает рабочий каталог несколькими папками:

```console
$ git clone -q --filter=blob:none --sparse file:///tmp/srv sparse && cd sparse
$ ls                                       # cone mode: only files of the root
$ git sparse-checkout set svc/a
$ ls
svc
$ find . -path ./.git -prune -o -type f -print | wc -l
10
$ git sparse-checkout add docs
$ ls
docs
svc
$ git sparse-checkout disable
$ ls
docs
svc
```

- `--sparse` включает «cone»-режим: в каталоге только файлы корня.
- `set`, `add`, `disable` управляют списком папок.
- Вместе с `--filter=blob:none` скачиваются только файлы выбранных папок.

## Ошибки новичка

- ❌ `--depth 1` в рабочей машине разработчика, потом удивление, что `git log` короткий → ✅ для разработки используйте `--filter=blob:none`.
- ❌ Ждать, что `git clone --filter` работает на любом сервере → ✅ сервер должен разрешать фильтры.
- ❌ Думать, что sparse-checkout уменьшает `.git` → ✅ он уменьшает только рабочий каталог; объекты не скачиваются лишь вместе с `--filter`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Удалённые репозитории](../03-remotes/basics.ru.md)

## Источники

- [git-clone: --depth, --filter, --sparse](https://git-scm.com/docs/git-clone)
- [git-sparse-checkout](https://git-scm.com/docs/git-sparse-checkout)
- [Partial clone](https://git-scm.com/docs/partial-clone)
- [Pro Git: Git Tools — Bundling](https://git-scm.com/book/en/v2/Git-Tools-Bundling)
