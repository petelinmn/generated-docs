---
title: "fzf: expert"
lang: en
track: linux
kind: library
doc: expert
slug: fzf
part: 1
tags: [fzf, fuzzy-search, shell, productivity]
versions: "fzf (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# fzf: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Option reference

| Option | Purpose |
|---|---|
| `-f`, `--filter` | non-interactive filter |
| `-q`, `--query` | initial query |
| `-1`, `-0` | pick the only one; exit if empty |
| `-m`, `--multi` | several items |
| `-e`, `--exact` | exact matching by default |
| `-i`, `+i` | letter case |
| `-n`, `--nth`; `--with-nth`; `-d` | where to search, what to show, delimiter |
| `--no-sort`, `--tac` | input order |
| `--height`, `--layout=reverse`, `--border` | appearance |
| `--preview`, `--preview-window` | preview pane |
| `--bind` | keys and actions (`reload`, `execute`) |
| `--header`, `--prompt` | captions |
| `--read0`, `--print0` | NUL delimiter |
| `--ansi` | colours from input |

Codes: 0 selected, 1 no match, 2 error, 130 cancelled.

> ⚠️ Check: the table follows the fzf documentation; only the options in the examples were run. The set of options depends on the version.

## Internals

fzf reads its input as a stream, so it is usable while the list is still being produced. Each matching line gets a score (consecutive letters and word starts count more) and the list is sorted by it. The interface is drawn straight to the terminal (`/dev/tty`) while stdout stays for the result, which is why `$(fzf)` works.

## Gotchas

- **Spaces in names:** quote `"$(fzf)"`; for lists use `--print0` and `xargs -0`.
- **Cancelling gives an empty string:** `cd "$(…)"` with an empty result behaves unexpectedly; check it.
- **A distribution package lags:** `--bash` is absent from old versions.
- **Without `FZF_DEFAULT_COMMAND`** the built-in walker may include unwanted directories.
- **Fuzzy matching yields "extra" hits** — use `'` for precision.
- **In a script without a terminal** interactive fzf does not work.

## Alternatives

- **skim** is a Rust analogue.
- **peco**, **percol** are simpler filters.
- **Bash's built-in `Ctrl+R`** needs nothing but matches substrings only.
- **IDE search** when you are not in a terminal.

## Interview questions

<details><summary>1. What does fzf do?</summary>

Filters stdin lines and prints the chosen one.

→ [basics](basics.en.md#the-first-search)

</details>

<details><summary>2. What does "fuzzy" mean?</summary>

Query letters appear in order, not necessarily adjacent.

→ [basics](basics.en.md#the-first-search)

</details>

<details><summary>3. How to request an exact match?</summary>

The `'` prefix.

→ [basics](basics.en.md#query-syntax)

</details>

<details><summary>4. How to exclude lines?</summary>

`!word`.

→ [basics](basics.en.md#query-syntax)

</details>

<details><summary>5. What is smart case?</summary>

A capital letter in the query makes it case-sensitive.

→ [advanced](advanced.en.md#letter-case)

</details>

<details><summary>6. What is the exit code with no matches?</summary>

1\.

→ [advanced](advanced.en.md#fields-and-exit-codes)

</details>

<details><summary>7. Which keys does bash integration add?</summary>

`Ctrl+R`, `Ctrl+T`, `Alt+C`.

→ [advanced](advanced.en.md#shell-integration)

</details>

<details><summary>8. Why does `$(fzf)` work despite the interface?</summary>

The interface goes to `/dev/tty`, the result to stdout.

→ [expert](expert.en.md#internals)

</details>

<details><summary>9. How to pass several chosen files safely?</summary>

`--print0` and `xargs -0`.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. What to check before `cd "$(… | fzf)"`?</summary>

That the result is not empty.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [03 · Shell basics](../../modules/03-shell-basics/overview.en.md)
- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [tmux](../../tools/tmux/overview.en.md)

## Sources

- [fzf README](https://github.com/junegunn/fzf)
- [Search syntax](https://junegunn.github.io/fzf/search-syntax/)
- [Shell integration](https://junegunn.github.io/fzf/shell-integration/)
