---
title: "Terraform in CI/CD: basics"
lang: en
track: terraform
kind: module
doc: basics
slug: 09-ci-cd
part: 3
tags: [terraform, ci-cd, plan-review, oidc, automation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Terraform in CI/CD: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-state/overview.en.md), [CI/CD](../../../cicd/overview.en.md) · **Time:** ~3 h

## What this module is about

Two people applied changes from laptops and the second overwrote the first. Nobody saw what exactly reached production.

By the end you can build the flow "plan for review → apply the same plan".

## The model

A concrete document is signed, not a promise: the approved plan is what will be executed.

```mermaid
flowchart LR
  PR["pull request"] --> PL["plan -out"] --> RV["review and approval"] --> AP["apply the saved plan"]
  CR["schedule"] --> DR["drift check"]
```

## Key concepts

**A saved plan** is a file with the exact set of actions.

**A stale plan** — state changed after it was made.

**OIDC** obtains temporary credentials from the pipeline identity instead of a stored key.

**A protected environment** is manual approval before applying.

## The plan as an artifact

```hcl
variable "release" {
  type    = string
  default = "v1"
}

resource "terraform_data" "deploy" {
  input = var.release
}
```

`terraform plan -detailed-exitcode -out=tfplan` exits with code 2 when there are changes:

```text
# terraform_data.deploy will be created
  + resource "terraform_data" "deploy" {
      + id     = (known after apply)
      + input  = "v1"
      + output = (known after apply)
    }

Plan: 1 to add, 0 to change, 0 to destroy.

Saved the plan to: tfplan

To perform exactly these actions, run the following command to apply:
    terraform apply "tfplan"
```

After `apply tfplan` the same request exits with 0:

```text
terraform_data.deploy: Refreshing state... [id=2602a243-b15d-f9a3-f7f0-f13fd718373c]

No changes. Your infrastructure matches the configuration.

Terraform has compared your real infrastructure against your configuration
and found no differences, so no changes are needed.
```

## A stale plan

A plan for `v2` is saved, then someone applied `v3`. An attempt to apply the old one:

```text
Error: Saved plan is stale

The given plan file can no longer be applied because the state was changed by
another operation after the plan was created.
```

Terraform does not execute decisions taken on an old state. The pipeline has to build the plan again and show it to a person again.

## When to use it

```yaml
jobs:
  plan:
    permissions: { id-token: write, contents: read }
    steps:
      - uses: actions/checkout@v4
      - uses: hashicorp/setup-terraform@v3
      - run: terraform init
      - run: terraform plan -out=tfplan
      - uses: actions/upload-artifact@v4
        with: { name: tfplan, path: tfplan }
  apply:
    needs: plan
    environment: production
```

> ⚠️ Check: the workflow is a shortened outline and was not run; verify action versions.

| Way | When |
|---|---|
| your own pipeline | CI already exists and flexibility is needed |
| HCP Terraform, Atlantis, Spacelift | ready queues, rights and interface are needed |

## Try it yourself

<details>
<summary>Apply the same plan file twice.</summary>

The second time it is stale.

</details>

<details>
<summary>Run <code>plan -detailed-exitcode</code> with an error in the code.</summary>

Code 1: a script must tell it from 2.

</details>

<details>
<summary>Open the plan file in a text editor.</summary>

It is a binary archive; it holds values, secrets included.

</details>

## Beginner mistakes

- ❌ `apply -auto-approve` without a saved plan after review.
- ❌ Administrator keys in CI variables.
- ❌ Running a plan with secrets for foreign pull requests.
- ❌ Parallel runs on one state.

## Summary

- Save the plan and apply that one.
- Codes 0, 1, 2.
- Temporary credentials and approval.

**Next:** what to do when a plan takes twenty minutes — [module 10](../10-at-scale/overview.en.md).

## Related materials

- [Identity](../../../identity/overview.en.md)

## Sources

- [Automating Terraform](https://developer.hashicorp.com/terraform/tutorials/automation/automate-terraform)
- [plan options](https://developer.hashicorp.com/terraform/cli/commands/plan)
- [GitHub: OpenID Connect](https://docs.github.com/en/actions/concepts/security/openid-connect)
