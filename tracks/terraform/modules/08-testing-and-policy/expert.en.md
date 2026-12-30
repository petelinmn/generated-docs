---
title: "Testing and policy: expert"
lang: en
track: terraform
kind: module
doc: expert
slug: 08-testing-and-policy
part: 2
tags: [terraform, testing, validation, policy-as-code, linting]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Testing and policy: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Policies

OPA/Conftest check the plan JSON (`terraform show -json plan`), Sentinel works in HCP Terraform.

```rego
deny[msg] {
  rc := input.resource_changes[_]
  rc.change.actions[_] == "delete"
  rc.type == "aws_db_instance"
  msg := sprintf("database deletion: %s", [rc.address])
}
```

> ⚠️ Check: the policy was not run; syntax depends on the OPA version.

## Gotchas

- A condition with an unknown value is checked only at apply.
- `check` does not block.
- Runs in one file share state in order.

## Trade-offs

Speed of feedback against realism.

## Code review

Bad:

```hcl
condition     = var.replicas >= 2
error_message = "Invalid."
```

Comments: forbids dev with one replica too; the message explains nothing.

Better: a condition for prod and the message "Production needs at least two replicas.".

## Code review checklist

- Is there a check for the costly mistake?
- Is the message clear?
- Do tests not create resources where forbidden?

## Interview questions

**1. What does `validate` check?**

<details><summary>Answer</summary>

Syntax and consistency.

</details>

**2. `validation` versus `precondition`?**

<details><summary>Answer</summary>

Variable versus resource.

</details>

**3. What is `expect_failures`?**

<details><summary>Answer</summary>

An expected failure.

</details>

**4. Does `command = plan` create resources?**

<details><summary>Answer</summary>

No.

</details>

**5. And `apply`?**

<details><summary>Answer</summary>

Yes, and destroys afterwards.

</details>

**6. Why mocks?**

<details><summary>Answer</summary>

Without a cloud.

</details>

**7. Does `check` block?**

<details><summary>Answer</summary>

No.

</details>

**8. What is policy as code?**

<details><summary>Answer</summary>

Rules as a program.

</details>

**9. Where does a policy get data?**

<details><summary>Answer</summary>

The plan JSON.

</details>

**10. What to run on every commit?**

<details><summary>Answer</summary>

`fmt`, `validate`, a linter.

</details>

## Cheat sheet

- `fmt` → `validate` → conditions → `test` → policies.

## Related materials

- [Infrastructure security](../../../infrastructure-security/overview.en.md)

## Sources

- [Mocks](https://developer.hashicorp.com/terraform/language/tests/mocking)
- [check blocks](https://developer.hashicorp.com/terraform/language/block/check)
- [TFLint](https://github.com/terraform-linters/tflint)
