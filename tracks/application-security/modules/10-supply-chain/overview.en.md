---
title: "Dependencies and supply chain"
lang: en
track: application-security
kind: module
doc: overview
slug: 10-supply-chain
part: 2
levels: [1, 2, 3, 4]
tags: [security, application-security, supply-chain, sbom, dependency-scanning]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Dependencies and supply chain

🌐 [Русский](overview.ru.md) · **English**

## In short

Most of an application's code was not written by you. A vulnerability or malicious code in a package, an image or a build step becomes your problem. In OWASP Top 10:2025 this is a separate category, A03 Software Supply Chain Failures.

## Key ideas

- Know what goes into the application, transitive dependencies included.
- Pin versions and verify hashes.
- Check dependencies for known vulnerabilities automatically and update them.
- A new package means trusting its author and all of its dependencies.
- Protect the build: it has secrets and the right to publish.

## Minimal example

```bash
dotnet package list --vulnerable
```

```text
Project `app` has the following vulnerable packages
   [net11.0]: 
   Top-level Package      Requested   Resolved   Severity   Advisory URL                                     
   > Newtonsoft.Json      12.0.1      12.0.1     High       https://github.com/advisories/GHSA-5crp-9r3c-p9vr
```

## When to apply it and when not

- ✅ In any project with external packages, starting with the first one.
- ❌ Do not add a dependency for a few lines you can write yourself.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | foreign code in the project, CVE, checking for vulnerable packages |
| [2. Advanced theory](advanced.en.md) | lock files, attacks on registries, SBOM and signatures |
| [3. Expert theory](expert.en.md) | artifact provenance, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn application-security 10-supply-chain level 5` |
| 6. Tests | not created yet — `/learn application-security 10-supply-chain level 6` |

## Related materials

- Prerequisites: [09 · Secrets and configuration](../09-secrets-and-configuration/overview.en.md)
- In the build: [supply chain in CI/CD](../../../cicd/modules/15-supply-chain/overview.en.md), [SBOM and image provenance](../../../docker/modules/15-multi-platform-and-supply-chain/overview.en.md), [Trivy](../../../kubernetes/tools/trivy/overview.en.md)
- Signatures: [digital signatures](../../../cryptography/modules/06-digital-signatures/overview.en.md)
- Next step: [11 · API security](../11-api-security/overview.en.md)
- [Infrastructure security: supply chain and artifacts](../../../infrastructure-security/modules/09-supply-chain-and-artifacts/overview.en.md)
