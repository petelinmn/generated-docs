---
title: "Reuse: advanced"
lang: en
track: cicd
kind: module
doc: advanced
slug: 07-reusable-workflows-and-actions
part: 2
tags: [github-actions,reusable-workflows,composite-actions,javascript-actions,docker-actions,workflow]
versions: "GitHub Actions (workflow_call, node24 actions), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Reuse: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## The boundaries of a reusable workflow

In the example from the [basics](basics.en.md#a-reusable-workflow) the caller workflow sets `env: APP: shop`, and the called one prints `APP=''`:

| What | Passed to the called workflow? |
|---|---|
| Workflow-level `env` | no |
| `inputs` (`with:`) | yes, with type checking |
| Secrets | only explicitly or with `secrets: inherit` |
| `vars` | yes — the caller repository's variables |
| `github` | the context of the calling run |
| `GITHUB_TOKEN` | yes, with the calling job's permissions |
| Working folder files | no: the called workflow's jobs start on clean runners |

Data goes back only through `outputs`: the called workflow's `env` and `GITHUB_ENV` are not visible to the caller.

## Outputs and a matrix

The chain: a step → `jobs.test.outputs.summary` → `on.workflow_call.outputs.summary` → `needs.test.outputs.summary` in the caller.

When called with a matrix there is one output for all calls: the **last successfully completed** call that set the value wins (an empty string does not overwrite an earlier one). In the example it is `python 3.13 ok`, but the completion order is not guaranteed. If you need each combination's results — use artifacts named by the matrix value ([04 · Build and test in CI](../04-build-and-test/expert.en.md#one-artifact-name-in-a-matrix)).

## Secrets and permissions

```yaml
jobs:
  deploy:
    uses: org/ci-templates/.github/workflows/deploy.yml@v1
    permissions:
      contents: read
      id-token: write
    secrets: inherit
```

- `secrets: inherit` passes all secrets available to the caller (organization, repository, environment) — only within one organization or enterprise.
- A secret that exists only in an environment can be passed by name.
- Secrets are passed only to the directly called workflow; a nested one gets them passed again.
- `required: true` on a secret checks that it was passed, not that it is non-empty.
- The called workflow can only lower the `GITHUB_TOKEN` permissions. If the calling job has no `permissions`, the default permissions apply.

## actionlint finds call errors

actionlint reads local reusable workflows and checks the call:

```console
$ actionlint .github/workflows/bad.yml
.github/workflows/bad.yml:7:7: input "pyton" is not defined in "./.github/workflows/test-python.yml" reusable workflow. defined input is "python" [workflow-call]
  |
7 |       pyton: "3.13"
  |       ^~~~~~
```

```console
$ actionlint .github/workflows/bad.yml
.github/workflows/bad.yml:5:5: when a reusable workflow is called with "uses", "runs-on" is not available. only following keys are allowed: "name", "uses", "with", "secrets", "needs", "if", and "permissions" in job "test" [syntax-check]
  |
5 |     runs-on: ubuntu-latest
  |     ^~~~~~~~
```

actionlint 1.7.12 does not list all allowed keys: according to the documentation, a calling job also has `strategy`, `concurrency` and `cache-mode`.

## JavaScript and Docker actions

A **JavaScript action** is an `action.yml` with `runs.using: node24` (or `node20`) and a code file:

```yaml
name: Hello JS
description: Greet from a JavaScript action
inputs:
  who:
    description: Who to greet
    default: world
outputs:
  length:
    description: Length of the greeting
runs:
  using: node24
  main: index.js
```

```javascript
// No dependencies: inputs come from INPUT_* variables, outputs go to the GITHUB_OUTPUT file.
const fs = require("node:fs");

const who = process.env["INPUT_WHO"] || "world";
const greeting = `Hello, ${who}! (node ${process.version})`;
console.log(greeting);
fs.appendFileSync(process.env.GITHUB_OUTPUT, `length=${greeting.length}\n`);
```

The output is in the example from the [basics](basics.en.md#a-composite-action): `Hello, Bob! (node v24.23.0)` and `js output length=27`.

- Inputs arrive in the `INPUT_<NAME>` variables (upper case, spaces replaced with `_`).
- Real actions use `@actions/core` (`getInput`, `setOutput`, `setFailed`) and bundle the code with dependencies into one file (`@vercel/ncc`, `esbuild`): the runner does not run `npm install`.
- `pre` and `post` are supported — code before and after the job (this is how `actions/cache` saves the cache).

A **Docker action** is an `action.yml` with `runs.using: docker`:

```yaml
name: Hello Docker
description: Greet from a Docker container action
inputs:
  who:
    description: Who to greet
    default: world
runs:
  using: docker
  image: Dockerfile
  args:
    - ${{ inputs.who }}
```

```dockerfile
FROM alpine:3.22
COPY entrypoint.sh /entrypoint.sh
ENTRYPOINT ["/entrypoint.sh"]
```

```sh
#!/bin/sh
echo "Hello, $1! (from $(cat /etc/alpine-release))"
```

```console
$ docker build -q -t learn/hello-docker:test .github/actions/hello-docker
$ docker run --rm learn/hello-docker:test Ann
Hello, Ann! (from 3.22.8)
```

The image was built and run by hand the same way the runner does it: `args` from `action.yml` are passed as `ENTRYPOINT` arguments.

| | JavaScript | Docker | Composite |
|---|---|---|---|
| Runner OS | Linux, Windows, macOS | Linux only | any (depends on the steps) |
| Start speed | fast | building or pulling the image | fast |
| Environment | the runner's Node.js | anything in the image | the runner's tools |
| Good for | logic, the GitHub API | your own tools and languages | gluing steps together |

## Related materials

- Next: [expert theory](expert.en.md)
- Token permissions: [06 · Secrets and environments](../06-secrets-and-environments/advanced.en.md#github_token-permissions)
- Dockerfile and ENTRYPOINT: [Docker: Dockerfile](../../../docker/modules/03-dockerfile/overview.en.md)

## Sources

- [GitHub Docs: Reuse workflows — outputs and secrets](https://docs.github.com/en/actions/how-tos/reuse-automations/reuse-workflows)
- [GitHub Docs: Metadata syntax — runs for JavaScript and Docker actions](https://docs.github.com/en/actions/reference/workflows-and-actions/metadata-syntax)
- [actions/toolkit — @actions/core](https://github.com/actions/toolkit/tree/main/packages/core)
