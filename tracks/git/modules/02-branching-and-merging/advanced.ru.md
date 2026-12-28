---
title: "Ветки и слияния: продвинутая теория"
lang: ru
track: git
kind: module
doc: advanced
slug: 02-branching-and-merging
part: 1
tags: [git, branching, merge, merge-conflict, fast-forward]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Ветки и слияния: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Код:** [`examples/03-conflict.sh`](code/examples/03-conflict.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

## Коммит слияния

```console
$ # "Add search" committed on branch search, "Add docs" on main
$ git merge --no-edit search
Merge made by the 'ort' strategy.
 search.txt | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 search.txt
$ git log --oneline --graph
*   3cb0fa7 Merge branch 'search'
|\
| * 13231f6 Add search
* | ede722a Add docs
|/
* 907322b Add login
* 25ecb04 Initial
```

Обе ветки ушли вперёд, поэтому появился коммит с двумя родителями. `--no-ff` создаёт его даже там, где можно было перемотать; `--ff-only`, наоборот, отказывается сливать, если нужна не перемотка:

```console
$ git merge --ff-only f3
hint: Diverging branches can't be fast-forwarded, you need to either:
...
fatal: Not possible to fast-forward, aborting.
```

## Конфликты

```console
$ # branch green sets color = green, main sets color = red
$ git merge green
Auto-merging app.cfg
CONFLICT (content): Merge conflict in app.cfg
Automatic merge failed; fix conflicts and then commit the result.
$ git status --short
UU app.cfg
$ cat app.cfg
title
<<<<<<< HEAD
color = red
=======
color = green
>>>>>>> green
end
```

Между `<<<<<<<` и `=======` — ваша сторона (`HEAD`), ниже — вливаемая. Порядок действий: отредактировать файл, убрать маркеры, `git add`, `git commit`.

```console
$ printf "title\ncolor = teal\nend\n" > app.cfg && git add app.cfg && git commit --no-edit
[main eea6bc4] Merge branch 'green'
```

Передумали — `git merge --abort`. Полезнее стиль `zdiff3`: он показывает ещё и общего предка, то есть что каждая сторона изменила.

```console
$ git config merge.conflictStyle zdiff3; git merge --abort; git merge green >/dev/null; cat app.cfg
title
<<<<<<< HEAD
color = red
||||||| 3cb0fa7
color = blue
=======
color = green
>>>>>>> green
end
```

## Squash

```console
$ git merge --squash f3 && git status --short
Automatic merge went well; stopped before committing as requested
Squash commit -- not updating HEAD
A  three.txt
$ git commit -qm "Squash three"
$ git branch -d f3
error: the branch 'f3' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D f3'
hint: Disable this message with "git config set advice.forceDeleteBranch false"
$ git cat-file -p HEAD | grep -c ^parent
1
```

Все изменения ветки стали одним обычным коммитом с одним родителем. Git не знает, что ветка влита, поэтому `-d` отказывается.

## Detached HEAD

```console
$ git switch --detach HEAD~1
HEAD is now at ebf8c46 Use red
$ echo exp > exp.txt; git add .; git commit -qm "Experiment"
$ git switch main
Warning: you are leaving 1 commit behind, not connected to
any of your branches:

  6565e5e Experiment

If you want to keep it by creating a new branch, this may be a good time
to do so with:

 git branch <new-branch-name> 6565e5e

Switched to branch 'main'
```

Без ветки коммит рано или поздно удалит сборщик мусора. Спасти его: `git branch experiment 6565e5e`.

## Лучшие практики

- Короткие ветки и частое подтягивание основной.
- После разрешения конфликта запускайте тесты: текстовое слияние не гарантирует рабочий код.
- `git branch --merged` покажет, что можно удалить.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [CI/CD: проверки перед слиянием](../../../cicd/modules/09-quality-gates/overview.ru.md)

## Источники

- [git-merge](https://git-scm.com/docs/git-merge)
- [merge.conflictStyle](https://git-scm.com/docs/git-config#Documentation/git-config.txt-mergeconflictStyle)
- [Pro Git: Advanced Merging](https://git-scm.com/book/en/v2/Git-Tools-Advanced-Merging)
