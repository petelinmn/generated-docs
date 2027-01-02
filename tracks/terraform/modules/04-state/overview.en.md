---
title: "State"
lang: en
track: terraform
kind: module
doc: overview
slug: 04-state
part: 1
levels: [1, 2, 3, 4]
tags: [terraform, state, remote-backend, state-locking, secrets]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# State

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

State links configuration blocks to real objects. Without it Terraform does not know what it has already created.

## Key ideas

- State is not a cache but the tool's memory.
- Secrets lie in it in plain text.
- In a team state is stored remotely with locking.

## Minimal example

```bash
terraform state list
terraform state show random_password.db
```

## When you need it

- ✅ Any work with Terraform.
- ❌ Editing the state file by hand.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | why state is needed, viewing, secrets, loss |
| [2. Advanced](advanced.en.md) | remote storage and locking |
| [3. Expert](expert.en.md) | format, state operations, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn terraform 04-state level 5` |
| 6. Tests | not generated yet — `/learn terraform 04-state level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Before: [03](../03-variables-and-expressions/overview.en.md)
- Next: [05 · Modules](../05-modules/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
