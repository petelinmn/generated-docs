---
title: "Exercises: Variables and expressions"
lang: en
track: terraform
kind: module
doc: exercises
slug: 03-variables-and-expressions
part: 1
tags: [terraform, variables, outputs, locals, for-each, validation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Exercises: Variables and expressions

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A new validation

**Task:** forbid an empty list of queues.

**Expected result:** an error on `-var 'queues=[]'`.

<details><summary>Hint</summary>

`length`.

</details>

<details><summary>Solution</summary>

```hcl
validation {
  condition     = length(var.queues) > 0
  error_message = "at least one queue is required."
}
```

</details>

## 2. 🟡 A map output

**Task:** print name → value for `by_key`.

**Expected result:** a map of three pairs.

<details><summary>Hint</summary>

`for`.

</details>

<details><summary>Solution</summary>

```hcl
output "queues" {
  value = { for name, q in terraform_data.by_key : name => q.output }
}
```

</details>

## 3. 🔴 Moving to keys

**Task:** move `by_count[0]` into `by_key` without recreation.

**Expected result:** "has moved to" in the plan.

<details><summary>Hint</summary>

A `moved` block; `by_key["orders"]` must not already exist.

</details>

<details><summary>Solution</summary>

In a configuration without `by_key`: rename the resource to `by_key` with `for_each` and add

```hcl
moved {
  from = terraform_data.by_count[0]
  to   = terraform_data.by_key["orders"]
}
```

</details>
