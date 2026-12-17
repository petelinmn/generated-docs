---
title: "03 · Importing users from CSV under a lock"
lang: en
track: linux
kind: code-review
doc: task
slug: 03-import-users
part: 3
tags: [code-review]
versions: "GNU bash 5, GNU coreutils and findutils (Git Bash on Windows also works)"
status: draft
updated: 2026-12-16
---


# 03 · Importing users from CSV under a lock 🔴

🌐 [Русский](03-import-users.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The script `import_users.sh USERS.csv` reads a file of `name,email` lines, "imports" each user (writes a record to the `$OUT` file) and prints a summary. Only one instance may run at a time.

Requirements:

- The summary `imported N users` shows the **right** number.
- All lines of the file are processed, including the last one without a newline; lines are taken as they are (a backslash is an ordinary character).
- A second instance refuses at once while the first is running (`already running`).
- The lock is always released: after success, after an error and after Ctrl-C.

## Code

`import_users.sh`:

```bash
#!/bin/bash
# Usage: import_users.sh USERS.csv   (OUT: the import log; IMPORT_LOCK: the lock path)
set -euo pipefail

LOCK=${IMPORT_LOCK:-/tmp/import.lock}

if [ -f $LOCK ]; then
  echo "already running" >&2
  exit 1
fi
touch $LOCK

count=0
cat "$1" | while read line; do
  name=${line%%,*}
  email=${line##*,}
  echo "importing $name <$email>" >> "$OUT"
  count=$((count + 1))
done

echo "imported $count users"
rm $LOCK
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 1 blocker, 2 important and 1 minor. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 7 · minor · an unquoted variable in the test and in `rm`**

`[ -f $LOCK ]` with an empty value becomes `[ -f ]` (which is a true test of a non-empty string) and a path with a space splits into words. Here the script sets `LOCK` itself, so the risk is small, but the habit of quoting must have no exceptions.

**PR comment:** "Quote `$LOCK`"

</details>

<details><summary>Problem 2</summary>

**Line 11 · important · a file lock: a race between check and create, and it is not released on error**

Between `[ -f $LOCK ]` and `touch $LOCK` a second instance can pass the check: both run. And `rm $LOCK` is at the end: on any error under `set -e` (a missing file, a failed command) or on Ctrl-C the script exits earlier and the lock stays forever until someone removes it by hand. It needs atomic creation (`mkdir "$lock"` or `flock`) and `trap 'rmdir "$lock"' EXIT`: the `EXIT` trap fires on an error and on `SIGINT`/`SIGTERM`.

**PR comment:** "An atomic lock (`mkdir`/`flock`) and `trap ... EXIT`"

</details>

<details><summary>Problem 3</summary>

**Line 14 · blocker · the counter changes in the pipeline subshell**

Each part of a pipeline runs in its own subshell, so `count=$((count + 1))` changes a copy of the variable that disappears with the loop. After `done` the counter is `0` again: the summary says `imported 0 users` although all records were imported. Read the file with a redirection `done < "$1"`: the loop stays in the main shell (and the useless `cat` goes away). If you need a pipeline, `shopt -s lastpipe` helps in bash when job control is off.

**PR comment:** "Blocker: read with `done < "$1"`, not through a pipeline"

</details>

<details><summary>Problem 4</summary>

**Line 14 · important · `read` without `-r` and `IFS=`, and a last line without a newline**

Without `-r` `read` processes backslashes (`a\b` becomes `ab`) and without `IFS=` it strips spaces at the ends of the line. If the last line has no `\n`, `read` returns a non-zero status and the loop skips it although the data read is in the variable: the record is lost silently. The right form is `while IFS= read -r line || [[ -n $line ]]; do`.

**PR comment:** "Use `IFS= read -r ... || [[ -n $line ]]`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 15.** The parameter expansion `${line%%,*}` cuts everything after the first comma with the shell itself, with no external process. It is faster and safer than `echo "$line" | cut -d, -f1`, so it should not be replaced. (A format with no escaping of commas in names is a limit of the task, not of the code.)

</details>

<details><summary>Comments that do not count</summary>

`set -euo pipefail` at the top of the script is right, and it is exactly because of `-e` that the lock release problem is so visible. Without the flag the script would go on after an error, but with other problems.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/import-users/import_users.sh](code/fixed/import-users/import_users.sh), [code/tests/import-users.bats](code/tests/import-users.bats).

```bash
cd tracks/linux/code-review/code
bats tests/import-users.bats
```

</details>

<details><summary>Related materials</summary>

- [Bash scripting](../modules/09-bash-scripting/overview.en.md)
- [Processes and signals](../modules/06-processes/overview.en.md)
- [Scheduling tasks](../modules/14-scheduling-tasks/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Bash manual: Pipelines (subshells)](https://www.gnu.org/software/bash/manual/html_node/Pipelines.html)
- [Bash manual: Bourne shell builtins (read, trap)](https://www.gnu.org/software/bash/manual/html_node/Bourne-Shell-Builtins.html)
- [Bash manual: Redirections](https://www.gnu.org/software/bash/manual/html_node/Redirections.html)
- [flock(1)](https://man7.org/linux/man-pages/man1/flock.1.html)

</details>
