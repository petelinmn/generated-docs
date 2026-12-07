---
title: "fzf"
lang: en
track: linux
kind: library
doc: overview
slug: fzf
part: 1
levels: [1, 2, 3, 4]
tags: [fzf, fuzzy-search, shell, productivity]
versions: "fzf (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# fzf

🌐 [Русский](overview.ru.md) · **English**

> Tool: fzf — interactive fuzzy search over any list in the terminal.

## In short

**fzf** reads lines from standard input, lets you filter them with a few letters and prints the choice. So it combines with anything: files, command history, git branches, processes. The search is **fuzzy**: `usrsvc` finds `user_service`. With shell integration you get `Ctrl+R` (history), `Ctrl+T` (files), `Alt+C` (directories).

## Key ideas

- A Unix filter: stdin → choice → stdout.
- Fuzzy by default; `'` is exact, `^` and `$` anchor, `!` excludes.
- A space means AND, `|` means OR.
- `--preview` shows the content of the highlighted item.
- `--filter` is a non-interactive mode for scripts and checks.
- Exit code 1 means no match, 130 cancelled.

## Minimal example

```console
$ cd /lab/p
$ find . -type f -not -path './node_modules/*' | fzf --filter usrsvc
./src/user_service.py
$ find . -type f -not -path './node_modules/*' | fzf --filter service | sort
./src/order_service.py
./src/user_service.py
```

## When to use and when not

| Task | Tool |
|---|---|
| Choose from a long list | fzf |
| Find text in files | ripgrep (with fzf on top) |
| Find a file by exact rules | `find` |
| An unattended script | `grep` is more predictable |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | fuzzy search, filtering lists, shell integration |
| [2. Advanced theory](advanced.en.md) | query syntax, preview, scripting |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux fzf level 5` |
| 6. Tests | not created yet — `/learn linux fzf level 6` |

## Related materials

- [03 · Shell basics](../../modules/03-shell-basics/overview.en.md)
- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [tmux](../../tools/tmux/overview.en.md)
