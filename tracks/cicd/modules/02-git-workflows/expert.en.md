---
title: "Git for CI/CD: expert"
lang: en
track: cicd
kind: module
doc: expert
slug: 02-git-workflows
part: 1
tags: [git,branching-strategy,pull-request,trunk-based-development,git-tags,semver,conventional-commits,branch-protection]
versions: "Git 2.53, GitHub (rulesets, branch protection)"
status: draft
updated: 2026-12-04
---

# Git for CI/CD: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The output was obtained in an Ubuntu 26.04 container with Git 2.53.0. To make commit hashes repeatable, the commit author and date are fixed with the `GIT_AUTHOR_*`/`GIT_COMMITTER_*` variables (date `2026-12-01T10:00:00Z`).

## Reference

### Commands

| Command | Purpose |
|---|---|
| `git switch -c branch` | create a branch and switch to it |
| `git merge [--no-ff \| --ff-only \| --squash] branch` | merge: always a merge commit / fast-forward only / one commit |
| `git rebase target`, `git rebase --continue \| --abort` | move commits on top of the target |
| `git merge --abort` | cancel an unfinished merge |
| `git tag -a vX.Y.Z -m …`, `git push origin vX.Y.Z` | an annotated tag and pushing it |
| `git describe [--tags]` | a commit name relative to the nearest tag |
| `git branch --merged`, `git branch -d \| -D` | merged branches, safe / forced deletion |
| `git push --force-with-lease` | overwriting a branch with a check |
| `git clone --depth N`, `git fetch --unshallow --tags` | a shallow clone and completing it |

### `actions/checkout@v7`: history and tags

| Parameter | Default | Meaning |
|---|---|---|
| `fetch-depth` | `1` | how many commits to fetch; `0` — all history, all branches and tags |
| `fetch-tags` | `false` | fetch tags when `fetch-depth` > 0 |
| `ref` | the event ref | which branch, tag or SHA to get |
| `persist-credentials` | `true` | keep the token for later `git push` |

### Rules for the main branch (rulesets / branch protection)

| Rule | Comment |
|---|---|
| Require a pull request before merging | number of approvals, re-review after new commits |
| Require status checks to pass | the list of required checks (job names) |
| Require branches to be up to date | strict mode, more CI reruns |
| Require linear history | squash or rebase only |
| Require merge queue | the `merge_group` event in workflows |
| Block force pushes, restrict deletions | history protection |

## Internals

- **Commits form a graph** (DAG): a normal commit has one parent, a merge commit has two. Branches and tags are **references** (refs) to commits: `refs/heads/main`, `refs/tags/v1.0.0`.
- **Fast-forward** moves a ref forward along the graph; there are no new commits.
- **Rebase** creates new commits with the same changes but other parents — that is why the hashes change.
- **A pull request on GitHub** is kept in the refs `refs/pull/N/head` (the PR branch) and `refs/pull/N/merge` (a test merge with the target). For the `pull_request` event `GITHUB_REF` is `refs/pull/N/merge`, and `GITHUB_SHA` is the last commit of that test merge. This way CI checks the result of the future merge, not the branch in isolation from `main`.
- **An annotated tag** is an object of type `tag` (`git cat-file -t v1.0.0` → `tag`), a lightweight one points straight at a commit (`commit`).

## Gotchas

### A shallow clone in CI

`actions/checkout` fetches one commit without tags by default. Everything that looks at history breaks:

```console
$ git clone -q --depth 1 file:///lab/app shallow; cd shallow
$ git rev-list --count HEAD; git describe
1
fatal: No names found, cannot describe anything.
$ git fetch -q --unshallow --tags; git rev-list --count HEAD; git describe
9
v1.0.0-1-g055e575
```

In a workflow — the full history:

```yaml
      - uses: actions/checkout@v7
        with:
          fetch-depth: 0   # full history and tags
```

### Lightweight tags and `git describe`

`git describe` without `--tags` ignores lightweight tags and fails if there are no others (see the [basics](basics.en.md#tags)). Version tools based on `describe` suddenly produce the wrong version.

### Squash and "unmerged" branches

`git branch --merged` and `git branch -d` do not recognize a branch merged with squash (see the [advanced theory](advanced.en.md#merge-methods-on-github)): such branches have to be cleaned with `-D` or GitHub's automatic deletion.

### Two green PRs make a red `main`

PR A renamed a function, PR B added a new call by the old name. Each is green alone, together they are not. Protection: "Require branches to be up to date" or a merge queue that checks a PR together with those already queued.

### A PR with a conflict does not run CI

According to the GitHub docs, workflows on the `pull_request` event do not run if the PR has a merge conflict: the test merge commit cannot be built. Resolve the conflict first.

## Trade-offs and alternatives

- **Merge commit or squash:** merge keeps detailed history, squash gives a clean `main` with one commit per PR.
- **Rebase or merge when updating a branch:** rebase gives linear history but rewriting and force pushes; merge rewrites nothing but adds extra merge commits.
- **Strict mode (up to date) or a merge queue:** strict mode is simple but forces constant branch updates; a queue automates this.
- **A monorepo or many repositories:** one history and atomic changes versus independent releases ([17 · Performance and monorepos](../17-performance-and-monorepos/overview.en.md)).

## Interview questions

<details><summary>1. How do merge commit, squash and rebase differ for history?</summary>

Merge keeps the branch commits and adds a merge commit; squash makes one new commit; rebase rewrites the branch commits on top of the target, history is linear.

→ [Advanced](advanced.en.md#merge-methods-on-github)

</details>

<details><summary>2. Why does `git branch -d` refuse to delete a branch after a squash merge?</summary>

The branch commits did not get into `main` — there is a new commit with the same content there; Git compares commits, not content.

→ [Advanced](advanced.en.md#merge-methods-on-github)

</details>

<details><summary>3. How is `--force-with-lease` safer than `--force`?</summary>

It overwrites the branch only if the server still has what you saw at the last fetch; otherwise it refuses with `stale info`.

→ [Advanced](advanced.en.md#safe-force-push)

</details>

<details><summary>4. On which commit do PR checks run?</summary>

On a test merge commit of the PR with the target branch (`refs/pull/N/merge`); `GITHUB_SHA` is its hash.

→ [Expert](expert.en.md#internals)

</details>

<details><summary>5. Why does `git describe` say `No names found` in CI?</summary>

`actions/checkout` clones one commit without tags by default; `fetch-depth: 0` or fetching the tags is needed.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>6. How does an annotated tag differ from a lightweight one?</summary>

An annotated tag is a separate object with an author, date, message (it can be signed); a lightweight one is just a reference to a commit. `git describe` sees only annotated tags by default.

→ [Basics](basics.en.md#tags)

</details>

<details><summary>7. What are Conventional Commits and why does CI need them?</summary>

The format `type(scope)!: description`; from commit types tools compute the semver version and a changelog.

→ [Advanced](advanced.en.md#conventional-commits-and-semver)

</details>

<details><summary>8. Which protection rules would you enable on the main branch?</summary>

A required PR with approval, required checks, blocking force pushes and deletion; with high traffic — a merge queue.

→ [Advanced](advanced.en.md#branch-protection)

</details>

<details><summary>9. Why a merge queue?</summary>

With high PR traffic each PR is checked together with the changes already in the queue, so `main` does not break from a combination of two green PRs.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>10. GitFlow or trunk-based for a team with daily deployments?</summary>

Trunk-based/GitHub Flow: short branches, frequent integration; GitFlow adds long-lived branches and delays.

→ [Advanced](advanced.en.md#branching-strategies)

</details>

<details><summary>11. Why did a workflow not run on a PR?</summary>

For example, the PR has a merge conflict: `pull_request` workflows do not run when there is a conflict; also branch and path filters.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>12. What does `v1.0.0-1-g055e575` mean?</summary>

The nearest tag `v1.0.0`, one commit after it, hash `055e575` (the `g` prefix means git).

→ [Basics](basics.en.md#tags)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Next: [03 · GitHub Actions basics](../03-github-actions-basics/overview.en.md)

## Sources

- [actions/checkout — README](https://github.com/actions/checkout)
- [GitHub Docs: Events that trigger workflows — pull_request](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows#pull_request)
- [GitHub Docs: Available rules for rulesets](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/available-rules-for-rulesets)
- [GitHub Docs: Managing a merge queue](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/configuring-pull-request-merges/managing-a-merge-queue)
- [Pro Git: Git Internals — Git References](https://git-scm.com/book/en/v2/Git-Internals-Git-References)
