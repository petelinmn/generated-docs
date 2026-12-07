---
title: "fzf: basics"
lang: en
track: linux
kind: library
doc: basics
slug: fzf
part: 1
tags: [fzf, fuzzy-search, shell, productivity]
versions: "fzf (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# fzf: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The interactive interface cannot be shown here, so the examples use `--filter` (`-f`): the same matching, with the result printed at once.

## The first search

```console
$ fzf --version | awk '{print $1}'
0.67.0
$ cd /lab/p && find . -type f -not -path './node_modules/*' | sort
./README.md
./docs/users.md
./src/order_service.py
./src/user_model.py
./src/user_service.py
```

Interactively it is just `fzf` in a directory or `something | fzf`: type, move with arrows, press `Enter`. The non-interactive equivalent:

```console
$ cd /lab/p
$ find . -type f -not -path './node_modules/*' | fzf --filter usrsvc
./src/user_service.py
$ find . -type f -not -path './node_modules/*' | fzf --filter service | sort
./src/order_service.py
./src/user_service.py
```

The query letters must appear in order but not necessarily next to each other.

## Interface and keys

| Key | Action |
|---|---|
| arrows, `Ctrl+j/k` | move |
| `Enter` | select |
| `Esc`, `Ctrl+c` | cancel |
| `Tab`, `Shift+Tab` | mark several (with `--multi`) |

Using the result in a command: `vim "$(fzf)"`.

> ⚠️ Check: the interactive keys are from the documentation; not checked.

## Query syntax

| Query | Meaning |
|---|---|
| `abc` | fuzzy match |
| `'abc` | exact substring |
| `^abc`, `abc$` | start, end of line |
| `!abc` | does not contain |
| `a b` | both |
| `a \| b` | either |

```console
$ cd /lab/p
$ list() { find . -type f -not -path './node_modules/*' | sed 's|^./||' | sort; }
$ list | fzf -f "'order"
src/order_service.py
$ list | fzf -f '^src py$' | sort
src/order_service.py
src/user_model.py
src/user_service.py
$ list | fzf -f 'user !model' | sort
docs/users.md
src/user_service.py
$ list | fzf -f 'md$ | model' | sort
README.md
docs/users.md
src/user_model.py
```

## Related materials

- [Advanced theory](advanced.en.md)
- [03 · Shell basics](../../modules/03-shell-basics/overview.en.md)
- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [tmux](../../tools/tmux/overview.en.md)

## Sources

- [fzf README](https://github.com/junegunn/fzf)
- [Search syntax](https://junegunn.github.io/fzf/search-syntax/)
- [Shell integration](https://junegunn.github.io/fzf/shell-integration/)
