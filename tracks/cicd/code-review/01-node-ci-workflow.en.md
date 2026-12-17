---
title: "01 · A continuous integration workflow for a Node project"
lang: en
track: cicd
kind: code-review
doc: task
slug: 01-node-ci-workflow
part: 1
tags: [code-review]
versions: "GitHub Actions workflows; actionlint 1.7, PyYAML; nothing is run on GitHub"
status: draft
updated: 2026-12-16
---


# 01 · A continuous integration workflow for a Node project 🟢

🌐 [Русский](01-node-ci-workflow.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The repository's first workflow: checking a Node project on every pull request and on every change of the `main` branch.

Requirements:

- If the tests fail, the check is red and the build does not run.
- The `GITHUB_TOKEN` gets only the right to read the code.
- Third-party actions are pinned by an immutable reference (a commit SHA) so they cannot be replaced.
- Dependency installation is reproducible (from `package-lock.json`) and cached.
- A hung step does not hold the runner for hours.

## Code

`.github/workflows/ci.yml`:

```yaml
name: CI
on: [push, pull_request]
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@master
      - uses: actions/setup-node@v4
        with:
          node-version: 22
      - run: npm install
      - run: npm test
        continue-on-error: true
      - run: npm run build
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**5 problems:** 1 blocker, 2 important and 2 minor. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 2 · minor · the check runs twice for every PR from a branch of the repository**

A change to a branch with an open PR triggers both `push` and `pull_request`: the same tests run twice. The requirement is PRs and changes of `main`: limit `push` with `branches: [main]`.

**PR comment:** "Limit `push` to the `main` branch"

</details>

<details><summary>Problem 2</summary>

**Line 3 · important · no `permissions` set**

Without a `permissions` block the token gets the repository's default permissions; in many repositories that is read and write for almost everything (contents, packages, pull requests). Any step or a compromised action can change the code. The requirement is read only: `permissions: contents: read` at the workflow level, raising it selectively in the jobs that need it.

**PR comment:** "Add `permissions: contents: read`"

</details>

<details><summary>Problem 3</summary>

**Line 7 · important · the action is pinned to the mutable `master` branch**

The branch changes with every commit of the action's author: today the code is one, tomorrow another, and if the author's access is stolen, foreign code runs in your workflow with your secrets (this is how `tj-actions/changed-files` was compromised). Pin the full commit SHA (`@11bd719...  # v4.2.2`): a tag can be moved too, while a SHA cannot. Keep the version in a comment and let Dependabot bring the updates.

**PR comment:** "Pin the actions by SHA"

</details>

<details><summary>Problem 4</summary>

**Line 11 · minor · `npm install` instead of `npm ci` and no cache**

`npm install` may change `package-lock.json` and install other versions than the lock file; `npm ci` installs exactly from the lock file and fails if it disagrees with `package.json`. The dependency cache is enabled with one line `cache: npm` in `setup-node`. Also set `timeout-minutes`: by default a job lives up to 6 hours.

**PR comment:** "`npm ci`, `cache: npm` and `timeout-minutes`"

</details>

<details><summary>Problem 5</summary>

**Line 13 · blocker · `continue-on-error: true` on the test step**

Failed tests do not turn the job red: the step is marked with an error but the job goes on and ends green. The check looks working but guarantees nothing, and broken code lands in `main`. The flag is justified only for steps that are optional by design (for example sending a report); tests must fail the job.

**PR comment:** "Blocker: remove `continue-on-error` from the tests"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 5.** `ubuntu-latest` is a normal choice for a project check: the image changes rarely and predictably, and pinning `ubuntu-24.04` is a matter of taste. A remark "the runner image is not pinned" is superfluous here.

</details>

<details><summary>Comments that do not count</summary>

A matrix of Node versions (`strategy.matrix`) is useful if the project supports several versions; the requirements do not need it.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/node-ci-workflow/.github/workflows/ci.yml](code/fixed/node-ci-workflow/.github/workflows/ci.yml), [code/tests/node-ci-workflow.bats](code/tests/node-ci-workflow.bats).

```bash
cd tracks/cicd/code-review/code
bats tests/node-ci-workflow.bats
```

</details>

<details><summary>Related materials</summary>

- [GitHub Actions basics](../modules/03-github-actions-basics/overview.en.md)
- [Build and test in CI](../modules/04-build-and-test/overview.en.md)
- [Pipeline security](../modules/14-pipeline-security/overview.en.md)

</details>

<details><summary>Sources</summary>

- [GitHub Actions: Workflow syntax](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [GitHub Actions: Secure use reference](https://docs.github.com/en/actions/reference/security/secure-use)
- [GitHub Actions: Controlling permissions for GITHUB_TOKEN](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#permissions)
- [npm: npm ci](https://docs.npmjs.com/cli/v11/commands/npm-ci)

</details>
