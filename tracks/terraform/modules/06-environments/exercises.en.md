---
title: "Exercises: Environments"
lang: en
track: terraform
kind: module
doc: exercises
slug: 06-environments
part: 2
tags: [terraform, environments, workspaces, state-isolation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Exercises: Environments

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A third workspace

**Task:** create `staging` and apply.

**Expected result:** `server = "tea-staging"`.

<details><summary>Hint</summary>

`workspace new`.

</details>

<details><summary>Solution</summary>

```bash
terraform workspace new staging
terraform apply
```

</details>

## 2. 🟡 Values in a file

**Task:** move the replica count into `prod.tfvars`.

**Expected result:** a plan with `-var-file` uses 3.

<details><summary>Hint</summary>

A `replicas` variable.

</details>

<details><summary>Solution</summary>

```hcl
variable "replicas" {
  type    = number
  default = 1
}
# prod.tfvars:  replicas = 3
```

</details>

## 3. 🔴 Forbid an unknown workspace

**Task:** allow only `dev` and `prod`.

**Expected result:** an error in `default`.

<details><summary>Hint</summary>

`precondition`.

</details>

<details><summary>Solution</summary>

```hcl
resource "terraform_data" "server" {
  input = "tea-${terraform.workspace}"

  lifecycle {
    precondition {
      condition     = contains(["dev", "prod"], terraform.workspace)
      error_message = "Select the dev or prod workspace."
    }
  }
}
```

</details>
