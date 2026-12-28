---
title: "Восстановление и bisect: продвинутая теория"
lang: ru
track: git
kind: module
doc: advanced
slug: 09-recovery-and-bisect
part: 2
tags: [git, reflog, recovery, bisect, fsck, regression, gc]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Восстановление и bisect: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## Автоматический bisect

Когда «хорошо/плохо» проверяется командой, `bisect run` делает всё сам:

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

Код возврата скрипта: `0` — коммит хороший, `1…127` кроме `125` — плохой, `125` — пропустить (не собирается), больше `127` — прервать bisect. Скрипт должен ложиться **вне** отслеживаемых файлов или быть в `PATH`, иначе он исчезнет при переключении коммитов.

### Свои термины

```console
$ git bisect start --term-old=fast --term-new=slow
$ git bisect slow HEAD
$ git bisect fast HEAD~7
Bisecting: 3 revisions left to test after this (roughly 2 steps)
[e6fb8b667004152bc931043bcccf9028d770b952] Change 4
```

Для вопросов вроде «когда стало медленнее» термины `old/new` (или собственные) понятнее, чем `good/bad`.

### Прервать, повторить, пропустить

- `git bisect skip` — коммит нельзя проверить (не собирается); Git выберет соседний.
- `git bisect log > файл` и `git bisect replay файл` — сохранить и повторить сессию.
- `git bisect visualize` (`view`) — показать оставшиеся подозреваемые.
- `git bisect start -- путь` — учитывать только коммиты, меняющие путь.

## Поиск потерянных объектов: fsck

```console
$ echo orphan > o && git add o && git reset --hard
HEAD is now at 212be0d Change 8
$ git fsck --lost-found | head -2     # the staged file survives as a dangling blob
dangling blob 029e05d8c5005f4eb93c355e7e704c7cebc8fe3f
dangling commit d0a9a8dbf90f01caa48ccaa4023c359678ce7912
```

`git fsck --lost-found` перечисляет объекты, на которые никто не ссылается: dangling blob — добавленный в индекс файл, чей коммит так и не был создан; dangling commit — отброшенный коммит. Они же попадают в `.git/lost-found`. Содержимое: `git show <хеш>`.

## Откат неудачного rebase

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

В reflog запись перед `rebase (start)` — положение до rebase. Обычно проще `git reset --hard ORIG_HEAD` сразу после операции.

## Другие сценарии

| Потеряно | Как вернуть |
|---|---|
| Удалённая ветка | `git branch имя <хеш из reflog>` |
| Амендированный коммит | `git reflog`, запись `commit (amend)` до правки |
| Сброшенный stash | `git fsck --unreachable`, `git stash store` (модуль 07) |
| Файл, удалённый в старом коммите | `git log --diff-filter=D -- файл`, затем `git checkout <коммит>^ -- файл` |
| Слияние в неудачную сторону | `git reset --hard ORIG_HEAD` |

## Лучшие практики

- Перед рискованной операцией — временная ветка: `git branch backup`.
- Тестируйте `bisect run` на заведомо плохом и хорошем коммитах до запуска.
- Для воспроизводимости вынесите проверку в отдельный скрипт.
- Не полагайтесь на reflog как на резервную копию: срок хранения ограничен, а сервер её не хранит.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [06 · Rebase](../06-rebase/advanced.ru.md)

## Источники

- [git-bisect: bisect run, exit codes](https://git-scm.com/docs/git-bisect)
- [git-fsck](https://git-scm.com/docs/git-fsck)
- [Fully automated bisecting](https://git-scm.com/docs/git-bisect#_bisect_run)
