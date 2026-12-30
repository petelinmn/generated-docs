---
title: "Exercises: Alternatives"
lang: en
track: terraform
kind: module
doc: exercises
slug: 11-alternatives
part: 3
tags: [terraform, opentofu, pulumi, bicep, cloudformation, ansible]
versions: "Terraform 1.17; other tools from documentation"
status: draft
updated: 2026-12-30
---

# Exercises: Alternatives

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A choice table

**Task:** score three tools by five criteria for your project.

**Expected result:** a table and a conclusion.

<details><summary>Hint</summary>

Platforms, skills, licence, state, modules.

</details>

<details><summary>Solution</summary>

A sample conclusion: two clouds and HCL experience — OpenTofu or Terraform, the licence decides; Azure only and a .NET team — Bicep or Pulumi.

</details>

## 2. 🟡 Boundaries

**Task:** split duties of Terraform and Ansible for a web server.

**Expected result:** two lists.

<details><summary>Hint</summary>

What is outside and inside the machine.

</details>

<details><summary>Solution</summary>

Terraform: network, machine, disk, DNS, access rules. Ansible: packages, users, web server configuration, services.

</details>

## 3. 🔴 A migration plan

**Task:** describe moving from manual resources to Terraform.

**Expected result:** steps with a check.

<details><summary>Hint</summary>

Module 07.

</details>

<details><summary>Solution</summary>

Inventory → description → `import` by group → a plan without replacements → forbid manual changes → scheduled drift checks.

</details>
