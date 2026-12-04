---
title: "Exercises: Secrets and environments"
lang: en
track: cicd
kind: module
doc: exercises
slug: 06-secrets-and-environments
part: 1
tags: [github-actions,secrets,environments,github-token,permissions,deployment]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Exercises: Secrets and environments

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Run workflows in your own test repository or locally with act.

## 1. 🟢 A secret and a variable

**Task:** a workflow for the `staging` environment: prints the `REGION` variable, uses the `API_TOKEN` secret through `env`, prints its length and runs a "token is configured" step only when the secret exists.

**Expected result:** `region=eu-west`, `token: ***`, `length: 12`, `token is configured`.

<details><summary>Hint</summary>

`act --secret … --var …`; a `HAS_TOKEN` flag in the job `env`.

</details>

<details><summary>Solution</summary>

```yaml
name: Secrets
on: workflow_dispatch
permissions:
  contents: read
jobs:
  deploy:
    runs-on: ubuntu-latest
    environment: staging
    env:
      HAS_TOKEN: ${{ secrets.API_TOKEN != '' }}
    steps:
      - run: echo "region=${{ vars.REGION }}"
      - name: Use the secret
        env:
          API_TOKEN: ${{ secrets.API_TOKEN }}
        run: |
          echo "token: $API_TOKEN"
          echo "length: ${#API_TOKEN}"
          echo "base64: $(printf %s "$API_TOKEN" | base64)"
      - if: env.HAS_TOKEN == 'true'
        run: echo "token is configured"
      - run: echo "missing secret is '${{ secrets.NOT_SET }}'"
```

</details>

## 2. 🟡 Mask a derived value

**Task:** a step computes the base64 of a secret and prints it so that asterisks end up in the log.

**Expected result:** `base64: ***`.

<details><summary>Hint</summary>

`::add-mask::` before the first output.

</details>

<details><summary>Solution</summary>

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

</details>

## 3. 🟡 Least privilege

**Task:** a workflow on `v*` tags: job `test` only reads code, job `release` after it creates a release with `gh` and deploys to the `production` environment with a URL.

**Expected result:** no actionlint findings; only `release` has `contents: write`.

<details><summary>Hint</summary>

`permissions` at the workflow and job level, `environment.name` and `environment.url`, `GH_TOKEN: ${{ github.token }}`.

</details>

<details><summary>Solution</summary>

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

</details>

## 4. 🔴 A clear error instead of an empty secret

**Task:** if the `API_TOKEN` secret is not set, the job must fail at once with an error annotation instead of deploying the application with an empty token.

**Expected result:** without the secret — `::error::` and a red job; with the secret — a deployment message with the token length.

<details><summary>Hint</summary>

A non-existent secret is an empty string; check a flag in `env`.

</details>

<details><summary>Solution</summary>

```yaml
name: Check secrets
on: workflow_dispatch
jobs:
  deploy:
    runs-on: ubuntu-latest
    env:
      HAS_TOKEN: ${{ secrets.API_TOKEN != '' }}
    steps:
      - if: env.HAS_TOKEN != 'true'
        run: |
          echo "::error::API_TOKEN is not configured"
          exit 1
      - env:
          API_TOKEN: ${{ secrets.API_TOKEN }}
        run: echo "deploying with a token of length ${#API_TOKEN}"
```

Without the secret: `::error::API_TOKEN is not configured` and a red job; with `--secret API_TOKEN=s3cr3t-value` — `deploying with a token of length 12`.

</details>
