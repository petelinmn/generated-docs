---
title: "02 · A database backup script"
lang: en
track: linux
kind: code-review
doc: task
slug: 02-database-backup
part: 2
tags: [code-review]
versions: "GNU bash 5, GNU coreutils and findutils (Git Bash on Windows also works)"
status: draft
updated: 2026-12-16
---


# 02 · A database backup script 🟡

🌐 [Русский](02-database-backup.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A nightly cron script `backup_db.sh DB_NAME DEST_DIR`: dumps MySQL, compresses and puts the file into the backup directory; backups older than 14 days are deleted. The password comes from the `DB_PASSWORD` environment variable.

Requirements:

- If the dump fails, the script exits with an error, does **not** create a file that looks like a backup and does **not** delete the old backups.
- An unfinished backup must not look like a finished one.
- The password is not visible to other users of the server in the process list.
- The destination directory may contain spaces.

## Code

`backup_db.sh`:

```bash
#!/bin/bash
# Usage: backup_db.sh DB_NAME DEST_DIR   (DB_PASSWORD comes from the environment)
DB=$1
DEST=$2
STAMP=$(date +%Y-%m-%d)

mysqldump -u backup -p"$DB_PASSWORD" "$DB" | gzip > $DEST/$DB-$STAMP.sql.gz
echo "backup done: $DEST/$DB-$STAMP.sql.gz"

find $DEST -name '*.sql.gz' -mtime +14 -delete
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 1 blocker and 3 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 7 · blocker · a `mysqldump` failure in a pipeline goes unnoticed**

The status of a pipeline is the status of its **last** command, that is `gzip`, which successfully compressed what it got (even nothing). The script prints `backup done`, returns 0, and then `find ... -delete` removes the old copies: after two weeks of such nights there is no working backup left while the cron monitoring is green. It needs `set -o pipefail` (the pipeline status becomes that of the first failed command) and `set -e`.

**PR comment:** "Blocker: `set -euo pipefail`"

</details>

<details><summary>Problem 2</summary>

**Line 7 · important · the password in the process arguments**

Command-line arguments are visible to any user of the server: `ps aux` or `/proc/<pid>/cmdline` show `-ps3cret`. The requirement is that the password is not visible. Pass it through the `MYSQL_PWD` environment variable for one command (`MYSQL_PWD=$DB_PASSWORD mysqldump ...`; the process environment is readable only by its owner and root) or through a `--defaults-extra-file` with mode `600`.

**PR comment:** "Do not pass the password as an argument"

</details>

<details><summary>Problem 3</summary>

**Line 7 · important · the dump is written straight into the final file**

If the script crashes or the server reboots in the middle of the dump, a truncated file with the real name stays on the disk, indistinguishable from a good copy. Write into a temporary file in the same directory (`mktemp`) and `mv` it after success: a rename within one filesystem is atomic. `trap ... EXIT` removes the temporary file on failure.

**PR comment:** "Write to a temporary file and rename"

</details>

<details><summary>Problem 4</summary>

**Line 10 · important · `$DEST` without quotes**

A directory with a space (`/srv/my backups`) splits into two words: the redirection `> $DEST/...` fails with `ambiguous redirect` and `find $DEST` searches two non-existent directories. Quote every variable expansion in double quotes: `"$dest/$db-$stamp.sql.gz"`.

**PR comment:** "Quote the variables"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 5.** An unquoted command substitution on the right side of an assignment is safe: in `VAR=$(...)` the words are neither split nor globbed, so `STAMP=$(date ...)` and `STAMP="$(date ...)"` are the same. A warning about quotes here would be a false one.

</details>

<details><summary>Comments that do not count</summary>

Checking the restore (`gzip -t`, a trial load into a test database) is worth adding as a separate task: a backup that has never been restored is not a backup.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/database-backup/backup_db.sh](code/fixed/database-backup/backup_db.sh), [code/tests/database-backup.bats](code/tests/database-backup.bats).

```bash
cd tracks/linux/code-review/code
bats tests/database-backup.bats
```

</details>

<details><summary>Related materials</summary>

- [Bash scripting](../modules/09-bash-scripting/overview.en.md)
- [Scheduling tasks](../modules/14-scheduling-tasks/overview.en.md)
- [Processes and signals](../modules/06-processes/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Bash manual: Pipelines (pipefail)](https://www.gnu.org/software/bash/manual/html_node/Pipelines.html)
- [MySQL: Environment variables (MYSQL_PWD)](https://dev.mysql.com/doc/refman/8.4/en/environment-variables.html)
- [mktemp(1)](https://man7.org/linux/man-pages/man1/mktemp.1.html)
- [rename(2): atomic replacement](https://man7.org/linux/man-pages/man2/rename.2.html)

</details>
