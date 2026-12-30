---
title: "Variables and expressions: expert"
lang: en
track: terraform
kind: module
doc: expert
slug: 03-variables-and-expressions
part: 1
tags: [terraform, variables, outputs, locals, for-each, validation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Variables and expressions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## sensitive and ephemeral

`sensitive` hides output, but the value lies in state. Ephemeral values and write-only arguments allow not storing a secret.

> ⚠️ Check: ephemeral resources and write-only arguments were not run here.

## Migrating count → for_each

`moved` blocks for every instance are needed, otherwise resources are recreated.

## Gotchas

- `toset` loses order and duplicates.
- A `null` default differs from an empty string.
- `for_each` does not accept sensitive values as keys.
- Numbers in map keys become strings.

## Trade-offs

Flexibility against readability.

## Code review

Bad:

```hcl
variable "db_password" { default = "secret123" }
resource "aws_db_instance" "db" {
  count = length(var.databases)
}
```

Comments: a secret in code; `count` over a list of databases.

Better: the secret from a secrets store, `for_each` over names. The fragment was not run.

## Code review checklist

- Are there types and descriptions?
- No secrets in code or tfvars?
- Are instance addresses stable?

## Interview questions

**1. `variable` versus `local`?**

<details><summary>Answer</summary>

Input versus internal value.

</details>

**2. `count` versus `for_each`?**

<details><summary>Answer</summary>

Number versus key.

</details>

**3. Why is a shift dangerous?**

<details><summary>Answer</summary>

Wrong objects are changed and destroyed.

</details>

**4. What does `sensitive` do?**

<details><summary>Answer</summary>

Hides in output.

</details>

**5. How to pass a value from the environment?**

<details><summary>Answer</summary>

`TF_VAR_name`.

</details>

**6. Precedence of `-var`?**

<details><summary>Answer</summary>

The highest.

</details>

**7. Why validation?**

<details><summary>Answer</summary>

An early clear error.

</details>

**8. How to include a resource conditionally?**

<details><summary>Answer</summary>

`count` 0 or 1.

</details>

**9. What is a `for` expression?**

<details><summary>Answer</summary>

Transforming a collection.

</details>

**10. Where to try an expression?**

<details><summary>Answer</summary>

`terraform console`.

</details>

## Cheat sheet

- Named objects — `for_each`; a switch — `count`.

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Expressions](https://developer.hashicorp.com/terraform/language/expressions)
- [Functions](https://developer.hashicorp.com/terraform/language/functions)
