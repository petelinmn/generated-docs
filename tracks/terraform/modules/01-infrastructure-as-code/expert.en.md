---
title: "Infrastructure as code: expert"
lang: en
track: terraform
kind: module
doc: expert
slug: 01-infrastructure-as-code
part: 1
tags: [terraform, infrastructure-as-code, plan-apply, drift, idempotency]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Infrastructure as code: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## What plan does

It reads the configuration and state, asks providers about reality (refresh), builds a dependency graph and computes the difference. It changes nothing.

## Modes

`-refresh-only` shows only the divergence of state and reality; `-destroy` plans removal.

## Idempotency

A repeat is safe while the provider reads state accurately. Provisioners and external scripts do not guarantee that.

## Gotchas

- A successful plan does not guarantee a successful apply.
- A partly executed `apply` is not rolled back: state reflects what was created.
- Unstable values (time, random) give perpetual drift.

## Trade-offs

One tool and review against the need to protect state and learn a language.

## Code review

Bad:

```bash
terraform apply -auto-approve   # on a laptop, against production
```

Comments: no plan for review, no trace of who applied what.

Better: save the plan in CI, show it in the pull request and apply exactly it.

## Code review checklist

- Are deletions and replacements read?
- Is the lock file committed?
- Are there no secrets or state in the diff?

## Interview questions

**1. What is IaC?**

<details><summary>Answer</summary>

Describing infrastructure in code.

</details>

**2. Declarative versus imperative?**

<details><summary>Answer</summary>

Result versus steps.

</details>

**3. What does `init` do?**

<details><summary>Answer</summary>

Downloads providers and modules, sets up the backend.

</details>

**4. What does `plan` change?**

<details><summary>Answer</summary>

Nothing.

</details>

**5. What is drift?**

<details><summary>Answer</summary>

A divergence of reality and code.

</details>

**6. What does `~` mean?**

<details><summary>Answer</summary>

An in-place change.

</details>

**7. What does `-/+` mean?**

<details><summary>Answer</summary>

A replacement.

</details>

**8. Why a lock file?**

<details><summary>Answer</summary>

Identical provider versions.

</details>

**9. Is there a rollback on a failed apply?**

<details><summary>Answer</summary>

No.

</details>

**10. What does `destroy` do?**

<details><summary>Answer</summary>

Removes managed resources.

</details>

## Cheat sheet

- `init` → `fmt` → `validate` → `plan` → `apply`.

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Dependency lock file](https://developer.hashicorp.com/terraform/language/files/dependency-lock)
- [Terraform CLI: init](https://developer.hashicorp.com/terraform/cli/commands/init)
