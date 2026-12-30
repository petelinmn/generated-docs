---
title: "State: advanced"
lang: en
track: terraform
kind: module
doc: advanced
slug: 04-state
part: 1
tags: [terraform, state, remote-backend, state-locking, secrets]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# State: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Operations

| Command | Effect |
|---|---|
| `state list`, `state show` | look |
| `state mv` | rename an address |
| `state rm` | forget an object without deleting |
| `force-unlock ID` | release a stuck lock |

Instead of `mv` and `rm` prefer [`moved` and `removed` blocks](../07-refactoring-and-import/overview.en.md): they pass review.

## Moving a backend

`terraform init -migrate-state`.

## Protection

Storage encryption, narrow access, versioning for recovery.

## Common mistakes

- ❌ `force-unlock` while another run is still going.

## Related materials

- [Clouds](../../../cloud/overview.en.md)

## Sources

- [State commands](https://developer.hashicorp.com/terraform/cli/state)
- [State locking](https://developer.hashicorp.com/terraform/language/state/locking)
