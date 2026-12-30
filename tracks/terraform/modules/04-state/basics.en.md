---
title: "State: basics"
lang: en
track: terraform
kind: module
doc: basics
slug: 04-state
part: 1
tags: [terraform, state, remote-backend, state-locking, secrets]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# State: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-infrastructure-as-code/overview.en.md) · **Time:** ~3 h

## What this module is about

A Tea Shop developer applied the configuration from their laptop, a colleague from another. The second time Terraform offered to create everything anew: the colleague had no records of what existed.

By the end you understand what lies in state and why it is protected.

## The model

An inventory book: "cabinet 3 in the list is this cabinet in the room". Lose the book and the things are there, but whose they are is unknown.

```mermaid
flowchart LR
  C["resource block"] --- S["state: address → real id"] --- R["real object"]
```

## Key concepts

**State** is JSON with resource addresses, identifiers and attributes.

**A backend** is where state is kept: a local file or remote storage.

**A lock** forbids two runs from changing state at once.

**`sensitive`** hides in command output; it is not encryption.

## What is inside

```hcl
terraform {
  required_providers {
    random = { source = "hashicorp/random", version = "~> 3.6" }
  }
}

resource "random_password" "db" {
  length = 16
}

output "password" {
  value     = random_password.db.result
  sensitive = true
}
```

After `apply` output hides the password:

```text
password = <sensitive>
```

`terraform state show random_password.db`:

```text
# random_password.db:
resource "random_password" "db" {
    bcrypt_hash = (sensitive value)
    id          = "none"
    length      = 16
    lower       = true
    min_lower   = 0
    min_numeric = 0
    min_special = 0
    min_upper   = 0
    number      = true
    numeric     = true
    result      = (sensitive value)
    special     = true
    upper       = true
}
```

But in the `terraform.tfstate` file the value lies as is (a sample password from a practice run):

```text
35:            "result": "jb?$DU}+ZM9Hd_5S",
49:                "value": "result"
```

## Losing state

The file was moved away and `plan` run:

```text
# random_password.db will be created
  + resource "random_password" "db" {
      + bcrypt_hash = (sensitive value)
      + id          = (known after apply)
      + length      = 16
      + lower       = true
      + min_lower   = 0
      + min_numeric = 0
      + min_special = 0
      + min_upper   = 0
      + number      = true
      + numeric     = true
      + result      = (sensitive value)
      + special     = true
      + upper       = true
    }

Plan: 1 to add, 0 to change, 0 to destroy.

Changes to Outputs:
  + password = (sensitive value)
```

Terraform offers to create the password anew. With a real database that would mean a second database or a "name taken" error, while the old one would be left unattended.

## When to use it

| Storage | When |
|---|---|
| a local file | learning, one person, temporary experiments |
| object storage (`s3`, `azurerm`, `gcs`) | a team |
| HCP Terraform and similar | runs and policies on the service side are needed |

```hcl
terraform {
  backend "s3" {
    bucket       = "tea-tfstate"
    key          = "shop/prod.tfstate"
    region       = "eu-central-1"
    use_lockfile = true
  }
}
```

> ⚠️ Check: a remote backend was not run here.

## Try it yourself

<details>
<summary>Run <code>terraform output -raw password</code>.</summary>

The password is printed: <code>sensitive</code> only protects from accidental display.

</details>

<details>
<summary>Change <code>length</code> to 24.</summary>

The password is replaced (<code>-/+</code>): everything that used it must be updated.

</details>

<details>
<summary>Run <code>terraform state rm random_password.db</code> and then <code>plan</code>.</summary>

The resource is forgotten, the plan offers a new one.

</details>

## Beginner mistakes

- ❌ State in git.
- ❌ A shared disk without locking.
- ❌ Treating `sensitive` as storage protection.
- ❌ Deleting state to "start over" without destroying resources.

## Summary

- State links code and objects.
- It is secret.
- Remote storage, versioning and locking.

**Next:** how to reuse configuration — [module 05](../05-modules/overview.en.md).

## Related materials

- [Cryptography](../../../cryptography/overview.en.md)

## Sources

- [Terraform: State](https://developer.hashicorp.com/terraform/language/state)
- [Sensitive data in state](https://developer.hashicorp.com/terraform/language/manage-sensitive-data)
- [S3 backend](https://developer.hashicorp.com/terraform/language/backend/s3)
