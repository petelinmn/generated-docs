---
title: "Terraform in CI/CD: expert"
lang: en
track: terraform
kind: module
doc: expert
slug: 09-ci-cd
part: 3
tags: [terraform, ci-cd, plan-review, oidc, automation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Terraform in CI/CD: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Threats

A plan executes provider code and `external` data sources: a change from a foreign branch can read pipeline secrets. So plans for outside contributors get no credentials.

## Ordering

One queue per state; apply in merge order.

## Gotchas

- A lock file without hashes of other platforms breaks `init` in CI: `providers lock -platform=…`.
- A comment with a plan may reveal sensitive values.
- The plan artifact needs limited access and lifetime.

## Trade-offs

Apply before or after merge: what counts as the source of truth.

## Code review

Bad:

```yaml
on: pull_request_target
steps:
  - uses: actions/checkout@v4
    with: { ref: "${{ github.event.pull_request.head.sha }}" }
  - run: terraform plan
    env: { ADMIN_KEY: "${{ secrets.ADMIN_KEY }}" }
```

Comments: foreign code runs with the administrator secret.

Better: `pull_request` without secrets for outside branches, OIDC with read rights. The fragment was not run.

## Code review checklist

- Is the same plan applied?
- Are credentials temporary?
- Who can run the pipeline with secrets?

## Interview questions

**1. Why `-out`?**

<details><summary>Answer</summary>

To apply exactly what was reviewed.

</details>

**2. What is a stale plan?**

<details><summary>Answer</summary>

State changed.

</details>

**3. Codes of `-detailed-exitcode`?**

<details><summary>Answer</summary>

0, 1, 2.

</details>

**4. Why OIDC?**

<details><summary>Answer</summary>

No long-lived keys.

</details>

**5. How to find drift?**

<details><summary>Answer</summary>

A scheduled plan.

</details>

**6. Is `plan` of foreign code dangerous?**

<details><summary>Answer</summary>

Yes.

</details>

**7. What is in a plan file?**

<details><summary>Answer</summary>

Actions and values.

</details>

**8. How to avoid parallel runs?**

<details><summary>Answer</summary>

A queue and a lock.

</details>

**9. `-lock-timeout`?**

<details><summary>Answer</summary>

Wait for the lock.

</details>

**10. Why environment approval?**

<details><summary>Answer</summary>

A person before changing prod.

</details>

## Cheat sheet

- PR: plan → review; main: apply the saved one; schedule: drift.

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Environment variables](https://developer.hashicorp.com/terraform/cli/config/environment-variables)
- [show](https://developer.hashicorp.com/terraform/cli/commands/show)
