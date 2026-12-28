---
title: "Отмена изменений: продвинутая теория"
lang: ru
track: git
kind: module
doc: advanced
slug: 04-undoing-changes
part: 1
tags: [git, restore, reset, revert, clean, undo, reflog]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Отмена изменений: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## Страховка: reflog и ORIG_HEAD

`reset --hard` стирает правки, но не коммиты: ветка просто перестаёт на них указывать, а журнал `reflog` помнит, где была `HEAD`.

```console
$ git reflog | head -4
c3b8f84 HEAD@{0}: reset: moving to HEAD~1
912b11d HEAD@{1}: commit: Three
c3b8f84 HEAD@{2}: reset: moving to HEAD~1
111e75a HEAD@{3}: commit: Three
$ git reset --hard HEAD@{1}         # undo the undo
HEAD is now at 912b11d Three
```

После опасной команды (`reset`, `merge`, `rebase`) Git сохраняет прежнее положение в `ORIG_HEAD`:

```console
$ git reset -q --hard HEAD~1
$ git rev-parse --short ORIG_HEAD   # where HEAD was before the reset
55043ff
$ git reset -q --hard ORIG_HEAD     # back
```

Записи reflog хранятся по умолчанию 90 дней (достижимые) и 30 дней (недостижимые). Подробнее о поиске потерянного — в модуле о восстановлении.

## Отмена слияния

Коммит слияния имеет два родителя, поэтому `revert` должен знать, какую линию оставить:

```console
$ git revert HEAD                   # HEAD is a merge commit
error: commit cadd74ef596d0d5ec0c8c6fb1bfa8cddf27f89ed is a merge but no -m option was given.
fatal: revert failed
$ git revert -m 1 HEAD              # keep the first parent's line (main)
[main 55043ff] Revert "Merge branch 'f'"
```

`-m 1` — «оставить первого родителя», то есть ветку, в которую сливали.

### Ловушка повторного слияния

После `revert` слияния Git считает изменения ветки уже «учтёнными» и не вернёт их:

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

Чтобы вернуть ветку, отмените **сам откат** (`git revert` на коммит отката) — или перенесите коммиты ветки заново.

## Отмена нескольких коммитов

```console
$ git revert -n HEAD~2..HEAD        # -n: apply the changes, do not commit
$ git status -s
D  r2
D  r3
$ git commit -m "Revert R2 and R3"
$ git log --oneline | head -2
a3fe767 Revert R2 and R3
f5d371e R3
```

`-n` (`--no-commit`) накапливает обратные изменения в индексе, и вы делаете один итоговый коммит. Без `-n` на каждый отменяемый коммит будет свой коммит отката.

## Конфликты при откате

Если позднее коммит правил те же строки, откат конфликтует, как слияние:

```console
$ git revert HEAD~1 --no-edit       # a later commit touched the same line
Auto-merging w.txt
CONFLICT (content): Merge conflict in w.txt
error: could not revert b8031dd... W2
hint: After resolving the conflicts, mark them with
$ git status -sb | head -2
## main
UU w.txt
$ git revert --abort                # back to the state before the revert
```

Решите конфликт, `git add` и `git revert --continue`, либо `--abort` (`--skip` пропускает текущий коммит в диапазоне).

## Что не вернуть

- Правки, которые не были в индексе или коммите, `restore` и `reset --hard` стирают окончательно.
- Файлы, удалённые `git clean`, не попадают ни в корзину, ни в историю.
- Если файл **был добавлен в индекс** (`git add`), его содержимое лежит в репозитории, и его можно найти:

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

## Лучшие практики

- Перед рискованной командой: `git status`, при необходимости `git stash -u` или временная ветка.
- Опубликованное исправляйте `revert`; переписывайте только локальное.
- Откат слияния сопровождайте записью, когда ветку вернут.
- `git clean -n` и `git clean -i` вместо слепого `-f`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [03 · Удалённые репозитории](../03-remotes/advanced.ru.md)

## Источники

- [git-revert](https://git-scm.com/docs/git-revert)
- [Revert a faulty merge (howto)](https://git-scm.com/docs/howto/revert-a-faulty-merge)
- [git-reflog](https://git-scm.com/docs/git-reflog)
- [git-fsck](https://git-scm.com/docs/git-fsck)
