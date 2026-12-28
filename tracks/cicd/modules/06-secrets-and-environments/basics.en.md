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
updated: 2026-12-28
---

# Secrets and environments: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [05 · Workflow syntax](../05-workflow-syntax/basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`. In act secrets and variables are passed with the `--secret` and `--var` flags; environments and their protection are not emulated.

## What this module is about

A pipeline needs passwords, tokens and addresses that must not be stored in code: a leak in a repository means compromise. GitHub Actions has secrets, variables and environments with protection rules for this. The module explains how a secret differs from a variable, how storage levels override each other, what masking in the log does and what it does not and how an environment requires approval; the through scenario models these rules in Python. It builds on [module 05](../05-workflow-syntax/basics.en.md): secrets and variables are available through the contexts `secrets` and `vars` and are evaluated by expressions.

By the end of the module the reader can:

- tell a secret from a variable and choose what goes where;
- explain the priority of organization, repository and environment;
- understand the limits of masking secrets in the log;
- protect a release with an environment approval rule.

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

## An analogy: a key safe in an office

A common key to the building lies in the organization's safe, a department has its own key to its room and the server room has a separate one. When the same key is requested the most specific available one is issued (environment, then repository, then organization). A guard crosses a key out of the visitor log but if someone wrote it down encrypted or reversed the record remains.

```mermaid
flowchart TD
  R[request API_KEY in production] --> E{environment has it?}
  E -->|yes| V1[use environment value]
  E -->|no| P{repository has it?}
  P -->|yes| V2[use repository value]
  P -->|no| O[organization value or empty]
```

## A scenario: priority, a mask and approval

`resolve` looks for a value first in the environment, then in the repository, then in the organization and returns an empty string if nothing is found. `valid_name` checks the naming rules. `Log` masks exact secret values as the runner does. `deploy` models the required reviewers of an environment. The values are fictitious. The script `secrets.py` uses only the standard library (Python 3.13):

```python
import base64
import re

# Three levels; the most specific one wins: environment > repository > organization.
ORG  = {"REGISTRY": "org.registry.local", "API_KEY": "org-key"}
REPO = {"API_KEY": "repo-key-123"}
ENV  = {"production": {"API_KEY": "prod-key-999"}, "staging": {}}

def resolve(name, environment=None):
    for level in (ENV.get(environment, {}), REPO, ORG):
        if name in level:
            return level[name]
    return ""            # missing secrets are empty strings, not errors

def valid_name(name):
    """Rule: letters, digits, underscore; no leading digit; no GITHUB_ prefix."""
    return bool(re.fullmatch(r"[A-Za-z_][A-Za-z0-9_]*", name)) and not name.upper().startswith("GITHUB_")

class Log:
    """Masks exact secret values in output, like the runner does."""
    def __init__(self, secrets): self.secrets, self.lines = secrets, []
    def write(self, line):
        for s in self.secrets:
            if s: line = line.replace(s, "***")
        self.lines.append(line)

print("staging  :", resolve("API_KEY", "staging"))
print("production:", resolve("API_KEY", "production"))
print("org only :", resolve("REGISTRY", "production"), "| missing:", repr(resolve("NOPE")))
print("names:", {n: valid_name(n) for n in ("API_KEY", "1KEY", "GITHUB_TOKEN2", "my-key")})

key = resolve("API_KEY", "production")
log = Log([key])
log.write(f"calling api with {key}")
log.write(f"encoded: {base64.b64encode(key.encode()).decode()}")     # derived value
log.write(f"reversed: {key[::-1]}")
print(*log.lines, sep="\n")

# Environment protection: a deployment waits for approval.
def deploy(environment, approved_by):
    required = {"production": 1, "staging": 0}[environment]
    return "deployed" if len(approved_by) >= required else "waiting for review"
print("staging:", deploy("staging", []), "| production:", deploy("production", []), "->", deploy("production", ["lead"]))
```

```text
staging  : repo-key-123
production: prod-key-999
org only : org.registry.local | missing: ''
names: {'API_KEY': True, '1KEY': False, 'GITHUB_TOKEN2': False, 'my-key': False}
calling api with ***
encoded: cHJvZC1rZXktOTk5
reversed: 999-yek-dorp
staging: deployed | production: waiting for review -> deployed
```

### Walkthrough

- Priority: for `staging` the environment has no value of its own so the repository value is taken (`repo-key-123`); for `production` the environment overrides it (`prod-key-999`). `REGISTRY` is set only at the organization level and is visible everywhere. A missing secret gives an empty string and not an error: a missed setting appears later as an access denial.
- Names: `API_KEY` fits; `1KEY` (starts with a digit), `GITHUB_TOKEN2` (a reserved prefix) and `my-key` (a hyphen) are rejected.
- Masking: the exact value in the log was replaced with `***` but derived forms — base64 (`cHJvZC1rZXktOTk5`) and the reversed string — remained. That is why secrets are not printed, not transformed and not passed in arguments of commands that print them.
- The environment: `staging` releases at once and `production` waits for a reviewer (`waiting for review`) and releases after approval. The environment secrets are available to the job only after this approval.

## When to use what

| What to store | Suits | Does not suit, better |
|---|---|---|
| a secret | tokens, passwords, keys | non-secret settings: a variable |
| a variable (`vars`) | addresses, flags, versions | anything that must not be shown in the log |
| an environment secret | release keys for production | values common to all environments: the repository |
| OIDC instead of a long-lived key | signing in to the cloud without storing a password | a system without OIDC support |

Comparison: external stores (HashiCorp Vault, cloud secret managers) give rotation and audit while a GitHub secret is simpler but static; short-lived tokens via OIDC are the safest ([pipeline security](../14-pipeline-security/basics.en.md)). The permissions of the built-in `GITHUB_TOKEN` are described below in the module.

## Try it yourself

1. Call `resolve("API_KEY")` without an environment. What is returned?
2. Add to `Log` a second secret equal to a part of the value. Will the remaining part be masked?
3. Why is a secret in a `vars` variable a mistake?

<details>
<summary>Answers</summary>

1. `repo-key-123`: there is no environment so the repository level applies.
2. Only what is passed as a secret is masked: a part of the value not registered separately remains visible. Secrets are registered whole and not in fragments.
3. A variable is stored as plain text and is printed in the log as is; anyone who sees the log or settings gets the value.

</details>

## Summary

- A secret is encrypted and masked in the log and a variable is plain text.
- The most specific level wins: environment, repository, organization.
- Masking covers the exact value; derived forms reveal a secret.
- Environment protection (approval) restricts who uses release secrets and when.

**Next:** values are protected; how not to repeat the same steps in dozens of repositories — reusable workflows and actions — is in the module [Reuse](../07-reusable-workflows-and-actions/basics.en.md).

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
