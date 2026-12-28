---
title: "Text processing: basics"
lang: en
track: linux
kind: module
doc: basics
slug: 05-text-processing
part: 1
tags: [linux,text-processing,grep,sed,awk,jq,pipes,xargs]
versions: "Ubuntu 26.04 LTS, GNU grep 3.12, GNU sed 4.9, mawk 1.3.4, uutils coreutils 0.10, jq 1.8.1"
status: draft
updated: 2026-12-28
---

# Text processing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [shell basics](../03-shell-basics/basics.en.md). The output was obtained in a `ubuntu:26.04` container: GNU grep 3.12, GNU sed 4.9, **mawk** 1.3.4 (the default `awk`), `sort`/`cut`/`uniq` from uutils coreutils 0.10, jq 1.8.1 (`apt-get install -y jq`).

> ⚠️ Run the examples in a disposable environment: `docker run --rm -it ubuntu:26.04 bash`.

Setup (used by all examples):

```bash
mkdir -p /lab && cd /lab
cat > access.log <<'EOF'
10.0.0.1 GET /index.html 200 512
10.0.0.2 GET /api/users 200 2048
10.0.0.1 POST /api/login 401 128
10.0.0.3 GET /index.html 200 512
10.0.0.2 GET /api/users 500 64
10.0.0.1 GET /missing 404 0
EOF
cat > users.csv <<'EOF'
name,dept,salary
ann,dev,100
bob,ops,80
cid,dev,120
dan,ops,90
EOF
```

## What this module is about

In [module 03](../03-shell-basics/basics.en.md) a pipeline connected commands, but the commands themselves were simple. Servers produce text: logs, utility outputs, tables and JSON, and a significant part of everyday work consists of finding the needed bit in this text and turning it into an answer. The module introduces a set of utilities for it.

By the end of the module the reader can:

- search lines by a pattern (`grep`) and cut fields (`cut`, `awk`);
- count and group (`sort`, `uniq`, `awk`) and edit text as a stream (`sed`);
- pass a list of names to a command (`xargs`);
- parse JSON from the command line (`jq`).

## grep: finding lines

```console
$ grep -c GET access.log
5
$ grep -n 404 access.log
6:10.0.0.1 GET /missing 404 0
$ grep -v GET access.log
10.0.0.1 POST /api/login 401 128
$ grep -E " (401|404|500) " access.log
10.0.0.1 POST /api/login 401 128
10.0.0.2 GET /api/users 500 64
10.0.0.1 GET /missing 404 0
$ grep -o "^[0-9.]*" access.log | head -2
10.0.0.1
10.0.0.2
```

| Flag | Meaning |
|---|---|
| `-c` | the number of matching lines |
| `-n` | line numbers |
| `-v` | invert |
| `-i` | ignore case |
| `-E` | extended regular expressions (`+`, `?`, `|`, `()`) |
| `-o` | print only the matches |
| `-r` | recursive over a directory |
| `-q` | quiet, only the exit code |

Exit code: `0` — found, `1` — not found, `2` — error (for example, a missing file). So `if grep -q GET access.log; then …` works without output.

## cut, sort, uniq: slicing and counting

```console
$ cut -d, -f1,3 users.csv
name,salary
ann,100
bob,80
cid,120
dan,90
$ cut -d' ' -f1 access.log | sort | uniq -c
      3 10.0.0.1
      2 10.0.0.2
      1 10.0.0.3
$ cut -d' ' -f1 access.log | sort | uniq -c | sort -rn | head -1
      3 10.0.0.1
$ sort -t, -k3 -n -r users.csv | head -2
cid,dev,120
ann,dev,100
```

- `cut -d DELIMITER -f FIELDS` takes fields, `-c` — characters.
- `uniq` collapses **only adjacent** equal lines, so `sort` must come before it.
- `sort -n` is a numeric sort, `-r` — reverse order, `-t` — a separator, `-k` — a key.

## Pipes and chains

The output of one command becomes the input of the next. The chain `cut | sort | uniq -c | sort -rn | head` answers "who is the most frequent" for any column.

## An analogy: a set of filters

Text-processing utilities resemble water filters: each does one job and passes the rest on. `grep` filters lines out, `cut` and `awk` take the needed columns, `sort` and `uniq` order and count, `sed` corrects, `jq` extracts values from JSON. A chain for the task is assembled from such filters. The choice of tool is determined by what is needed: selecting lines, selecting columns, computing or editing.

```mermaid
flowchart LR
    L["a log or JSON"] --> G["grep: lines"]
    G --> A["awk, cut: columns and counting"]
    A --> S["sort, uniq: order and count"]
    S --> R["the answer"]
    L -.-> J["jq: JSON"]
    L -.-> E["sed: stream editing"]
```

## A scenario: a daily report from the shop log

The file `access.log` contains six requests (fields: client, method, path, response code, size in bytes), and `events.json` holds order events, one JSON object per line. The task is to get traffic volume by client, pick out errors, estimate the average size of a successful response, anonymise addresses, count lines in several files and add up the sums of paid orders. The scenario was run in an Ubuntu 26.04 container (`jq` is installed with `apt-get install jq`):

```bash
cat > access.log <<'LOG'
10.0.0.1 GET /index.html 200 512
10.0.0.2 GET /api/users 200 2048
10.0.0.1 POST /api/login 401 128
10.0.0.3 GET /index.html 200 512
10.0.0.2 GET /api/users 500 64
10.0.0.1 GET /missing 404 0
LOG
echo "--- awk: bytes per client"
awk '{bytes[$1] += $5} END {for (ip in bytes) print ip, bytes[ip]}' access.log | sort
echo "--- awk: only errors, chosen fields"
awk '$4 >= 400 {print $1, $3, $4}' access.log
echo "--- awk: average size of successful responses"
awk '$4 == 200 {s += $5; n++} END {printf "%.1f\n", s/n}' access.log
echo "--- sed: mask the last octet of the address"
sed -E 's/^([0-9]+\.[0-9]+\.[0-9]+)\.[0-9]+/\1.x/' access.log | head -3
echo "--- sed: delete a line and edit in place"
cp access.log tmp.log; sed -i '/missing/d' tmp.log; wc -l < tmp.log
echo "--- xargs: count lines in files found by find"
printf 'a\nb\n' > one.txt; printf 'a\n' > two.txt
find . -name '*.txt' | sort | xargs wc -l
echo "--- jq: JSON lines"
cat > events.json <<'J'
{"order":1001,"status":"paid","total":120.5}
{"order":1002,"status":"failed","total":80}
{"order":1003,"status":"paid","total":42}
J
jq -r 'select(.status=="paid") | "\(.order) \(.total)"' events.json
jq -s 'map(select(.status=="paid") | .total) | add' events.json
```

```text
--- awk: bytes per client
10.0.0.1 640
10.0.0.2 2112
10.0.0.3 512
--- awk: only errors, chosen fields
10.0.0.1 /api/login 401
10.0.0.2 /api/users 500
10.0.0.1 /missing 404
--- awk: average size of successful responses
1024.0
--- sed: mask the last octet of the address
10.0.0.x GET /index.html 200 512
10.0.0.x GET /api/users 200 2048
10.0.0.x POST /api/login 401 128
--- sed: delete a line and edit in place
5
--- xargs: count lines in files found by find
2 ./one.txt
1 ./two.txt
3 total
--- jq: JSON lines
1001 120.5
1003 42
162.5
```

### Walkthrough

- `awk '{bytes[$1] += $5} ...'` reads the file line by line, splits a line into fields (`$1` is the address, `$5` the size) and accumulates a sum in the associative array `bytes` under the address key. The `END` block runs after the last line and prints the total. The sum for `10.0.0.1` is 512 + 128 + 0 = 640. The order of traversing the array is not defined, so the output is passed through `sort`.
- The expression before the braces (`$4 >= 400`) works as a filter: the block runs for lines where the condition is true. Here three error lines were selected and the chosen fields printed.
- The average over successful responses: the condition `$4 == 200`, counters `s` and `n`, division in `END`: (512 + 2048 + 512) / 3 = 1024.0.
- `sed -E 's/pattern/replacement/'` replaces the first match in each line; the group in parentheses `\1` keeps the first three octets and the fourth is replaced by `x`. Without `-i` the result goes to stdout and the file does not change, and with `-i` the edit is done in place: after deleting the line with `missing` 5 lines remained in `tmp.log`. Before `-i` it is better to check the command without it.
- `find ... | xargs wc -l` turns a list of names from stdin into command arguments: `wc -l ./one.txt ./two.txt` prints per-file counts and the total `3 total`. A pipeline without `xargs` would not pass names as arguments.
- `jq -r` with `select` chooses objects by a condition and prints values without quotes, and `-s` collects all lines into an array and `add` sums the numbers: 120.5 + 42 = 162.5. For JSON `grep` and `sed` do not fit: they do not know the structure, while `jq` understands nesting and types.

## Regular expressions in brief

The patterns in `grep`, `sed` and `awk` are called regular expressions. Ordinary characters match themselves, and special ones define a class or a repeat: `.` is any character, `[0-9]` is any digit, `^` and `$` are the start and end of a line, `*` is any number of repeats of the previous one. In basic `grep` syntax the `+` character is ordinary, and in extended (`grep -E`) it means "one or more":

```text
$ grep 'a+' t          # t: aaa, a+, b
a+
$ grep -E 'a+' t
aaa
a+
$ printf '404 /missing\nerror 404\n' | grep -E '^[0-9]{3} '
404 /missing
```

The first command found only the line where a plus is literally written; the second found lines with one or more letters `a`; the third selected the line that starts with three digits and a space and rejected "error 404" because of the anchor `^`. A practical rule: for patterns more complex than a literal use `-E` at once, and escape with a backslash special characters that must match literally (a dot in an address, a plus).

## When to use what

| Task | Tool | Why |
|---|---|---|
| find lines by a pattern | `grep` | the fastest and simplest |
| take columns with a delimiter | `cut` | one delimiter, fixed fields |
| a condition on a field, sums and averages | `awk` | a small language with counters |
| replace text, delete lines | `sed` | stream editing |
| order and count repeats | `sort`, `uniq -c` | `uniq` counts only neighbours |
| pass a list of names to a command | `xargs` | stdin into arguments |
| parse JSON | `jq` | understands structure |
| complex parsing, logic, libraries | Python ([Python](../../../python/overview.en.md)) | a chain of five utilities reads badly |

Comparison: the same tasks in PowerShell are solved with cmdlets over objects (`Select-String`, `Group-Object`, `ConvertFrom-Json`), and in Python with a few lines using the modules `re`, `collections`, `json`. Linux utilities win in typing speed and in working with huge files as a stream, while Python wins in readability of long logic and in tests. For one-off tasks on a server utilities are almost always enough.

## Try it yourself

1. Run `echo "10x0y0z1 10.0.0.1" | sed 's/10.0.0.1/X/g'`. What will come out and how to replace only the real address?
2. Pass `printf 'a\nb c\n' | xargs -n1 echo item:`. How many times will `echo` run?
3. How does `jq '.total'` differ from `jq -s 'map(.total) | add'` on two JSON lines?

<details>
<summary>Answers</summary>

1. `X X`: a dot in a regular expression means "any character", so the pattern `10.0.0.1` matched `10x0y0z1` too. With the escaped `10\.0\.0\.1` only the real address is replaced: `10x0y0z1 X`.
2. `xargs` splits input on whitespace: `b c` became two items and `echo` ran three times (`item: a`, `item: b`, `item: c`). For names with spaces use `find -print0 | xargs -0`.
3. Without `-s` `jq` processes each line separately and prints `1` and `2`; with `-s` ("slurp") all lines are collected into one array and `add` gives `3`.

</details>

## Common beginner mistakes

- ❌ `sort` without `-n` for numbers: `100` lands before `9` → ✅ `sort -n`.
- ❌ `uniq` without `sort` → ✅ `sort | uniq`.
- ❌ `grep a+` without `-E` → ✅ `grep -E 'a+'`.
- ❌ Reading the `grep` exit code as "error": `1` means "no matches" → ✅ tell 1 and 2 apart.

## Summary

- Text-processing utilities each do one job and are assembled into pipelines: `grep` selects lines, `cut` and `awk` take fields, `sort` and `uniq` order and count, `sed` edits, `jq` reads JSON.
- `awk` with a condition and an array replaces long chains: sums, averages and groupings are computed in one pass.
- `uniq` counts only adjacent repeats, so `sort` is needed before it; a dot in a regular expression means any character.
- `sed -i` edits a file in place: check the command without `-i` first.
- `xargs` turns stdin into arguments, and names with spaces need `-0`.

**Next:** the text that the shell processes is produced by programs that run in the system. [Module 06](../06-processes/basics.en.md) explains processes and signals.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [03 · Shell basics](../03-shell-basics/basics.en.md)

## Sources

- [GNU grep manual](https://www.gnu.org/software/grep/manual/grep.html)
- [GNU coreutils: cut, sort, uniq](https://www.gnu.org/software/coreutils/manual/html_node/index.html)
- [uutils coreutils](https://uutils.github.io/coreutils/docs/)
