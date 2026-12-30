---
title: "Environments: expert"
lang: en
track: terraform
kind: module
doc: expert
slug: 06-environments
part: 2
tags: [terraform, environments, workspaces, state-isolation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Environments: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Workspaces and HCP Terraform

The name matches, the meaning is wider: there a workspace is a separate unit with variables, rights and run history.

## Tools on top

Terragrunt and Terraform Stacks reduce repetition between directories.

> ⚠️ Check: Terragrunt and Stacks were not run here.

## Gotchas

- `default` cannot be deleted.
- Locally workspace states lie in `terraform.tfstate.d`.
- `.terraform/environment` keeps the choice and is not committed.
- In CI the choice is set explicitly (`TF_WORKSPACE`).

## Trade-offs

Less repetition against stronger isolation.

## Code review

Bad:

```hcl
count = terraform.workspace == "prod" ? 3 : 1
size  = terraform.workspace == "prod" ? "large" : "small"
```

Comments: environment differences are smeared over the code; a new workspace silently gets "not prod".

Better: `replicas` and `size` variables from tfvars with validations.

## Code review checklist

- Are state and rights separate?
- Are names unique?
- Is it visible in CI where it applies?

## Interview questions

**1. What is a workspace?**

<details><summary>Answer</summary>

A separate state of the same configuration.

</details>

**2. Does it isolate access?**

<details><summary>Answer</summary>

No.

</details>

**3. When directories?**

<details><summary>Answer</summary>

Permanent environments with different rights.

</details>

**4. How to differ values?**

<details><summary>Answer</summary>

tfvars.

</details>

**5. Where are workspace states locally?**

<details><summary>Answer</summary>

`terraform.tfstate.d`.

</details>

**6. Can `default` be deleted?**

<details><summary>Answer</summary>

No.

</details>

**7. How to set a workspace in CI?**

<details><summary>Answer</summary>

`TF_WORKSPACE`.

</details>

**8. What is promotion?**

<details><summary>Answer</summary>

One version across environments.

</details>

**9. The risk of one state?**

<details><summary>Answer</summary>

A mistake hits everything.

</details>

**10. A partial backend?**

<details><summary>Answer</summary>

Values at `init`.

</details>

## Cheat sheet

- Temporary copies — workspaces; prod — a separate directory and account.

## Related materials

- [Clouds](../../../cloud/overview.en.md)

## Sources

- [Backend configuration](https://developer.hashicorp.com/terraform/language/backend)
- [Variable definition files](https://developer.hashicorp.com/terraform/language/values/variables)
