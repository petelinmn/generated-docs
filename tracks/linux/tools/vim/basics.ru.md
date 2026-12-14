---
title: "Vim: базовая теория"
lang: ru
track: linux
kind: library
doc: basics
slug: vim
part: 1
tags: [vim, editor, modal-editing]
versions: "Vim 9 (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Vim: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Чтобы показать настоящие результаты без интерактивного терминала, команды из нажатий клавиш выполняются в режиме Ex (`-es`) небольшим помощником `vi-run`. Интерактивно вы набираете то же самое: например, `normal! ggdw` означает клавиши `g g d w`.

## Режимы, сохранение и выход

```console
$ vim --version | head -1 | cut -c1-40
VIM - Vi IMproved 9.1 (2024 Jan 02, comp
```

Помощник для примеров:

```sh
#!/bin/sh
# apply normal-mode keys / ex commands to a file without a terminal: vi-run FILE COMMAND...
f=$1; shift
n=$#
for c in "$@"; do set -- "$@" -c "$c"; done
shift $n
vim -Nu NONE -i NONE -es "$@" -c 'wq' "$f" < /dev/null
```

| Действие | Клавиши |
|---|---|
| В режим вставки: перед курсором, после, новой строкой ниже, выше | `i`, `a`, `o`, `O` |
| Назад в normal | `Esc` |
| Сохранить; выйти; то и другое | `:w`, `:q`, `:wq` (или `ZZ`) |
| Выйти без сохранения | `:q!` |
| Отменить, повторить отмену | `u`, `Ctrl+r` |

Вставка строк в начало и конец файла (`gg` — начало, `G` — конец):

```console
$ printf '%s\n' 'alpha' 'beta' 'gamma' > f.txt
$ vi-run f.txt 'normal! ggOfirst line' 'normal! Gonew last line'
$ cat f.txt
first line
alpha
beta
gamma
new last line
```

## Движение

| Клавиши | Куда |
|---|---|
| `h j k l` | влево, вниз, вверх, вправо |
| `w`, `b`, `e` | по словам |
| `0`, `^`, `$` | начало строки, первый непробел, конец |
| `gg`, `G`, `42G` | начало, конец файла, строка 42 |
| `f x`, `t x` | до символа `x` в строке |
| `/слово`, `n`, `N` | поиск, следующее, предыдущее |
| `Ctrl+d`, `Ctrl+u` | на полэкрана |

## Удаление, копирование, вставка

`d` удаляет, `y` копирует, `p` вставляет; удвоенный оператор действует на строку.

```console
$ printf '%s\n' 'one two three' 'delete me' 'keep me' > f.txt
$ vi-run f.txt 'normal! ggdw' 'normal! jdd' 'normal! ggyyp'
$ cat f.txt
two three
two three
keep me
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Обработка текста](../../modules/05-text-processing/overview.ru.md)
- [01 · Установка и окружение](../../modules/01-setup/overview.ru.md)

## Источники

- [Vim: motion](https://vimhelp.org/motion.txt.html)
- [Vim: change (substitute, operators)](https://vimhelp.org/change.txt.html)
- [Vim: recording and macros](https://vimhelp.org/repeat.txt.html)
- [Vim: Ex mode and -es](https://vimhelp.org/starting.txt.html)
- [Vim user manual](https://vimhelp.org/usr_toc.txt.html)
