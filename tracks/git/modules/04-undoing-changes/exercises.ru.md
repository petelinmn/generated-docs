---
title: "Упражнения: Отмена изменений"
lang: ru
track: git
kind: module
doc: exercises
slug: 04-undoing-changes
part: 1
tags: [git, restore, reset, revert, clean, undo, reflog]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Упражнения: Отмена изменений

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Передумали добавлять файл

**Задача:** вы выполнили `git add a.txt b.txt`, но `b.txt` должен попасть в другой коммит. Уберите его из индекса, не потеряв правки.

**Ожидаемый результат:** `git status -s` показывает `M  a.txt` и ` M b.txt`.

<details><summary>Подсказка</summary>

`git restore` с ключом про индекс.

</details>

<details><summary>Решение</summary>

```console
$ git restore --staged b.txt
$ git status -s
M  a.txt
 M b.txt
```

</details>

## 2. 🟢 Вернуть последний коммит в индекс

**Задача:** последний коммит сделан слишком рано: верните его изменения в индекс, коммит удалите.

**Ожидаемый результат:** история короче на один коммит, файлы в индексе.

<details><summary>Подсказка</summary>

Режим `reset`, который не трогает ни индекс, ни каталог.

</details>

<details><summary>Решение</summary>

```console
$ git log --oneline
570d4b4 Three
c3b8f84 Two
57fe232 One
$ git reset --soft HEAD~1           # only the branch moves
$ git status -s
M  a.txt
 M b.txt
$ git reset HEAD~1                  # mixed (default): the branch and the index move
$ git status -s
 M a.txt
 M b.txt
$ git reset --hard HEAD~1           # everything moves; edits are gone
HEAD is now at c3b8f84 Two
```

</details>

## 3. 🟡 Откат слияния

**Задача:** вы слили `feature` в `main` и отправили. Отмените слияние без переписывания истории, затем верните ветку.

**Ожидаемый результат:** после отката `f.txt` исчезает, после второго отката возвращается.

<details><summary>Подсказка</summary>

`-m 1`, а потом откат отката.

</details>

<details><summary>Решение</summary>

```console
$ git revert HEAD                   # HEAD is a merge commit
error: commit cadd74ef596d0d5ec0c8c6fb1bfa8cddf27f89ed is a merge but no -m option was given.
fatal: revert failed
$ git revert -m 1 HEAD              # keep the first parent's line (main)
[main 55043ff] Revert "Merge branch 'f'"
```

```console
$ git revert -m 1 HEAD --no-edit
[main 2825f1c] Revert "Merge branch 'feature'"
$ git merge feature                 # bring the branch back
Already up to date.
$ ls
base.txt
m.txt
$ git revert HEAD --no-edit         # revert the revert instead
[main 68c6f15] Reapply "Merge branch 'feature'"
$ ls
base.txt
f.txt
m.txt
```

</details>

## 4. 🔴 Спасти правки после ошибки

**Задача:** вы выполнили `git add a.txt`, потом `git reset --hard`. Найдите потерянное содержимое.

**Ожидаемый результат:** вы вывели содержимое `a.txt`, которое было в индексе.

<details><summary>Подсказка</summary>

`git fsck` ищет объекты без ссылок.

</details>

<details><summary>Решение</summary>

```console
$ echo precious > a.txt; git add a.txt
$ git reset --hard
HEAD is now at b3fe701 One
$ cat a.txt
base
$ git fsck --lost-found
dangling blob fbbdf22a3483e250b1a1ffe75e0dab4e58d7af3c
$ git show fbbdf22
precious
```

</details>
