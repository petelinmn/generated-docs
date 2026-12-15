---
title: "Exploring history: expert"
lang: en
track: git
kind: module
doc: expert
slug: 05-exploring-history
part: 1
tags: [git, log, diff, blame, pickaxe, history, revision]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Exploring history: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Commits form a directed acyclic graph: each has one or more parents. `git log` walks the graph from the given tips, cutting off what is reachable from the "excluded" ones (`^X`, and `A..B` ≡ `B ^A`). The walk goes by commit dates, so the order in `log` does not always match topological order; `--topo-order` guarantees a descendant is shown before its parents, and `--date-order` and `--author-date-order` change the criterion.

`git diff` compares trees. Renames are **not stored**: Git detects them by content similarity during comparison (default threshold 50%, so `R100` is an exact match). The same goes for `--follow` and `blame`: they compute renames, they do not read them.

`blame` starts at the latest version of the file and goes back through parents, "passing the blame" to a line until it is found unchanged in the parent.

## Reference

### Revisions

| Notation | Meaning |
|---|---|
| `HEAD`, `@` | the current commit |
| `X^`, `X^1` | first parent; `X^2` is the second (of a merge) |
| `X~3` | three steps along first parents (`X^^^`) |
| `name@{n}` | where the reference was n changes ago (reflog) |
| `@{upstream}`, `@{u}` | the tracked branch |
| `:/text` | the newest commit whose message matches the regex |
| `X:path` | a file in a commit (blob) |
| `A..B` | reachable from B, not from A |
| `A...B` | reachable from one, not both (symmetric difference) |
| `^A B` | the same as `A..B` |
| `--all` | all references; `--branches`, `--tags`, `--remotes` |

### log filters

| Option | Effect |
|---|---|
| `--author`, `--committer`, `--grep` | search metadata (regex) |
| `--since`, `--until` (`--after`, `--before`) | by date; understands "2 weeks ago" |
| `--merges`, `--no-merges` | only or without merges |
| `--first-parent` | the main line only |
| `--diff-filter=ACDMRT` | by file change type |
| `-S`, `-G`, `-L` | pickaxe and fragment history |
| `--follow` | follow renames (one file) |
| `--reverse` | oldest first |
| `--left-right` | mark the side for `A...B` |

### Formatting

| Code | Meaning |
|---|---|
| `%H`, `%h` | hash, short hash |
| `%an`, `%ae` | author, email |
| `%ad`, `%ar`, `%ai` | author date: formatted, relative, ISO |
| `%cn`, `%cd` | committer, commit date |
| `%s`, `%b` | subject, body |
| `%P` | parent hashes |
| `%d` | decoration (branches, tags) |

`--date=short|iso|relative|format:…`; `--pretty=oneline|short|medium|full|fuller|format:…`.

### diff

| Option | Effect |
|---|---|
| `--stat`, `--numstat`, `--shortstat` | summary |
| `--name-only`, `--name-status` | names only |
| `-w`, `--ignore-space-change` | ignore whitespace |
| `--word-diff`, `--color-moved` | by word; highlight moved code |
| `--diff-algorithm=myers|minimal|patience|histogram` | difference algorithm |
| `-M`, `-C` | detect renames and copies |
| `--check` | whitespace errors |

## Gotchas

### Without --follow the history stops at a rename

```console
$ git log --oneline -- math_ops.py          # stops at the rename
536a68b Rename calc
$ git log --follow --oneline -- math_ops.py # follows it
536a68b Rename calc
d0307ba Fix sub order
17b143d Refactor sub
c3ddf89 Add sub
f25ee94 Add calc
```

### Two dots versus three

```console
$ git log --oneline main..f          # in f, not in main
94599d2 F
$ git log --oneline --left-right main...f   # in either, not in both
< d9724f4 M
> 94599d2 F
$ git diff main...f --stat           # changes of f since the common ancestor
 f | 1 +
 1 file changed, 1 insertion(+)
$ git diff main..f --stat            # the difference between the two tips
 f | 1 +
 m | 1 -
 2 files changed, 1 insertion(+), 1 deletion(-)
```

`diff main..f` also shows the **reverse** change from `main` (`m | 1 -`): it is the difference between two tips. For "what the branch brings" you need `...`. But in `log` the same `..` and `...` mean something else: `..` is a one-sided filter, `...` covers both sides.

### -S and -G answer different questions

```console
$ git log -S"b - a" --oneline       # the number of occurrences of the string changed
d0307ba Fix sub order
17b143d Refactor sub
$ git log -G"return a - b" --oneline # a changed line matches the regex
d0307ba Fix sub order
17b143d Refactor sub
c3ddf89 Add sub
```

`-S` will not show a commit that merely replaced a string with another with the same count; `-G` will.

### blame names the last toucher, not the author of the idea

```console
$ git blame -s a.txt | head -2       # the "Reindent" commit owns every line
919b9d8d 1)     one
919b9d8d 2)     two
$ git blame -ws a.txt | head -2      # -w ignores whitespace changes
^2970de7 1)     one
^2970de7 2)     two
$ git blame -s --ignore-rev 919b9d8 a.txt | head -2
^2970de7 1)     one
^2970de7 2)     two
$ echo 919b9d8… > .git-blame-ignore-revs
$ git -c blame.ignoreRevsFile=.git-blame-ignore-revs blame -s a.txt | head -2
^2970de7 1)     one
^2970de7 2)     two
```

### shortlog without a tty waits for standard input

```console
$ git shortlog -sn HEAD
     5	Ann
     2	Bob
     1	Cid
$ git shortlog -sn                    # no tty and no revision: it waits on stdin
```

In scripts and CI give a revision (`HEAD`), otherwise the command reads stdin and "hangs" or prints nothing.

### log order and dates

`log` sorts by commit date, and dates can be forged or wrong (moves between time zones, `rebase`). For a reliable ancestor order use `--topo-order`.

## Trade-offs and alternatives

| Task | Option | Note |
|---|---|---|
| Search history | `log -S/-G` | slow on large repositories |
| Search text | `git grep` | tracked files only |
| Origin of a line | `blame` | hidden by reformatting |
| Regression | `git bisect` | needs a good/bad test |
| Visualization | `gitk`, `git log --graph` | graphics with nothing to install |

## Interview questions

**1. How does `A..B` differ from `A...B`?**

<details><summary>Answer</summary>

`A..B` is commits in `B` that are not in `A`; `A...B` is commits reachable from one of the two but not from both. In `diff`, `A...B` compares with the common ancestor.

</details>

**2. How do you see a file's history across a rename?**

<details><summary>Answer</summary>

`git log --follow -- file`. Without `--follow` the history stops at the rename.

</details>

**3. How does `-S` differ from `-G`?**

<details><summary>Answer</summary>

`-S`: the number of occurrences of a string changed; `-G`: a line matching the regex changed.

</details>

**4. How do you find when a function disappeared?**

<details><summary>Answer</summary>

`git log -S"function_name" --oneline` or `git log -L:function:file`.

</details>

**5. What does `git diff` show with no arguments?**

<details><summary>Answer</summary>

The working tree against the index: already staged changes are not shown, `--staged` shows them.

</details>

**6. How do you view a file from an old commit without switching?**

<details><summary>Answer</summary>

`git show commit:path`.

</details>

**7. How do you skip a formatting commit in blame?**

<details><summary>Answer</summary>

`git blame --ignore-rev <hash>`, or a `.git-blame-ignore-revs` file with `blame.ignoreRevsFile`.

</details>

**8. What does `HEAD^2` mean?**

<details><summary>Answer</summary>

The second parent of a merge commit, that is the tip of the merged branch.

</details>

**9. How does Git know about a rename if it is not stored?**

<details><summary>Answer</summary>

It computes it from the similarity of the contents of two trees (50% threshold by default).

</details>

**10. Gotcha: `git shortlog -sn` printed nothing in a script. Why?**

<details><summary>Answer</summary>

With no tty and no revision it reads standard input. Add `HEAD`.

</details>

**11. How do you show only the main line's commits?**

<details><summary>Answer</summary>

`git log --first-parent`.

</details>

**12. How do you find a commit by message text without `--grep`?**

<details><summary>Answer</summary>

`git show :/text`, the newest commit whose message matches.

</details>

## Cheat sheet

```bash
git log --oneline --graph --decorate --all
git log main..feature            # what the branch brings
git diff main...feature          # its changes
git log -S"string" --oneline     # when it appeared or vanished
git log --follow -- file
git log -L:function:file
git blame -w -C file
git show commit:path
git shortlog -sn HEAD
```

## Related materials

- [Quiz](quiz.en.md)
- [01 · Git basics](../01-basics/expert.en.md)

## Sources

- [gitrevisions](https://git-scm.com/docs/gitrevisions)
- [git-log: pretty formats](https://git-scm.com/docs/git-log#_pretty_formats)
- [git-diff](https://git-scm.com/docs/git-diff)
- [git-blame](https://git-scm.com/docs/git-blame)
