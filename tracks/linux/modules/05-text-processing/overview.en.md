---
title: "Text processing"
lang: en
track: linux
kind: module
doc: overview
slug: 05-text-processing
part: 1
levels: [1, 2, 3, 4]
tags: [linux,text-processing,grep,sed,awk,jq,pipes,xargs]
versions: "Ubuntu 26.04 LTS, GNU grep 3.12, GNU sed 4.9, mawk 1.3.4, uutils coreutils 0.10, jq 1.8.1"
status: draft
updated: 2026-12-28
---

# Text processing

🌐 [Русский](overview.ru.md) · **English**

> In Linux almost everything is text, and small utilities connected by pipes answer most questions about logs and data.

## In short

Each utility does one thing: `grep` finds lines, `sed` edits a stream, `awk` works with fields, `cut`, `sort`, `uniq` slice and count, `xargs` turns input into arguments, `jq` reads JSON. They read stdin, write stdout and are glued with the pipe `|`.

## Key ideas

- **Line and field:** most utilities work line by line, `awk` and `cut` also by fields.
- **`grep`** filters; exit code 0 — found, 1 — not found, 2 — error.
- **`sed`** applies commands to every line; most often `s/old/new/`.
- **`awk`** is a small language: `pattern { action }`, fields `$1…$NF`, variables and arrays.
- **`sort | uniq -c | sort -rn`** is the classic "top values" chain.
- **`xargs`** builds a command from input; names with spaces need `-0`.
- **`jq`** is `awk` for JSON.

## Minimal example

```console
$ cut -d' ' -f1 access.log | sort | uniq -c | sort -rn | head -1
      3 10.0.0.1
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Task | Tool |
|---|---|
| Find lines | `grep` |
| Replace text in a stream or file | `sed` |
| Count or filter by a column | `awk` |
| Parse JSON | `jq` |
| Complex logic, nested structures, CSV with quotes | Python or another language, not pipes |

- ❌ Do not parse HTML or quoted CSV with regular expressions: real parsers exist for them.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | grep, cut, sort, uniq, pipes |
| [2. Advanced theory](advanced.en.md) | sed, awk, xargs, jq |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux 05-text-processing level 5` |
| 6. Tests | not created yet — `/learn linux 05-text-processing level 6` |

## Related materials

- Before: [03 · Shell basics](../03-shell-basics/overview.en.md) (pipes and redirections), [02 · Filesystem](../02-filesystem/overview.en.md)
- Next: [06 · Processes and signals](../06-processes/overview.en.md)
- Planned: the jq and ripgrep tools, the "Log analysis" recipe (see the [roadmap](../../overview.en.md))
- Scripts: [09 · Bash scripting](../09-bash-scripting/overview.en.md)
- [Tool: Vim](../../tools/vim/overview.en.md)
- [Tool: fzf](../../tools/fzf/overview.en.md)
- [Tool: ripgrep](../../tools/ripgrep/overview.en.md)
- [Tool: jq](../../tools/jq/overview.en.md)
- [Recipe: log analysis](../../recipes/log-analysis/overview.en.md)
