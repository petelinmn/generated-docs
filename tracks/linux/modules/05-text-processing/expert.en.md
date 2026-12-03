---
title: "Text processing: expert"
lang: en
track: linux
kind: module
doc: expert
slug: 05-text-processing
part: 1
tags: [linux,text-processing,grep,sed,awk,jq,pipes,xargs]
versions: "Ubuntu 26.04 LTS, GNU grep 3.12, GNU sed 4.9, mawk 1.3.4, uutils coreutils 0.10, jq 1.8.1"
status: draft
updated: 2026-12-03
---

# Text processing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: GNU grep 3.12, GNU sed 4.9, mawk 1.3.4, uutils coreutils 0.10, jq 1.8.1.

## Reference

### grep

| Flag | What it does |
|---|---|
| `-E`, `-F`, `-P` | extended regular expressions, a fixed string, Perl-compatible (if built in) |
| `-i`, `-w`, `-x` | ignore case, whole word, whole line |
| `-v`, `-c`, `-o`, `-q` | invert, count lines, only matches, quiet |
| `-n`, `-H`, `-h` | line numbers, file name, no file name |
| `-l`, `-L` | only names of files with and without a match |
| `-A N`, `-B N`, `-C N` | lines after, before, around |
| `-r` | recursive |

### sed

| Command | What it does |
|---|---|
| `s/re/repl/[g][N][p][i]` | substitution (flags: all occurrences, the Nth, print, ignore case) |
| `d`, `p`, `q` | delete, print, quit |
| `i\text`, `a\text`, `c\text` | insert before, append after, replace the line |
| `y/abc/xyz/` | transliteration |
| addresses `N`, `N,M`, `/re/`, `$` | line selection |
| `-n`, `-E`, `-i[SUFFIX]`, `-s`, `-z` | no auto-print, ERE, in place, per file, null byte as the separator |

### awk (mawk 1.3.4)

| What | Example |
|---|---|
| Fields and records | `$0`, `$1…$NF`, `NF`, `NR`, `FNR`, `FILENAME` |
| Separators | `FS`/`-F`, `OFS`, `RS`, `ORS` |
| Blocks | `BEGIN`, `END`, `pattern {action}`, `/re/`, `start,end` |
| Functions | `length`, `substr`, `index`, `split`, `sub`, `gsub`, `match`, `sprintf`, `tolower`, `toupper` |
| Output | `print`, `printf "%5.2f|%-4s|%03d\n"` |
| Variables from the shell | `-v name=value` |

### Other utilities

| Utility | Purpose |
|---|---|
| `cut -d -f / -c` | fields and characters |
| `sort -n -r -u -t -k -o` | sorting |
| `uniq -c -d -u` | count, only repeats, only unique |
| `tr`, `wc -l -w -c`, `head`, `tail -n +N`, `paste -sd`, `tee`, `diff` | pipeline small fry |
| `jq -r -c -e -n --arg` | JSON: no quotes, compact, exit code from the result, no input, a variable |

## Internals

- **Streams:** all utilities read stdin (descriptor 0) and write stdout (1); a pipe is a kernel buffer between two processes that run in parallel.
- **Regular expressions:** BRE (the default in `grep` and `sed`) and ERE (`-E`) are different dialects; `+`, `?`, `|`, `()` must be escaped in BRE (a GNU extension).
- **`awk`:** string values that look like numbers count as numbers in comparisons (`$4 >= 400`), so a comparison works without conversion.
- **mawk and gawk:** in Ubuntu 26.04 `awk` is mawk; it has no `gensub` or `asort`.
- **Pipeline exit code:** by default the last one is taken; `pipefail` changes this.

## Gotchas

### `grep a+` without `-E`

```console
$ echo aab | grep 'a+'; echo exit=$?
exit=1
$ echo aab | grep -E 'a+'
aab
$ echo aab | grep 'a+'
aab
```

In BRE `+` is a literal. The GNU extension `+` works but is not portable.

### `cut -d' '` and several spaces

```console
$ printf 'a  b\nc  d\n' > sp.txt
$ cut -d' ' -f2 sp.txt | od -c | head -2
0000000  \n  \n
$ tr -s ' ' < sp.txt | cut -d' ' -f2
b
d
$ awk '{print $2}' sp.txt
b
d
```

Two spaces mean an empty field between them. `awk` squeezes spaces by default.

### `sort f > f`

```console
$ printf '3\n1\n2\n' > nums; sort nums > nums; wc -c < nums
0
```

The redirection happens before the command starts and truncates the file. Use `sort -o nums nums`.

### `xargs` without `-r` on empty input

```console
$ true | xargs echo run
run
$ true | xargs -r echo run
```

GNU `xargs` runs the command once by default even for empty input.

### `-c` counts lines, not occurrences

```console
$ printf 'xx\nx\n' | grep -c x
2
$ printf 'xx\nx\n' | grep -o x | wc -l
3
```

### `pipefail` and `grep` with no matches

```console
$ set -o pipefail; grep nomatch access.log | wc -l; echo "exit=$?"
0
exit=1
```

The count was printed, but the pipeline returned 1 because `grep` found no matches. Under `set -e` this ends the script.

### `gensub` and `asort` in mawk

```console
$ echo 'x y' | awk '{print gensub(/x/,"z","g")}'
awk: line 2: function gensub never defined
$ echo 3 1 2 | awk '{n=split($0,a," "); asort(a); print a[1]}'
awk: line 2: function asort never defined
```

These are gawk extensions. For portability use `sub`/`gsub` and `sort`, or install `gawk`.

### Sorting depends on the locale

```console
$ printf 'b\nA\na\nB\n' | LC_ALL=C sort
A
B
a
b
$ printf 'b\nA\na\nB\n' | LC_ALL=en_US.UTF-8 sort
a
A
b
B
```

In scripts where reproducibility matters, set `LC_ALL=C`.

## Trade-offs and alternatives

- **Pipes or a Python script:** pipes are quicker to write, a script is easier to test and extend.
- **`awk` or `jq`/`mlr`:** for JSON and structured data `jq` is more reliable, for CSV with quotes use dedicated parsers.
- **`grep` or ripgrep (`rg`):** `rg` is faster over code trees and respects `.gitignore`.
- **mawk or gawk:** mawk is fast and small, gawk is richer in functions.

## Interview questions

<details><summary>1. What does `grep -q` do and why is it needed?</summary>

It prints nothing and only returns an exit code (0 — a match exists). Used in `if`.

→ [Basics](basics.en.md#grep-finding-lines)

</details>

<details><summary>2. How do `grep` exit codes 1 and 2 differ?</summary>

1 — no matches, 2 — an error (for example, a missing file). No matches is not a failure.

→ [Basics](basics.en.md#grep-finding-lines)

</details>

<details><summary>3. Why `sort | uniq` and not just `uniq`?</summary>

`uniq` collapses only adjacent lines; on unsorted input equal lines remain.

→ [Basics](basics.en.md#cut-sort-uniq-slicing-and-counting)

</details>

<details><summary>4. Why does `sort` put `100` before `9`?</summary>

By default the sort is lexicographic; numbers need `sort -n`.

→ [Basics](basics.en.md#common-beginner-mistakes)

</details>

<details><summary>5. How to find the top IP addresses in a log?</summary>

`cut -d' ' -f1 log | sort | uniq -c | sort -rn | head`.

→ [Basics](basics.en.md#pipes-and-chains)

</details>

<details><summary>6. What does `sed -n '2,3p'` do?</summary>

It prints only lines 2–3: `-n` turns off auto-printing, `p` prints the selected ones.

→ [Advanced](advanced.en.md#sed-editing-a-stream)

</details>

<details><summary>7. How to replace in a file in place and keep a copy?</summary>

`sed -i.bak 's/a/b/' file` — the copy is `file.bak`.

→ [Advanced](advanced.en.md#sed-editing-a-stream)

</details>

<details><summary>8. What does `NR>1` mean in `awk`?</summary>

The line number is greater than 1, that is, skipping the header.

→ [Advanced](advanced.en.md#awk-fields-and-calculations)

</details>

<details><summary>9. Why `find -print0 | xargs -0`?</summary>

The null byte is the only character that cannot occur in a file name; spaces and newlines do not break the arguments.

→ [Advanced](advanced.en.md#xargs-from-input-to-arguments)

</details>

<details><summary>10. What does `jq '.missing'` return if the field is absent?</summary>

`null`; exit code 0. To check, use `jq -e`.

→ [Advanced](advanced.en.md#jq-json)

</details>

<details><summary>11. Why does `grep a+` find nothing in `aab`?</summary>

In basic syntax (BRE) `+` is an ordinary character; use `-E` or `\+` (a GNU extension).

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>12. What happens with `sort f > f`?</summary>

The shell truncates `f` before `sort` starts, so the file becomes empty. Use `sort -o f f` or a temporary file.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>13. What does `true | xargs echo run` do without `-r`?</summary>

GNU `xargs` runs the command once with no arguments and prints `run`; `-r` disables that.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>14. Why does a script not fail on `false | true`?</summary>

A pipeline's status is the last command's; `set -o pipefail` returns the first failing one.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>15. Why does `sort` output differ between machines?</summary>

The order depends on the locale: in `C` uppercase comes before lowercase, in `en_US.UTF-8` it does not. For reproducibility use `LC_ALL=C`.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>16. How does `grep -c` differ from `grep -o | wc -l`?</summary>

`-c` counts lines, `-o | wc -l` counts occurrences.

→ [Expert](expert.en.md#gotchas)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)

## Sources

- [GNU grep manual](https://www.gnu.org/software/grep/manual/grep.html)
- [GNU sed manual](https://www.gnu.org/software/sed/manual/sed.html)
- [mawk(1) — Debian manpage](https://manpages.debian.org/mawk)
- [jq 1.8 manual](https://jqlang.org/manual/)
- [POSIX: Shell Command Language — Pipelines](https://pubs.opengroup.org/onlinepubs/9799919799/utilities/V3_chap02.html#tag_19_09_02)
