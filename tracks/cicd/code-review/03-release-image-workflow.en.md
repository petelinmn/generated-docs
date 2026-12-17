---
title: "03 · A workflow that publishes an image on a tag"
lang: en
track: cicd
kind: code-review
doc: task
slug: 03-release-image-workflow
part: 3
tags: [code-review]
versions: "GitHub Actions workflows; actionlint 1.7, PyYAML; nothing is run on GitHub"
status: draft
updated: 2026-12-16
---


# 03 · A workflow that publishes an image on a tag 🔴

🌐 [Русский](03-release-image-workflow.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A workflow that publishes a release: when a `vX.Y.Z` tag is pushed it runs the tests and publishes the image to the registry with that tag. The registry token is stored in the `REGISTRY_TOKEN` secret.

Requirements:

- The image is published after **successful** tests and is **not** published if the tests fail.
- Two tags pushed in a row do not cancel each other: a started publication always runs to the end.
- The registry token does not get into the script text; the `GITHUB_TOKEN` permissions are minimal for each job (the tests need only read).
- The build cache does not return a stale result when the sources or the dependencies change.

## Code

`.github/workflows/release.yml`:

```yaml
name: release
on:
  push:
    tags: ["v*"]
concurrency:
  group: release
  cancel-in-progress: true
permissions:
  contents: write
  packages: write
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@11bd71901bbe5b1630ceea73d27597364c9af683 # v4.2.2
      - run: make test
  publish:
    runs-on: ubuntu-latest
    if: github.ref == 'refs/heads/main'
    steps:
      - uses: actions/checkout@11bd71901bbe5b1630ceea73d27597364c9af683 # v4.2.2
      - uses: actions/cache@5a3ec84eff668545956fd18022155c47e93e2684 # v4.2.3
        with:
          path: ~/.cache/build
          key: build-${{ runner.os }}
      - run: echo "${{ secrets.REGISTRY_TOKEN }}" | docker login ghcr.io -u bot --password-stdin
      - run: make image VERSION=${{ github.ref_name }}
      - run: docker push ghcr.io/example/app:${{ github.ref_name }}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**6 problems:** 2 blockers and 4 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 7 · important · a new tag cancels the publication in progress**

The `release` group is shared by all tags and `cancel-in-progress: true` cancels the previous run when a new one appears: a cancel in the middle of `docker push` leaves an incomplete set of layers in the registry. For releases the runs are queued (`cancel-in-progress: false`) and the group is made per tag so that different versions do not wait for each other.

**PR comment:** "For releases use `cancel-in-progress: false`"

</details>

<details><summary>Problem 2</summary>

**Line 9 · important · write permissions for the whole workflow, tests included**

A `permissions` block at the workflow level applies to every job. `contents: write` (changing code and tags) is needed neither by the tests nor by publishing the image: ghcr.io requires only `packages: write`. By the requirement the tests only read. The base is `contents: read`, and `packages: write` is added to the `publish` job.

**PR comment:** "Permissions: read by default, packages write only in `publish`"

</details>

<details><summary>Problem 3</summary>

**Line 17 · blocker · `publish` does not wait for the tests**

Jobs without `needs` run in parallel: the image is built and published at the same time as the tests and stays in the registry even if the tests fail. The requirement is not to publish when the tests fail: it needs `needs: test`. (The condition from the first problem only hides this one without solving it: once it is fixed, the publication would go around the tests.)

**PR comment:** "Add `needs: test`"

</details>

<details><summary>Problem 4</summary>

**Line 19 · blocker · the job condition is never true for a tag**

The workflow starts only on a tag push, and for such a run `github.ref` is `refs/tags/v1.2.3`, not `refs/heads/main`. The condition is always false: the tests pass, `publish` gets the status "skipped", the image is not published and the workflow is green. A condition for a tag, if needed, is `startsWith(github.ref, 'refs/tags/v')`, but here the trigger is already limited by `tags: ["v*"]`, so the `if` can be removed.

**PR comment:** "Blocker: remove the branch check, a tag has another `ref`"

</details>

<details><summary>Problem 5</summary>

**Line 25 · important · the cache key does not depend on the content**

The key `build-Linux` is the same for all runs: the first saved cache is restored forever and the release is built from stale artifacts even when the dependencies changed. The key includes a hash of the files the result depends on: `hashFiles('**/go.sum', 'Makefile')`. Then a change of any of them produces a new key.

**PR comment:** "Add `hashFiles(...)` to the key"

</details>

<details><summary>Problem 6</summary>

**Line 26 · important · the secret is substituted into the script text**

The `${{ secrets.X }}` expression is expanded before the shell starts and the value lands in the command text: in the debug log, in the body of a temporary script on the runner's disk. The requirement is that the token is not in the script text. Pass it through the step's `env` and read it as `"$REGISTRY_TOKEN"`: the value stays in the environment and masking in the log works more reliably.

**PR comment:** "Pass the secret through the step's `env`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 27.** The tag name is substituted straight into `run`, which looks like an injection, but only someone with write access to the repository can push a tag, and such a person can change the workflow anyway. Taking `$GITHUB_REF_NAME` from the environment is safer (as in the fixed version), but this line is not counted as a problem and `actionlint` does not flag it.

</details>

<details><summary>Comments that do not count</summary>

Signing the image (cosign) and a provenance attestation are worth adding as a separate change: see the supply chain materials.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/release-image-workflow/.github/workflows/release.yml](code/fixed/release-image-workflow/.github/workflows/release.yml), [code/tests/release-image-workflow.bats](code/tests/release-image-workflow.bats).

```bash
cd tracks/cicd/code-review/code
bats tests/release-image-workflow.bats
```

</details>

<details><summary>Related materials</summary>

- [Releases and versioning](../modules/10-releases-and-versioning/overview.en.md)
- [Containers in CI](../modules/08-containers-in-ci/overview.en.md)
- [Pipeline security](../modules/14-pipeline-security/overview.en.md)
- [Supply chain](../modules/15-supply-chain/overview.en.md)

</details>

<details><summary>Sources</summary>

- [GitHub Actions: Using concurrency](https://docs.github.com/en/actions/how-tos/write-workflows/choose-when-workflows-run/control-workflow-concurrency)
- [GitHub Actions: Workflow syntax (needs, if, permissions)](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [GitHub Actions: Dependency caching (hashFiles, keys)](https://docs.github.com/en/actions/reference/workflows-and-actions/dependency-caching)
- [GitHub Actions: Contexts (github.ref)](https://docs.github.com/en/actions/reference/workflows-and-actions/contexts#github-context)

</details>
