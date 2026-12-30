---
title: "Testing and policy: advanced"
lang: en
track: terraform
kind: module
doc: advanced
slug: 08-testing-and-policy
part: 2
tags: [terraform, testing, validation, policy-as-code, linting]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Testing and policy: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Mocks

`mock_provider` replaces a provider to test without a cloud.

```hcl
mock_provider "aws" {}
```

> ⚠️ Check: mocks were not run here.

## check blocks

Check after applying and warn without stopping.

## Linters and scanners

`tflint` for provider errors; Trivy, Checkov for unsafe settings.

## Common mistakes

- ❌ A test leaving resources after a failure with nobody checking.

## Related materials

- [Infrastructure security](../../../infrastructure-security/overview.en.md)

## Sources

- [Mocks](https://developer.hashicorp.com/terraform/language/tests/mocking)
- [check blocks](https://developer.hashicorp.com/terraform/language/block/check)
- [TFLint](https://github.com/terraform-linters/tflint)
