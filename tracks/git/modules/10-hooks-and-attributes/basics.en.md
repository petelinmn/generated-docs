---
title: "Hooks and attributes: basics"
lang: en
track: git
kind: module
doc: basics
slug: 10-hooks-and-attributes
part: 2
tags: [git, hooks, pre-commit, gitattributes, line-endings, crlf, filters]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Hooks and attributes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked on Git 2.53 in an Ubuntu 26.04 container. Your hashes will differ.

## What a hook is

A hook is a file in `.git/hooks` named after an event, for example `pre-commit`. If the file is executable, Git runs it at the right moment. Exit code `0` means continue, non-zero cancels the operation (for hooks that can cancel).

A new repository has `*.sample` examples in the directory; to enable a hook, remove `.sample` and make the file executable.

## pre-commit: stop a bad commit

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

The hook runs before the commit is created and sees the index (`git diff --cached`). Print the reason to stderr and exit with `1`. The `--no-verify` option skips the check, so it does not replace a check on the server.

## commit-msg: checking the message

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

Git passes the hook the path to the file with the message (`$1`); the hook can check or change it.

## post-commit: a notification

```console
$ cat .git/hooks/post-commit
#!/bin/sh
echo "post-commit: committed $(git rev-parse --short HEAD)"
$ git commit -qam "docs: more"
post-commit: committed 498748f
```

`post-*` hooks run after the operation and **cannot cancel it**; the exit code is ignored.

## Shared hooks for a team

`.git/hooks` is not cloned. Put hooks in a folder inside the repository and point Git at it:

```console
$ git config core.hooksPath .githooks      # a folder inside the repository
$ git commit -qam "fix: shared"
shared pre-commit ran
$ ls c2/.git/hooks | head -3               # a fresh clone: only the samples
applypatch-msg.sample
commit-msg.sample
fsmonitor-watchman.sample
```

Each participant runs `git config core.hooksPath .githooks` once (or an install script or a hook manager does it).

## If a hook "does not fire"

```console
$ chmod -x .githooks/pre-commit
$ git commit -qam "fix: not exec"; echo "exit $?"
hint: The '.githooks/pre-commit' hook was ignored because it's not set as executable.
hint: You can disable this warning with `git config set advice.ignoredHook false`.
exit 0
```

It needs the execute bit (`chmod +x`) and a correct `#!` line.

## Line endings: the essentials

Windows ends lines with `CRLF`, Linux and macOS with `LF`. If a team has both, Git shows "changes" on every line. The most reliable protection is a `.gitattributes` file in the repository:

```text
* text=auto
```

`text=auto` asks Git to detect text files itself and store them in the repository with `LF`. More in the advanced level.

## Beginner mistakes

- ❌ A hook that is not executable or lacks `#!` → ✅ `chmod +x` and a first line `#!/bin/sh`.
- ❌ Assuming everyone has the hook → ✅ `core.hooksPath` and a mandatory check in CI.
- ❌ A slow hook on every commit → ✅ fast checks in `pre-commit`, heavy ones in `pre-push`/CI.
- ❌ Printing to stdout and expecting the user to see it → ✅ print the reason for refusal to stderr.

## Related materials

- [Advanced](advanced.en.md)
- [03 · Remote repositories](../03-remotes/basics.en.md)

## Sources

- [Pro Git: Git Hooks](https://git-scm.com/book/en/v2/Customizing-Git-Git-Hooks)
- [githooks](https://git-scm.com/docs/githooks)
- [gitattributes](https://git-scm.com/docs/gitattributes)
