---
title: "Shell basics: fundamentals"
lang: en
track: linux
kind: module
doc: basics
slug: 03-shell-basics
part: 1
tags: [linux, bash, shell, redirection, pipeline, quoting, exit-status]
versions: "Ubuntu 26.04 LTS, Bash 5.3, WSL 2"
status: draft
updated: 2026-12-28
---

# Shell basics: fundamentals

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [filesystem](../02-filesystem/basics.en.md) · **Time:** ~2 h

## What this module is about

Files are already familiar ([module 02](../02-filesystem/basics.en.md)), now they have to be managed. A shell is a program into which commands are typed, and how it parses a line determines the result of every command. The module explains the structure of a command, help, input and output streams, pipelines, exit codes and quotes.

By the end of the module the reader can:

- find help on an unfamiliar command (`--help`, `man`, `help`, `apropos`);
- redirect output and errors to files and connect commands with a pipeline;
- read an exit code and build chains with `&&` and `||`;
- choose quotes and understand what the shell expands before running a command.

## Why it matters

Servers are managed from the shell. It starts programs, connects them to each other and repeats actions without a mouse.

## Anatomy of a command

`command -options arguments`: first the shell processes the line (quotes, variables, patterns), then it starts the command with the finished argument list. Short options often combine: `-l -a` = `-la`. `--` means "only arguments from here".

A command is either built into the shell or a program on disk:

```bash
type cd ls
type -a echo
help cd | head -n 3
```

```text
cd is a shell builtin
ls is /usr/bin/ls
echo is a shell builtin
echo is /usr/bin/echo
echo is /bin/echo
cd: cd [-L|[-P [-e]]] [-@] [dir]
    Change the shell working directory.
    
```

## Getting help

| You need | Command |
|---|---|
| A short option list | `command --help` |
| The full description | `man command` (search `/text`, quit `q`) |
| A bash builtin | `help command` |
| You don't know the name | `apropos word` (or `man -k`) |

man sections: 1 commands, 5 file formats, 8 administration. `man 5 passwd` and `man 1 passwd` are different pages.

```bash
man -f passwd
apropos -s 5 'password file'
ls --help | head -n 1
```

```text
passwd (1)           - change user password
passwd (5)           - the password file
passwd (5)           - the password file
shadow (5)           - shadowed password file
List directory contents.
```

## Keys and history

| Keys | Effect |
|---|---|
| `Tab` | complete a name |
| `↑`, `↓` | previous commands |
| `Ctrl+R` | search the history |
| `Ctrl+C` | interrupt the command |
| `Ctrl+D` | end of input; on an empty line, exit |
| `Ctrl+A`, `Ctrl+E` | start and end of line |
| `Ctrl+L` | clear the screen |
| `!!`, `sudo !!` | repeat the last command, repeat it with sudo |

`history` prints the list. It is saved in `~/.bash_history`.

## Three streams and redirections

A program has standard input (0, stdin), output (1, stdout) and error (2, stderr).

| Syntax | Effect |
|---|---|
| `> f` | stdout to a file, overwriting it |
| `>> f` | append |
| `2> f` | stderr to a file |
| `< f` | stdin from a file |
| `> f 2>&1` | both to the file |

```bash
ls /etc/hostname nope > out.txt 2> err.txt
cat out.txt
cat err.txt
echo again >> out.txt
wc -l < out.txt
```

```text
/etc/hostname
ls: cannot access 'nope': No such file or directory
2
```

## Pipelines

`a | b` feeds the stdout of `a` into the stdin of `b`. stderr does not enter the pipe. The commands run concurrently.

```bash
printf 'pear\napple\npear\nfig\n' > fruit
sort fruit | uniq -c | sort -rn | head -n 2
```

```text
      2 pear
      1 fig
```

## Exit status

Every command returns a number from 0 to 255: `0` means success. It is stored in `$?`. `&&` runs the next command after success, `||` after failure.

```bash
ls /etc/hostname > /dev/null; echo $?
ls nope 2> /dev/null; echo $?
no-such-command 2> /dev/null; echo $?
mkdir demo && cd demo && echo inside
cd /nope 2> /dev/null || echo 'cannot enter'
```

```text
0
2
127
inside
cannot enter
```

## Quoting

- Unquoted: variables and patterns expand, and the result is split into words.
- `"..."`: variables and `$(...)` expand; no word splitting, no patterns.
- `'...'`: everything is literal.

```bash
name=world
echo "hi $name"
echo 'hi $name'
touch 1.log 2.log
echo *.log
echo "*.log"
echo "today: $(basename /usr/bin)"
```

```text
hi world
hi $name
1.log 2.log
*.log
today: bin
```

## An analogy: a factory conveyor

A Linux command resembles a machine with an input tray, an output tray and a reject tray. A pipeline sets machines in a chain: the output of one is fed to the input of the next. Rejects (the error stream) go to a separate tray and do not enter the chain unless redirected. The exit code is a plate on the machine: "0" means "all good", any other number means "it did not work".

```mermaid
flowchart LR
    F["file access.log"] -->|"stdin"| C["cut"]
    C -->|"stdout → stdin"| S["sort | uniq -c"]
    S -->|"stdout"| T["terminal"]
    C -.->|"stderr (2)"| E["terminal or an error file"]
```

## A scenario: a web server log report

The file `access.log` holds requests to the shop: the client address, method, path and response code. The task is to find who sends the most requests, save server errors to a separate file, understand how "no matches" differs from "no file", and see how quotes affect a name with a space. The scenario was run in an Ubuntu 26.04 container:

```bash
mkdir lab03 && cd lab03
cat > access.log <<'LOG'
10.0.0.5 GET /orders 200
10.0.0.7 GET /orders 200
10.0.0.5 POST /orders 500
10.0.0.9 GET /cart 404
10.0.0.5 GET /orders 200
10.0.0.7 GET /cart 200
10.0.0.9 POST /orders 500
LOG
echo "--- visitors by requests"
cut -d' ' -f1 access.log | sort | uniq -c | sort -rn
echo "--- failures (status 5xx)"
grep -E ' 5[0-9]{2}$' access.log > failures.txt; echo "grep exit=$?"; wc -l < failures.txt
echo "--- no matches"
grep ' 503$' access.log; echo "grep exit=$?"
echo "--- missing file: stdout vs stderr"
grep -c 404 missing.log > count.txt 2> err.txt; echo "exit=$?"; echo "count.txt: [$(cat count.txt)]"; echo "err.txt: $(cat err.txt)"
echo "--- chaining"
grep -q ' 500$' access.log && echo "alert: server errors found"
grep -q ' 503$' access.log || echo "no 503"
echo "--- quoting"
touch 'monthly report.txt'
ls monthly report.txt 2>&1 | head -2
ls 'monthly report.txt'
f='monthly report.txt'; ls $f 2>&1 | head -1; ls "$f"
```

```text
--- visitors by requests
      3 10.0.0.5
      2 10.0.0.9
      2 10.0.0.7
--- failures (status 5xx)
grep exit=0
2
--- no matches
grep exit=1
--- missing file: stdout vs stderr
exit=2
count.txt: []
err.txt: grep: missing.log: No such file or directory
--- chaining
alert: server errors found
no 503
--- quoting
ls: cannot access 'monthly': No such file or directory
ls: cannot access 'report.txt': No such file or directory
monthly report.txt
ls: cannot access 'monthly': No such file or directory
monthly report.txt
```

### Walkthrough

- The pipeline `cut | sort | uniq -c | sort -rn` builds a ranking: `cut` takes the first field (the address), `sort` groups identical lines together, `uniq -c` counts consecutive repeats and the second `sort -rn` orders by number descending. `uniq` without a preceding sort would count only adjacent duplicates, so `sort` before it is mandatory. Addresses with an equal number (`10.0.0.9` and `10.0.0.7`) go in an order that is not defined by the given key.
- The `grep` exit code distinguishes three outcomes: `0` — found (exit=0 and 2 lines in `failures.txt`), `1` — no matches (the search for `503`), `2` — an error (no file). So "an empty result" and "a breakdown" are separated by `$?`, not by the output.
- When the file is missing, the error message went to `err.txt` through `2>`, and `count.txt` stayed empty: stdout and stderr are different streams, and `>` affects only the first.
- `grep -q` prints nothing and reports the result only by its code, so it suits `&&` and `||`: the message `alert` is printed on a find and `no 503` on its absence. Such chains replace short `if` statements.
- The name `monthly report.txt` without quotes became two arguments for `ls`, and both were not found; in quotes it stays one. The same happens with a variable: `$f` without quotes is split into words and `"$f"` is not. This is the most frequent cause of errors in scripts working with files "with spaces".

## What the shell does before running a command

A command is passed not the line the user typed but the result of substitutions. The shell expands in turn braces (`{a,b}.txt` becomes `a.txt b.txt`), the tilde (`~` becomes the home directory), variables and `$(...)`, then splits the result into words and substitutes patterns (`*.log` becomes a list of matching files). The `set -x` mode prints the line after substitutions, and it shows what the program will receive:

```text
$ name="web 01"; set -x; echo $name "$name" *.log
+ echo web 01 'web 01' a.log b.log
```

Without quotes the value `web 01` gave two words, and in quotes it stayed one, as the quoted form `'web 01'` in the trace says. The `echo` program sees neither quotes nor the pattern `*.log`: all of them were processed beforehand. So behaviour that looks like a quirk of a command is more often a quirk of substitution, and for puzzling results the `set -x` trace is looked at first.

## When to use what

| Task | Solution | Why |
|---|---|---|
| learn how to use a command | `command --help`, `man`, `apropos` | help next to the program |
| save a result | `> file`, `>> file` | overwrite or append |
| separate errors from the result | `2> file` | the streams are independent |
| connect commands | a pipeline `a \| b` | no temporary files |
| run a second command only on success | `&&` | by the exit code |
| run on failure | `\|\|` | a fallback or a message |
| data with spaces and patterns | double quotes | no splitting into words |
| an exact string without substitutions | single quotes | nothing is expanded |

Comparison: in PowerShell a pipeline passes objects with properties, while in bash it passes text, so Linux commands usually parse lines with the utilities `cut`, `grep`, `awk`. In return the text format is universal: any program reads stdin and writes stdout. For complex text transformations there are separate tools ([text processing](../05-text-processing/basics.en.md)), and repeatable chains of commands are formalised as scripts ([bash scripting](../09-bash-scripting/basics.en.md)).

## Try it yourself

1. Remove the first `sort` from the ranking pipeline. Will the result change on this file and why is it unreliable?
2. Replace `2> err.txt` with `2>&1`. Where will the error message go?
3. What is `$?` after `grep -q ' 500$' access.log && echo ok` if a match is found?

<details>
<summary>Answers</summary>

1. The result changes: the addresses in the file are not consecutive, and without sorting `uniq -c` sees only adjacent repeats, i.e. it prints one line with count 1 per request. That is why `sort` before `uniq` is mandatory.
2. Into `count.txt`: `2>&1` sends stderr to the same place as stdout, and the error message will be among the ordinary output.
3. `0`: the `&&` chain returned the code of the last command run, `echo`, and printed `ok` before that.

</details>

## Beginner mistakes

- ❌ `sort f > f` → ✅ `sort -o f f`: the shell truncates the file before `sort` starts.
- ❌ `rm $file` → ✅ `rm -- "$file"`.
- ❌ Running your script as `script.sh` → ✅ `./script.sh`: the current directory is not in `PATH`.

## Summary

- A shell parses a line and expands variables, patterns and `$(...)` before running the command; quotes control this expansion.
- Help is `--help`, `man`, `help` for builtins and `apropos` for searching descriptions.
- A program has three streams: stdin, stdout and stderr; `>`, `>>`, `2>` and `<` redirect them, and `|` connects one command's stdout to another's stdin.
- Exit code `0` means success; `&&` and `||` build chains on it, and `grep` distinguishes "found", "not found" and "error".
- Names with spaces require double quotes around variables.

**Next:** commands can read and write files, but who has the right to? [Module 04](../04-files-and-permissions/basics.en.md) explains file access permissions.

## Related materials

- Prerequisites: [02 · Filesystem](../02-filesystem/overview.en.md)
- Practice environment: [01 · Environment setup](../01-setup/overview.en.md)
- Streams and pipelines from a program: [Node.js: files, streams, processes](../../../javascript/modules/16-nodejs-files-streams-processes/overview.en.md)

## Sources

- [bash(1)](https://man7.org/linux/man-pages/man1/bash.1.html)
- [man(1)](https://man7.org/linux/man-pages/man1/man.1.html)
