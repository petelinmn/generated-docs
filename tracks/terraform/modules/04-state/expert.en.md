---
title: "State: expert"
lang: en
track: terraform
kind: module
doc: expert
slug: 04-state
part: 1
tags: [terraform, state, remote-backend, state-locking, secrets]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# State: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Format

Fields `version`, `terraform_version`, `serial`, `lineage`, `resources`. `serial` grows with each change, `lineage` tells histories apart.

## remote_state

`terraform_remote_state` reads another configuration's outputs but needs access to its whole state.

## Encryption

OpenTofu supports client-side state encryption; Terraform relies on the backend.

> ⚠️ Check: OpenTofu features were not run here.

## Gotchas

- An older Terraform may not read a newer state.
- `backend` accepts no variables.
- The local `.backup` also holds secrets.
- A plan file contains values, secrets included.

## Trade-offs

One big state is simple but slow and risky.

## Code review

Bad:

```text
git add terraform.tfstate
git commit -m "save state"
```

Comments: secrets in history forever; no locking.

Better: a remote backend, `*.tfstate*` in `.gitignore`, rotate secrets that reached history.

## Code review checklist

- Where is state and who reads it?
- Is there locking and versioning?
- Is the plan file not in widely accessible artifacts?

## Interview questions

**1. Why state?**

<details><summary>Answer</summary>

Mapping code to objects.

</details>

**2. What on loss?**

<details><summary>Answer</summary>

Resources must be imported.

</details>

**3. Is a secret encrypted?**

<details><summary>Answer</summary>

No.

</details>

**4. What is a backend?**

<details><summary>Answer</summary>

The storage place.

</details>

**5. Why a lock?**

<details><summary>Answer</summary>

Against simultaneous writes.

</details>

**6. `state rm`?**

<details><summary>Answer</summary>

Forget without deleting.

</details>

**7. What is `serial`?**

<details><summary>Answer</summary>

A change number.

</details>

**8. How to move state?**

<details><summary>Answer</summary>

`init -migrate-state`.

</details>

**9. The risk of `remote_state`?**

<details><summary>Answer</summary>

Broad access.

</details>

**10. Variables in a backend?**

<details><summary>Answer</summary>

Not allowed.

</details>

## Cheat sheet

- Remote, locked, not in git, narrow access.

## Related materials

- [Clouds](../../../cloud/overview.en.md)

## Sources

- [State commands](https://developer.hashicorp.com/terraform/cli/state)
- [State locking](https://developer.hashicorp.com/terraform/language/state/locking)
