---
title: "Vim: basics"
lang: en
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

# Vim: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

To show real results without an interactive terminal, keystroke commands are run in Ex mode (`-es`) by a small `vi-run` helper. Interactively you type the same: for instance `normal! ggdw` means the keys `g g d w`.

## Modes, saving and quitting

```console
$ vim --version | head -1 | cut -c1-40
VIM - Vi IMproved 9.1 (2024 Jan 02, comp
```

The helper used by the examples:

```sh
#!/bin/sh
# apply normal-mode keys / ex commands to a file without a terminal: vi-run FILE COMMAND...
f=$1; shift
n=$#
for c in "$@"; do set -- "$@" -c "$c"; done
shift $n
vim -Nu NONE -i NONE -es "$@" -c 'wq' "$f" < /dev/null
```

| Action | Keys |
|---|---|
| Insert mode: before the cursor, after, new line below, above | `i`, `a`, `o`, `O` |
| Back to normal | `Esc` |
| Save; quit; both | `:w`, `:q`, `:wq` (or `ZZ`) |
| Quit without saving | `:q!` |
| Undo, redo | `u`, `Ctrl+r` |

Adding lines at the start and end of a file (`gg` is the start, `G` the end):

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

## Motion

| Keys | Where |
|---|---|
| `h j k l` | left, down, up, right |
| `w`, `b`, `e` | by words |
| `0`, `^`, `$` | line start, first non-blank, end |
| `gg`, `G`, `42G` | file start, end, line 42 |
| `f x`, `t x` | to the character `x` in the line |
| `/word`, `n`, `N` | search, next, previous |
| `Ctrl+d`, `Ctrl+u` | half a screen |

## Delete, copy, paste

`d` deletes, `y` copies, `p` pastes; a doubled operator acts on the line.

```console
$ printf '%s\n' 'one two three' 'delete me' 'keep me' > f.txt
$ vi-run f.txt 'normal! ggdw' 'normal! jdd' 'normal! ggyyp'
$ cat f.txt
two three
two three
keep me
```

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [01 · Setup](../../modules/01-setup/overview.en.md)

## Sources

- [Vim: motion](https://vimhelp.org/motion.txt.html)
- [Vim: change (substitute, operators)](https://vimhelp.org/change.txt.html)
- [Vim: recording and macros](https://vimhelp.org/repeat.txt.html)
- [Vim: Ex mode and -es](https://vimhelp.org/starting.txt.html)
- [Vim user manual](https://vimhelp.org/usr_toc.txt.html)
