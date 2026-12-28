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
updated: 2026-12-28
---

# Bash scripting: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [shell basics](../03-shell-basics/basics.en.md). The output was obtained in a `ubuntu:26.04` container: GNU bash 5.3.9, ShellCheck 0.11.0 (`apt-get install -y shellcheck`). Scripts were run as `bash name.sh` in the `/lab` directory.

> ⚠️ Run the examples in a disposable environment: `docker run --rm -it ubuntu:26.04 bash`.

## What this module is about

The commands from modules 03–08 are typed one at a time, while a server needs repeatability: the same sequence must run at night, on another machine, without a person. For this the commands are written into a script. The module shows how to write reliable bash scripts that stop on error, leave no litter and report the cause.

By the end of the module the reader can:

- use variables, arrays, conditions, loops and functions;
- parse arguments and options (`getopts`) and return meaningful exit codes;
- enable the strict mode `set -euo pipefail` and understand what it changes;
- clean up after itself with `trap` and check a script with `shellcheck`.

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

## An analogy: a recipe for cooks who are not around

A script is a recipe executed by a performer without common sense: they will not understand "well, you know what to do" if a step fails. A reliable recipe says when to stop on a failure (`set -e`), does not accept an empty value instead of an ingredient (`set -u`), does not pretend the dish is ready when one pipeline step failed (`pipefail`) and cleans the kitchen (`trap`).

```mermaid
flowchart TD
    A["start"] --> B["parse arguments"]
    B -->|"invalid"| E1["usage to stderr, code 64"]
    B --> C["check the input"]
    C -->|"no directory"| E2["an error to stderr, code 2"]
    C --> D["temporary file, archive, check"]
    D -->|"failure"| T["trap: remove the temporary file"]
    D --> F["rename, rotate"]
```

## A scenario: a backup script

The script `backup.sh` archives a directory into `dest` under a name with a timestamp, checks the archive, keeps only the last `-k` copies and ends correctly on errors. For reproducibility the stamp can be set with the variable `BACKUP_TS`. The scenario was run in an Ubuntu 26.04 container (`shellcheck` is installed with `apt-get install shellcheck`). The last experiment limits the file size (`ulimit -f 1`) so that the archive cannot be written:

```bash
mkdir -p /lab && cd /lab
cat > backup.sh <<'EOF'
#!/usr/bin/env bash
# Usage: backup.sh [-k KEEP] SOURCE_DIR DEST_DIR
set -euo pipefail

keep=3
while getopts ':k:' opt; do
  case "$opt" in
    k) keep=$OPTARG ;;
    *) echo "usage: $0 [-k KEEP] SOURCE_DIR DEST_DIR" >&2; exit 64 ;;
  esac
done
shift $((OPTIND - 1))
[[ $# -eq 2 ]] || { echo "usage: $0 [-k KEEP] SOURCE_DIR DEST_DIR" >&2; exit 64; }
src=$1 dest=$2
[[ -d $src ]] || { echo "error: $src is not a directory" >&2; exit 2; }
mkdir -p "$dest"

tmp=$(mktemp "$dest/.partial.XXXXXX")
trap 'rm -f "$tmp"' EXIT          # no half-written archives are left behind

stamp=${BACKUP_TS:-$(date +%Y%m%d-%H%M%S)}
tar -czf "$tmp" -C "$src" .
tar -tzf "$tmp" > /dev/null       # verify the archive can be read
mv "$tmp" "$dest/shop-$stamp.tar.gz"
echo "created shop-$stamp.tar.gz"

# keep only the newest $keep archives
archives=("$dest"/shop-*.tar.gz)   # the glob is sorted by name, oldest first
excess=$(( ${#archives[@]} - keep ))
for (( i = 0; i < excess; i++ )); do
  rm -- "${archives[i]}"; echo "removed $(basename "${archives[i]}")"
done
EOF
chmod +x backup.sh
mkdir data && echo "order 1" > data/orders.txt && echo "order 2" > "data/second order.txt"
echo "--- shellcheck"; shellcheck backup.sh && echo "shellcheck: clean"
echo "--- four runs, keep 3"
for ts in 1 2 3 4; do BACKUP_TS=2026010$ts ./backup.sh -k 3 data out; done
ls out
echo "--- failures"
./backup.sh data; echo "exit=$?"
./backup.sh nodir out; echo "exit=$?"
./backup.sh -x data out; echo "exit=$?"
echo "--- a write error in the middle: the trap removes the partial file"
head -c 20000 /dev/urandom > data/big.bin
( ulimit -f 1; ./backup.sh data out2 ); echo "exit=$?"
ls -A out2 | wc -l
echo "--- archive content"
tar -tzf out/shop-20260104.tar.gz | sort
```

```text
--- shellcheck
shellcheck: clean
--- four runs, keep 3
created shop-20260101.tar.gz
created shop-20260102.tar.gz
created shop-20260103.tar.gz
created shop-20260104.tar.gz
removed shop-20260101.tar.gz
shop-20260102.tar.gz
shop-20260103.tar.gz
shop-20260104.tar.gz
--- failures
usage: ./backup.sh [-k KEEP] SOURCE_DIR DEST_DIR
exit=64
error: nodir is not a directory
exit=2
usage: ./backup.sh [-k KEEP] SOURCE_DIR DEST_DIR
exit=64
--- a write error in the middle: the trap removes the partial file
File size limit exceeded (core dumped)
tar: Child returned status 153
tar: Error is not recoverable: exiting now
exit=2
0
--- archive content
./
./orders.txt
./second order.txt
```

### Walkthrough

- The first line `#!/usr/bin/env bash` chooses the interpreter, and `set -euo pipefail` turns on the strict mode: `-e` stops the script on a command error, `-u` treats access to an unset variable as an error, `pipefail` makes a pipeline's code equal to the code of the first failed command.
- `getopts ':k:'` parses the option `-k` with a value, and `shift $((OPTIND - 1))` leaves only positional arguments. Wrong usage ends with the code `64`, a missing directory with `2`, and both messages go to `stderr` (`>&2`) so as not to mix with the result.
- `mktemp` creates a temporary file in the target directory, and `trap 'rm -f "$tmp"' EXIT` guarantees its removal on any ending. In the experiment with `ulimit -f 1` `tar` failed (`status 153`), the script stopped and the directory `out2` is empty (`0`): a partially written archive did not remain. After a successful `mv` the file `$tmp` no longer exists and `rm -f` does nothing.
- The archive is first written into a temporary file and checked with `tar -tzf`, and the name `shop-....tar.gz` appears through the atomic operation `mv`. So there are no unreadable archives on disk.
- All variables are quoted (`"$src"`, `"$dest"`): the file `second order.txt` with a space got into the archive intact. The array `archives=("$dest"/shop-*.tar.gz)` stores names without splitting into words, and the glob returns them sorted, so the oldest come first, and by the `excess` formula the extra ones are removed.
- `shellcheck` found no remarks. The variant with `ls | sort | head` gets the warning SC2012 (parsing `ls` output is unreliable), so the names are collected into an array.

## Where `set -e` does not work

The `set -e` mode does not stop a script if the failed command is in a condition: in an `if` test, in an `||` or `&&` list. This is deliberate because in such places the exit code is part of the logic. A check shows the boundary:

```text
set -e; if false; then :; fi; echo "after if"      -> after if
set -e; false || echo "handled"; echo "continues"   -> handled, continues
set -e; false && echo x; echo "list does not stop"  -> list does not stop
set -e; x=$(false); echo "not reached"              -> exit code 1
```

An assignment with command substitution, on the contrary, stops the script: the command's error code becomes the assignment's code. The conclusion: `set -e` is insurance, not a replacement for explicit checks. Critical steps (creating a directory, writing a file) are better checked explicitly with a message, as in the scenario, than relying on the mode to work in every context. For the same reason a function called inside `if` is not interrupted by `set -e`, and the commands after its error go on running.

## When to use what

| Task | Solution | Why |
|---|---|---|
| one command in the console | type by hand | no script needed |
| a repeatable sequence of commands | a bash script | simple and present everywhere |
| a scheduled run | a script and cron or a systemd timer ([module 14](../14-scheduling-tasks/basics.en.md)) | without a person |
| an error must not pass silently | `set -euo pipefail` | stops at the first failure |
| temporary files | `mktemp` and `trap ... EXIT` | cleanliness on any exit |
| complex logic, data structures, tests | Python ([Python](../../../python/overview.en.md)) | bash is poor for data and branching |
| build and delivery | a CI pipeline ([CI/CD](../../../cicd/overview.en.md)) | scripts inside stages |

Comparison: PowerShell works with objects and suits Windows administration, while bash works with text and exists on any Linux server and in containers. A bash script is good while it fits on one or two screens and works with files and commands; when complex data, JSON parsing, retries and tests appear, it pays to switch to Python.

## Try it yourself

1. Run `backup.sh -k 1` three times with different `BACKUP_TS`. How many archives will remain?
2. What happens on accessing `$undefined_var` in a script with `set -u`?
3. How does `false | cat` differ in `set -e` mode with and without `pipefail`?

<details>
<summary>Answers</summary>

1. Only the newest archive remains: `shop-20260103.tar.gz`. The extra ones are removed by the number `excess = count - keep`.
2. The script stops with the error `unbound variable`: `set -u` turns a typo in a variable name from a silent empty string into an explicit error.
3. Without `pipefail` a pipeline's code equals the code of the last command (`cat`, 0), and the error of `false` is lost, the script goes on. With `pipefail` the pipeline's code is the first non-zero among the commands, and `set -e` stops the script.

</details>

## Common beginner mistakes

- ❌ `ls $f` for a name with a space → ✅ `ls "$f"`.
- ❌ `[ $x = a ]` with an empty `x` → ✅ `[[ $x == a ]]`.
- ❌ `for f in $(ls)` → ✅ `for f in *` or `find`.
- ❌ Forgetting the shebang and the execute permission → ✅ `#!/usr/bin/env bash`, `chmod +x`.
- ❌ Returning a value from a function through `return` → ✅ `echo` and `$(…)`.

## Summary

- A script is a repeatable sequence of commands; the first line `#!/usr/bin/env bash` chooses the interpreter, and the file is made executable (`chmod +x`).
- The strict mode `set -euo pipefail` stops a script on a command error, an unknown variable and a failure in the middle of a pipeline.
- Arguments are parsed with `getopts` and `shift`, error messages go to stderr and meaningful exit codes are returned.
- `mktemp` and `trap ... EXIT` leave no litter, and writing through a temporary file and `mv` makes the result atomic.
- `shellcheck` finds typical errors (quotes, parsing `ls`); large and complex programs are better written in Python.

**Next:** scripts work on one machine while servers talk over a network. [Module 10](../10-networking/basics.en.md) shows `ip`, `ss`, `curl`, DNS and routing.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [03 · Shell basics](../03-shell-basics/basics.en.md)

## Sources

- [Bash Reference Manual](https://www.gnu.org/software/bash/manual/bash.html)
- [Bash: Shell Parameter Expansion](https://www.gnu.org/software/bash/manual/html_node/Shell-Parameter-Expansion.html)
- [Bash: Conditional Constructs](https://www.gnu.org/software/bash/manual/html_node/Conditional-Constructs.html)
