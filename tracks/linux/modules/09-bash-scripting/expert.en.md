---
title: "Bash scripting: expert"
lang: en
track: linux
kind: module
doc: expert
slug: 09-bash-scripting
part: 2
tags: [linux,bash,shell-scripting,set-e,pipefail,trap,shellcheck,getopts,quoting]
versions: "Ubuntu 26.04 LTS, GNU bash 5.3.9, ShellCheck 0.11.0"
status: draft
updated: 2026-12-03
---

# Bash scripting: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: GNU bash 5.3.9, ShellCheck 0.11.0.

## Reference

### Special parameters

| Parameter | Meaning |
|---|---|
| `$0`, `$1…`, `$#` | script name, arguments, their count |
| `"$@"`, `"$*"` | arguments separately, as one string |
| `$?`, `$$`, `$!` | last command's code, shell PID, last background PID |
| `$_`, `$-` | the last argument, shell flags |
| `$LINENO`, `$FUNCNAME`, `$BASH_SOURCE` | debugging |
| `${PIPESTATUS[@]}` | codes of all pipeline commands |

### Parameter expansion

| Form | Result |
|---|---|
| `${v:-d}`, `${v:=d}`, `${v:?msg}`, `${v:+x}` | default; assign; error; if set |
| `${#v}`, `${v:off:len}` | length, substring |
| `${v#pat}`, `${v##pat}`, `${v%pat}`, `${v%%pat}` | strip prefix/suffix (short/long) |
| `${v/a/b}`, `${v//a/b}` | replace first / all |
| `${v^^}`, `${v,,}` | case |
| `${arr[@]}`, `${#arr[@]}`, `${!arr[@]}` | elements, count, keys |

### Constructs

| Construct | Example |
|---|---|
| Conditions | `if … then … elif … else … fi`, `case … esac`, `[[ ]]`, `(( ))` |
| Loops | `for x in …`, `for ((i=0;i<n;i++))`, `while`, `until`, `break`, `continue` |
| Substitutions | `$(cmd)`, `<(cmd)`, `$((expr))` |
| Redirections | `>`, `>>`, `2>&1`, `<<EOF`, `<<<`, `&>` |
| Shell options | `set -e -u -o pipefail -x`, `shopt -s nullglob globstar lastpipe` |
| Debugging | `bash -n`, `bash -x`, `set -x` |

## Internals

- **Parsing order:** brace, tilde, parameter and arithmetic expansion, command substitution, word splitting, pathname expansion, quote removal. That is why an unquoted value is split into words and expanded as a pattern.
- **Exit codes:** 0 success, 1–125 program errors, 126 not executable, 127 not found, 128+N — signal N.
- **A subshell** is a copy of the shell (`( … )`, `$( … )`, pipeline elements): variable changes in it do not come back.
- **`set -e`** fires on an unchecked command with a non-zero code, but not inside checked contexts.
- **Loading a script:** the kernel reads the shebang and runs the named interpreter with the script path.

## Gotchas

### `[ -n $x ]` with an empty value

```console
$ bash -c "[ -z \$unset ] && echo unquoted-ok; [ -n \$unset ] && echo UNQUOTED-N-TRUE"
unquoted-ok
UNQUOTED-N-TRUE
$ bash -c "[[ -n \$unset ]] || echo dbl-bracket-false"
dbl-bracket-false
```

Unquoted, `[ -n ]` is a test of the string `-n`, which is true. `[[ ]]` has no such issue.

### `<` in `[ ]` — redirection or string comparison

```console
$ bash -c "[ 10 -lt 9 ]; echo \$?; [ 10 \< 9 ]; echo \$?"
1
0
```

Numbers are compared with `-lt`; `\<` compares strings alphabetically, and `10` turns out to be less than `9`.

### Word splitting with `set --`

```console
$ bash -c "var=\"a b\"; set -- \$var; echo \$#"
2
```

### The code after `||`

```console
$ bash -c "cd /nonexistent 2>/dev/null || echo cd-failed; echo \$?"
cd-failed
0
```

`$?` is the code of the last executed command (`echo`), not `cd`.

### `readonly`

```console
$ bash -c "readonly R=1; R=2" ; echo exit=$?
bash: line 1: R: readonly variable
exit=1
```

### Arithmetic and formatting

```console
$ bash -c "echo \$((10/3)) \$((10%3)) \$((2**10))"
3 1 1024
$ bash -c "printf \"%s-%03d-%5.1f\n\" a 7 3.14159"
a-007-  3.1
$ bash -c "read -r a b <<< \"1 2 3\"; echo \"\$a|\$b\""
1|2 3
```

Division is integer; `read` puts the rest of the line into the last variable.

### `local` and global variables

In a function without `local` an assignment changes the global variable: `inc() { count=$((count+1)); }` increases the caller's `count` (as intended), while `local a=$1` protects against accidental overwriting.

### Unset arguments under `set -u`

```console
$ bash -c "set -u; echo \${1:-none}"
none
```

The form `${1:-none}` is safe under `set -u`, a bare `$1` is not.

## Trade-offs and alternatives

- **Bash or POSIX `sh`:** Bash is more convenient (arrays, `[[ ]]`), `sh` is more portable (Alpine/BusyBox, Debian `dash`).
- **Bash or Python:** Bash is better for gluing commands, Python for logic, data and tests.
- **`set -e` or explicit checks:** `set -e` is a safety net, explicit `|| exit` is clearer.
- **`getopts` or `getopt`/hand parsing:** `getopts` is built in but has no long flags.

## Interview questions

<details><summary>1. What does `set -euo pipefail` do?</summary>

`-e` exit on error, `-u` an error on an unset variable, `pipefail` — the pipeline's code from the first failing command.

→ [Advanced](advanced.en.md#set--euo-pipefail)

</details>

<details><summary>2. When does `set -e` not fire?</summary>

In `if`/`while` conditions, after `||` and `&&`, inside functions called from a condition: `false` in such a function will not stop the script.

→ [Advanced](advanced.en.md#where-set--e-does-not-fire)

</details>

<details><summary>3. Why quotes around `$var`?</summary>

Without them the value is split into words and expands patterns (`my file.txt` → two arguments).

→ [Advanced](advanced.en.md#quoting-and-subshell-gotchas)

</details>

<details><summary>4. How is `[[ ]]` better than `[ ]`?</summary>

It does not split words or expand patterns inside, supports `==` with a pattern, `=~` and `&&`/`||`; it is a Bash extension, not POSIX.

→ [Basics](basics.en.md#conditions-and-loops)

</details>

<details><summary>5. How does `$@` differ from `$*`?</summary>

`"$@"` — each argument as a separate word, `"$*"` — one string of all.

→ [Basics](basics.en.md#functions-and-arguments)

</details>

<details><summary>6. How to return a value from a function?</summary>

Print to stdout and capture with `$(f)`; `return` sets only a code 0–255.

→ [Basics](basics.en.md#functions-and-arguments)

</details>

<details><summary>7. Why does `echo | while read` not change variables?</summary>

A loop in a pipeline runs in a subshell; use `< <(cmd)` or `shopt -s lastpipe`.

→ [Advanced](advanced.en.md#quoting-and-subshell-gotchas)

</details>

<details><summary>8. What is `trap … EXIT` for?</summary>

It runs on any exit: removes temporary files, releases locks.

→ [Advanced](advanced.en.md#trap-clean-up-and-report)

</details>

<details><summary>9. What are `getopts` and `OPTIND`?</summary>

A builtin flag parser; `OPTIND` is the index of the first unparsed argument, after `shift $((OPTIND-1))` the positional ones remain.

→ [Advanced](advanced.en.md#arguments-getopts)

</details>

<details><summary>10. What is `shellcheck` and why?</summary>

A static analyzer for scripts; finds missing quotes, unsafe `cd`, mistakes in `[ ]`. Returns a non-zero code on findings.

→ [Advanced](advanced.en.md#shellcheck)

</details>

<details><summary>11. Why is `[ -n $x ]` with an empty `x` dangerous?</summary>

Unquoted it becomes `[ -n ]`, which is true: a non-empty string `-n`.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>12. What does `bash -n` do?</summary>

It checks syntax without running the script.

→ [Expert](expert.en.md#reference)

</details>

<details><summary>13. What is `local` and what happens without it?</summary>

`local` limits a variable to the function; without it the variable is global and may overwrite someone else's.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>14. Why `#!/usr/bin/env bash` and not `#!/bin/bash`?</summary>

`env` finds bash in `PATH`, which is more portable; but it ties you to the environment.

→ [Expert](expert.en.md#reference)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Containers: [Docker: Dockerfile](../../../docker/modules/03-dockerfile/expert.en.md)

## Sources

- [Bash Reference Manual](https://www.gnu.org/software/bash/manual/bash.html)
- [Bash: Shell Expansions](https://www.gnu.org/software/bash/manual/html_node/Shell-Expansions.html)
- [Bash: Exit Status](https://www.gnu.org/software/bash/manual/html_node/Exit-Status.html)
- [ShellCheck wiki](https://www.shellcheck.net/wiki/)
- [Greg's Wiki: Bash Pitfalls](https://mywiki.wooledge.org/BashPitfalls)
