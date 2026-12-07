---
title: "ripgrep"
lang: en
track: linux
kind: library
doc: overview
slug: ripgrep
part: 1
levels: [1, 2, 3, 4]
tags: [ripgrep, search, regex, gitignore]
versions: "ripgrep (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# ripgrep

🌐 [Русский](overview.ru.md) · **English**

> Tool: ripgrep (`rg`) — fast recursive code search that respects `.gitignore`.

## In short

**ripgrep** searches for a regular expression in every file of a directory. By default it **skips** what `.gitignore` lists, hidden files and binaries, so in a repository it shows only what matters and runs fast. The most frequent options: `-i` (ignore case), `-w` (whole word), `-F` (literal string), `-t`/`-g` (file filter), `-C` (context), `-l` (names only).

## Key ideas

- `rg pattern` searches recursively from the current directory.
- `.gitignore`, hidden and binary files are skipped; `-u`, `-uu`, `-uuu` lift the filters one by one.
- The regex syntax is Rust's: no lookaround unless `-P` is given.
- `-r` replaces in the output only; files are not changed.
- Exit code: 0 found, 1 not found, 2 error.

## Minimal example

```console
$ cd /lab/p
$ rg --version | head -1 | awk '{print $1, $2}'
ripgrep 15.1.0
$ rg -n --sort path DB_URL
src/app.js:1:const url = process.env.DB_URL; // todo
src/db.py:4:    url = os.getenv("DB_URL")
```

## When to use and when not

| Task | Tool |
|---|---|
| Search a project | `rg` |
| A script on any server | `grep` is everywhere |
| Syntax-aware code search | ast-grep, IDE tools |
| Find a file by name | `find`, `rg --files \| fzf` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | searching a directory, file filters, context |
| [2. Advanced theory](advanced.en.md) | globs and types, output replacement, PCRE2, JSON, performance |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux ripgrep level 5` |
| 6. Tests | not created yet — `/learn linux ripgrep level 6` |

## Related materials

- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [fzf](../../tools/fzf/overview.en.md)
