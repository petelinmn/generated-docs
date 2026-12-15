---
title: "Восстановление и bisect: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 09-recovery-and-bisect
part: 2
tags: [git, reflog, recovery, bisect, fsck, regression, gc]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Восстановление и bisect: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены на Git 2.53 в контейнере Ubuntu 26.04. Хеши у вас будут другими.

## reflog: журнал перемещений

Каждый раз, когда `HEAD` или ветка меняют положение (коммит, переключение, `reset`, `rebase`), Git записывает это в **reflog**. Журнал локален: на сервер он не отправляется.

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

`HEAD@{n}` — положение `HEAD` n перемещений назад. После `branch -D` коммиты остались в базе: достаточно создать ветку на нужный хеш.

## Вернуть коммит после reset --hard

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

Запись `HEAD@{1}: commit: F3` — состояние до сброса. `git reset --hard HEAD@{1}` возвращает ветку на неё.

## Журнал конкретной ветки

```console
$ git reflog show feature | head -3        # the journal of one branch
dda292b feature@{0}: reset: moving to HEAD@{1}
ac31c85 feature@{1}: reset: moving to HEAD~2
dda292b feature@{2}: commit: F3
$ git reflog --date=iso -1                 # with dates
dda292b HEAD@{2026-12-10 10:30:00 +0000}: reset: moving to HEAD@{1}
$ git log -g --format="%gd %gs" -2         # the reflog as a log
HEAD@{0} reset: moving to HEAD@{1}
HEAD@{1} reset: moving to HEAD~2
```

`git reflog show ветка` показывает только перемещения этой ветки, `--date=iso` — с датами, `git log -g` — как обычный `log`.

## bisect: найти коммит, сломавший код

Версия 5 из 8 работала, версия 8 нет. Вместо проверки по одной, `bisect` делит интервал пополам:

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

Три проверки вместо семи нашли первую плохую версию. `git bisect reset` вернёт вас на исходную ветку.

Алгоритм: известный «хороший» и известный «плохой» коммиты задают интервал; Git переключается на середину, вы проверяете и отвечаете `good` или `bad`, интервал сокращается вдвое.

## Что вернуть нельзя

- Незакоммиченные правки и не добавленные в индекс — например, после `reset --hard` или `restore`.
- Коммиты, у которых истёк срок хранения и которые уже собраны `git gc`.
- Чужие репозитории: свой reflog не покажет, что делал коллега.

## Ошибки новичка

- ❌ Паниковать после `reset --hard` → ✅ `git reflog` и `reset --hard HEAD@{1}`.
- ❌ Пытаться восстановить по `git log` → ✅ `git log` показывает только достижимое, нужен `reflog`.
- ❌ Забыть `git bisect reset` → ✅ вы останетесь в отсоединённом состоянии посреди истории.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Отмена изменений](../04-undoing-changes/basics.ru.md)

## Источники

- [Pro Git: Maintenance and Data Recovery](https://git-scm.com/book/en/v2/Git-Internals-Maintenance-and-Data-Recovery)
- [git-reflog](https://git-scm.com/docs/git-reflog)
- [git-bisect](https://git-scm.com/docs/git-bisect)
