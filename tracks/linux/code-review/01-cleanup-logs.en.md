---
title: "01 · A log cleanup script"
lang: en
track: linux
kind: code-review
doc: task
slug: 01-cleanup-logs
part: 1
tags: [code-review]
versions: "GNU bash 5, GNU coreutils and findutils (Git Bash on Windows also works)"
status: draft
updated: 2026-12-16
---


# 01 · A log cleanup script 🟢

🌐 [Русский](01-cleanup-logs.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A script for cron: `cleanup_logs.sh LOG_DIR [DAYS]`. It runs as the service user on a production server.

Requirements:

- In `LOG_DIR` delete the `*.log` files older than `DAYS` days (7 by default). Do not touch other files.
- Empty the `LOG_DIR/tmp` directory (its contents, not the directory itself).
- File names may contain spaces.
- On wrong arguments or a missing directory delete nothing and exit with an error.

## Code

`cleanup_logs.sh`:

```bash
#!/bin/bash
LOG_DIR=$1
DAYS=7

cd $LOG_DIR
for f in $(ls *.log); do
  if [ $(find $f -mtime +$DAYS) ]; then
    rm $f
  fi
done

rm -rf $LOG_DIR/tmp/*
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 3 · important · `DAYS` is hard-coded, the second argument is ignored**

The requirement is that the retention period comes from the second argument (7 by default). The script always uses 7, so `cleanup_logs.sh dir 30` still deletes files older than a week. It needs `days=${2:-7}` and a check that it is a number: otherwise `-mtime +abc` makes `find` fail in the middle of the work.

**PR comment:** "Read `DAYS` from `$2` and validate the number"

</details>

<details><summary>Problem 2</summary>

**Line 5 · blocker · `cd` without a check and without `set -e`**

If the directory does not exist, `cd` prints an error but the script goes on: the loop deletes `*.log` in the directory it was started from (for cron that is the home directory). The requirement is to delete nothing when the directory is missing. It needs `set -euo pipefail` and an explicit `[[ -d $dir ]]` check.

**PR comment:** "Add `set -euo pipefail` and a directory check"

</details>

<details><summary>Problem 3</summary>

**Line 6 · important · parsing `ls` output and unquoted expansions: names with spaces**

An unquoted `$(ls ...)` is split on spaces: the file `old report.log` becomes two words `old` and `report.log`, both "missing", and the file is never deleted. The same happens with `find $f` and `rm $f`. Do not parse the output of `ls`; iterate over files with a glob (`for f in *.log`) or use `find`, and quote every variable.

**PR comment:** "Do not parse `ls`: use `find ... -delete` and quotes"

</details>

<details><summary>Problem 4</summary>

**Line 12 · blocker · an empty `$LOG_DIR` turns `rm -rf` into deleting `/tmp/*` (and a similar case into `/*`)**

If the script runs without an argument, `LOG_DIR` is empty and `$LOG_DIR/tmp/*` expands to `/tmp/*`: it erases the temporary files of every process. The classic disaster is `rm -rf $DIR/` with an empty variable deleting `/`. Protection: `${1:?usage...}` (the script stops when the argument is missing), `set -u`, quotes, and better `find "$dir/tmp" -mindepth 1 -delete`, which can never leave the given directory.

**PR comment:** "Blocker: validate the argument (`${1:?}`) and avoid `rm -rf` with a variable"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 1.** `#!/bin/bash` on a Linux server works, and the script is started as `bash cleanup_logs.sh`, so the shebang breaks nothing. `#!/usr/bin/env bash` is more portable (bash is not in `/bin` everywhere), but that is a wish, not a defect.

</details>

<details><summary>Comments that do not count</summary>

If the logs are rotated by `logrotate`, a separate script may be redundant. But that is a question for the task, not for the code.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/cleanup-logs/cleanup_logs.sh](code/fixed/cleanup-logs/cleanup_logs.sh), [code/tests/cleanup-logs.bats](code/tests/cleanup-logs.bats).

```bash
cd tracks/linux/code-review/code
bats tests/cleanup-logs.bats
```

</details>

<details><summary>Related materials</summary>

- [Bash scripting](../modules/09-bash-scripting/overview.en.md)
- [Files and permissions](../modules/04-files-and-permissions/overview.en.md)
- [Scheduling tasks](../modules/14-scheduling-tasks/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Bash manual: Shell expansions (word splitting)](https://www.gnu.org/software/bash/manual/html_node/Word-Splitting.html)
- [Bash manual: The Set Builtin (-e, -u, pipefail)](https://www.gnu.org/software/bash/manual/html_node/The-Set-Builtin.html)
- [Bash manual: Shell parameter expansion](https://www.gnu.org/software/bash/manual/html_node/Shell-Parameter-Expansion.html)
- [GNU findutils: Deleting files](https://www.gnu.org/software/findutils/manual/html_mono/find.html#Deleting-Files)
- [Greg's Wiki: Why you shouldn't parse the output of ls](https://mywiki.wooledge.org/ParsingLs)

</details>
