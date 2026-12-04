---
title: "Exercises: Pipeline security"
lang: en
track: cicd
kind: module
doc: exercises
slug: 14-pipeline-security
part: 3
tags: [ci,security,github-actions,script-injection,oidc,pull-request-target,sha-pinning,least-privilege]
versions: "GitHub Actions, actions/checkout v7.0.1, aws-actions/configure-aws-credentials@v6, actionlint 1.7.12, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Exercises: Pipeline security

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Run workflows in your own test repository or locally with act.

## 1. 🟢 Find and close an injection

**Task:** write a `pull_request` workflow that thanks for a PR by its title, in two variants: vulnerable and safe. Feed act an event whose title contains a quote and a command.

**Expected result:** the vulnerable job prints `INJECTED: running as root…`, the safe one — the whole title; actionlint complains only about the vulnerable one.

<details><summary>Hint</summary>

`act pull_request -e evil.json`; `env:` in the safe variant.

</details>

<details><summary>Solution</summary>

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

```console
$ act pull_request -e evil.json
[Greet PR/safe      ]   | Thanks for the PR: fix typo"; echo "INJECTED: running as $(id -un) in $PWD"; echo "
[Greet PR/vulnerable]   | Thanks for the PR: fix typo
[Greet PR/vulnerable]   | INJECTED: running as root in /mnt/…/sec
[Greet PR/vulnerable]   |
[Greet PR/vulnerable] 🏁  Job succeeded
[Greet PR/safe      ] 🏁  Job succeeded
```

</details>

## 2. 🟢 Pins and updates

**Task:** pin `actions/checkout` and `actions/setup-python` to a full SHA with a version comment, remove the default permissions and do not keep the token. Set up Dependabot for actions.

**Expected result:** the workflow passes in act, no actionlint findings.

<details><summary>Hint</summary>

`git ls-remote https://github.com/<action> refs/tags/<version>`.

</details>

<details><summary>Solution</summary>

```console
$ git ls-remote https://github.com/actions/checkout refs/tags/v7.0.1
3d3c42e5aac5ba805825da76410c181273ba90b1	refs/tags/v7.0.1
$ git ls-remote https://github.com/actions/setup-python refs/tags/v7.1.0
6d4fd22b20465ccc0f7354476588e8df7c9ca0e0	refs/tags/v7.1.0
```

```yaml
name: Pinned
on: push
permissions: {}
jobs:
  test:
    runs-on: ubuntu-latest
    permissions:
      contents: read
    steps:
      - uses: actions/checkout@3d3c42e5aac5ba805825da76410c181273ba90b1 # v7.0.1
        with:
          persist-credentials: false
      - uses: actions/setup-python@6d4fd22b20465ccc0f7354476588e8df7c9ca0e0 # v7.1.0
        with:
          python-version: "3.13"
      - run: python --version
```

```yaml
version: 2
updates:
  - package-ecosystem: github-actions
    directory: "/"
    schedule:
      interval: weekly
```

</details>

## 3. 🟡 Checking a trust policy

**Task:** a script that, for a set of `sub` patterns, shows which claims (a deploy with an environment, a push to main, a PR, a feature branch, another repository of the organization, a foreign organization) they admit.

**Expected result:** the strict pattern admits 1, `repo:acme*` — all 6.

<details><summary>Hint</summary>

`fnmatch.fnmatchcase` behaves like `StringLike` with `*`.

</details>

<details><summary>Solution</summary>

```python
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

</details>

## 4. 🔴 Deploying to AWS without keys

**Task:** a deploy workflow on push to `main` with OIDC: only `id-token: write` and `contents: read` permissions, the `production` environment, the role trusts only this environment of this repository.

**Expected result:** no actionlint findings; `sub` in the policy is `repo:acme/shop:environment:production`, `aud` is `sts.amazonaws.com`.

<details><summary>Hint</summary>

`aws-actions/configure-aws-credentials@v6` with `role-to-assume` and `aws-region`.

</details>

<details><summary>Solution</summary>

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

The role's trust policy:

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

</details>
