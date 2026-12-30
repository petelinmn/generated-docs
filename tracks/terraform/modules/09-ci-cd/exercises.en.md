---
title: "Exercises: Terraform in CI/CD"
lang: en
track: terraform
kind: module
doc: exercises
slug: 09-ci-cd
part: 3
tags: [terraform, ci-cd, plan-review, oidc, automation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Exercises: Terraform in CI/CD

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A drift script

**Task:** print `drift` if there are changes.

**Expected result:** tells 0, 1, 2 apart.

<details><summary>Hint</summary>

`$?`.

</details>

<details><summary>Solution</summary>

```bash
terraform plan -detailed-exitcode >/dev/null
case $? in
  0) echo "clean" ;;
  2) echo "drift" ;;
  *) echo "error"; exit 1 ;;
esac
```

</details>

## 2. 🟡 A plan for a person

**Task:** turn a plan file into text.

**Expected result:** a file `plan.txt`.

<details><summary>Hint</summary>

`show`.

</details>

<details><summary>Solution</summary>

```bash
terraform show -no-color tfplan > plan.txt
```

</details>

## 3. 🔴 Counting deletions

**Task:** count resources being deleted from the plan JSON.

**Expected result:** a number.

<details><summary>Hint</summary>

`resource_changes[].change.actions`.

</details>

<details><summary>Solution</summary>

```bash
terraform show -json tfplan | node -e "let s='';process.stdin.on('data',d=>s+=d).on('end',()=>console.log((JSON.parse(s).resource_changes||[]).filter(r=>r.change.actions.includes('delete')).length))"
```

</details>
