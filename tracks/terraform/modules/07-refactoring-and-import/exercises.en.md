---
title: "Exercises: Refactoring and import"
lang: en
track: terraform
kind: module
doc: exercises
slug: 07-refactoring-and-import
part: 2
tags: [terraform, refactoring, import, moved, removed, drift]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Exercises: Refactoring and import

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Move into a module

**Task:** move `terraform_data.web` into a `site` module.

**Expected result:** `0 to add, 0 to destroy`.

<details><summary>Hint</summary>

An address with `module.`.

</details>

<details><summary>Solution</summary>

```hcl
module "site" {
  source = "./modules/site"
}

moved {
  from = terraform_data.web
  to   = module.site.terraform_data.web
}
```

</details>

## 2. 🟡 A clean import

**Task:** fix the import configuration.

**Expected result:** no `replaced` in the plan.

<details><summary>Hint</summary>

Which attribute is flagged?

</details>

<details><summary>Solution</summary>

```hcl
resource "random_string" "existing" {
  length = 9
}
```

</details>

## 3. 🔴 Forget everything

**Task:** drop `for_each` instances from management.

**Expected result:** objects are not destroyed.

<details><summary>Hint</summary>

`removed` points at the resource without a key.

</details>

<details><summary>Solution</summary>

```hcl
removed {
  from = terraform_data.by_key

  lifecycle {
    destroy = false
  }
}
```

</details>
