---
title: "Git for CI/CD: basics"
lang: en
track: cicd
kind: module
doc: basics
slug: 02-git-workflows
part: 1
tags: [git,branching-strategy,pull-request,trunk-based-development,git-tags,semver,conventional-commits,branch-protection]
versions: "Git 2.53, GitHub (rulesets, branch protection)"
status: draft
updated: 2026-12-28
---

# Git for CI/CD: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [01 · What is CI/CD](../01-what-is-cicd/basics.en.md). The output was obtained in an Ubuntu 26.04 container with Git 2.53.0. To make commit hashes repeatable, the commit author and date are fixed with the `GIT_AUTHOR_*`/`GIT_COMMITTER_*` variables (date `2026-12-01T10:00:00Z`).

## What this module is about

A pipeline is started by repository events: a commit, a pull request, a tag. If branches and merges are chaotic the pipeline checks not what goes into the release. The module explains branches, a merge with a merge commit, conflicts, a pull request as a check point and tags as release marks; the through scenario performs these operations with a real Git in a temporary repository. It builds on [module 01](../01-what-is-cicd/basics.en.md) (a pipeline and the event that starts it); Git commands are described in detail in the [Git track](../../../git/overview.en.md).

By the end of the module the reader can:

- work in a separate branch and merge it into `main` with a merge commit;
- recognize a merge conflict and abort a merge;
- explain the role of a pull request for a pipeline;
- put an annotated release tag.

## Branches and commits

A branch is a movable pointer to a commit. Work is done in a separate branch, and `main` stays working:

```mermaid
gitGraph
  commit id: "init"
  branch feature/login
  commit id: "add login"
  commit id: "fix typo"
  checkout main
  commit id: "hotfix"
  merge feature/login
```

## Merging

If `main` has moved on, `git merge --no-ff` creates a **merge commit** with two parents:

```console
$ git switch -c feature/login
Switched to a new branch 'feature/login'
$ echo login > login.txt; git add .; git commit -qm "feat: add login"
$ echo "login v2" > login.txt; git commit -qam "fix: login typo"
$ git switch main
Switched to branch 'main'
$ echo hotfix > hotfix.txt; git add .; git commit -qm "fix: urgent hotfix"
$ git merge --no-ff -m "Merge feature/login" feature/login
Merge made by the 'ort' strategy.
 login.txt | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 login.txt
$ git log --oneline --graph
*   b242afb Merge feature/login
|\
| * aca6fa2 fix: login typo
| * ee46710 feat: add login
* | 3abe785 fix: urgent hotfix
|/
* c640514 feat: initial app
```

If `main` has not changed, the merge is a **fast-forward**: the pointer just moves, no new commit is needed:

```console
$ git switch -c docs; echo readme > README.md; git add .; git commit -qm "docs: readme"; git switch -q main
Switched to a new branch 'docs'
$ git merge docs
Updating b242afb..1d182d1
Fast-forward
 README.md | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 README.md
```

## Conflicts

If both branches changed the same lines, Git does not choose by itself:

```console
$ git merge c1
Auto-merging app.txt
CONFLICT (content): Merge conflict in app.txt
Automatic merge failed; fix conflicts and then commit the result.
$ git status --short
UU app.txt
$ cat app.txt
<<<<<<< HEAD
v2 from main
=======
v2 from c1
>>>>>>> c1
```

Edit the file, keep the correct variant, then `git add app.txt` and `git commit`. Changed your mind — `git merge --abort` restores everything.

## Pull requests

A pull request is a proposal to merge a branch, and CI is built around it:

1. `git push -u origin feature/login` — the branch is on GitHub.
2. A PR into `main` is opened; workflows with the `pull_request` event run.
3. A reviewer looks at the changes, CI shows the status of the checks.
4. If the checks are green and there is an approval, the PR is merged with the chosen method.

PR checks run on a **test merge commit** of the PR with the target branch, not on the bare branch (more in the [expert theory](expert.en.md#internals)).

## Tags

A tag is a fixed label on a commit, usually a release version:

```console
$ git tag v0.9.0 HEAD~3
$ git describe
fatal: No annotated tags can describe '055e575a48078f11b17293bc76fa4c1b32e5c4d7'.
However, there were unannotated tags: try --tags.
$ git describe --tags
v0.9.0-3-g055e575
$ git tag -a v1.0.0 -m "Release 1.0.0" HEAD~1
$ git describe
v1.0.0-1-g055e575
$ git cat-file -t v1.0.0; git cat-file -t v0.9.0
tag
commit
```

- A **lightweight** tag (`git tag v0.9.0`) is just a name for a commit.
- An **annotated** tag (`git tag -a`) is a separate object with an author, date and message. `git describe` without `--tags` sees only these.
- `v1.0.0-1-g055e575` — the nearest tag, the number of commits after it and the abbreviated hash.
- Tags are pushed separately: `git push origin v1.0.0`.

## Common beginner mistakes

- ❌ Working directly in `main` → ✅ a branch and a PR, even for small things.
- ❌ A branch lives for weeks → ✅ merge in small parts.
- ❌ Resolving a conflict without looking at both versions → ✅ understand why each was changed.
- ❌ Lightweight tags for releases → ✅ `git tag -a`.

## An analogy: a draft and a fair copy

An article is written as a draft and a fair copy (`main`) goes to the journal. An editor's corrections go to a copy and get into the fair copy only after a check (a pull request). If two authors edited one line the editor chooses a version manually (a conflict). The number of a journal issue is a tag: it always allows finding what exactly was printed.

```mermaid
gitGraph
  commit id: "init"
  branch feature/login
  commit id: "add login"
  checkout main
  commit id: "hotfix"
  merge feature/login
  commit id: "v1.0.0" tag: "v1.0.0"
```

## A scenario: a branch, a merge, a conflict and a tag

The script creates a temporary repository and calls `git` as an external command. First the branch `feature/login` and a merge with `main` with the flag `--no-ff`. Then two branches change the same line of a file which causes a conflict. At the end an annotated tag is put. The script `flow.py` uses only the Python 3.13 standard library and an installed Git (checked with Git 2.53 on Windows):

```python
import os
import subprocess
import tempfile
from pathlib import Path

def git(cwd, *args, check=True):
    env = dict(os.environ, GIT_AUTHOR_NAME="dev", GIT_AUTHOR_EMAIL="dev@example.com",
               GIT_COMMITTER_NAME="dev", GIT_COMMITTER_EMAIL="dev@example.com")
    r = subprocess.run(["git", *args], cwd=cwd, env=env, capture_output=True, text=True)
    if check and r.returncode != 0:
        raise RuntimeError(r.stderr)
    return r

def commit(d, name, text, msg):
    Path(d, name).write_text(text)
    git(d, "add", name)
    git(d, "commit", "-q", "-m", msg)

with tempfile.TemporaryDirectory() as d:
    git(d, "init", "-q", "-b", "main")
    commit(d, "app.txt", "v1\n", "init")
    git(d, "switch", "-q", "-c", "feature/login")
    commit(d, "login.txt", "login\n", "add login")
    git(d, "switch", "-q", "main")
    commit(d, "app.txt", "v1\nhotfix\n", "hotfix")
    git(d, "merge", "-q", "--no-ff", "-m", "merge login", "feature/login")
    log = git(d, "log", "--graph", "--format=%s").stdout
    print(log.rstrip())
    parents = git(d, "log", "-1", "--format=%p").stdout.split()
    print("merge commit parents:", len(parents))

    # a conflict: two branches change the same line
    git(d, "switch", "-q", "-c", "fix-a"); commit(d, "app.txt", "A\n", "change a")
    git(d, "switch", "-q", "main"); git(d, "switch", "-q", "-c", "fix-b"); commit(d, "app.txt", "B\n", "change b")
    git(d, "switch", "-q", "fix-a")
    r = git(d, "merge", "fix-b", check=False)
    print("merge exit code:", r.returncode, "|", "CONFLICT" in r.stdout)
    print("file during conflict:", Path(d, "app.txt").read_text().splitlines())
    git(d, "merge", "--abort")
    print("after abort:", Path(d, "app.txt").read_text().strip())

    # tags mark releases
    git(d, "switch", "-q", "main")
    git(d, "tag", "-a", "v1.0.0", "-m", "release 1.0.0")
    print("describe:", git(d, "describe", "--tags").stdout.strip())
    print("tags:", git(d, "tag").stdout.split())
```

```text
*   merge login
|\  
| * add login
* | hotfix
|/  
* init
merge commit parents: 2
merge exit code: 1 | True
file during conflict: ['<<<<<<< HEAD', 'A', '=======', 'B', '>>>>>>> fix-b']
after abort: A
describe: v1.0.0
tags: ['v1.0.0']
```

### Walkthrough

- The graph shows the branch `feature/login` and the merge commit `merge login` with two parents (`merge commit parents: 2`). So the history shows which changes came with one branch and the pipeline starts on the result of the merge.
- The conflict: `git merge` returned code `1` and markers `<<<<<<<`, `=======`, `>>>>>>>` with both versions appeared in the file. Git does not guess: it stops and asks a person. The command `git merge --abort` returned the file to the state before the merge (`after abort: A`).
- The tag: `git describe` gave `v1.0.0` because `HEAD` coincides with the tag. A tag points at a commit immovably so the release pipeline builds exactly what was marked.

## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| a merge with `--no-ff` | branch history and a unit of rollback are needed | a linear history matters more: `--squash` or `rebase` |
| short branches and frequent merges | fast CI, few conflicts | long branches: conflicts accumulate |
| a pull request with required checks | a team, review, a protected `main` | a personal repository without review |
| an annotated tag | a release mark, a version | intermediate marks: commit messages suffice |

Comparison: branching strategies — trunk-based (short branches and frequent merges into `main`), Git Flow (long-lived `develop` and release branches), GitHub Flow (`main` and short feature branches). For CI/CD short branches suit more often: the pipeline sees small changes. Details are in the [advanced theory of the module](advanced.en.md).

## Try it yourself

1. Try `git merge --ff-only feature` with diverged branches. What happens?
2. Put a tag `v1`, make one more commit and call `git describe --tags`. What do you see?
3. How can a conflict be resolved instead of aborting the merge?

<details>
<summary>Answers</summary>

1. The command ends with the error `fatal: Not possible to fast-forward, aborting.` (code `128`): fast-forward is impossible and `--ff-only` forbids creating a merge commit.
2. Output like `v1-1-g<hash>`: one commit after the tag and the short hash of the current commit. This shows that the build is not equal to the release.
3. Open the file, keep the needed version and delete the markers, then run `git add` and `git commit`; Git will finish the merge.

</details>

## Summary

- A pipeline is started by repository events so the order of branches determines what is checked.
- A merge with `--no-ff` keeps a unit of changes and makes rollback easier.
- A conflict is resolved by a person; a merge can be aborted with `git merge --abort`.
- An annotated tag fixes a release and starts the release pipeline.

**Next:** repository events are described; how to write the reaction to them in a pipeline file is in the module [GitHub Actions basics](../03-github-actions-basics/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [01 · What is CI/CD](../01-what-is-cicd/overview.en.md)

## Sources

- [Pro Git: Git Branching](https://git-scm.com/book/en/v2/Git-Branching-Basic-Branching-and-Merging)
- [git-merge](https://git-scm.com/docs/git-merge)
- [git-tag](https://git-scm.com/docs/git-tag), [git-describe](https://git-scm.com/docs/git-describe)
- [GitHub Docs: About pull requests](https://docs.github.com/en/pull-requests/collaborating-with-pull-requests/proposing-changes-to-your-work-with-pull-requests/about-pull-requests)
