---
title: "Упражнения: Восстановление и bisect"
lang: ru
track: git
kind: module
doc: exercises
slug: 09-recovery-and-bisect
part: 2
tags: [git, reflog, recovery, bisect, fsck, regression, gc]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Упражнения: Восстановление и bisect

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Вернуть ветку

**Задача:** ветка `feature` с двумя коммитами удалена `git branch -D`. Верните её.

**Ожидаемый результат:** `git log --oneline feature` показывает оба коммита.

<details><summary>Подсказка</summary>

Хеш последнего коммита есть в reflog.

</details>

<details><summary>Решение</summary>

```console
$ git branch -D feature
Deleted branch feature (was d0a9a8d).
$ git reflog | head -4
ac31c85 HEAD@{0}: checkout: moving from feature to main
d0a9a8d HEAD@{1}: commit: F2
6d2a086 HEAD@{2}: commit: F1
ac31c85 HEAD@{3}: checkout: moving from main to feature
$ git branch feature HEAD@{1}         # the tip is in the reflog
$ git log --oneline feature
d0a9a8d F2
6d2a086 F1
ac31c85 Base
```

</details>

## 2. 🟡 Отменить reset

**Задача:** после `git reset --hard HEAD~2` верните коммиты.

**Ожидаемый результат:** история прежняя.

<details><summary>Подсказка</summary>

`HEAD@{1}`.

</details>

<details><summary>Решение</summary>

```console
$ git reset --hard HEAD~2
HEAD is now at ac31c85 Base
$ git reflog -4
ac31c85 HEAD@{0}: reset: moving to HEAD~2
dda292b HEAD@{1}: commit: F3
6d2a086 HEAD@{2}: checkout: moving from main to feature
ac31c85 HEAD@{3}: checkout: moving from feature to main
$ git reset --hard HEAD@{1}
HEAD is now at dda292b F3
```

</details>

## 3. 🟡 Найти сломавший коммит

**Задача:** в истории из восьми коммитов с некоторого момента появился файл `bug`. Найдите первый такой коммит вручную.

**Ожидаемый результат:** `Change 6` — первый плохой.

<details><summary>Подсказка</summary>

`bisect start`, `bad`, `good`, затем отвечайте по очереди.

</details>

<details><summary>Решение</summary>

```console
$ git log --oneline
212be0d Change 8
eecc010 Change 7
830a32d Change 6
2fd60dd Change 5
e6fb8b6 Change 4
08f6a0a Change 3
3269678 Change 2
47bf19b Change 1
ac31c85 Base
$ git bisect start
$ git bisect bad HEAD
$ git bisect good HEAD~7              # Change 1 still worked
Bisecting: 3 revisions left to test after this (roughly 2 steps)
[e6fb8b667004152bc931043bcccf9028d770b952] Change 4
$ git bisect good                     # after testing Change 4
Bisecting: 1 revision left to test after this (roughly 1 step)
[830a32db9c6058f0706bf9bfeccccc40b420e01d] Change 6
$ git bisect bad
Bisecting: 0 revisions left to test after this (roughly 0 steps)
[2fd60ddf8d458ce122fb375a50b01106effdffa9] Change 5
$ git bisect log | grep -v "^#"
git bisect start
git bisect bad 212be0dfa12c02e35ce193df8e2a86cf3100044f
git bisect good 47bf19bfec79d30a0dc3d66dca877c21375abbc1
git bisect good e6fb8b667004152bc931043bcccf9028d770b952
git bisect bad 830a32db9c6058f0706bf9bfeccccc40b420e01d
$ git bisect reset                    # return to where you were
Switched to branch 'main'
```

</details>

## 4. 🔴 Автоматический поиск

**Задача:** повторите поиск автоматически скриптом, который падает, если файл `bug` существует.

**Ожидаемый результат:** тот же коммит, три запуска скрипта.

<details><summary>Подсказка</summary>

`bisect run`.

</details>

<details><summary>Решение</summary>

```console
$ cat test.sh
#!/bin/sh
! [ -f bug ]
$ git bisect start HEAD HEAD~7
Bisecting: 3 revisions left to test after this (roughly 2 steps)
[e6fb8b667004152bc931043bcccf9028d770b952] Change 4
$ git bisect run ./test.sh
running './test.sh'
Bisecting: 1 revision left to test after this (roughly 1 step)
[830a32db9c6058f0706bf9bfeccccc40b420e01d] Change 6
running './test.sh'
Bisecting: 0 revisions left to test after this (roughly 0 steps)
[2fd60ddf8d458ce122fb375a50b01106effdffa9] Change 5
running './test.sh'
830a32db9c6058f0706bf9bfeccccc40b420e01d is the first bad commit
commit 830a32db9c6058f0706bf9bfeccccc40b420e01d
Author: Ann <ann@example.com>
Date:   Thu Dec 10 11:40:00 2026 +0000

    Change 6

 bug | 1 +
 ver | 2 +-
 2 files changed, 2 insertions(+), 1 deletion(-)
 create mode 100644 bug
bisect found first bad commit
```

</details>

## 5. 🔴 Испорченный rebase

**Задача:** интерактивный rebase случайно отбросил все коммиты ветки `work`. Верните её.

**Ожидаемый результат:** `work` указывает на прежний кончик.

<details><summary>Подсказка</summary>

Запись в reflog перед `rebase (start)`.

</details>

<details><summary>Решение</summary>

```console
$ # an interactive rebase where all lines were changed to "drop"
$ git log --oneline -3
2e2a4ce M
212be0d Change 8
eecc010 Change 7
$ git reflog -3
2e2a4ce HEAD@{0}: rebase (finish): returning to refs/heads/work
2e2a4ce HEAD@{1}: rebase (start): checkout main
64725a3 HEAD@{2}: checkout: moving from main to work
$ git reset --hard HEAD@{2}           # the entry just before "rebase (start)": 64725a3 is the old tip of work
```

</details>
