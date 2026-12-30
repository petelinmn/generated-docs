---
title: "At scale: expert"
lang: en
track: terraform
kind: module
doc: expert
slug: 10-at-scale
part: 3
tags: [terraform, state-splitting, performance, provider-upgrades]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# At scale: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## API limits

Refresh is a request per resource; high parallelism hits platform limits.

## Order between states

Terraform does not know dependencies of different states: the pipeline provides the order.

## Gotchas

- `-refresh=false` may apply a plan from stale data.
- `remote_state` couples configurations by output names.
- `terraform_remote_state` reveals the whole state to the reader.
- A provider upgrade may change defaults.

## Trade-offs

Isolation against the complexity of links.

## Code review

Bad:

```bash
terraform apply -target=module.reports -lock=false -auto-approve
```

Comments: a partial apply without a lock and without review.

Better: a full plan; if reports get in the way, move them into their own state.

## Code review checklist

- Is `-target` needed and what stayed undone?
- Is the provider changelog read?
- Who owns the state?

## Interview questions

**1. Why is a plan slow?**

<details><summary>Answer</summary>

Many resources and requests.

</details>

**2. How to speed up?**

<details><summary>Answer</summary>

Splitting state.

</details>

**3. `-target`?**

<details><summary>Answer</summary>

A part of the graph.

</details>

**4. `-replace`?**

<details><summary>Answer</summary>

Deliberate recreation.

</details>

**5. What is blast radius?**

<details><summary>Answer</summary>

The area of effects.

</details>

**6. How to link states?**

<details><summary>Answer</summary>

data, parameters, remote_state.

</details>

**7. Risk of `refresh=false`?**

<details><summary>Answer</summary>

Drift is invisible.

</details>

**8. How to upgrade providers?**

<details><summary>Answer</summary>

`init -upgrade`, lock, plan.

</details>

**9. Default parallelism?**

<details><summary>Answer</summary>

10.

</details>

**10. How to split?**

<details><summary>Answer</summary>

By life cycle and owners.

</details>

## Cheat sheet

- Split by life cycle; `-target` only in an emergency.

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [Debugging](https://developer.hashicorp.com/terraform/internals/debugging)
- [CLI configuration: plugin cache](https://developer.hashicorp.com/terraform/cli/config/config-file)
