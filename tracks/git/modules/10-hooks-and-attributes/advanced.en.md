---
title: "Hooks and attributes: advanced"
lang: en
track: git
kind: module
doc: advanced
slug: 10-hooks-and-attributes
part: 2
tags: [git, hooks, pre-commit, gitattributes, line-endings, crlf, filters]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Hooks and attributes: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## pre-push

```console
$ cat .githooks/pre-push
#!/bin/sh
# stdin: <local ref> <local sha> <remote ref> <remote sha>
while read lref lsha rref rsha; do echo "pre-push: $lref -> $rref"; done
echo "pre-push: remote=$1"
exit 1
$ git push origin main; echo "exit $?"
pre-push: refs/heads/main -> refs/heads/main
pre-push: remote=origin
error: failed to push some refs to '../srv.git'
exit 1
$ git push --no-verify -q origin main; echo "exit $?"
exit 0
```

`pre-push` receives the remote's name (`$1`), its address (`$2`) and, on stdin, lines `<local ref> <hash> <remote ref> <hash>`. From them you can, for example, forbid pushing to `main` or run tests only for the commits being pushed. `--no-verify` skips it.

## Name clash: .git/hooks and core.hooksPath

With `core.hooksPath` Git looks **only** in the given folder, not in `.git/hooks`. The path can be relative (to the root of the working tree) or absolute; a common folder for all repositories can be set in the global config.

## Line endings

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

The columns of `git ls-files --eol`: `i/` is how it is stored in the index, `w/` in the working tree, `attr/` which attribute applies. `i/crlf` means `CRLF` got into the repository.

- `text=auto`: Git detects text itself and normalizes it to `LF` when adding;
- `eol=lf` / `eol=crlf`: which line endings to write to the working tree (`.sh` scripts always with `LF`, `.bat` with `CRLF`);
- `binary`: do not touch and do not compare line by line;
- `git add --renormalize .` recalculates already committed files by the new rules.

### What check-attr shows

```console
$ git check-attr -a run.sh win.txt data.bin
run.sh: text: set
run.sh: eol: lf
win.txt: text: auto
data.bin: binary: set
data.bin: diff: unset
data.bin: merge: unset
data.bin: text: unset
$ git check-attr text eol -- run.bat
run.bat: text: set
run.bat: eol: crlf
```

### A safeguard: safecrlf

```console
$ git -c core.safecrlf=true -c core.autocrlf=input add f1.txt   # f1.txt has CRLF
fatal: CRLF would be replaced by LF in f1.txt
$ git -c core.autocrlf=input add f1.txt
warning: in the working copy of 'f1.txt', CRLF will be replaced by LF the next time Git touches it
$ git ls-files --eol f1.txt
i/lf    w/crlf  attr/text=auto        	f1.txt
```

`core.safecrlf=true` stops an operation that would irreversibly change line endings; `warn` only warns.

## export-ignore and export-subst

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

`export-ignore` excludes paths from `git archive` (and from archives the host builds); `export-subst` substitutes placeholders like `$Format:%h$`, handy for baking in a release hash.

## Best practices

- Commit `.gitattributes` on the first day of a project with `* text=auto` and explicit `eol` for scripts.
- After changing the rules: `git add --renormalize .` and a separate commit.
- Keep hooks fast and duplicate them in CI: a hook can be bypassed.
- Do not put secrets or network calls in hooks.

## Related materials

- [Expert](expert.en.md)
- [03 · Remote repositories](../03-remotes/advanced.en.md)

## Sources

- [githooks: pre-push](https://git-scm.com/docs/githooks#_pre_push)
- [gitattributes: Checking-out and checking-in](https://git-scm.com/docs/gitattributes#_checking_out_and_checking_in)
- [git-ls-files: --eol](https://git-scm.com/docs/git-ls-files)
- [git-check-attr](https://git-scm.com/docs/git-check-attr)
