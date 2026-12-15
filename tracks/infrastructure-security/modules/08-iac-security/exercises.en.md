---
title: "Exercises: infrastructure as code security"
lang: en
track: infrastructure-security
kind: module
doc: exercises
slug: 08-iac-security
part: 2
tags: [iac-security, policy-as-code, drift-detection, terraform, static-analysis, shift-left, state-file, opa]
status: draft
updated: 2026-12-15
---

# Exercises: infrastructure as code security

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Rule

Add a rule: a database has no backups (`backups: false`).

<details><summary>Hint</summary>

A new function with the decorator.

</details>

<details><summary>Solution</summary>

`@rule('IAC006','medium') def no_backup(r): if r['type']=='database' and not r.get('backups'): return 'no backups'`.

</details>

## 2. Exception

Make exceptions with an end date: after the date the finding returns.

<details><summary>Hint</summary>

A `{key: date}` dictionary.

</details>

<details><summary>Solution</summary>

Keep `{'IAC003:ssh': date(2027,1,31)}`; when `today > date` ignore the exception (pass the date as a parameter — determinism).

</details>

## 3. Drift

What will the comparison show if `bucket.data` is removed from reality?

<details><summary>Hint</summary>

Three classes.

</details>

<details><summary>Solution</summary>

`missing: bucket.data`.

</details>

## 4. Pipeline

Describe which checks at which pipeline steps you will set.

<details><summary>Hint</summary>

IDE → PR → plan → apply → drift.

</details>

<details><summary>Solution</summary>

pre-commit: secrets; PR: scanner and policies; plan: policies over the plan; apply: from the pipeline with review; nightly: drift search.

</details>
