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
updated: 2026-12-28
---

# Hooks and attributes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## What this module is about

Team agreements ("do not commit `.env`", "a message starts with `feat:`", "do not publish drafts") get broken without a check. From [module 03](../03-remotes/basics.en.md) it is known that `push` sends commits to the server. Hooks let a check be built right into Git commands. By the end of the module the reader can:

- write the hooks `pre-commit`, `commit-msg`, `post-commit`, `pre-push`;
- distribute hooks to a team through `core.hooksPath`;
- diagnose a hook that "does not fire";
- configure line endings through `.gitattributes`.

## The model: checkpoints on the team's path

A hook is a "controller" script that Git calls at points of its work. The file name sets the event: `pre-commit` (before the commit is created), `commit-msg` (checking the message), `pre-push` (before sending), `post-commit` (after the commit). One rule: for a hook with the prefix `pre-` a non-zero exit code means **cancelling** the operation; `post-` hooks cancel nothing. A hook receives data through arguments and standard input and sees the repository. The file `.gitattributes` is a different mechanism: it sets **path attributes** (how to treat line endings, what is binary) and does not run code.

```mermaid
flowchart LR
  C["git commit"] --> P1["pre-commit"] --> P2["commit-msg"] --> OK["commit created"] --> P3["post-commit"]
  PU["git push"] --> P4["pre-push"] -->|"exit 0"| S["server"]
  P4 -->|"exit 1"| X["push cancelled"]
```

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

## A scenario: keep a WIP commit off the server

The team agreed not to publish draft commits. An agreement must be checked by a machine: the `pre-push` hook looks at commits that are not on the server yet and rejects the push if a message starts with `wip`. The hook lives in the folder `.githooks` inside the repository because `.git/hooks` is not cloned; `core.hooksPath` points to that folder. At the end a line-ending rule in `.gitattributes`.

```bash
git init -q --bare server.git
git clone -q server.git work 2>/dev/null && cd work
mkdir .githooks
cat > .githooks/pre-push <<'EOF'
#!/bin/sh
# stdin: "<local ref> <local sha> <remote ref> <remote sha>" per pushed ref
while read local_ref local_sha remote_ref remote_sha; do
  if git log --format=%s "$local_sha" --not --remotes 2>/dev/null | grep -qi '^wip'; then
    echo "pre-push: a WIP commit would be published, squash it first" >&2
    exit 1
  fi
done
EOF
chmod +x .githooks/pre-push
git config core.hooksPath .githooks
echo base > app.txt && git add . && git commit -qm "Base"
git push -q origin main
echo "--- a WIP commit is blocked"
echo a >> app.txt && git commit -qam "wip: half done"
git push origin main 2>&1 | tail -2; echo "exit ${PIPESTATUS[0]}"
echo "--- fix the history, push again"
git commit -q --amend -m "feat: finish the feature"
git push origin main 2>&1 | tail -1
echo "--- line endings: one rule for everyone"
printf '* text=auto eol=lf\n*.png binary\n' > .gitattributes
printf 'one\r\ntwo\r\n' > crlf.txt
git add .gitattributes crlf.txt 2>&1 | head -2
git ls-files --eol crlf.txt
```

```text
--- a WIP commit is blocked
pre-push: a WIP commit would be published, squash it first
error: failed to push some refs to '/lab/server.git'
exit 1
--- fix the history, push again
   4090e83..ce494d1  main -> main
--- line endings: one rule for everyone
warning: in the working copy of 'crlf.txt', CRLF will be replaced by LF the next time Git touches it
i/lf    w/crlf  attr/text=auto eol=lf 	crlf.txt
```

### Walkthrough

- The `pre-push` hook receives on standard input one line per pushed ref: the local ref, its hash, the remote ref and the hash on the server. `git log … --not --remotes` selects only commits that are not in any remote branch yet.
- For the commit `wip: half done` the hook prints the reason to stderr and exits with code 1: the `push` is cancelled (`error: failed to push some refs`) and nothing reached the server.
- After `commit --amend` with a proper message the push goes through. A hook can be bypassed (`git push --no-verify`) so a serious rule is duplicated by a check on the server or in CI ([CI/CD track](../../../cicd/overview.en.md)).
- `* text=auto eol=lf` asks Git to store text files with `LF`: `git ls-files --eol` shows `i/lf` (the index holds `LF`) while `w/crlf` (the working copy has `CRLF`); Git warns that it will replace the endings the next time it touches the file.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a quick check before a commit (formatting, secrets) | `pre-commit` | running the full test suite |
| a uniform message format | `commit-msg` | remarks in review |
| do not publish draft commits, run tests before sending | `pre-push` | `pre-commit` (too often) |
| a mandatory check for everyone | CI and branch protection on the server | only a local hook (bypassed by `--no-verify`) |
| hooks for the whole team | `core.hooksPath .githooks` or a hook manager | copying to `.git/hooks` by hand |
| identical line endings in a mixed team | `.gitattributes` (`* text=auto`) | `core.autocrlf` for everyone separately |

Comparison with analogues: Local hooks are a hint for the developer: they are fast but can be bypassed. Server checks (server hooks, CI, branch rules on GitHub and GitLab) are mandatory for everyone but the feedback is slower. The practice: quick checks in `pre-commit`/`pre-push` and full mandatory ones in CI ([CI/CD track](../../../cicd/overview.en.md)). Hook managers (pre-commit, Husky, Lefthook) simplify distribution. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Why do hooks in `.git/hooks` not reach colleagues on `git clone`?
2. What happens if a `pre-commit` hook lacks the execute permission?
3. Why does a check only in a local hook not guarantee that the rule is kept?

<details>
<summary>Answers</summary>

1. The `.git` folder is internal and not part of history; that is why shared hooks are kept in an ordinary repository folder and connected with `core.hooksPath`.
2. Git skips it: it prints the hint `hook was ignored because it's not set as executable` and the commit goes through without the check. `chmod +x` and a `#!` line are needed.
3. A hook can be bypassed with `--no-verify` or not installed: the rule must be duplicated by a check on the server or in CI.

</details>

## Beginner mistakes

- ❌ A hook that is not executable or lacks `#!` → ✅ `chmod +x` and a first line `#!/bin/sh`.
- ❌ Assuming everyone has the hook → ✅ `core.hooksPath` and a mandatory check in CI.
- ❌ A slow hook on every commit → ✅ fast checks in `pre-commit`, heavy ones in `pre-push`/CI.
- ❌ Printing to stdout and expecting the user to see it → ✅ print the reason for refusal to stderr.

## Summary

- A hook is an executable file named after an event; for `pre-*` a non-zero exit code cancels the operation and `post-*` cancels nothing.
- The reason for refusal is printed to stderr and the exit code is 1.
- `.git/hooks` is not cloned: shared hooks live in the repository and `core.hooksPath` points to them.
- A hook without the execute permission silently does not fire; Git only hints.
- Local hooks can be bypassed: mandatory rules are duplicated on the server and in CI. `.gitattributes` configures line endings and binary files.

**Next:** how Git itself is built — objects, hashes and references — in [module 11](../11-internals/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [03 · Remote repositories](../03-remotes/basics.en.md)

## Sources

- [Pro Git: Git Hooks](https://git-scm.com/book/en/v2/Customizing-Git-Git-Hooks)
- [githooks](https://git-scm.com/docs/githooks)
- [gitattributes](https://git-scm.com/docs/gitattributes)
