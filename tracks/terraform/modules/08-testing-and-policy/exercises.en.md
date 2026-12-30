---
title: "Exercises: Testing and policy"
lang: en
track: terraform
kind: module
doc: exercises
slug: 08-testing-and-policy
part: 2
tags: [terraform, testing, validation, policy-as-code, linting]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Exercises: Testing and policy

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Input check

**Task:** forbid `replicas < 1`.

**Expected result:** an error on 0.

<details><summary>Hint</summary>

`validation`.

</details>

<details><summary>Solution</summary>

```hcl
validation {
  condition     = var.replicas >= 1
  error_message = "replicas must be at least 1."
}
```

</details>

## 2. 🟡 A dev test

**Task:** check that one replica is enough in dev.

**Expected result:** the run passes.

<details><summary>Hint</summary>

`assert` on `input.replicas`.

</details>

<details><summary>Solution</summary>

```hcl
run "dev_allows_one_replica" {
  command = plan

  variables {
    environment = "dev"
    replicas    = 1
  }

  assert {
    condition     = terraform_data.app.input.replicas == 1
    error_message = "replica count changed"
  }
}
```

</details>

## 3. 🔴 Failure on a variable

**Task:** test the `validation` from exercise one.

**Expected result:** the run passes.

<details><summary>Hint</summary>

`expect_failures = [var.replicas]`.

</details>

<details><summary>Solution</summary>

```hcl
run "zero_replicas_rejected" {
  command = plan

  variables {
    environment = "dev"
    replicas    = 0
  }

  expect_failures = [var.replicas]
}
```

</details>
