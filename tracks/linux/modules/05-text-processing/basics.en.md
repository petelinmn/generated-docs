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
updated: 2026-12-03
---

# Text processing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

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

## Common beginner mistakes

- ❌ `sort` without `-n` for numbers: `100` lands before `9` → ✅ `sort -n`.
- ❌ `uniq` without `sort` → ✅ `sort | uniq`.
- ❌ `grep a+` without `-E` → ✅ `grep -E 'a+'`.
- ❌ Reading the `grep` exit code as "error": `1` means "no matches" → ✅ tell 1 and 2 apart.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [03 · Shell basics](../03-shell-basics/basics.en.md)

## Sources

- [GNU grep manual](https://www.gnu.org/software/grep/manual/grep.html)
- [GNU coreutils: cut, sort, uniq](https://www.gnu.org/software/coreutils/manual/html_node/index.html)
- [uutils coreutils](https://uutils.github.io/coreutils/docs/)
