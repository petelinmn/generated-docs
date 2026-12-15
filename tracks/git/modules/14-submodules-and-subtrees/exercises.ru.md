---
title: "Упражнения: Подмодули и subtree"
lang: ru
track: git
kind: module
doc: exercises
slug: 14-submodules-and-subtrees
part: 3
tags: [git, submodule, subtree, gitlink, dependencies, monorepo]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Упражнения: Подмодули и subtree

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Подключить библиотеку

**Задача:** добавьте локальный репозиторий `lib` как подмодуль `vendor/lib` и закоммитьте.

**Ожидаемый результат:** `git submodule status` показывает коммит подмодуля; `.gitmodules` содержит путь и URL.

<details><summary>Подсказка</summary>

Для локального пути нужен `-c protocol.file.allow=always`.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. 🟡 Обновить зависимость

**Задача:** добавьте коммит в `lib` и обновите указатель в родителе.

**Ожидаемый результат:** `git diff --submodule` показывает новый коммит; после коммита родитель чист.

<details><summary>Подсказка</summary>

`git -C vendor/lib pull`, затем `git add vendor/lib`.

</details>

<details><summary>Решение</summary>

```console
$ git -C vendor/lib pull -q origin main            # the library got a new commit
$ git status --short
 M vendor/lib
$ git diff --submodule
Submodule vendor/lib 630c0c0..5e84943:
  > lib v2
$ git add vendor/lib && git commit -qm "bump lib"  # the super-project now records the new commit
```

</details>

## 3. 🟡 Клонировать с подмодулем

**Задача:** склонируйте родителя и получите содержимое подмодуля двумя способами.

**Ожидаемый результат:** сначала папка пуста, затем содержит `lib.txt`.

<details><summary>Подсказка</summary>

`submodule update --init` и `--recurse-submodules`.

</details>

<details><summary>Решение</summary>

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

</details>

## 4. 🔴 Потерянный коммит

**Задача:** сделайте коммит в подмодуле на detached HEAD, затем выполните `submodule update -f` и найдите коммит.

**Ожидаемый результат:** коммит виден только в reflog.

<details><summary>Подсказка</summary>

`git -C vendor/lib reflog`.

</details>

<details><summary>Решение</summary>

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

</details>

## 5. 🔴 Subtree вместо подмодуля

**Задача:** подключите `lib` как subtree и подтяните обновление.

**Ожидаемый результат:** каталог `lib` содержит последнюю версию, история короткая.

<details><summary>Подсказка</summary>

`git subtree add --prefix=lib URL main --squash`, затем `pull`.

</details>

<details><summary>Решение</summary>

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

</details>
