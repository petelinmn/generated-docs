---
title: "Infrastructure as code security"
lang: en
track: infrastructure-security
kind: module
doc: overview
slug: 08-iac-security
part: 2
levels: [1, 2, 3, 4]
tags: [iac-security, policy-as-code, drift-detection, terraform, static-analysis, shift-left, state-file, opa]
versions: "Python 3.14 (модель / model); Terraform, Checkov, tfsec/Trivy, OPA (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Infrastructure as code security

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Infrastructure as code (IaC) describes servers, networks and permissions in files. This allows checking security before deployment: static scanners and policy as code find open storage, extra ports and hard-coded secrets in the code itself, and comparing with the real state catches drift. A defect found in a pull request is cheaper than one found in production.

## Key ideas

- Shift left: checks in the IDE, pre-commit and CI before applying.
- Static analysis finds typical mistakes: public resources, open ports, missing encryption.
- Policy as code (OPA/Rego and analogs) expresses organization rules.
- Secrets are not kept in code or in the state file without protection.
- Drift is a divergence of the real state from the code; it is found by comparison and removed by code.
- Exceptions (suppressions) are documented and time-limited.
- The IaC pipeline itself is a privileged target: the rights and protection of its credentials.

## Minimal example

```bash
# model scanner: exit code 1 when critical/high findings exist
python iac.py
```

```text
critical | IAC004 | main | hard-coded value in 'password'
```

## When to use and when not to

- ✅ Any infrastructure described by code (Terraform, Bicep, CloudFormation, Helm, Kubernetes manifests).
- ✅ Common security rules for many teams.
- ❌ Relying on a scanner alone: it does not see logic and context.
- ❌ Editing resources in the cloud console by hand without code.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | static analysis and rules, exceptions |
| [2. Advanced](advanced.en.md) | policy as code, drift, state and secrets |
| [3. Expert](expert.en.md) | the pipeline, gotchas, checklist |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: cloud security](../07-cloud-security/overview.en.md)
- [Next module: supply chain and artifacts](../09-supply-chain-and-artifacts/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
- [Kubernetes: security](../06-kubernetes-security/overview.en.md)
- [Secrets management](../04-secrets-management/overview.en.md)
- [Track glossary](../../glossary.en.md)
