---
title: "Bash scripting: advanced"
lang: en
track: linux
kind: module
doc: advanced
slug: 09-bash-scripting
part: 2
tags: [linux,bash,shell-scripting,set-e,pipefail,trap,shellcheck,getopts,quoting]
versions: "Ubuntu 26.04 LTS, GNU bash 5.3.9, ShellCheck 0.11.0"
status: draft
updated: 2026-12-28
---

# Bash scripting: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The output is from real runs.

## set -euo pipefail

```bash
#!/usr/bin/env bash
set -euo pipefail
echo before
false
echo after
```

```console
$ bash e1.sh; echo exit=$?
before
exit=1
$ bash e2.sh; echo exit=$?     # echo "$undefined_var"
e2.sh: line 3: undefined_var: unbound variable
exit=1
```

- `-e` — exit on a command error, `-u` — an error on an unset variable, `-o pipefail` — the pipeline's code equals the first failing command's ([pipes](../05-text-processing/expert.en.md#gotchas)).

### Where set -e does not fire

```bash
set -e
check() { false; echo "still running in function"; }
if check; then echo "ok"; fi
x=$(false); echo "after assignment: x='$x'"
```

```console
$ bash e3.sh; echo exit=$?
still running in function
ok
exit=1
```

- Inside a condition (`if check`) `set -e` is off for the whole function body: `false` did not stop execution.
- But `x=$(false)` — an assignment with a failing substitution — ended the script: `echo "after assignment"` was not printed.
- Commands in `||`, `&&` and `if`/`while` conditions also do not trigger an exit. So `set -e` is a safety net, not a replacement for explicit checks.

## trap: clean up and report

```bash
#!/usr/bin/env bash
set -euo pipefail
trap 'echo "failed at line $LINENO (exit $?)" >&2' ERR
trap 'echo cleanup' EXIT
echo start
ls /nonexistent
echo unreachable
```

```console
$ bash e4.sh; echo exit=$?
start
ls: cannot access '/nonexistent': No such file or directory
failed at line 6 (exit 2)
cleanup
exit=2
```

`ERR` fires on an error (with the line number in `$LINENO`), `EXIT` — always on exit. The typical temporary-file pattern:

```bash
tmp=$(mktemp -d)
trap 'rm -rf "$tmp"' EXIT
```

## Quoting and subshell gotchas

```bash
f="my file.txt"
touch "$f"
ls $f 2>&1 | head -2
ls "$f"
v="a   b"
echo $v
echo "$v"
```

```console
$ bash q.sh
ls: cannot access 'my': No such file or directory
ls: cannot access 'file.txt': No such file or directory
my file.txt
a b
a   b
```

Without quotes the value is split into words. Another trap: a loop in a pipeline runs in a **subshell**, and variable changes vanish:

```console
$ bash p.sh
pipe total=0
procsub total=6
```

`printf … | while read …` did not change `total`, while `while … done < <(printf …)` (process substitution) did.

## Arguments: getopts

```bash
usage() { echo "usage: $0 [-v] [-n NAME] FILE" >&2; exit 2; }
verbose=0; name="anon"
while getopts "vn:" opt; do
  case $opt in v) verbose=1;; n) name=$OPTARG;; *) usage;; esac
done
shift $((OPTIND - 1))
[[ $# -ge 1 ]] || usage
echo "verbose=$verbose name=$name file=$1"
```

```console
$ bash args.sh -v -n ann data.txt; echo exit=$?
verbose=1 name=ann file=data.txt
exit=0
$ bash args.sh; echo exit=$?
usage: args.sh [-v] [-n NAME] FILE
exit=2
$ bash args.sh -x f; echo exit=$?
args.sh: illegal option -- x
usage: args.sh [-v] [-n NAME] FILE
exit=2
```

`n:` — a flag with an argument (`$OPTARG`), `shift $((OPTIND - 1))` drops parsed flags, usage errors go to stderr and end with code 2.

## shellcheck

```console
$ shellcheck bad.sh
In bad.sh line 2:
files=$(ls *.txt)
           ^-- SC2035 (info): Use ./*glob* or -- *glob* so names with dashes won't become options.

In bad.sh line 4:
  rm $f
     ^-- SC2086 (info): Double quote to prevent globbing and word splitting.

In bad.sh line 7:
cd /tmp
^-----^ SC2164 (warning): Use 'cd ... || exit' or 'cd ... || return' in case cd fails.
```

(The output is shortened: three of four findings are shown.) `shellcheck` returns code 1 when there are findings — handy for CI.

## Best practices

- Start with `#!/usr/bin/env bash` and `set -euo pipefail`.
- Always `"$var"`; arrays — `"${arr[@]}"`.
- `[[ … ]]` and `(( … ))` in Bash; `local` in functions.
- Temporary things — `mktemp` and `trap … EXIT`.
- Check with `shellcheck` and `bash -n` (a syntax check without running).
- Errors and usage messages go to stderr (`>&2`), exit codes are meaningful.

## Common mistakes

- ❌ Assuming `set -e` catches everything → ✅ explicit checks and `trap ERR`.
- ❌ Changing variables inside `cmd | while read` → ✅ process substitution `< <(cmd)`.
- ❌ `cd` without a check → ✅ `cd dir || exit 1`.
- ❌ Parsing `ls` output → ✅ patterns, `find -print0`.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Bash: The Set Builtin](https://www.gnu.org/software/bash/manual/html_node/The-Set-Builtin.html)
- [Bash: Bourne Shell Builtins (trap, getopts)](https://www.gnu.org/software/bash/manual/html_node/Bourne-Shell-Builtins.html)
- [ShellCheck wiki](https://www.shellcheck.net/wiki/)
- [Bash FAQ: set -e](https://mywiki.wooledge.org/BashFAQ/105)
