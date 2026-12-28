---
title: "Подмодули и subtree: продвинутая теория"
lang: ru
track: git
kind: module
doc: advanced
slug: 14-submodules-and-subtrees
part: 3
tags: [git, submodule, subtree, gitlink, dependencies, monorepo]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Подмодули и subtree: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## Работа внутри подмодуля

```console
$ git submodule foreach 'echo "$name $sha1 $(git log -1 --format=%s)"'
Entering 'vendor/lib'
vendor/lib 630c0c0087cc1a6c8447deea19207a2f0a345a4d lib v1
$ echo x >> vendor/lib/lib.txt && git status --short
 m vendor/lib
$ git -C vendor/lib commit -q --allow-empty -m "local"   # a commit inside the submodule
$ git status --short
 M vendor/lib
$ git submodule status
+ef6198378c657b3b2bcf7f3b9f39467603c248a9 vendor/lib (heads/main)
$ git config push.recurseSubmodules check          # refuse to push if the submodule commit is unpublished
$ git config push.recurseSubmodules
check
```

- `submodule foreach` выполняет команду в каждом подмодуле (доступны `$name`, `$sha1`, `$path`).
- `m` (строчная) в `status` — внутри подмодуля есть незакоммиченные изменения; `M` — указатель изменился.
- Знак `+` в `submodule status` — подмодуль на другом коммите, чем записано в родителе.
- `push.recurseSubmodules=check` отказывается отправлять родитель, если коммит подмодуля не опубликован.

## Отсоединённый HEAD

```console
$ git -C vendor/lib branch --show-current           # prints an empty line: HEAD is detached
$ git -C vendor/lib rev-parse --short HEAD
5e84943
$ git -C vendor/lib checkout -q --detach && git -C vendor/lib commit -q --allow-empty -m "detached work"
$ git submodule update -f
Submodule path 'vendor/lib': checked out '630c0c0087cc1a6c8447deea19207a2f0a345a4d'
$ git -C vendor/lib reflog | head -3               # the work survives only in the reflog
630c0c0 HEAD@{0}: checkout: moving from fc15fefdf5b31b354610887f0ca792983a1703ba to 630c0c0087cc1a6c8447deea19207a2f0a345a4d
fc15fef HEAD@{1}: commit: detached work
ef61983 HEAD@{2}: checkout: moving from main to HEAD
```

`submodule update` переключает подмодуль на записанный коммит в режиме detached HEAD. Коммиты, сделанные в этом состоянии, никто не держит: после `update -f` они остались только в reflog (см. [09 · Восстановление](../09-recovery-and-bisect/basics.ru.md)). Перед работой перейдите на ветку: `git -C vendor/lib switch main`.

## Удалить подмодуль

```console
$ git submodule deinit -f vendor/lib
Cleared directory 'vendor/lib'
Submodule 'vendor/lib' (/tmp/lib) unregistered for path 'vendor/lib'
$ git rm -q -f vendor/lib
$ ls .git/modules                                  # the module's repository is still here
vendor
$ rm -rf .git/modules/vendor/lib                   # remove it by hand for a clean state
```

Папка `.git/modules/…` остаётся: если позже добавить подмодуль с тем же путём, Git может повторно использовать старый репозиторий.

## Subtree

`git subtree` (поставляется в составе Git; в контейнере лаборатории он был доступен) копирует чужой репозиторий в каталог вашего:

```console
$ git subtree add --prefix=lib /tmp/lib main --squash | tail -1
Added dir 'lib'
$ ls lib
lib.txt
$ git log --oneline
482737f Merge commit 'b5e17a679c963ef491bdbd2709aa8c54e48c5d46' as 'lib'
762deff mono
b5e17a6 Squashed 'lib/' content from commit 5e84943
$ git subtree pull --prefix=lib /tmp/lib main --squash | tail -1   # after "lib v3" appeared upstream
 1 file changed, 1 insertion(+), 1 deletion(-)
$ cat lib/lib.txt
v3
```

- `--squash` сворачивает историю библиотеки в один коммит; без него история попадёт целиком.
- `subtree pull` обновляет каталог, `subtree push` отправляет изменения обратно в исходный репозиторий.
- Клонирование не требует дополнительных шагов: код лежит в обычных файлах.

## Лучшие практики

- Фиксируйте подмодули на тегах или проверенных коммитах и обновляйте осознанно.
- В CI клонируйте с `--recurse-submodules` (и не забывайте про `--depth` и `--filter`, см. [13 · Большие репозитории](../13-large-repositories/basics.ru.md)).
- Если разработчики часто меняют и подмодуль, и родителя, рассмотрите монорепозиторий.
- Для зависимостей, у которых есть пакеты, используйте менеджер пакетов.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [11 · Внутреннее устройство](../11-internals/advanced.ru.md)

## Источники

- [git-submodule: foreach, update, deinit](https://git-scm.com/docs/git-submodule)
- [git-config: submodule.\*, push.recurseSubmodules](https://git-scm.com/docs/git-config)
- [git-subtree (contrib)](https://github.com/git/git/blob/master/contrib/subtree/git-subtree.adoc)
- [Pro Git: Submodules](https://git-scm.com/book/en/v2/Git-Tools-Submodules)
