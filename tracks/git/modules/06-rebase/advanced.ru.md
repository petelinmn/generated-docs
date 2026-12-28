---
title: "Rebase: продвинутая теория"
lang: ru
track: git
kind: module
doc: advanced
slug: 06-rebase
part: 2
tags: [git, rebase, interactive-rebase, autosquash, history-rewriting]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Rebase: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## Интерактивный rebase

`git rebase -i main` открывает редактор со списком коммитов (от старого к новому) и командами:

```console
$ git rebase -i main                # the editor opens with this list
pick 2ae6a74 # Todo 1
pick 122d990 # Todo 2
pick eaac090 # Todo 3

# Commands:
# p, pick <commit> = use commit
# r, reword <commit> = use commit, but edit the commit message
# e, edit <commit> = use commit, but stop for amending
# s, squash <commit> = use commit, but meld into previous commit
# f, fixup [-C | -c] <commit> = like "squash" but keep only the previous
```

Заменяя слово `pick`, вы меняете судьбу коммита:

| Команда | Действие |
|---|---|
| `pick` | оставить |
| `reword` | оставить, изменить сообщение |
| `edit` | остановиться, чтобы поправить содержимое |
| `squash` | влить в предыдущий, объединив сообщения |
| `fixup` | влить в предыдущий, сообщение отбросить |
| `drop` | удалить |
| `exec` | выполнить команду |

Порядок строк — порядок коммитов: строки можно менять местами.

```console
$ # the list after editing (squash 2 into 1, drop 3, reword 4):
pick 311712f # Work 1
squash caf139f # Work 2
drop 55fb16e # Work 3
reword 8994f65 # Work 4
$ git log --oneline
db6ccc2 Work 4, reworded
ded19b3 Work 1
163d7c2 Base
```

Первые два коммита слились в один, третий исчез, у четвёртого новое сообщение.

## fixup и autosquash

Заметили опечатку в коммите трёхдневной давности? Сделайте коммит `git commit --fixup <хеш>` (или `--squash`): он получит тему `fixup! …`. Затем:

```console
$ git log --oneline | head -3
b78b033 fixup! Add a1
546d40f Add a2
be2c653 Add a1
$ GIT_SEQUENCE_EDITOR=true git rebase -i --autosquash main
Rebasing (2/3)Rebasing (3/3)Successfully rebased and updated refs/heads/ai.
$ git log --oneline | head -2
4587009 Add a2
6d86379 Add a1
$ cat a1                            # the fixup was folded into "Add a1"
1
1b
```

Git сам переставил `fixup!` под нужный коммит и влил. Включить навсегда: `git config --global rebase.autoSquash true`.

## --onto: перенос среза

```console
$ git log --oneline --graph base2..feat2    # feat2 grew out of dev, dev out of base2
* 9ab759e FEAT
* e1c4e46 D1
$ git rebase --onto main dev feat2          # take what is after dev and put it on main
Rebasing (1/1)Successfully rebased and updated refs/heads/feat2.
$ git log --oneline | head -2
7102225 FEAT
268b311 M3
```

`git rebase --onto НОВАЯ_ОСНОВА СТАРАЯ_ОСНОВА ВЕТКА`: коммиты между старой основой и веткой переносятся на новую. Так вынимают ветку из «чужой» ветки или переносят зависимую работу.

## Проверка каждого коммита: --exec

```console
$ git rebase main --exec 'test -f e3'    # a check after every commit
warning: execution failed: test -f e3
You can fix the problem, and then run

  git rebase --continue

$ git status -sb | head -1
## HEAD (no branch)
$ git rebase --abort
```

`--exec 'команда'` запускает команду после каждого коммита и останавливается, когда она падает. Так проверяют, что каждый коммит в серии собирается (`--exec 'make test'`).

## Редактирование: edit

Команда `edit` останавливает rebase на коммите: правьте файлы, `git add`, `git commit --amend` и `git rebase --continue`. Так делят коммит на два или меняют старый.

## Серия зависимых веток: --update-refs

```console
$ git log --oneline --graph     # s2 is stacked on s1, both on the old main
$ git rebase --update-refs main
Rebasing (1/3)Rebasing (2/3)Rebasing (3/3)Successfully rebased and updated refs/heads/s2.
Updated the following refs with --update-refs:
	refs/heads/s1
$ git log --oneline
136c49f S2
8f31f57 S1
628cba4 MM
e3acb82 Base
```

Когда `s2` вырос из `s1`, обычный rebase `s2` оставил бы `s1` на старом месте. С `--update-refs` Git передвигает и промежуточные ветки.

## Стратегии и уход за грязным деревом

```console
$ echo dirty >> x
$ git rebase main
error: cannot rebase: You have unstaged changes.
error: Please commit or stash them.
$ git -c rebase.autoStash=true rebase main
Applied autostash.
```

`rebase.autoStash=true` прячет правки на время rebase и возвращает их.

## После rebase опубликованной ветки

```console
$ git rebase main                   # ft was already pushed
Successfully rebased and updated refs/heads/ft.
$ git push
 ! [rejected]        ft -> ft (non-fast-forward)
error: failed to push some refs to '/tmp/tmp.3gSFwCamoc/srv.git'
hint: Updates were rejected because the tip of your current branch is behind
$ git push --force-with-lease
 + c6de840...2c3b0d9 ft -> ft (forced update)
```

Обычный `push` отклонён: история разошлась. Нужен `--force-with-lease`, и только на **вашей** ветке.

## Лучшие практики

- Rebase — локальная гигиена перед публикацией, не инструмент для общих веток.
- Перед сложным rebase запомните положение: `git branch backup` — или полагайтесь на reflog.
- Мелкие осмысленные коммиты, `fixup` вместо правки «задним числом».
- Если конфликтов слишком много — `--abort` и `merge`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [03 · Удалённые репозитории](../03-remotes/advanced.ru.md)

## Источники

- [git-rebase: interactive mode](https://git-scm.com/docs/git-rebase#_interactive_mode)
- [git-rebase: --onto, --update-refs](https://git-scm.com/docs/git-rebase)
- [git-commit: --fixup](https://git-scm.com/docs/git-commit)
