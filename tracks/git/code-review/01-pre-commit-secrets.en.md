---
title: "01 · A pre-commit hook: keys and big files"
lang: en
track: git
kind: code-review
doc: task
slug: 01-pre-commit-secrets
part: 1
tags: [code-review]
versions: "Git 2.4x, GNU bash 5 (Git Bash on Windows also works); every test uses a temporary repository and a local bare remote"
status: draft
updated: 2026-12-16
---


# 01 · A pre-commit hook: keys and big files 🟢

🌐 [Русский](01-pre-commit-secrets.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A `pre-commit` hook for a shared repository. It must keep accidentally added secrets and heavy files out of commits.

Requirements:

- The hook checks what **will be committed** (the staged content), not what lies in the working directory.
- If an added or modified file contains an AWS key (`AKIA` and 16 capital letters or digits), the commit is rejected with code `1` and the file name is named on stderr.
- A file larger than 1 MB (1048576 bytes) is rejected too.
- File names may contain spaces; deleted files and binary files must not break the hook.

## Code

`pre-commit`:

```bash
#!/bin/sh
for f in $(git diff --cached --name-only); do
  if grep -q 'AKIA[0-9A-Z]\{16\}' $f; then
    echo "secret in $f"
  fi
done
exit 0
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 2 · important · names with spaces and deleted files**

`for f in $(…)` splits the output on spaces: the file `my file.txt` becomes two words, `my` and `file.txt`, and the check runs on files that do not exist. Also `--name-only` lists deleted files too, for which `grep` prints `No such file`. Names are read with `-z` in a `while read -d ''` loop and deleted files are cut off with the filter `--diff-filter=ACM`.

**PR comment:** "Read names with `-z` and skip deleted files (`--diff-filter=ACM`)"

</details>

<details><summary>Problem 2</summary>

**Line 3 · blocker · the working file is checked, not the index**

`grep` reads the file from disk while the commit gets the content of the index. If the key is removed from the working file after `git add` (or added to it), the hook errs both ways: it misses a secret that sits in the index and accuses a clean staged file. The staged text is read through `git show :path` (or `git cat-file blob :path`).

**PR comment:** "Blocker: read the index (`git show :$f`), not the working file"

</details>

<details><summary>Problem 3</summary>

**Line 6 · important · no file size check**

The 1 MB requirement is not implemented at all: the hook never looks at the size. A heavy file stays in the history forever and bloats every clone. The size of the staged object is given by `git cat-file -s :path`.

**PR comment:** "Add a size check (`git cat-file -s`)"

</details>

<details><summary>Problem 4</summary>

**Line 7 · blocker · the hook blocks nothing: the exit code is always `0`**

The hook only prints `secret in …` and exits with `0`, while `pre-commit` cancels a commit only with a non-zero code. The secret goes into the history and the warning is lost among the rest of the `git commit` output. It must remember that something was found and finish with `exit 1`.

**PR comment:** "Blocker: the hook must finish with `exit 1`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 3.** The string `AKIA[0-9A-Z]\{16\}` in the hook looks like a leaked key, but it is a search pattern: the brackets and the quantifier keep it from matching a real key, and the hook itself can be committed. The mistake is not the pattern but where and how it is applied.

</details>

<details><summary>Comments that do not count</summary>

Hooks live in `.git/hooks` and are not part of the repository: a team distributes them through `core.hooksPath` or a tool such as pre-commit. A local hook can be skipped with `--no-verify`, so the same check also goes into CI.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/pre-commit-secrets/pre-commit](code/fixed/pre-commit-secrets/pre-commit), [code/tests/pre-commit-secrets.bats](code/tests/pre-commit-secrets.bats).

```bash
cd tracks/git/code-review/code
bats tests/pre-commit-secrets.bats
```

</details>

<details><summary>Related materials</summary>

- [Hooks and attributes](../modules/10-hooks-and-attributes/overview.en.md)
- [Git basics](../modules/01-basics/overview.en.md)
- [Large repositories](../modules/13-large-repositories/overview.en.md)
- [Signing and security](../modules/15-signing-and-security/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Git: githooks (pre-commit)](https://git-scm.com/docs/githooks#_pre_commit)
- [Git: git-diff (--cached, --diff-filter, -z)](https://git-scm.com/docs/git-diff)
- [Git: git-cat-file](https://git-scm.com/docs/git-cat-file)
- [Git: git-show (object names such as :path)](https://git-scm.com/docs/git-show)

</details>
