---
title: "Secrets and environments: advanced"
lang: en
track: cicd
kind: module
doc: advanced
slug: 06-secrets-and-environments
part: 1
tags: [github-actions,secrets,environments,github-token,permissions,deployment]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Secrets and environments: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## The limits of masking

The runner replaces exact values of the current job's secrets with `***` in the output. Anything derived from a secret by a transformation is not masked: base64 and other encodings, URL encoding, a substring, JSON with a secret inside. The documentation says it plainly: masking is not guaranteed, and structured data (JSON, XML, YAML) is better not used as a secret value.

A derived value is masked by hand **before** its first output:

```yaml
name: Mask
on: workflow_dispatch
jobs:
  demo:
    runs-on: ubuntu-latest
    steps:
      - name: Mask a derived value
        env:
          API_TOKEN: ${{ secrets.API_TOKEN }}
        run: |
          ENCODED=$(printf %s "$API_TOKEN" | base64)
          echo "::add-mask::$ENCODED"
          echo "base64: $ENCODED"
```

```console
$ act workflow_dispatch -W .github/workflows/mask.yml --secret API_TOKEN=s3cr3t-value
[Mask/demo]   | base64: ***
```

Compare with `base64: czNjcjN0LXZhbHVl` from the [basics](basics.en.md#secrets-and-variables): the same output, but after `::add-mask::`.

## Secrets in conditions

```yaml
name: Bad
on: workflow_dispatch
permissions:
  content: read
jobs:
  deploy:
    runs-on: ubuntu-latest
    steps:
      - if: secrets.API_TOKEN != ''
        run: echo "deploying"
```

```console
$ actionlint .github/workflows/bad.yml
.github/workflows/bad.yml:4:3: unknown permission scope "content". all available permission scopes are "actions", "artifact-metadata", "attestations", "checks", "contents", "deployments", "discussions", "id-token", "issues", "models", "packages", "pages", "pull-requests", "repository-projects", "security-events", "statuses" [permissions]
  |
4 |   content: read
  |   ^~~~~~~~
.github/workflows/bad.yml:9:13: context "secrets" is not allowed here. available contexts are "env", "github", "inputs", "job", "matrix", "needs", "runner", "steps", "strategy", "vars". see https://docs.github.com/en/actions/learn-github-actions/contexts#context-availability for more details [expression]
  |
9 |       - if: secrets.API_TOKEN != ''
  |             ^~~~~~~~~~~~~~~~~
```

- `secrets` cannot be used in `if`: in `steps.if` the available contexts are `env`, `github`, `inputs`, `job`, `matrix`, `needs`, `runner`, `steps`, `strategy`, `vars`.
- The workaround is a flag in the job `env`: `HAS_TOKEN: ${{ secrets.API_TOKEN != '' }}` and `if: env.HAS_TOKEN == 'true'` (the example in the [basics](basics.en.md#secrets-and-variables)).
- GitHub will not accept the typo `content` instead of `contents` either, but you learn about it only after a push; actionlint finds it locally.

## GITHUB_TOKEN permissions

```yaml
name: Release
on:
  push:
    tags: ["v*"]
permissions:
  contents: read
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: echo "tests"
  release:
    needs: test
    runs-on: ubuntu-latest
    permissions:
      contents: write
    environment:
      name: production
      url: https://example.com
    steps:
      - uses: actions/checkout@v7
      - env:
          GH_TOKEN: ${{ github.token }}
        run: gh release create "$GITHUB_REF_NAME" --generate-notes
```

- `permissions` at the workflow level is the value for all jobs; at the job level it overrides it.
- Specify at least one permission — all the others become `none`. `permissions: {}` disables everything.
- Shorthands: `read-all`, `write-all`.
- Job `test` gets only `contents: read`, only job `release` has write access, and only after the `production` environment rules pass.
- Without `permissions` the permissions come from the repository or organization settings: permissive (read and write everywhere) or restricted (only read for `contents` and `packages`).

| Permission | What it allows (examples) |
|---|---|
| `contents` | read code; `write` — push, tags, releases |
| `pull-requests` | PR comments and labels |
| `issues` | issues and their comments |
| `packages` | GitHub Packages, including GHCR |
| `actions` | workflow runs, caches, artifacts |
| `checks`, `statuses` | checks and commit statuses |
| `deployments` | deployments |
| `id-token` | only `write`/`none`: an OIDC token for the cloud (module 14) |
| `attestations`, `security-events`, `pages`, `discussions`, `models`, … | the corresponding APIs |

## Environment protection

| Rule | Details |
|---|---|
| Required reviewers | up to 6 users or teams; one approval is enough; approving your own run can be forbidden (prevent self-review) |
| Wait timer | from 1 to 43,200 minutes (30 days); waiting is not billed |
| Deployment branches and tags | no restriction, protected branches only, or selected branch and tag patterns |
| Custom protection rules | external checks through GitHub Apps |
| Bypass by administrators | by default administrators can bypass the rules; this can be forbidden |

- All rules must pass **before** the job goes to a runner; environment secrets are not available until then.
- A rejected job fails.
- The deployment history per environment is visible on the repository page.

## Forks, Dependabot and reusable workflows

| Situation | Secrets | `GITHUB_TOKEN` |
|---|---|---|
| `pull_request` from a branch of the same repository | yes | normal permissions |
| `pull_request` from a fork | no (except `GITHUB_TOKEN`) | read-only |
| Dependabot events | no (there are separate Dependabot secrets) | read-only |
| A reusable workflow | only passed explicitly or via `secrets: inherit` | the caller's permissions, can be narrowed |

`pull_request_target` runs in the context of the base branch **with secrets** — a dangerous trigger covered in [14 · Pipeline security](../14-pipeline-security/overview.en.md).

## Related materials

- Next: [expert theory](expert.en.md)
- Workflow commands and `::add-mask::`: [03 · GitHub Actions basics](../03-github-actions-basics/advanced.en.md#workflow-commands)
- A deployment queue: [05 · Workflow syntax](../05-workflow-syntax/advanced.en.md#concurrency)

## Sources

- [GitHub Docs: Using secrets — limits and redaction](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/use-secrets)
- [GitHub Docs: Workflow syntax — permissions](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#permissions)
- [GitHub Docs: Deployments and environments](https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments)
- [GitHub Docs: GITHUB_TOKEN](https://docs.github.com/en/actions/concepts/security/github_token)
