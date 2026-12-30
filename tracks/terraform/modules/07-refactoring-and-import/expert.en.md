---
title: "Refactoring and import: expert"
lang: en
track: terraform
kind: module
doc: expert
slug: 07-refactoring-and-import
part: 2
tags: [terraform, refactoring, import, moved, removed, drift]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Refactoring and import: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Splitting state

In the source configuration `removed` with `destroy = false`, in the new one `import`. Back up state first.

## Drift

`plan -refresh-only` shows divergences; accept them into state with `apply -refresh-only`; fix reality with a normal `apply`.

## Gotchas

- `moved` between different types works only if the provider supports it.
- Every resource has its own `id` format.
- Not all resources can be imported.
- Import does not restore secrets and write-only values.

## Trade-offs

Describing the existing is slow, but recreation is riskier.

## Code review

Bad:

```text
Plan: 12 to add, 0 to change, 12 to destroy.
PR title: "rename modules, no functional changes"
```

Comments: "no changes" is claimed while the plan recreates everything.

Better: add `moved` and reach `0 to add, 0 to destroy`.

## Code review checklist

- Are there deletions and replacements in a refactoring plan?
- Is state backed up?
- Is no object in two states?

## Interview questions

**1. What does `moved` do?**

<details><summary>Answer</summary>

Changes an address without changing the object.

</details>

**2. Without it?**

<details><summary>Answer</summary>

Deletion and creation.

</details>

**3. `removed`?**

<details><summary>Answer</summary>

Ends management.

</details>

**4. What does `import` do?**

<details><summary>Answer</summary>

Binds an existing object.

</details>

**5. Why may an import require replacement?**

<details><summary>Answer</summary>

Code does not match the object.

</details>

**6. What is drift?**

<details><summary>Answer</summary>

Divergence of reality and code.

</details>

**7. `refresh-only`?**

<details><summary>Answer</summary>

Only reconciling state.

</details>

**8. `moved` versus `state mv`?**

<details><summary>Answer</summary>

Visible in review and applied to all.

</details>

**9. How to split state?**

<details><summary>Answer</summary>

`removed` + `import`.

</details>

**10. What to check afterwards?**

<details><summary>Answer</summary>

An empty plan.

</details>

## Cheat sheet

- `moved` / `removed` / `import`, then a plan without replacements.

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Generating configuration](https://developer.hashicorp.com/terraform/language/import/generating-configuration)
- [state mv](https://developer.hashicorp.com/terraform/cli/commands/state/mv)
