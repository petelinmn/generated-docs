---
title: "Text processing: advanced"
lang: en
track: linux
kind: module
doc: advanced
slug: 05-text-processing
part: 1
tags: [linux,text-processing,grep,sed,awk,jq,pipes,xargs]
versions: "Ubuntu 26.04 LTS, GNU grep 3.12, GNU sed 4.9, mawk 1.3.4, uutils coreutils 0.10, jq 1.8.1"
status: draft
updated: 2026-12-28
---

# Text processing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The data comes from the setup in the basic theory.

## sed: editing a stream

```console
$ sed 's/GET/get/' access.log | head -2
10.0.0.1 get /index.html 200 512
10.0.0.2 get /api/users 200 2048
$ sed -n '2,3p' access.log
10.0.0.2 GET /api/users 200 2048
10.0.0.1 POST /api/login 401 128
$ sed '/401/d' access.log | wc -l
5
$ echo 'a/b' | sed 's#/#-#'
a-b
$ cp users.csv u2.csv; sed -i.bak 's/dev/eng/' u2.csv; cat u2.csv; ls u2.csv*
name,dept,salary
ann,eng,100
bob,ops,80
cid,eng,120
dan,ops,90
u2.csv
u2.csv.bak
```

- `s/pattern/replacement/flags` is a substitution; the `g` flag replaces all occurrences in a line; in the replacement `&` is the whole match.
- `-n` with the `p` command prints only the selected lines, `d` deletes.
- Any character can be the delimiter (`s#/#-#`) — convenient for paths.
- `-i.bak` edits a file in place and keeps a backup. `-i` without a suffix keeps no copy.

## awk: fields and calculations

```console
$ awk '{print $1, $4}' access.log | head -3
10.0.0.1 200
10.0.0.2 200
10.0.0.1 401
$ awk '$4 >= 400' access.log
10.0.0.1 POST /api/login 401 128
10.0.0.2 GET /api/users 500 64
10.0.0.1 GET /missing 404 0
$ awk '{s+=$5} END {print s}' access.log
3264
$ awk -F, 'NR>1 {sum[$2]+=$3} END {for (d in sum) print d, sum[d]}' users.csv | sort
dev 220
ops 170
```

- A program is a set of `pattern { action }`. Without a pattern the action applies to every line, without an action the line is printed.
- `$0` is the whole line, `$1…$NF` are fields, `NR` is the line number, `NF` is the number of fields.
- `BEGIN` runs before the input, `END` after it; `END` is handy for totals.
- `-F,` sets the field separator; `NR>1` skips a CSV header.
- Associative arrays allow grouping: `sum[$2]+=$3`. The traversal order of `for (k in a)` is undefined — sort the output.

## xargs: from input to arguments

```console
$ printf 'a\nb\nc\n' | xargs -n1 echo item
item a
item b
item c
$ printf 'x\ny\n' | xargs -I{} echo 'got {}'
got x
got y
$ touch 'my file.txt'; ls *.txt | xargs ls -l | wc -l
ls: cannot access 'my': No such file or directory
ls: cannot access 'file.txt': No such file or directory
0
$ find . -name '*.txt' -print0 | xargs -0 ls
./my file.txt
```

`xargs` splits input on spaces and newlines, so a name with a space breaks. The reliable pair is `find -print0 | xargs -0`.

## jq: JSON

Setup: `d.json` holds `{"users":[{"name":"ann","age":30,"tags":["a","b"]},{"name":"bob","age":25,"tags":[]}]}`.

```console
$ jq -r '.users[].name' d.json
ann
bob
$ jq '.users | map(.age) | add' d.json
55
$ jq '.users[] | select(.age > 26) | .name' d.json
"ann"
$ jq -c '.users[]' d.json
{"name":"ann","age":30,"tags":["a","b"]}
{"name":"bob","age":25,"tags":[]}
$ jq '.missing' d.json
null
```

- `.field`, `.[]`, `|` (a pipeline inside jq), `select(condition)`, `map(…)`, `length`, `add`.
- `-r` prints strings without quotes, `-c` — one object per line.
- A missing field gives `null`, not an error.

## Best practices

- First `grep`/`awk` on a small piece (`head`), then on the whole file.
- Set separators explicitly with `-F`/`-d` rather than relying on spaces.
- For JSON use `jq`, not `grep` and `sed`.
- Put `sort` before `uniq -c` and after it — for a ranking.
- In scripts enable `set -o pipefail` (see [gotchas](expert.en.md#gotchas)).

## Common mistakes

- ❌ `sed -i` without a backup on the only copy of data → ✅ `-i.bak` or work on a copy.
- ❌ `ls | xargs` for names with spaces → ✅ `find -print0 | xargs -0`.
- ❌ Assuming the `for (k in a)` order in `awk` is stable → ✅ `| sort`.
- ❌ Parsing JSON with `grep` → ✅ `jq`.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [GNU sed manual](https://www.gnu.org/software/sed/manual/sed.html)
- [The GNU Awk User's Guide](https://www.gnu.org/software/gawk/manual/gawk.html) (mawk supports a subset of it)
- [jq 1.8 manual](https://jqlang.org/manual/)
- [xargs — GNU findutils](https://www.gnu.org/software/findutils/manual/html_node/find_html/xargs-options.html)
