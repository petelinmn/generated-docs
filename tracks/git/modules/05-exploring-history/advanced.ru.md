---
title: "Изучение истории: продвинутая теория"
lang: ru
track: git
kind: module
doc: advanced
slug: 05-exploring-history
part: 1
tags: [git, log, diff, blame, pickaxe, history, revision]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Изучение истории: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## Поиск по содержимому: «кирка»

```console
$ git log -S"b - a" --oneline       # the number of occurrences of the string changed
d0307ba Fix sub order
17b143d Refactor sub
$ git log -G"return a - b" --oneline # a changed line matches the regex
d0307ba Fix sub order
17b143d Refactor sub
c3ddf89 Add sub
```

- `-S"строка"` — коммиты, в которых **число вхождений** строки изменилось (появилась, исчезла). Перенос строки внутри файла не считается.
- `-G"regex"` — коммиты, где изменилась строка, подходящая под регулярное выражение, даже если число вхождений то же. Поэтому нашёлся и коммит «Add sub».
- `--pickaxe-regex` включает regex для `-S`.

## История файла и функции

```console
$ git log --oneline -- math_ops.py          # stops at the rename
536a68b Rename calc
$ git log --follow --oneline -- math_ops.py # follows it
536a68b Rename calc
d0307ba Fix sub order
17b143d Refactor sub
c3ddf89 Add sub
f25ee94 Add calc
```

```console
$ git log -L:sub:math_ops.py --oneline
d0307ba Fix sub order

diff --git a/calc.py b/calc.py
--- a/calc.py
+++ b/calc.py
@@ -4,2 +4,2 @@
 def sub(a, b):
-    return b - a
+    return a - b
17b143d Refactor sub

diff --git a/calc.py b/calc.py
--- a/calc.py
+++ b/calc.py
@@ -4,2 +4,2 @@
 def sub(a, b):
-    return a - b
+    return b - a
c3ddf89 Add sub

diff --git a/calc.py b/calc.py
--- a/calc.py
+++ b/calc.py
@@ -3,0 +4,2 @@
+def sub(a, b):
+    return a - b
```

`-L:функция:файл` (или `-L начало,конец:файл`) показывает историю только этого куска кода. Git находит границы функции по языку файла; для своих языков помогает `.gitattributes` (`diff=…`).

## blame: кто и когда

```console
$ git blame math_ops.py
^f25ee94 calc.py (Ann 2026-12-11 11:00:00 +0000 1) def add(a, b):
^f25ee94 calc.py (Ann 2026-12-11 11:00:00 +0000 2)     return a + b
c3ddf895 calc.py (Bob 2026-12-11 12:00:00 +0000 3)
c3ddf895 calc.py (Bob 2026-12-11 12:00:00 +0000 4) def sub(a, b):
d0307ba0 calc.py (Ann 2026-12-11 15:00:00 +0000 5)     return a - b
```

Столбец с именем файла показывает, откуда строка пришла: `blame` следует за переименованием сам. Символ `^` перед хешем — коммит, с которого начинается история.

### Реформатирование перекрывает источник

```console
$ git blame -s a.txt | head -2       # the "Reindent" commit owns every line
919b9d8d 1)     one
919b9d8d 2)     two
$ git blame -ws a.txt | head -2      # -w ignores whitespace changes
^2970de7 1)     one
^2970de7 2)     two
$ git blame -s --ignore-rev 919b9d8 a.txt | head -2
^2970de7 1)     one
^2970de7 2)     two
$ echo 919b9d8… > .git-blame-ignore-revs
$ git -c blame.ignoreRevsFile=.git-blame-ignore-revs blame -s a.txt | head -2
^2970de7 1)     one
^2970de7 2)     two
```

Для всей команды список «шумных» коммитов кладут в файл `.git-blame-ignore-revs` и подключают `git config blame.ignoreRevsFile .git-blame-ignore-revs`; GitHub использует файл с этим именем автоматически.

### Перенесённый код

```console
$ git blame -s new.py                # new.py was created in "Move helpers"
3dd7f423 1) def compute_total(items):
3dd7f423 2)     return sum(i.price for i in items)
3dd7f423 3) # moved
$ git blame -s -C new.py             # look for copies in files changed in the same commit
^14f6227 old.py 1) def compute_total(items):
^14f6227 old.py 2)     return sum(i.price for i in items)
3dd7f423 new.py 3) # moved
```

`-C` ищет копии в файлах, изменённых в том же коммите; `-C -C` — в коммите, создавшем файл; `-C -C -C` — в любых коммитах. `-M` ловит перемещения внутри файла. У `-M` порог совпадения по умолчанию — 20 буквенно-цифровых символов, у `-C` — 40; короткие строки не распознаются, порог задаётся числом (`-C20`).

## Поиск по файлам: grep

```console
$ git grep -n return                 # in the working tree
math_ops.py:2:    return a + b
math_ops.py:5:    return a - b
$ git grep -n return HEAD~3 -- '*.py'   # in an older commit
HEAD~3:math_ops.py:2:    return a + b
HEAD~3:math_ops.py:5:    return a - b
```

`git grep` быстрее обычного `grep -r`, ищет только по отслеживаемым файлам и умеет искать в любом коммите.

## Удалённые файлы

```console
$ git log --diff-filter=D --name-only --format=%s
Rm

README.md
$ git log --oneline -- README.md      # also shows the deletion
136eebb Rm
caa5c1f Add readme
```

`--diff-filter=D` оставляет коммиты, удалившие файлы (`A` — добавившие, `M` — изменившие, `R` — переименовавшие).

## Статистика

```console
$ git shortlog -sn HEAD
     5	Ann
     2	Bob
     1	Cid
$ git shortlog -sn                    # no tty and no revision: it waits on stdin
```

## Лучшие практики

- Сначала `git log --oneline --graph --all`, потом детали.
- Для ревью ветки — `git diff main...feature` и `git log main..feature`.
- Формат коммита с осмысленной темой делает `--grep` и `--oneline` полезными.
- Заведите `.git-blame-ignore-revs` после массового форматирования.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [04 · Отмена изменений](../04-undoing-changes/advanced.ru.md)

## Источники

- [git-log: -S, -G, -L](https://git-scm.com/docs/git-log)
- [git-blame](https://git-scm.com/docs/git-blame)
- [git-grep](https://git-scm.com/docs/git-grep)
- [git-shortlog](https://git-scm.com/docs/git-shortlog)
