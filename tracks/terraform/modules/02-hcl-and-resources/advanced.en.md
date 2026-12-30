---
title: "HCL and resources: advanced"
lang: en
track: terraform
kind: module
doc: advanced
slug: 02-hcl-and-resources
part: 1
tags: [terraform, hcl, resources, data-sources, dependency-graph]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# HCL and resources: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## lifecycle

| Argument | Effect |
|---|---|
| `create_before_destroy` | new first, then delete the old |
| `prevent_destroy` | forbid deletion |
| `ignore_changes` | do not treat attribute changes as drift |
| `replace_triggered_by` | replace when another resource changes |

```hcl
lifecycle {
  prevent_destroy = true
}
```

## Provider aliases

Several settings of one provider (for example regions) differ by `alias`.

## Best practices

- Refer to attributes.
- `prevent_destroy` on databases.

## Common mistakes

- ❌ `ignore_changes = all` hiding real drift.

## Related materials

- [Clouds](../../../cloud/overview.en.md)

## Sources

- [lifecycle meta-argument](https://developer.hashicorp.com/terraform/language/meta-arguments/lifecycle)
- [Provider configuration](https://developer.hashicorp.com/terraform/language/providers/configuration)
