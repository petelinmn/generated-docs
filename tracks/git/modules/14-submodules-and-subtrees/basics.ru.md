---
title: "Подмодули и subtree: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 14-submodules-and-subtrees
part: 3
tags: [git, submodule, subtree, gitlink, dependencies, monorepo]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Подмодули и subtree: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены на Git 2.53 (контейнер Ubuntu 26.04), «сервером» служит локальный каталог.

## Добавить подмодуль

```console
$ git submodule add /tmp/lib vendor/lib
Cloning into '/tmp/app/vendor/lib'...
fatal: transport 'file' not allowed
fatal: clone of '/tmp/lib' into submodule path '/tmp/app/vendor/lib' failed
$ git -c protocol.file.allow=always submodule add -q /tmp/lib vendor/lib   # a local path needs an explicit allow
$ git commit -qm "add lib"
$ cat .gitmodules
[submodule "vendor/lib"]
	path = vendor/lib
	url = /tmp/lib
$ git submodule status
 630c0c0087cc1a6c8447deea19207a2f0a345a4d vendor/lib (heads/main)
$ git ls-tree HEAD
100644 blob 3ad7f743a14c15e949e06d79495ec884d985dfe4	.gitmodules
100644 blob b80f0bd60822d4fa4893de455958ef32f6c521bf	app.txt
040000 tree 6eaa26b4e4f0407e189d675818b5999955deba3d	vendor
```

- `submodule add URL путь` клонирует репозиторий в `vendor/lib`, создаёт `.gitmodules` и записывает в индекс указатель на коммит.
- Начиная с Git 2.38.1 транспорт `file` для подмодулей запрещён по умолчанию из соображений безопасности; для локального пути в тестах его включают явно (`-c protocol.file.allow=always`). Для обычных адресов (`https://`, `ssh`) это не нужно.
- В дереве коммита `vendor/lib` — это не tree, а gitlink (режим `160000`, подробнее в [11 · Внутреннее устройство](../11-internals/expert.ru.md)).
- Результат нужно закоммитить: `.gitmodules` и указатель — часть вашего коммита.

## Клонировать проект с подмодулями

```console
$ git clone -q app clone && cd clone
$ ls vendor/lib | wc -l                            # an ordinary clone leaves the folder empty
0
$ git submodule status
-5e849434d9ed730e30b4be03d66e1f3f98cf1e28 vendor/lib
$ git submodule update --init -q
$ ls vendor/lib
lib.txt
$ git clone -q --recurse-submodules app clone2     # or immediately in one command
$ ls clone2/vendor/lib
lib.txt
```

- Обычный `git clone` создаёт пустую папку `vendor/lib`.
- `git submodule update --init` скачивает подмодуль на тот коммит, который записан в родителе.
- `git clone --recurse-submodules` делает всё сразу.

## Обновить подмодуль

```console
$ git -C vendor/lib pull -q origin main            # the library got a new commit
$ git status --short
 M vendor/lib
$ git diff --submodule
Submodule vendor/lib 630c0c0..5e84943:
  > lib v2
$ git add vendor/lib && git commit -qm "bump lib"  # the super-project now records the new commit
```

- После `pull` в подмодуле родитель видит изменение (`M vendor/lib`).
- `git diff --submodule` показывает коммиты, которые появились.
- Новый указатель попадает в репозиторий только после `add` и `commit` в родителе: коллеги получат его вместе с `git pull` и `git submodule update`.

Подтянуть последнюю версию отслеживаемой ветки без захода в папку:

```console
$ git submodule update --remote -q                 # move to the tip of the tracked branch
$ git submodule status
 5e849434d9ed730e30b4be03d66e1f3f98cf1e28 vendor/lib (heads/main)
```

## Ошибки новичка

- ❌ Склонировать проект и удивляться пустой папке → ✅ `--recurse-submodules` или `submodule update --init`.
- ❌ Закоммитить в родителе новый указатель, но не отправить коммит самого подмодуля → ✅ сначала `push` в подмодуле (поможет `push.recurseSubmodules=check`).
- ❌ Редактировать файлы подмодуля как обычные → ✅ это отдельный репозиторий: у него свои `status`, `commit`, `push`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Удалённые репозитории](../03-remotes/basics.ru.md)

## Источники

- [git-submodule](https://git-scm.com/docs/git-submodule)
- [gitsubmodules](https://git-scm.com/docs/gitsubmodules)
- [gitmodules](https://git-scm.com/docs/gitmodules)
- [Pro Git: Submodules](https://git-scm.com/book/en/v2/Git-Tools-Submodules)
