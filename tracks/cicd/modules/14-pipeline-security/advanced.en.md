---
title: "Pipeline security: advanced"
lang: en
track: cicd
kind: module
doc: advanced
slug: 14-pipeline-security
part: 3
tags: [ci,security,github-actions,script-injection,oidc,pull-request-target,sha-pinning,least-privilege]
versions: "GitHub Actions, actions/checkout v7.0.1, aws-actions/configure-aws-credentials@v6, actionlint 1.7.12, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Pipeline security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basic theory](basics.en.md). The workflows of this level were checked with actionlint 1.7.12; OIDC and `pull_request_target` cannot be reproduced in act (no real GitHub and cloud) — the behavior is per the GitHub documentation. Matching `sub` against a trust policy was checked with a script.

## OIDC instead of keys

Instead of `AWS_ACCESS_KEY_ID` in secrets, the job requests a signed JWT from GitHub and exchanges it for temporary cloud credentials:

```yaml
name: Deploy
on:
  push:
    branches: [main]
permissions: {}
jobs:
  deploy:
    runs-on: ubuntu-latest
    environment: production
    permissions:
      contents: read
      id-token: write
    steps:
      - uses: aws-actions/configure-aws-credentials@v6
        with:
          role-to-assume: arn:aws:iam::123456789012:role/shop-deploy
          aws-region: eu-central-1
      - run: aws sts get-caller-identity
```

1. `id-token: write` lets the job get a JWT; the issuer is `https://token.actions.githubusercontent.com`.
2. `configure-aws-credentials` sends the token to AWS STS together with the role ARN.
3. AWS checks the signature and the conditions of the role's trust policy and issues temporary keys valid within the job.

The main token claims:

| Claim | Example |
|---|---|
| `sub` | `repo:acme/shop:environment:production` |
| `aud` | by default — the URL of the repository owner; the AWS action requests `sts.amazonaws.com` |
| `repository`, `repository_owner`, `repository_id` | `acme/shop`, `acme`, a numeric id |
| `ref`, `environment`, `event_name` | `refs/heads/main`, `production`, `push` |
| `job_workflow_ref` | which reusable workflow is running |

The `sub` format depends on the event: with `environment` — `repo:ORG/REPO:environment:NAME`; for a PR without an environment — `repo:ORG/REPO:pull_request`; otherwise — `repo:ORG/REPO:ref:refs/heads/BRANCH` or `…:ref:refs/tags/TAG`.

## The trust policy

```json
{
  "Effect": "Allow",
  "Principal": {"Federated": "arn:aws:iam::123456789012:oidc-provider/token.actions.githubusercontent.com"},
  "Action": "sts:AssumeRoleWithWebIdentity",
  "Condition": {
    "StringEquals": {
      "token.actions.githubusercontent.com:aud": "sts.amazonaws.com",
      "token.actions.githubusercontent.com:sub": "repo:acme/shop:environment:production"
    }
  }
}
```

The main mistake is a too broad `sub`. Checking patterns on a set of claims:

```python
# oidc_trust.py
"""How a cloud trust policy matches GitHub OIDC `sub` claims (StringLike-style wildcards)."""
from fnmatch import fnmatchcase

CLAIMS = {
    "deploy job, environment production": "repo:acme/shop:environment:production",
    "push to main, no environment": "repo:acme/shop:ref:refs/heads/main",
    "pull request": "repo:acme/shop:pull_request",
    "feature branch": "repo:acme/shop:ref:refs/heads/feature/x",
    "another repo in the org": "repo:acme/scratch:ref:refs/heads/main",
    "attacker's repo": "repo:acme-evil/shop:environment:production",
}
POLICIES = {
    "repo:acme/shop:environment:production": "strict",
    "repo:acme/shop:*": "any ref of the repo",
    "repo:acme/*": "whole org",
    "repo:acme*": "typo: missing slash",
}

for pattern, label in POLICIES.items():
    allowed = [who for who, sub in CLAIMS.items() if fnmatchcase(sub, pattern)]
    print(f"{pattern:42} ({label}): {len(allowed)} allowed")
    for who in allowed:
        print(f"    - {who}")
```

```console
$ python oidc_trust.py
repo:acme/shop:environment:production      (strict): 1 allowed
    - deploy job, environment production
repo:acme/shop:*                           (any ref of the repo): 4 allowed
    - deploy job, environment production
    - push to main, no environment
    - pull request
    - feature branch
repo:acme/*                                (whole org): 5 allowed
    - deploy job, environment production
    - push to main, no environment
    - pull request
    - feature branch
    - another repo in the org
repo:acme*                                 (typo: missing slash): 6 allowed
    - deploy job, environment production
    - push to main, no environment
    - pull request
    - feature branch
    - another repo in the org
    - attacker's repo
```

- An exact `sub` with an environment admits only the deploy job — and the environment already has required reviewers.
- `repo:acme/shop:*` admits PRs and any branch: anyone who can open a PR to the repository gets the role.
- `repo:acme*` without a slash matches the foreign organization `acme-evil`.

## pull_request_target

An event for PRs that runs **in the context of the base repository**: the workflow is taken from the default branch, the job gets the base repository's secrets and `GITHUB_TOKEN`. It is meant for actions on PR metadata — labels, comments:

```yaml
name: Label PR
on: pull_request_target
permissions:
  pull-requests: write
jobs:
  label:
    runs-on: ubuntu-latest
    steps:
      # No checkout of the PR code: only metadata is used, so secrets stay safe
      - run: gh pr edit "$PR" --repo "$GITHUB_REPOSITORY" --add-label needs-review
        env:
          GH_TOKEN: ${{ github.token }}
          PR: ${{ github.event.pull_request.number }}
```

The dangerous variant is a "pwn request": checking out and running PR code with secrets:

```yaml
name: Test PR (dangerous)
on: pull_request_target
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
        with:
          ref: ${{ github.event.pull_request.head.sha }}
          allow-unsafe-pr-checkout: true
      - run: npm ci && npm test
        env:
          NPM_TOKEN: ${{ secrets.NPM_TOKEN }}
```

`npm ci` runs the `postinstall` from the PR author's `package.json` — with `NPM_TOKEN` and a write token. `actions/checkout` v7 by default refuses to check out fork PR code under `pull_request_target` and `workflow_run`; `allow-unsafe-pr-checkout: true` in the example disables this protection.

A safe scheme for "build the PR and comment the result":

1. `pull_request` (without secrets) builds and tests, puts the result into an artifact.
2. `workflow_run` (with permissions) downloads the artifact and writes a comment, treating the artifact contents **as data**: it does not execute them or substitute them into `run`.

## persist-credentials

`actions/checkout` by default (`persist-credentials: true`) keeps the token so that later `git push` works. Since v6 it is stored in a separate file in `$RUNNER_TEMP` rather than in `.git/config`. If the job does not push — `persist-credentials: false`: fewer chances for the token to end up in an artifact or with a later step.

## Organization policies

| Setting | What it gives |
|---|---|
| Allowed actions | only your own, GitHub's, verified creators' or by a list; `!` in a pattern blocks |
| Require actions to be pinned to a full-length commit SHA | workflows with tags do not run |
| Default `GITHUB_TOKEN` permissions | restricted (read) instead of permissive |
| Approval for fork runs | for new users, first-time contributors or all outside contributors |
| Allow GitHub Actions to create and approve pull requests | off — a workflow does not approve its own PRs |

## Best practices

- Untrusted values only through `env`; better — through an action with inputs instead of an inline script.
- `permissions: {}` on the workflow, permissions per job.
- Actions by SHA + Dependabot; your own reusable workflows — also by SHA or a tag of your repository.
- OIDC with `sub` bound to an environment; the environment is protected by reviewers.
- `pull_request` for checks; `pull_request_target` only for metadata.
- Static analysis of workflows in CI: actionlint, zizmor.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [07 · Reuse](../07-reusable-workflows-and-actions/advanced.en.md) — permissions and secrets of reusable workflows
- [10 · Releases and versioning](../10-releases-and-versioning/advanced.en.md#publishing-to-pypi-without-a-token) — trusted publishing is also OIDC
- [12 · GitLab CI/CD](../12-gitlab-ci/advanced.en.md#oidc) — `id_tokens` in GitLab

## Sources

- [GitHub Docs: OpenID Connect](https://docs.github.com/en/actions/concepts/security/openid-connect)
- [GitHub Docs: OIDC reference](https://docs.github.com/en/actions/reference/security/oidc)
- [GitHub Docs: Securely using pull_request_target](https://docs.github.com/en/actions/reference/security/securely-using-pull_request_target)
- [GitHub Security Lab: Preventing pwn requests](https://securitylab.github.com/resources/github-actions-preventing-pwn-requests/)
- [aws-actions/configure-aws-credentials](https://github.com/aws-actions/configure-aws-credentials)
- [actions/checkout](https://github.com/actions/checkout)
