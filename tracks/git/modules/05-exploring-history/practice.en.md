---
title: "Practicum: exploring history"
lang: en
track: git
kind: module
doc: practice
slug: 05-exploring-history
part: 1
tags: [git, log, diff, blame, pickaxe, history, revision]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Practicum: exploring history

🌐 [Русский](practice.ru.md) · **English**

`log` with filters, `diff` between points, `show`, content search, `blame` and statistics. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Git settings come from a temporary file, so your global configuration is not touched. The variables last until the terminal is closed.

```bash
git --version
mkdir /tmp/git-practice-05 && cd /tmp/git-practice-05   # a new, empty folder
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

## Part 1. A repository with history

```bash
git init -q shop && cd shop
printf 'def total(x):\n    return x\n' > price.py
git add . && GIT_AUTHOR_DATE="2026-12-01T10:00:00" GIT_COMMITTER_DATE="2026-12-01T10:00:00" git commit -qm "Add total"
printf 'def total(x):\n    return x * 1.2\n' > price.py
git commit -qam "Add VAT 20%" --author="Bob Dev <bob@example.com>" --date="2026-12-05T10:00:00"
git mv price.py pricing.py && git commit -qm "Rename price.py to pricing.py"
echo '# shop' > README.md && git add . && git commit -qm "Add readme"
```

## Part 2. log: filters and format

```bash
git log --oneline
git log --author=Bob --oneline
git log --grep=vat -i --oneline
git log --format="%h %an %ad %s" --date=short -3
git log --stat --oneline -2
```

```text
6804340 Add readme
6acf902 Rename price.py to pricing.py
b8767ca Add VAT 20%
833d4f2 Add total
b8767ca Add VAT 20%
b8767ca Add VAT 20%
6804340 Ann Dev 2026-12-28 Add readme
6acf902 Ann Dev 2026-12-28 Rename price.py to pricing.py
b8767ca Bob Dev 2026-12-05 Add VAT 20%
6804340 Add readme
...
6acf902 Rename price.py to pricing.py
 price.py => pricing.py | 0
 1 file changed, 0 insertions(+), 0 deletions(-)
```

## Part 3. diff and show

```bash
git diff HEAD~2 HEAD --stat
git diff --name-status HEAD~3 HEAD
git show HEAD~2 --stat --format="%h %an: %s"
git show HEAD~3:price.py                        # a file as it was in a commit
```

```text
 README.md              | 1 +
 price.py => pricing.py | 0
 2 files changed, 1 insertion(+)
A	README.md
D	price.py
A	pricing.py
b8767ca Bob Dev: Add VAT 20%

 price.py | 2 +-
 1 file changed, 1 insertion(+), 1 deletion(-)
def total(x):
    return x
```

## Part 4. Two dots and three dots

```bash
git switch -qc f HEAD~1 && echo x > f.txt && git add . && git commit -qm "Feature file"
git switch -q main
git log --oneline main..f                       # in f, not in main
git log --oneline --left-right main...f         # in either, not in both
git diff main...f --stat                        # changes of f since the common ancestor
git diff main..f --stat                         # the difference between the two tips
```

```text
7107416 Feature file
> 7107416 Feature file
< 6804340 Add readme
 f.txt | 1 +
 1 file changed, 1 insertion(+)
 README.md | 1 -
 f.txt     | 1 +
 2 files changed, 1 insertion(+), 1 deletion(-)
```

## Part 5. blame, search and deleted files

```bash
git blame --date=short pricing.py
git log -S"1.2" --format="%h %an %s"            # commits that added or removed this text
git log --follow --oneline -- pricing.py        # history through the rename
git grep -n "total"
git rm -q README.md && git commit -qm "Remove readme"
git log --diff-filter=D --format="%h %s" --name-only
git show HEAD~1:README.md                       # restore from the commit before the removal
```

```text
^833d4f2 price.py (Ann Dev 2026-12-01 1) def total(x):
b8767cac price.py (Bob Dev 2026-12-05 2)     return x * 1.2
b8767ca Bob Dev Add VAT 20%
6acf902 Rename price.py to pricing.py
b8767ca Add VAT 20%
833d4f2 Add total
pricing.py:1:def total(x):
0b5d345 Remove readme

README.md
# shop
```

## Part 6. Statistics

```bash
git shortlog -sn HEAD
git rev-list --count HEAD
```

```text
     4	Ann Dev
     1	Bob Dev
5
```

## Cleaning up

```bash
cd ~ && rm -rf /tmp/git-practice-05
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM GIT_PAGER
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
