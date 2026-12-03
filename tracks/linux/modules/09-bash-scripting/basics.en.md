---
title: "Bash scripting: basics"
lang: en
track: linux
kind: module
doc: basics
slug: 09-bash-scripting
part: 2
tags: [linux,bash,shell-scripting,set-e,pipefail,trap,shellcheck,getopts,quoting]
versions: "Ubuntu 26.04 LTS, GNU bash 5.3.9, ShellCheck 0.11.0"
status: draft
updated: 2026-12-03
---

# Bash scripting: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [shell basics](../03-shell-basics/basics.en.md). The output was obtained in a `ubuntu:26.04` container: GNU bash 5.3.9, ShellCheck 0.11.0 (`apt-get install -y shellcheck`). Scripts were run as `bash name.sh` in the `/lab` directory.

> ⚠️ Run the examples in a disposable environment: `docker run --rm -it ubuntu:26.04 bash`.

## Variables, quotes, arrays

```bash
#!/usr/bin/env bash
name="world"
echo "hello, $name"
echo 'single: $name'
echo "len=${#name} upper=${name^^} sub=${name:1:3} repl=${name/o/0}"
echo "default=${missing:-fallback}"
n=$((2 + 3 * 4)); echo "n=$n"
files=(a.txt "b c.txt" d.txt)
echo "count=${#files[@]} second=${files[1]}"
for f in "${files[@]}"; do echo "[$f]"; done
declare -A age=([ann]=30 [bob]=25)
echo "ann=${age[ann]} keys=$(printf '%s\n' "${!age[@]}" | sort | paste -sd,)"
```

```text
hello, world
single: $name
len=5 upper=WORLD sub=orl repl=w0rld
default=fallback
n=14
count=3 second=b c.txt
[a.txt]
[b c.txt]
[d.txt]
ann=30 keys=ann,bob
```

- Double quotes expand `$var`, single quotes do not.
- `${#name}` length, `${name^^}` uppercase, `${name:1:3}` substring, `${name/o/0}` replacement, `${var:-value}` default value.
- `$((…))` arithmetic; arrays `(…)` and `"${files[@]}"` keep elements with spaces; `declare -A` is an associative array.

## Conditions and loops

```bash
x=5
if [[ $x -gt 3 && -n $x ]]; then echo "big"; elif (( x == 3 )); then echo "three"; else echo "small"; fi
s="abc"
[[ $s == a* ]] && echo "glob match"
[[ $s =~ ^a(.)c$ ]] && echo "regex group=${BASH_REMATCH[1]}"
[ -f /etc/passwd ] && echo "file exists"
case "$s" in a*) echo "starts with a";; *) echo other;; esac
for i in 1 2 3; do (( i == 2 )) && continue; echo "i=$i"; done
i=0; while (( i < 2 )); do echo "w=$i"; ((i++)); done
while IFS=, read -r a b; do echo "row: $a|$b"; done <<< $'x,1\ny,2'
```

```text
big
glob match
regex group=b
file exists
starts with a
i=1
i=3
w=0
w=1
row: x|1
row: y|2
```

| Test | Meaning |
|---|---|
| `-f`, `-d`, `-e` | file, directory, exists |
| `-n`, `-z` | string non-empty, empty |
| `-eq -ne -lt -gt` | numbers |
| `==`, `=~` in `[[ ]]` | a pattern, a regular expression |
| `(( … ))` | an arithmetic condition |

`read -r` reads a line without processing backslashes; `IFS=,` sets the field separator.

## Functions and arguments

```bash
add() { local a=$1 b=$2; echo $((a + b)); }
res=$(add 2 3); echo "res=$res"
fail() { return 3; }
fail; echo "rc=$?"
f() { echo "args=$# first=$1 all=$*"; }
f a "b c" d
g() { for x in "$@"; do echo "<$x>"; done; }
g a "b c"
```

```text
res=5
rc=3
args=3 first=a all=a b c d
<a>
<b c>
```

- A function "returns" a code (`return N`) and prints the value to stdout — `$(…)` collects it.
- `local` limits a variable to the function.
- `$1…`, `$#` the number of arguments, `"$@"` — each argument separately (quoted, keeps spaces), `$*` — joined.

## Common beginner mistakes

- ❌ `ls $f` for a name with a space → ✅ `ls "$f"`.
- ❌ `[ $x = a ]` with an empty `x` → ✅ `[[ $x == a ]]`.
- ❌ `for f in $(ls)` → ✅ `for f in *` or `find`.
- ❌ Forgetting the shebang and the execute permission → ✅ `#!/usr/bin/env bash`, `chmod +x`.
- ❌ Returning a value from a function through `return` → ✅ `echo` and `$(…)`.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [03 · Shell basics](../03-shell-basics/basics.en.md)

## Sources

- [Bash Reference Manual](https://www.gnu.org/software/bash/manual/bash.html)
- [Bash: Shell Parameter Expansion](https://www.gnu.org/software/bash/manual/html_node/Shell-Parameter-Expansion.html)
- [Bash: Conditional Constructs](https://www.gnu.org/software/bash/manual/html_node/Conditional-Constructs.html)
