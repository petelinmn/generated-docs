---
title: "Infrastructure as code security: advanced"
lang: en
track: infrastructure-security
kind: module
doc: advanced
slug: 08-iac-security
part: 2
tags: [iac-security, policy-as-code, drift-detection, terraform, static-analysis, shift-left, state-file, opa]
versions: "Python 3.14 (модель / model); Terraform, Checkov, tfsec/Trivy, OPA (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Infrastructure as code security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The pipeline

1. IDE and pre-commit: quick checks, secrets.
2. Pull request: static analysis of the code, policy checks, `plan` with result analysis.
3. Applying: only from the pipeline with minimal rights, review mandatory.
4. After applying: comparison with the real state, drift search.

## Policy as code

Organization rules ("all storage is encrypted", "management ports are closed") are written in a policy language (for example Rego in OPA) and applied to code, to the plan and to the cluster ([admission in Kubernetes](../06-kubernetes-security/overview.en.md)). One policy — one behavior everywhere.

## State and secrets

A tool's state file (for example Terraform's) may contain secrets in clear text: keep it in an encrypted remote store with locking and restricted access. Do not write secrets in code: pass references to a secrets store ([secrets](../04-secrets-management/overview.en.md)).

## Modules and dependencies

Use vetted modules with pinned versions; providers and modules are part of the [supply chain](../09-supply-chain-and-artifacts/overview.en.md).

## Protecting the pipeline itself

The pipeline's account often has wide rights: use short-lived credentials (OIDC), separate roles for plan and apply, branch protection and mandatory review.

## Scanner limits

A scanner sees code but not behavior: it does not know that a public bucket is an intended site and does not find logic errors. False positives are triaged, not by switching off the whole rule.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [Terraform: Sensitive data in state](https://developer.hashicorp.com/terraform/language/state/sensitive-data)
- [Checkov documentation](https://www.checkov.io/1.Welcome/What%20is%20Checkov.html)
- [Trivy: Misconfiguration scanning](https://trivy.dev/latest/docs/scanner/misconfiguration/)
- [Open Policy Agent: Policy Language](https://www.openpolicyagent.org/docs/latest/policy-language/)
- [OWASP: Infrastructure as Code Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Infrastructure_as_Code_Security_Cheat_Sheet.html)
