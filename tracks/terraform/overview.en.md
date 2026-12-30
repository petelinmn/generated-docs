---
title: "Terraform and infrastructure as code"
lang: en
track: terraform
kind: track
doc: overview
slug: terraform
tags: [terraform, infrastructure-as-code, hcl, state]
versions: "Terraform 1.17"
default_level: 4
status: draft
updated: 2026-12-30
---

# Terraform and infrastructure as code

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Infrastructure as code describes servers, networks and services in files: changes are reviewed and repeated identically. Terraform compares the description with the saved state and builds a plan of actions. The open fork OpenTofu is covered where behaviour differs.

## How to read the track

Read the modules in order: in each `basics` first, then `advanced`, `expert`, the quiz and exercises as wished. The through example is the infrastructure of the Tea Shop online store. The experiments need no cloud: the Terraform CLI, the built-in `terraform_data` resource and the `local` and `random` providers are enough. Unfamiliar terms are explained in the [track glossary](glossary.en.md).

## Environment

| What | Tool |
|---|---|
| Language and runtime | Terraform or OpenTofu CLI |
| Tools | the `local` and `docker` providers for experiments without a cloud; LocalStack and emulators where suitable |
| Tests | `terraform validate`, `terraform test` |
| Module code | levels 1–4 without `code/`; examples inside the documents |

## Roadmap

The default detail level of modules is **4** (theory and self-check, no `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Infrastructure as code](modules/01-infrastructure-as-code/overview.en.md) — the declarative approach, `init`, `plan`, `apply`, `destroy`
- [02 · HCL and resources](modules/02-hcl-and-resources/overview.en.md) — blocks, providers, resources, data sources, dependencies
- [03 · Variables and expressions](modules/03-variables-and-expressions/overview.en.md) — variables, outputs, locals, functions, `for_each` and `count`
- [04 · State](modules/04-state/overview.en.md) — why it exists, remote storage, locking, secrets in state

### Part 2. Advanced topics

- [05 · Modules](modules/05-modules/overview.en.md) — structure, versions, the registry, composition
- [06 · Environments](modules/06-environments/overview.en.md) — workspaces, directories, separate state
- [07 · Refactoring and import](modules/07-refactoring-and-import/overview.en.md) — `moved`, `import`, `removed`, drift
- [08 · Testing and policy](modules/08-testing-and-policy/overview.en.md) — `validate`, `terraform test`, linters, policy as code

### Part 3. Expert topics

- [09 · Terraform in CI/CD](modules/09-ci-cd/overview.en.md) — plan in a pull request, access without long-lived keys, apply
- [10 · Large configurations](modules/10-at-scale/overview.en.md) — splitting state, plan time, provider upgrades
- [11 · Alternatives](modules/11-alternatives/overview.en.md) — OpenTofu, Pulumi, Bicep, CloudFormation, Ansible

## Related tracks

- [Cloud](../cloud/overview.en.md) — what is most often described
- [Docker](../docker/overview.en.md) — local experiments
- [Kubernetes](../kubernetes/overview.en.md) — a neighbouring declarative approach
- [CI/CD](../cicd/overview.en.md) — plan and apply in a pipeline

## Sources

- [Terraform language](https://developer.hashicorp.com/terraform/language)
- [Terraform CLI](https://developer.hashicorp.com/terraform/cli)
- [OpenTofu documentation](https://opentofu.org/docs/)
