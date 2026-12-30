---
title: "Modules: expert"
lang: en
track: terraform
kind: module
doc: expert
slug: 05-modules
part: 2
tags: [terraform, modules, reuse, versioning, composition]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Modules: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Interface design

Few required inputs, sensible defaults, objects with `optional`, validations; outputs are what a consumer needs.

## Compatibility

Renaming a resource inside a module breaks consumers: add `moved` and raise the version.

## Lock file

`.terraform.lock.hcl` pins providers, not registry modules.

## Gotchas

- `depends_on` on a module postpones all its `data`.
- Relative paths inside a module go through `path.module`.
- A local module has no `version`.

## Trade-offs

Uniformity against flexibility.

## Code review

Bad:

```hcl
module "vpc" {
  source = "git::https://example.com/modules.git//vpc"
}
```

Comments: no version pin: the code changes by itself.

Better: add `?ref=v1.2.0`. The fragment was not run.

## Code review checklist

- Is the version pinned?
- Is the module needed at all?
- Is there `moved` for renames?

## Interview questions

**1. What is a module?**

<details><summary>Answer</summary>

A configuration folder.

</details>

**2. Root versus child?**

<details><summary>Answer</summary>

Where run versus called.

</details>

**3. How to get a value from a module?**

<details><summary>Answer</summary>

Through an output.

</details>

**4. Address of a resource in a module?**

<details><summary>Answer</summary>

`module.name.type.name`.

</details>

**5. Why pin a version?**

<details><summary>Answer</summary>

Repeatability.

</details>

**6. What does `~> 5.0` allow?**

<details><summary>Answer</summary>

5.x.

</details>

**7. Where to configure a provider?**

<details><summary>Answer</summary>

In the root.

</details>

**8. Can a module have `for_each`?**

<details><summary>Answer</summary>

Yes.

</details>

**9. What is `path.module`?**

<details><summary>Answer</summary>

The module folder path.

</details>

**10. When is a module harmful?**

<details><summary>Answer</summary>

When it only passes arguments through.

</details>

## Cheat sheet

- A small interface, a pinned version, `moved` on changes.

## Related materials

- [Clouds](../../../cloud/overview.en.md)

## Sources

- [Version constraints](https://developer.hashicorp.com/terraform/language/expressions/version-constraints)
- [Providers within modules](https://developer.hashicorp.com/terraform/language/modules/develop/providers)
