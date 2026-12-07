---
title: "ripgrep: expert"
lang: en
track: linux
kind: library
doc: expert
slug: ripgrep
part: 1
tags: [ripgrep, search, regex, gitignore]
versions: "ripgrep (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# ripgrep: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Option reference

| Group | Options |
|---|---|
| Pattern | `-e`, `-f file`, `-F`, `-w`, `-x`, `-v`, `-i`, `-S`, `-s`, `-U`, `--multiline-dotall`, `-P` |
| Files | `-t`, `-T`, `-g`, `--iglob`, `--hidden`, `--no-ignore`, `-u`, `-L`, `--max-depth`, `--max-filesize` |
| Output | `-n`, `-N`, `-H`, `-I`, `-o`, `-r`, `-A`, `-B`, `-C`, `-c`, `--count-matches`, `-l`, `--heading`, `--vimgrep`, `--json`, `--column`, `--max-columns` |
| Control | `-m`, `-q`, `-j`, `--sort`, `--stats`, `--debug`, `-z`, `--pre` |

A config file is set with the `RIPGREP_CONFIG_PATH` variable: one option per line.

> ⚠️ Check: the table follows the ripgrep guide; the options used in the examples were run.

## Machine output and diagnostics

`--json` emits a stream of objects (`begin`, `match`, `end`, `summary`):

```console
$ cd /lab/p
$ rg --json -n TODO src/db.py | head -2 | cut -c1-150
{"type":"begin","data":{"path":{"text":"src/db.py"}}}
{"type":"match","data":{"path":{"text":"src/db.py"},"lines":{"text":"    return url  # TODO: retry\n"},"line_number":5,"absolute_offset":56,"submatche
```

`--stats` and `--debug` help to understand what was skipped and why:

```console
$ cd /lab/p
$ rg --stats --sort path TODO | grep -E '(matched lines|files contained|files searched)'
1 matched lines
1 files contained matches
2 files searched
$ rg --debug TODO 2>&1 | grep -E 'ignoring .*(build|debug.log)' | sed 's/^.*: ignoring/ignoring/' | cut -c1-60
ignoring ./build: Ignore(IgnoreMatch(Gitignore(Glob { from: 
ignoring ./debug.log: Ignore(IgnoreMatch(Gitignore(Glob { fr
```

Exit codes:

```console
$ cd /lab/p
$ rg -q TODO; echo "$?"
0
$ rg -q nothing-here; echo "$?"
1
$ rg -q '(' ; echo "$?"
rg: regex parse error:
    (?:()
    ^
error: unclosed group
2
```

## Internals

ripgrep walks directories in parallel and applies ignore rules on the way, never entering excluded directories. The regex engine is automata-based and guarantees linear time in the input size, which is why it has no backreferences or lookaround. Required literals are searched first (using SIMD) and the full expression is checked only on candidates.

## Gotchas

- **Output order is not guaranteed** due to parallelism; `--sort path` orders it at a speed cost.
- **A file named explicitly is always searched**, even if ignored.
- **When piped** the format changes: no headings or line numbers.
- **`.gitignore` applies inside a git repository**; outside use `--no-require-git`.
- **`rg` reading stdin:** in some environments it waits for input — give the path `./`.
- **A binary file** stops its search with a message; `-a` treats it as text.

## Alternatives

- **GNU grep** is the standard, available everywhere.
- **git grep** searches tracked files and history.
- **The Silver Searcher (ag)** is a predecessor.
- **ast-grep** searches the syntax tree.

## Interview questions

<details><summary>1. What does `rg` skip by default?</summary>

Ignored, hidden and binary files.

→ [basics](basics.en.md#the-first-search)

</details>

<details><summary>2. What is `-S`?</summary>

Smart case.

→ [basics](basics.en.md#case-and-words)

</details>

<details><summary>3. How to print only file names?</summary>

`-l`.

→ [basics](basics.en.md#file-lists)

</details>

<details><summary>4. When is `-F` needed?</summary>

For a literal string with metacharacters.

→ [basics](basics.en.md#a-literal-string)

</details>

<details><summary>5. What does `-uu` do?</summary>

Disables ignore rules and the hidden-file skip.

→ [advanced](advanced.en.md#what-is-skipped)

</details>

<details><summary>6. Does `-r` modify files?</summary>

No, only the output.

→ [advanced](advanced.en.md#groups-and-output-replacement)

</details>

<details><summary>7. Why does lookahead fail without `-P`?</summary>

The default engine is automata-based.

→ [advanced](advanced.en.md#pcre2-and-multiline-search)

</details>

<details><summary>8. `rg` exit codes?</summary>

0, 1, 2.

→ [expert](expert.en.md#machine-output-and-diagnostics)

</details>

<details><summary>9. Why does output order change?</summary>

The search is parallel.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. Does `rg` search an ignored file named explicitly?</summary>

Yes.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [05 · Text processing](../../modules/05-text-processing/overview.en.md)
- [fzf](../../tools/fzf/overview.en.md)

## Sources

- [ripgrep user guide](https://github.com/BurntSushi/ripgrep/blob/master/GUIDE.md)
- [ripgrep FAQ](https://github.com/BurntSushi/ripgrep/blob/master/FAQ.md)
- [Rust regex syntax](https://docs.rs/regex/latest/regex/#syntax)
