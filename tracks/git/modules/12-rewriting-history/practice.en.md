---
title: "Practicum: rewriting history"
lang: en
track: git
kind: module
doc: practice
slug: 12-rewriting-history
part: 3
tags: [git, filter-branch, filter-repo, force-with-lease, history-rewriting, secrets, range-diff]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Practicum: rewriting history

🌐 [Русский](practice.ru.md) · **English**

Changing the author, removing a secret from every commit, publishing rewritten history, `range-diff` and notes. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Git settings come from a temporary file, so your global configuration is not touched. The variables last until the terminal is closed.

```bash
git --version
mkdir /tmp/git-practice-12 && cd /tmp/git-practice-12   # a new, empty folder
export GIT_CONFIG_GLOBAL="$PWD/gitconfig" GIT_CONFIG_NOSYSTEM=1 GIT_PAGER=cat   # an isolated configuration
git config --global user.name "Ann Dev"
git config --global user.email ann@example.com
git config --global init.defaultBranch main
git config --global core.autocrlf false
git config --global advice.detachedHead false
```

```text
git version 2.50.1.windows.1
```

## Part 1. The filter-repo tool

`git filter-repo` is not part of Git and is installed separately.

```bash
python -m pip install --user git-filter-repo
```

```bash
git filter-repo --version
```

```text
a40bce548d2c
```

## Part 2. A repository with a secret

```bash
git init -q --bare server.git
git clone -q server.git work 2>/dev/null && cd work
echo "print('shop')" > app.py && git add . && git commit -qm "Add app"
echo "DB_PASSWORD=hunter2" > secret.env
echo "db = connect(password='hunter2')" >> app.py
git add . && git commit -qm "Add database access"
echo "print('v2')" >> app.py && git commit -qam "Update app"
git push -q origin main
git log --oneline -S"hunter2"                    # the secret is in history
cd ..
```

```text
08e522c Add database access
```

## Part 3. Removing the secret

Revoke or rotate the secret first: copies of the history may already exist. `filter-repo` rewrites history and by default works only in a fresh clone.

```bash
git clone -q --no-local server.git clean && cd clean
printf 'hunter2==>***REMOVED***\n' > ../replacements.txt
git filter-repo --quiet --invert-paths --path secret.env --replace-text ../replacements.txt     # DANGEROUS: rewrites history
git log --oneline
git log --all --oneline -S"hunter2" | wc -l      # 0: gone from every commit
git show HEAD:app.py
git remote -v | wc -l                            # filter-repo removes the remote on purpose
```

```text
NOTICE: Removing 'origin' remote; see 'Why is my origin removed?'
        in the manual if you want to push back there.
        (was /tmp/git-practice-12/server.git)
New history written in 0.68 seconds; now repacking/cleaning...
Completely finished after 1.40 seconds.
fedf42f Update app
2ccf91b Add database access
b3f2501 Add app
0
print('shop')
db = connect(password='***REMOVED***')
print('v2')
0
```

## Part 4. Publishing the rewritten history

```bash
git remote add origin ../server.git
git push --force --mirror origin 2>&1 | tail -1  # DANGEROUS: replaces everything on the server
git -C ../server.git log --oneline
cd ..
git -C work fetch -q
git -C work status -sb | head -1                 # the old clone has diverged
git -C work log --oneline -S"hunter2" | wc -l    # and still has the secret: clone again
```

```text
 + 775303f...fedf42f main -> main (forced update)
fedf42f Update app
2ccf91b Add database access
b3f2501 Add app
## main...origin/main [ahead 2, behind 2]
1
```

## Part 5. Changing the author

```bash
git init -q authors && cd authors
for i in 1 2 3; do echo $i > f$i; git add .; git -c user.email=wrong@example.com commit -qm "c$i"; done
git log --format='%s %ae'
git rebase -q -r --root --exec 'git commit --amend --no-edit --reset-author -q'
git log --format='%s %ae'
```

```text
c3 wrong@example.com
c2 wrong@example.com
c1 wrong@example.com
c3 ann@example.com
c2 ann@example.com
c1 ann@example.com
```

## Part 6. range-diff: what changed in a series

```bash
git switch -qc v1 && echo a > a.txt && git add . && git commit -qm "Add a" && seq 1 10 > b.txt && git add . && git commit -qm "Add b"
git switch -qc v2 main && git cherry-pick v1~1 >/dev/null && seq 1 10 | sed 's/^5$/five/' > b.txt && git add . && git commit -qm "Add b"
git range-diff main v1 v2
```

```text
1:  01e095a = 1:  01e095a Add a
2:  4622e16 ! 2:  afc6d64 Add b
    @@ b.txt (new)
     +2
     +3
     +4
    -+5
    ++five
     +6
     +7
     +8
```

## Part 7. Notes: a comment without rewriting

```bash
git switch -q main
git rev-parse --short HEAD
git notes add -m "reviewed" HEAD
git rev-parse --short HEAD                       # the id is the same
git log -1 --format='%h %s | note: %N'
```

```text
9d3b519
9d3b519
9d3b519 c3 | note: reviewed
```

## Cleaning up

```bash
cd ~ && rm -rf /tmp/git-practice-12
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM GIT_PAGER
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
