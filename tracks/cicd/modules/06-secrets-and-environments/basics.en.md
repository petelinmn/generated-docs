---
title: "Secrets and environments: basics"
lang: en
track: cicd
kind: module
doc: basics
slug: 06-secrets-and-environments
part: 1
tags: [github-actions,secrets,environments,github-token,permissions,deployment]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Secrets and environments: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [05 · Workflow syntax](../05-workflow-syntax/basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`. In act secrets and variables are passed with the `--secret` and `--var` flags; environments and their protection are not emulated.

## Secrets and variables

| | Secret (`secrets`) | Variable (`vars`) |
|---|---|---|
| Storage | encrypted, the value is not shown after saving | plain text |
| In logs | masked as `***` | printed as is |
| In `if` | not available | available |
| Levels | organization, repository, environment | organization, repository, environment |
| Where to set | Settings → Secrets and variables → Actions or `gh secret set` | the same place or `gh variable set` |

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

```console
$ act workflow_dispatch -W .github/workflows/secrets.yml --secret API_TOKEN=s3cr3t-value --var REGION=eu-west
[Secrets/deploy]   | region=eu-west
[Secrets/deploy]   | token: ***
[Secrets/deploy]   | length: 12
[Secrets/deploy]   | base64: czNjcjN0LXZhbHVl
[Secrets/deploy]   | token is configured
[Secrets/deploy]   | missing secret is ''
[Secrets/deploy] 🏁  Job succeeded
```

- `token: ***` — the exact secret value is masked.
- `length: 12` — the length and other properties are not secret.
- `base64: czNjcjN0LXZhbHVl` — **a leak**: a transformed secret is not masked, and it is easy to decode. How to protect against it is in the [advanced theory](advanced.en.md#the-limits-of-masking).
- `missing secret is ''` — a non-existent secret gives an empty string with no error.
- `HAS_TOKEN` — a flag for the presence of the secret for conditions (a secret cannot be used in `if`).

The passing rule: the secret goes into the step's `env`, and the script uses the shell variable (`"$API_TOKEN"` in quotes). Substituting `${{ secrets.X }}` straight into `run` inserts the value into the script text.

## Secret and variable names

- Only Latin letters, digits and `_`, no spaces.
- They do not start with `GITHUB_` or a digit.
- Case does not matter: GitHub stores secret names in upper case.

## Environments

```yaml
jobs:
  deploy:
    runs-on: ubuntu-latest
    environment:
      name: production
      url: https://example.com
```

An environment is set up in Settings → Environments. It has:

| What | Why |
|---|---|
| Environment secrets and variables | different values for `staging` and `production` under one name |
| Required reviewers | the job waits for a person's approval |
| Wait timer | a delay before the job starts |
| Deployment branches and tags | which branches and tags may deploy |
| `url` | a link to the deployed application in the run UI |

For private repositories on the GitHub Free plan environments are not available (on Pro and Team they are, but required reviewers and the wait timer only in public repositories).

## GITHUB_TOKEN permissions

For every job GitHub creates a `GITHUB_TOKEN` (`${{ secrets.GITHUB_TOKEN }}` or `${{ github.token }}`). Its permissions are set explicitly, following the principle of least privilege:

```yaml
permissions:
  contents: read
```

Details are in the [advanced theory](advanced.en.md#github_token-permissions).

## Common beginner mistakes

- ❌ A secret in YAML or in code → ✅ only in Secrets.
- ❌ `run: deploy --token ${{ secrets.TOKEN }}` → ✅ `env: TOKEN: …` and `"$TOKEN"`.
- ❌ Printing a secret "for debugging" in a modified form → ✅ print only the fact that it exists or its length.
- ❌ Not setting `permissions` → ✅ the token permissions depend on the repository settings and can be wider than needed.
- ❌ Expecting secrets in a PR from a fork → ✅ they are not there by design.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [05 · Workflow syntax](../05-workflow-syntax/overview.en.md)
- Secrets in Kubernetes: [ConfigMap and Secret](../../../kubernetes/modules/07-config-and-secrets/overview.en.md)

## Sources

- [GitHub Docs: Using secrets in GitHub Actions](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/use-secrets)
- [GitHub Docs: Secrets reference](https://docs.github.com/en/actions/reference/security/secrets)
- [GitHub Docs: Variables reference](https://docs.github.com/en/actions/reference/workflows-and-actions/variables)
- [GitHub Docs: Deployments and environments](https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments)
- [GitHub Docs: Managing environments for deployment](https://docs.github.com/en/actions/how-tos/deploy/configure-and-manage-deployments/manage-environments)
