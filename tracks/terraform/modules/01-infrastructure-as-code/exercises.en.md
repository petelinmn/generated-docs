---
title: "Exercises: Infrastructure as code"
lang: en
track: terraform
kind: module
doc: exercises
slug: 01-infrastructure-as-code
part: 1
tags: [terraform, infrastructure-as-code, plan-apply, drift, idempotency]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Exercises: Infrastructure as code

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A second file

**Task:** add a resource for a file `about.txt`.

**Expected result:** plan: 1 to add.

<details><summary>Hint</summary>

A copy of the block with another name.

</details>

<details><summary>Solution</summary>

```hcl
resource "local_file" "about" {
  filename = "${path.module}/about.txt"
  content  = "Tea since 2026\n"
}
```

</details>

## 2. 🟡 A replacement

**Task:** change `content` and read the plan.

**Expected result:** `-/+` and `forces replacement`.

<details><summary>Hint</summary>

`terraform plan`.

</details>

<details><summary>Solution</summary>

Change the greeting string and run `terraform plan`: the plan says `1 to add, 0 to change, 1 to destroy`.

</details>

## 3. 🔴 Divergence only

**Task:** delete `motd.txt` and see what Terraform noticed without proposing changes.

**Expected result:** a message about changes outside Terraform.

<details><summary>Hint</summary>

`-refresh-only`.

</details>

<details><summary>Solution</summary>

```bash
rm motd.txt
terraform plan -refresh-only
```

</details>
