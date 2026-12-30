---
title: "HCL and resources: basics"
lang: en
track: terraform
kind: module
doc: basics
slug: 02-hcl-and-resources
part: 1
tags: [terraform, hcl, resources, data-sources, dependency-graph]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# HCL and resources: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-infrastructure-as-code/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop app needs a database and the database needs a network. The creation order matters, and keeping it as a separate list is unreliable.

By the end you can read HCL blocks and understand where the order comes from.

## The model

A recipe saying "sauce from this stock": the order follows from the ingredients.

```mermaid
flowchart RL
  APP["app"] --> DB["database"] --> NET["network"]
  LOGS["logs"]
```

## Key concepts

**HCL** is HashiCorp's configuration language.

**A block** is `type "label" "name" { ... }`.

**An argument** is what you set; **an attribute** is what can be read.

**A resource address** is `type.name`.

**An implicit dependency** comes from a reference; **an explicit** one from `depends_on`.

**A data source** reads an existing object.

**`terraform_data`** is a built-in resource without external objects, handy for experiments.

## Four resources

```hcl
resource "terraform_data" "network" {
  input = "shop-net"
}

resource "terraform_data" "database" {
  input = "db in ${terraform_data.network.output}"
}

resource "terraform_data" "app" {
  input      = "app"
  depends_on = [terraform_data.database]
}

resource "terraform_data" "logs" {
  input = "logs"
}

output "database" {
  value = terraform_data.database.output
}
```

`terraform apply`:

```text
# terraform_data.app will be created
  + resource "terraform_data" "app" {
      + id     = (known after apply)
      + input  = "app"
      + output = (known after apply)
    }

  # terraform_data.database will be created
  + resource "terraform_data" "database" {
      + id     = (known after apply)
      + input  = (known after apply)
      + output = (known after apply)
    }

  # terraform_data.logs will be created
  + resource "terraform_data" "logs" {
      + id     = (known after apply)
      + input  = "logs"
      + output = (known after apply)
    }

  # terraform_data.network will be created
  + resource "terraform_data" "network" {
      + id     = (known after apply)
      + input  = "shop-net"
      + output = (known after apply)
    }

Plan: 4 to add, 0 to change, 0 to destroy.

Changes to Outputs:
  + database = (known after apply)
terraform_data.logs: Creating...
terraform_data.network: Creating...
terraform_data.network: Creation complete after 0s [id=1bb1ac9a-eed5-f144-e3eb-fddffc1be249]
terraform_data.logs: Creation complete after 0s [id=4e701ca3-0b0e-c921-325e-ec7f52dc2568]
terraform_data.database: Creating...
terraform_data.database: Creation complete after 0s [id=13017a07-d9a2-fed1-73dd-5cbc07038054]
terraform_data.app: Creating...
terraform_data.app: Creation complete after 0s [id=d1eb6169-230d-a74d-9bd7-d56024d9bb39]

Apply complete! Resources: 4 added, 0 changed, 0 destroyed.

Outputs:

database = "db in shop-net"
```

Reading it:

- `network` and `logs` started at the same time: they are independent.
- `database` waited for the network because it refers to it.
- `app` waited for the database because of `depends_on`.
- The output `database` contains a value from the network.

`terraform graph` prints dependencies:

```text
digraph G {
  rankdir = "RL";
  node [shape = rect, fontname = "sans-serif"];
  "terraform_data.app" [label="terraform_data.app"];
  "terraform_data.database" [label="terraform_data.database"];
  "terraform_data.logs" [label="terraform_data.logs"];
  "terraform_data.network" [label="terraform_data.network"];
  "terraform_data.app" -> "terraform_data.database";
  "terraform_data.database" -> "terraform_data.network";
}
```

`depends_on` is needed only for hidden dependencies not visible from references. Extra ones slow down and confuse.

## When to use it

| Block | When |
|---|---|
| `resource` | this configuration manages the object |
| `data` | someone else created it, its properties are needed |
| `output` | a value is needed by a person or another configuration |
| `provider` | connection settings |

## Try it yourself

<details>
<summary>Remove <code>depends_on</code>.</summary>

<code>app</code> is created in parallel with the network.

</details>

<details>
<summary>Make <code>network</code> refer to <code>app</code>.</summary>

A "Cycle" error.

</details>

<details>
<summary>Reorder the blocks in the file.</summary>

Nothing changes: the order in the text does not matter.

</details>

## Beginner mistakes

- ❌ Hard-coding identifiers instead of references.
- ❌ `depends_on` just in case.
- ❌ `data` for an object created in the same configuration.
- ❌ Renaming a block without `moved`.

## Summary

- A configuration is a set of blocks.
- References build the graph.
- The order of lines does not matter.

**Next:** how not to copy values — [module 03](../03-variables-and-expressions/overview.en.md).

## Related materials

- [Algorithms: graphs](../../../algorithms/overview.en.md)

## Sources

- [Terraform: Resources](https://developer.hashicorp.com/terraform/language/resources)
- [Terraform: Data sources](https://developer.hashicorp.com/terraform/language/data-sources)
- [terraform_data](https://developer.hashicorp.com/terraform/language/resources/terraform-data)
