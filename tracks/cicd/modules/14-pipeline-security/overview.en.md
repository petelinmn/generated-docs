---
title: "Pipeline security"
lang: en
track: cicd
kind: module
doc: overview
slug: 14-pipeline-security
part: 3
levels: [1, 2, 3, 4]
tags: [ci,security,github-actions,script-injection,oidc,pull-request-target,sha-pinning,least-privilege]
versions: "GitHub Actions, actions/checkout v7.0.1, aws-actions/configure-aws-credentials@v6, actionlint 1.7.12, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Pipeline security

🌐 [Русский](overview.ru.md) · **English**

> A pipeline has access to code, secrets and production — it is an attack target. How to keep someone else's code from running with your permissions.

## In short

The main CI threats: **injection** of untrusted data (a PR title, a branch name) into a script, **someone else's code with your secrets** (`pull_request_target`, `workflow_run`), **a swapped dependency** (an action by a mutable tag) and **long-lived keys** in secrets. The defense is data through `env`, minimal token permissions, actions by SHA, OIDC instead of keys and care with triggers that give permissions to fork code.

## Key ideas

- `${{ … }}` in `run` is text substitution, not a parameter: untrusted values go through `env`.
- `permissions: {}` by default, each job gets the permissions it needs separately.
- Actions by the full commit SHA with a version comment.
- A fork PR gets no secrets with `pull_request`; `pull_request_target` gives them — do not run PR code in it.
- OIDC: a short-lived token instead of a cloud key; trust by an exact `sub`.
- Linters (actionlint, zizmor) catch some mistakes before the merge.

## Minimal example

```yaml
name: Greet PR
on: pull_request
permissions:
  contents: read
jobs:
  vulnerable:
    runs-on: ubuntu-latest
    steps:
      - run: |
          echo "Thanks for the PR: ${{ github.event.pull_request.title }}"
  safe:
    runs-on: ubuntu-latest
    steps:
      - run: |
          echo "Thanks for the PR: $TITLE"
        env:
          TITLE: ${{ github.event.pull_request.title }}
```

The `vulnerable` job executes commands from the PR title, `safe` just prints it. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

It is always needed when the pipeline has anything valuable: secrets, write access to the repository, access to a cloud or a registry. Especially in public repositories, where anyone can open a PR.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | injections in `run`, minimal permissions, SHA pinning, secrets and forks |
| [2. Advanced theory](advanced.en.md) | OIDC instead of keys, trust policies, `pull_request_target` and `workflow_run`, persist-credentials, organization policies |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd 14-pipeline-security level 5` |
| 6. Tests | not created yet — `/learn cicd 14-pipeline-security level 6` |

## Related materials

- Before: [06 · Secrets and environments](../06-secrets-and-environments/overview.en.md), [13 · GitOps in the pipeline](../13-gitops/overview.en.md)
- Publishing without tokens: [10 · Releases and versioning](../10-releases-and-versioning/advanced.en.md#publishing-to-pypi-without-a-token)
- Image security: [Docker: security deep dive](../../../docker/modules/13-security-deep-dive/overview.en.md)
- Architecture: [System design: security architecture](../../../system-design/modules/15-security-architecture/overview.en.md)
- Next: [15 · Supply chain](../15-supply-chain/overview.en.md)
- [actionlint](../../tools/actionlint/overview.en.md)
- [Preview environments for pull requests](../../recipes/preview-environments/overview.en.md)
- [Cloud: security](../../../cloud/modules/14-security/overview.en.md)
- How artifact signing works: [digital signatures](../../../cryptography/modules/06-digital-signatures/overview.en.md)
- Secrets and keys: [key management](../../../cryptography/modules/10-key-management/overview.en.md)
