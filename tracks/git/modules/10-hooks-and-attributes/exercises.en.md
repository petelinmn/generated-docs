---
title: "Exercises: Hooks and attributes"
lang: en
track: git
kind: module
doc: exercises
slug: 10-hooks-and-attributes
part: 2
tags: [git, hooks, pre-commit, gitattributes, line-endings, crlf, filters]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Exercises: Hooks and attributes

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. 🟢 Forbid `.env`

**Task:** write a `pre-commit` that refuses a commit when the index contains a `.env` file.

**Expected result:** a commit with `.env` is rejected with code 1, and passes with `--no-verify`.

<details><summary>Hint</summary>

`git diff --cached --name-only` and `grep`.

</details>

<details><summary>Solution</summary>

```console
$ cat .git/hooks/pre-commit
#!/bin/sh
if git diff --cached --name-only | grep -q '\.env$'; then
  echo "pre-commit: refusing to commit a .env file" >&2
  exit 1
fi
$ git add .env
$ git commit -m "add env"; echo "exit $?"
pre-commit: refusing to commit a .env file
exit 1
$ git commit --no-verify -m "add env anyway"; echo "exit $?"
[main 1d56791] add env anyway
 1 file changed, 1 insertion(+)
 create mode 100644 .env
exit 0
```

</details>

## 2. 🟡 Message format

**Task:** add a hook that requires a subject like `feat: …`, `fix: …`, `docs: …` or `chore: …`.

**Expected result:** `update` is rejected, `fix: update` is accepted.

<details><summary>Hint</summary>

`commit-msg` gets the message file in `$1`.

</details>

<details><summary>Solution</summary>

```console
$ cat .git/hooks/commit-msg
#!/bin/sh
# $1 is the file with the message
if ! grep -qE '^(feat|fix|docs|chore): ' "$1"; then
  echo "commit-msg: subject must start with feat|fix|docs|chore:" >&2
  exit 1
fi
$ git commit -am "update"; echo "exit $?"
commit-msg: subject must start with feat|fix|docs|chore:
exit 1
$ git commit -am "fix: update"; echo "exit $?"
[main 25e14ef] fix: update
 1 file changed, 1 insertion(+)
exit 0
```

</details>

## 3. 🟡 Hooks for everyone

**Task:** make the team's hooks live in the repository and work for every participant.

**Expected result:** after `git config core.hooksPath .githooks` the hook from the repository fires.

<details><summary>Hint</summary>

You need a folder inside the repository and a path setting.

</details>

<details><summary>Solution</summary>

```console
$ git config core.hooksPath .githooks      # a folder inside the repository
$ git commit -qam "fix: shared"
shared pre-commit ran
$ ls c2/.git/hooks | head -3               # a fresh clone: only the samples
applypatch-msg.sample
commit-msg.sample
fsmonitor-watchman.sample
```

</details>

## 4. 🟡 Uniform line endings

**Task:** the repository has a file `win.txt` with CRLF. Configure `.gitattributes` so the index holds `LF` and `.sh` always has `LF`.

**Expected result:** `git ls-files --eol` shows `i/lf`.

<details><summary>Hint</summary>

`text=auto` and `git add --renormalize`.

</details>

<details><summary>Solution</summary>

```console
$ git ls-files --eol                       # index / working tree / attribute
i/-text w/-text attr/                 	data.bin
i/lf    w/lf    attr/                 	unix.txt
i/crlf  w/crlf  attr/                 	win.txt
$ cat .gitattributes
* text=auto
*.sh text eol=lf
*.bat text eol=crlf
*.bin binary
$ git add --renormalize . && git status -s
M  win.txt
?? .gitattributes
?? run.bat
?? run.sh
$ git ls-files --eol
i/-text w/-text attr/-text            	data.bin
i/lf    w/lf    attr/text=auto        	unix.txt
i/lf    w/crlf  attr/text=auto        	win.txt
warning: in the working copy of 'win.txt', CRLF will be replaced by LF the next time Git touches it
```

</details>

## 5. 🔴 An archive without tests

**Task:** build a release archive without the `tests/` directory and substitute the short commit hash into the file `VERSION`.

**Expected result:** the archive has no `tests/`, and `VERSION` contains the hash.

<details><summary>Hint</summary>

`export-ignore` and `export-subst`.

</details>

<details><summary>Solution</summary>

```console
$ echo 'tests/ export-ignore' >> .gitattributes
$ git archive HEAD | tar -t | sort            # tests/ is not in the archive
.gitattributes
data.bin
f1.txt
main.py
run.bat
run.sh
unix.txt
win.txt
$ echo 'VERSION export-subst' >> .gitattributes
$ echo '$Format:%h$' > VERSION && git add -A && git commit -qm v
$ git archive HEAD VERSION | tar -xO         # substituted only in the archive
5a7d989
```

</details>
