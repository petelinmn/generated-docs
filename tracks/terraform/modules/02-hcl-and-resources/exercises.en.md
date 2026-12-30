---
title: "Exercises: HCL and resources"
lang: en
track: terraform
kind: module
doc: exercises
slug: 02-hcl-and-resources
part: 1
tags: [terraform, hcl, resources, data-sources, dependency-graph]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Exercises: HCL and resources

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 One more link

**Task:** add `monitoring` depending on `app`.

**Expected result:** created last.

<details><summary>Hint</summary>

Reference `output`.

</details>

<details><summary>Solution</summary>

```hcl
resource "terraform_data" "monitoring" {
  input = "watching ${terraform_data.app.output}"
}
```

</details>

## 2. 🟡 Another output

**Task:** print the network `id`.

**Expected result:** a value after apply.

<details><summary>Hint</summary>

The `id` attribute.

</details>

<details><summary>Solution</summary>

```hcl
output "network_id" {
  value = terraform_data.network.id
}
```

</details>

## 3. 🔴 Replacement on a trigger

**Task:** replace `app` when the network changes.

**Expected result:** `-/+` on `app`.

<details><summary>Hint</summary>

`replace_triggered_by`.

</details>

<details><summary>Solution</summary>

```hcl
resource "terraform_data" "app" {
  input      = "app"
  depends_on = [terraform_data.database]

  lifecycle {
    replace_triggered_by = [terraform_data.network]
  }
}
```

</details>
