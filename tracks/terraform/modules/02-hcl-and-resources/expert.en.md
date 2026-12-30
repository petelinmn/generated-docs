---
title: "HCL and resources: expert"
lang: en
track: terraform
kind: module
doc: expert
slug: 02-hcl-and-resources
part: 1
tags: [terraform, hcl, resources, data-sources, dependency-graph]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# HCL and resources: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## The graph

Nodes are resources, providers, variables; traversal is parallel (10 operations by default). Destruction goes in reverse.

## Unknown values

While an attribute is unknown the plan cannot compute what depends on it; `count` and `for_each` need values known at planning.

## Provisioners

A last resort: their actions are not visible in a plan.

## Gotchas

- `depends_on` on a `data` may postpone reading to apply.
- `prevent_destroy` does not help if the block is removed from the file.
- `create_before_destroy` conflicts with unique names.

## Trade-offs

Simplicity of the language against expressiveness.

## Code review

Bad:

```hcl
resource "aws_instance" "app" {
  subnet_id  = "subnet-0a1b2c"
  depends_on = [aws_subnet.main]
}
```

Comments: the identifier is typed by hand; the dependency is set separately and may drift apart.

Better: `subnet_id = aws_subnet.main.id` without `depends_on`. The fragment was not run.

## Code review checklist

- References instead of literals?
- Is `depends_on` justified?
- Is data protected from deletion?

## Interview questions

**1. What is a resource address?**

<details><summary>Answer</summary>

`type.name`.

</details>

**2. Where does creation order come from?**

<details><summary>Answer</summary>

From the reference graph.

</details>

**3. `resource` versus `data`?**

<details><summary>Answer</summary>

Managing versus reading.

</details>

**4. When `depends_on`?**

<details><summary>Answer</summary>

A hidden dependency.

</details>

**5. What on a cycle?**

<details><summary>Answer</summary>

An error.

</details>

**6. Destruction order?**

<details><summary>Answer</summary>

Reverse.

</details>

**7. `create_before_destroy`?**

<details><summary>Answer</summary>

Replacement without downtime if possible.

</details>

**8. What is unknown?**

<details><summary>Answer</summary>

A value known after apply.

</details>

**9. Default parallelism?**

<details><summary>Answer</summary>

10.

</details>

**10. Why `terraform_data`?**

<details><summary>Answer</summary>

Triggers and experiments without a provider.

</details>

## Cheat sheet

- A reference = a dependency; `depends_on` is the exception.

## Related materials

- [Clouds](../../../cloud/overview.en.md)

## Sources

- [lifecycle meta-argument](https://developer.hashicorp.com/terraform/language/meta-arguments/lifecycle)
- [Provider configuration](https://developer.hashicorp.com/terraform/language/providers/configuration)
