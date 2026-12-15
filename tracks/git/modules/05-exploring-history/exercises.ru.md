---
title: "Упражнения: Изучение истории"
lang: ru
track: git
kind: module
doc: exercises
slug: 05-exploring-history
part: 1
tags: [git, log, diff, blame, pickaxe, history, revision]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Упражнения: Изучение истории

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Что делал Bob

**Задача:** выведите в одну строку каждый коммит Bob.

**Ожидаемый результат:** два коммита: `Refactor sub` и `Add sub`.

<details><summary>Подсказка</summary>

Фильтр по автору и компактный формат.

</details>

<details><summary>Решение</summary>

```console
$ git log --author=Bob --oneline
17b143d Refactor sub
c3ddf89 Add sub
```

</details>

## 2. 🟢 Что принесёт ветка

**Задача:** покажите коммиты и изменения ветки `f`, не включая то, что есть только в `main`.

**Ожидаемый результат:** один коммит `F` и diff с одним добавленным файлом.

<details><summary>Подсказка</summary>

Две точки в `log`, три в `diff`.

</details>

<details><summary>Решение</summary>

```console
$ git log --oneline main..f          # in f, not in main
94599d2 F
$ git log --oneline --left-right main...f   # in either, not in both
< d9724f4 M
> 94599d2 F
$ git diff main...f --stat           # changes of f since the common ancestor
 f | 1 +
 1 file changed, 1 insertion(+)
$ git diff main..f --stat            # the difference between the two tips
 f | 1 +
 m | 1 -
 2 files changed, 1 insertion(+), 1 deletion(-)
```

</details>

## 3. 🟡 Когда появилась строка

**Задача:** найдите коммит, в котором появилась строка `return b - a`, и коммит, где она исчезла.

**Ожидаемый результат:** оба коммита в выводе.

<details><summary>Подсказка</summary>

Кирка по тексту строки.

</details>

<details><summary>Решение</summary>

```console
$ git log -S"b - a" --oneline       # the number of occurrences of the string changed
d0307ba Fix sub order
17b143d Refactor sub
$ git log -G"return a - b" --oneline # a changed line matches the regex
d0307ba Fix sub order
17b143d Refactor sub
c3ddf89 Add sub
```

</details>

## 4. 🟡 История переименованного файла

**Задача:** выведите полную историю `math_ops.py`, включая время до переименования.

**Ожидаемый результат:** пять коммитов, последний — `Add calc`.

<details><summary>Подсказка</summary>

У `log` есть ключ следования за переименованием.

</details>

<details><summary>Решение</summary>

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

</details>

## 5. 🔴 Обойти форматирование

**Задача:** `git blame` приписывает все строки коммиту «Reindent». Покажите настоящий источник и сделайте так, чтобы команда пропускала этот коммит всегда.

**Ожидаемый результат:** blame указывает на «Add a».

<details><summary>Подсказка</summary>

`--ignore-rev` разово, `blame.ignoreRevsFile` постоянно.

</details>

<details><summary>Решение</summary>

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

</details>
