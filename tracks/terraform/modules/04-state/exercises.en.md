---
title: "Exercises: State"
lang: en
track: terraform
kind: module
doc: exercises
slug: 04-state
part: 1
tags: [terraform, state, remote-backend, state-locking, secrets]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Exercises: State

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A listing

**Task:** list addresses and count resources.

**Expected result:** one line.

<details><summary>Hint</summary>

`state list`.

</details>

<details><summary>Solution</summary>

```bash
terraform state list | wc -l
```

</details>

## 2. 🟡 Password rotation

**Task:** recreate the password without editing code.

**Expected result:** `will be replaced, as requested`.

<details><summary>Hint</summary>

`-replace`.

</details>

<details><summary>Solution</summary>

```bash
terraform apply -replace=random_password.db
```

</details>

## 3. 🔴 Find the secret

**Task:** show that the password is readable from the state file.

**Expected result:** the value on screen.

<details><summary>Hint</summary>

It is JSON.

</details>

<details><summary>Solution</summary>

```bash
grep '"result"' terraform.tfstate
terraform output -raw password
```

</details>
