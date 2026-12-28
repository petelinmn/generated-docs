---
title: "Reuse: reusable workflows and custom actions"
lang: en
track: cicd
kind: module
doc: overview
slug: 07-reusable-workflows-and-actions
part: 2
levels: [1, 2, 3, 4]
tags: [github-actions,reusable-workflows,composite-actions,javascript-actions,docker-actions,workflow]
versions: "GitHub Actions (workflow_call, node24 actions), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Reuse: reusable workflows and custom actions

🌐 [Русский](overview.ru.md) · **English**

> How to stop copying the same steps across dozens of workflows: move them into a reusable workflow or your own action.

## In short

A **reusable workflow** is a workflow with the `workflow_call` trigger; it is called as a whole job (`jobs.<id>.uses`), you pass `inputs` and secrets and get `outputs`. An **action** is a reusable step (`steps[*].uses`) with an `action.yml` file: **composite** (a set of YAML steps), **JavaScript** (Node.js code) or **Docker** (a container).

## Key ideas

- A reusable workflow replaces jobs, an action replaces steps.
- A calling job with `uses:` has no `runs-on` and `steps`.
- The caller workflow's `env` is not passed to the called one — only `inputs`, secrets, `vars`.
- Secrets are passed explicitly or with `secrets: inherit`; token permissions can only be lowered.
- In a composite action every `run` requires `shell`.
- A JavaScript action reads `INPUT_*` and writes to `$GITHUB_OUTPUT`; a Docker action works only on Linux runners.
- Versions are pinned with a tag or SHA: this is someone else's code in your pipeline.

## Minimal example

```yaml
# .github/workflows/ci.yml — the caller
name: CI
on: workflow_dispatch
env:
  APP: shop
jobs:
  test:
    strategy:
      matrix:
        python: ["3.12", "3.13"]
    uses: ./.github/workflows/test-python.yml
    with:
      python: ${{ matrix.python }}
    secrets:
      api-token: ${{ secrets.API_TOKEN }}
  report:
    needs: test
    runs-on: ubuntu-latest
    steps:
      - run: echo "summary=${{ needs.test.outputs.summary }}"
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Task | Tool |
|---|---|
| The same pipeline (tests, build, deploy) in many repositories | a reusable workflow |
| A repeated pair of steps inside a job | a composite action |
| Logic beyond a couple of commands, GitHub API, tests needed | a JavaScript action |
| Your own toolset or language is needed | a Docker action |
| A step is used once | a plain `run` |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | a reusable workflow, a composite action, how to call them and pass data |
| [2. Advanced theory](advanced.en.md) | outputs and a matrix, secrets, permissions, JavaScript and Docker actions, versions |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd 07-reusable-workflows-and-actions level 5` |
| 6. Tests | not created yet — `/learn cicd 07-reusable-workflows-and-actions level 6` |

## Related materials

- Before: [06 · Secrets and environments](../06-secrets-and-environments/overview.en.md), [05 · Workflow syntax](../05-workflow-syntax/overview.en.md)
- Docker images for Docker actions: [Docker: Dockerfile](../../../docker/modules/03-dockerfile/overview.en.md)
- Reuse in GitLab: [12 · GitLab CI/CD](../12-gitlab-ci/overview.en.md)
- [CI for a .NET application](../../recipes/ci-for-dotnet-app/overview.en.md)
- [Automated releases](../../recipes/automated-releases/overview.en.md)
