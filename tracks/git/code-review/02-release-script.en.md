---
title: "02 · A release script"
lang: en
track: git
kind: code-review
doc: task
slug: 02-release-script
part: 2
tags: [code-review]
versions: "Git 2.4x, GNU bash 5 (Git Bash on Windows also works); every test uses a temporary repository and a local bare remote"
status: draft
updated: 2026-12-16
---


# 02 · A release script 🟡

🌐 [Русский](02-release-script.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The script `release.sh X.Y.Z` publishes a version: it creates a tag and pushes it to `origin`. A developer runs it by hand (and CI does too).

Requirements:

- The version has the form `X.Y.Z`; the tag is named `vX.Y.Z` and must not exist yet.
- Releases only from the `main` branch and only with a clean working directory.
- The tag is annotated, with the message `Release X.Y.Z`.
- Only `main` and this tag go to `origin`. No forced pushes.
- Any error stops the script; "released" is printed only on success.

## Code

`release.sh`:

```bash
#!/bin/bash
VERSION=$1
git pull
git tag v$VERSION
git push -f origin HEAD
git push origin --tags
echo "released $VERSION"
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**6 problems:** 2 blockers and 4 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 2 · important · the version is not validated**

Without an argument the script creates and pushes the tag `v`, and a value like `1.4; rm -rf x` lands in the commands as is, because no expansion is quoted. The version is checked against the pattern `^[0-9]+\.[0-9]+\.[0-9]+$` and a missing argument stops the script with a usage hint. This is also the place to check the branch, the clean tree and that the tag does not exist.

**PR comment:** "Validate the version, the branch, the clean tree and that the tag is absent"

</details>

<details><summary>Problem 2</summary>

**Line 3 · important · `git pull` without `--ff-only` in an unchecked state**

`git pull` brings other people's changes into whatever branch you are on and may silently create a merge in the middle of a release; on diverged branches it simply fails while the script carries on. It should be `git pull --ff-only origin main` after the branch check: either a fast-forward or a stop.

**PR comment:** "Use `git pull --ff-only origin main`"

</details>

<details><summary>Problem 3</summary>

**Line 4 · important · a lightweight tag without a message**

`git tag name` creates a lightweight tag: just a reference without an author, date or message. Releases need an annotated one: `git tag -a v1.4.0 -m "Release 1.4.0"`. `git describe` sees it without `--tags`, it can be signed, and `git show` tells who released the version and when.

**PR comment:** "It needs an annotated tag: `git tag -a … -m …`"

</details>

<details><summary>Problem 4</summary>

**Line 5 · blocker · a forced push of the current branch**

`-f` overwrites the branch on the server with what is local. If a colleague pushed a commit to `origin/main` that you do not have, it disappears without a warning, and the script even reports success. Also `HEAD` pushes whatever branch you are on, not `main`. A release must force nothing: push `main` and the tag explicitly and without `-f`; if the branches have diverged, the push must fail.

**PR comment:** "Blocker: remove `-f`, push `main` and the tag by name"

</details>

<details><summary>Problem 5</summary>

**Line 6 · important · `--tags` pushes every local tag**

Along with the release tag every local one goes to the server: a draft `wip-experiment`, a tag from someone's experiment, a forgotten try. Removing tags from the server is awkward and everyone sees them. Exactly one tag must be pushed: `git push origin refs/tags/v$VERSION`.

**PR comment:** "Push the one tag, not `--tags`"

</details>

<details><summary>Problem 6</summary>

**Line 7 · blocker · no `set -e`: "released" is printed whatever failed**

The script does not stop on errors: if the tag already exists or the server is unreachable it still prints `released` and exits with `0`. CI will decide the release is out. It needs `set -euo pipefail` at the start and the success message only at the end, when everything went through.

**PR comment:** "Blocker: add `set -euo pipefail`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 4.** The `v` prefix in the tag name is not a mistake: it is the accepted convention (`v1.4.0`) and the requirements ask for exactly this name. The version without the prefix, `1.4.0`, is what the script argument holds.

</details>

<details><summary>Comments that do not count</summary>

For trusted releases the tag is signed (`git tag -s`, [signing commits and tags](../modules/15-signing-and-security/overview.en.md)). Branch protection for `main` on the server is still needed: the ban on forced pushes must not rest on a careful script.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/release-script/release.sh](code/fixed/release-script/release.sh), [code/tests/release-script.bats](code/tests/release-script.bats).

```bash
cd tracks/git/code-review/code
bats tests/release-script.bats
```

</details>

<details><summary>Related materials</summary>

- [Remote repositories](../modules/03-remotes/overview.en.md)
- [Workflows](../modules/08-workflows/overview.en.md)
- [Signing and security](../modules/15-signing-and-security/overview.en.md)
- [Branching and merging](../modules/02-branching-and-merging/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Git: git-tag](https://git-scm.com/docs/git-tag)
- [Git: git-push (--force, --tags, refspecs)](https://git-scm.com/docs/git-push)
- [Git: git-pull (--ff-only)](https://git-scm.com/docs/git-pull)
- [Git: git-status (--porcelain)](https://git-scm.com/docs/git-status)

</details>
