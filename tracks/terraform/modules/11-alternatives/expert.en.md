---
title: "Alternatives: expert"
lang: en
track: terraform
kind: module
doc: expert
slug: 11-alternatives
part: 3
tags: [terraform, opentofu, pulumi, bicep, cloudformation, ansible]
versions: "Terraform 1.17; other tools from documentation"
status: draft
updated: 2026-12-30
---

# Alternatives: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Criteria

Platform coverage and how fast new features appear, state model, testability, module ecosystem, licence, support, hiring.

## Execution model

HCL tools and Pulumi build a graph and compute the difference on the client or service; CloudFormation and ARM do it on the cloud side and CloudFormation can roll a stack back.

## Gotchas

- Native tools get new resources sooner.
- A general-purpose language tempts into complex logic.
- OpenTofu takes providers and modules from its own registry.

## Trade-offs

Universality against depth.

## Code review

Bad:

```text
Terraform manages the security group; an Ansible task also adds rules to it.
```

Comments: two owners: each `apply` removes or restores the other's rules.

Better: one tool describes the rules.

## Code review checklist

- Does a resource have one owner?
- Is there a migration and rollback plan?
- Is the licence checked?

## Interview questions

**1. What is OpenTofu?**

<details><summary>Answer</summary>

An open fork of Terraform.

</details>

**2. Why did it appear?**

<details><summary>Answer</summary>

Terraform's licence change to BSL.

</details>

**3. Bicep and state?**

<details><summary>Answer</summary>

Azure keeps the state.

</details>

**4. How does Pulumi differ?**

<details><summary>Answer</summary>

General-purpose languages.

</details>

**5. Role of Ansible?**

<details><summary>Answer</summary>

Configuration inside systems.

</details>

**6. When a native tool?**

<details><summary>Answer</summary>

One cloud.

</details>

**7. Can they be mixed?**

<details><summary>Answer</summary>

Yes, over different resources.

</details>

**8. How to migrate?**

<details><summary>Answer</summary>

Import and an empty plan.

</details>

**9. What is CDK?**

<details><summary>Answer</summary>

Languages producing CloudFormation templates.

</details>

**10. The main migration risk?**

<details><summary>Answer</summary>

Recreating resources.

</details>

## Cheat sheet

- Multi-cloud — HCL; one cloud — native is fine; servers — Ansible.

## Related materials

- [Clouds](../../../cloud/overview.en.md)

## Sources

- [OpenTofu migration](https://opentofu.org/docs/intro/migration/)
- [CloudFormation: DeletionPolicy](https://docs.aws.amazon.com/AWSCloudFormation/latest/TemplateReference/aws-attribute-deletionpolicy.html)
