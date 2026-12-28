---
title: "Secrets and environments"
lang: en
track: cicd
kind: module
doc: overview
slug: 06-secrets-and-environments
part: 1
levels: [1, 2, 3, 4]
tags: [github-actions,secrets,environments,github-token,permissions,deployment]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Secrets and environments

🌐 [Русский](overview.ru.md) · **English**

> How to give a pipeline access to passwords and tokens without showing them in logs, and how to keep insufficiently checked code from rolling out to production.

## In short

**Secrets** are encrypted values (tokens, passwords) that GitHub substitutes into a job and masks in logs. **Variables** (`vars`) are plain configuration. **Environments** — `staging`, `production` — have their own secrets and protection rules: manual approval, a delay, allowed branches. **`GITHUB_TOKEN`** is the job's automatic token; its permissions are set with the `permissions` key.

## Key ideas

- A secret is passed to a step through `env`, not substituted into the script text.
- Masking catches only the exact string: a transformed secret leaks.
- A non-existent secret is an empty string, with no error.
- `secrets` is not available in `if` — check through `env`.
- `permissions`: specify one permission — the rest become `none`; the minimum permissions for each job.
- Environment secrets are available only after its protection rules pass.
- PRs from forks get no secrets, and their `GITHUB_TOKEN` is read-only.

## Minimal example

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

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Value | Where to store |
|---|---|
| A token, password, key | a secret (repository or environment) |
| A region, URL, cluster name | a `vars` variable |
| Different values for staging and production | environment secrets and variables |
| Cloud access | OIDC without long-lived keys ([14 · Pipeline security](../14-pipeline-security/overview.en.md)) |
| The value is needed in `if` | a variable or a derived flag in `env`, not a secret |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | secrets, `vars` variables, environments, `GITHUB_TOKEN` permissions |
| [2. Advanced theory](advanced.en.md) | masking and its limits, secrets in conditions, `permissions`, environment protection, forks |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd 06-secrets-and-environments level 5` |
| 6. Tests | not created yet — `/learn cicd 06-secrets-and-environments level 6` |

## Related materials

- Before: [05 · Workflow syntax](../05-workflow-syntax/overview.en.md)
- Next: [07 · Reuse](../07-reusable-workflows-and-actions/overview.en.md)
- Secrets in a cluster: [Kubernetes: ConfigMap and Secret](../../../kubernetes/modules/07-config-and-secrets/overview.en.md)
- Container configuration: [Docker: runtime configuration](../../../docker/modules/10-runtime-configuration/overview.en.md)
- Pipeline attacks and OIDC: [14 · Pipeline security](../14-pipeline-security/overview.en.md)
- [act](../../tools/act/overview.en.md)
- [GitHub CLI (gh)](../../tools/gh/overview.en.md)
- [CI for a Python project](../../recipes/ci-for-python-app/overview.en.md)
- [Deploying to Kubernetes](../../recipes/deploy-to-kubernetes/overview.en.md)
- [Cloud: identity and access](../../../cloud/modules/02-identity-and-access/overview.en.md)
- [Cloud: secrets and configuration](../../../cloud/modules/11-secrets-and-configuration/overview.en.md)
- Application security: [Secrets and configuration](../../../application-security/modules/09-secrets-and-configuration/overview.en.md)
