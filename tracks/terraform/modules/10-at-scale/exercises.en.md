---
title: "Exercises: At scale"
lang: en
track: terraform
kind: module
doc: exercises
slug: 10-at-scale
part: 3
tags: [terraform, state-splitting, performance, provider-upgrades]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Exercises: At scale

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Replacement

**Task:** recreate only the network and read what it affects.

**Expected result:** app is in the plan too.

<details><summary>Hint</summary>

`-replace`.

</details>

<details><summary>Solution</summary>

```bash
terraform plan -replace=terraform_data.network
```

</details>

## 2. 🟡 Move reports out

**Task:** move `reports` to another configuration without recreating (the old side).

**Expected result:** the object is not destroyed.

<details><summary>Hint</summary>

`removed`.

</details>

<details><summary>Solution</summary>

```hcl
removed {
  from = terraform_data.reports

  lifecycle {
    destroy = false
  }
}
```

</details>

## 3. 🔴 Pass a value

**Task:** read the network name from another local state.

**Expected result:** the output value.

<details><summary>Hint</summary>

`terraform_remote_state` with the `local` backend.

</details>

<details><summary>Solution</summary>

```hcl
data "terraform_remote_state" "network" {
  backend = "local"
  config  = { path = "../network/terraform.tfstate" }
}

output "network" {
  value = data.terraform_remote_state.network.outputs.name
}
```

</details>
