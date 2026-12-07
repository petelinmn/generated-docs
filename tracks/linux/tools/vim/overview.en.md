---
title: "Vim"
lang: en
track: linux
kind: library
doc: overview
slug: vim
part: 1
levels: [1, 2, 3, 4]
tags: [vim, editor, modal-editing]
versions: "Vim 9 (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Vim

🌐 [Русский](overview.ru.md) · **English**

> Tool: Vim — an editor found on almost any server; the minimum to feel confident.

## In short

**Vim** is a modal editor: the same keys do different things in different modes. In **normal** mode keys are commands, in **insert** mode you type text, on the **command line** (`:`) you save and replace. The survival kit: `i` to write, `Esc` to go back, `:wq` to save and quit, `:q!` to quit without saving. Beyond that the power is in the "operator + motion" grammar: `dw`, `ci"`, `yap`.

## Key ideas

- Three main modes: normal, insert, command-line (plus visual).
- `Esc` always returns to normal.
- A command = [count] operator motion: `d2w`, `y$`.
- `.` repeats the last change, `u` undoes.
- `:%s/old/new/g` replaces in the whole file.
- `vimtutor` is the built-in half-hour lesson.

## Minimal example

```console
$ printf '%s\n' 'port=80' 'host=localhost' '# port=81' 'port=82' > app.conf
$ vi-run app.conf '%s/^port=/PORT=/'
$ vi-run app.conf 'g/^#/d'
$ cat app.conf
PORT=80
host=localhost
PORT=82
```

## When to use and when not

| Task | What to use |
|---|---|
| Fix a config on a server | Vim or nano |
| Bulk editing without a terminal | `sed`, or Vim in `-es` mode |
| A large project | an IDE (many support Vim keys) |
| Just read a file | `less` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | modes, motion, editing, save and quit |
| [2. Advanced theory](advanced.en.md) | operators and text objects, search and replace, macros, configuration |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux vim level 5` |
| 6. Tests | not created yet — `/learn linux vim level 6` |

## Related materials

- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [01 · Setup](../../modules/01-setup/overview.en.md)
