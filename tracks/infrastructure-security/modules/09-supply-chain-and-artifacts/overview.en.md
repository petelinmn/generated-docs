---
title: "Supply chain and artifacts"
lang: en
track: infrastructure-security
kind: module
doc: overview
slug: 09-supply-chain-and-artifacts
part: 2
levels: [1, 2, 3, 4]
tags: [supply-chain-security, sbom, cyclonedx, cosign, slsa, provenance, digest-pinning, dependency-confusion, artifact-signing, ed25519]
versions: "Python 3.14, cryptography 51; CycloneDX 1.5, SLSA (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Supply chain and artifacts

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The supply chain is everything that reaches production: dependencies, base images, build tools, the pipeline itself and registries. An attack on any link compromises the result. Protection: know the composition (SBOM), pin versions and digests, sign artifacts and verify the signature at deployment, record provenance (SLSA) and prevent internal packages from being replaced by external ones.

## Key ideas

- An SBOM is the list of an artifact's components; it quickly finds systems affected by a vulnerability.
- A digest (a content hash) is immutable, a tag is not: deploy by digest.
- An artifact's signature proves who released it; verification happens at cluster admission.
- Provenance describes what it was built from, where and by whom (SLSA).
- Dependencies are pinned (lock files, hashes) and updated deliberately.
- Dependency confusion: an internal name must resolve only from the internal registry.
- The build is trusted, isolated, reproducible; the pipeline is protected like production.

## Minimal example

```python
import hashlib
print("sha256:" + hashlib.sha256(b"app-binary-v1.4.2").hexdigest()[:16] + "...")
```

```text
sha256:ada6f914b4389463...
```

## When to use and when not to

- ✅ Any organization releasing or consuming software: images, packages, IaC modules.
- ✅ Customer and regulator requirements for SBOM and signing.
- ❌ Trusting the `latest` tag and unverified public images.
- ❌ Treating a signature as a guarantee of no vulnerabilities: it confirms the source, not the quality.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | digest, SBOM, signature, provenance |
| [2. Advanced](advanced.en.md) | dependencies and substitution, registries |
| [3. Expert](expert.en.md) | SLSA, gotchas, checklist |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: IaC security](../08-iac-security/overview.en.md)
- [Next module: vulnerability management](../10-vulnerability-management/overview.en.md)
- [Application security: supply chain](../../../application-security/modules/10-supply-chain/overview.en.md)
- [Cryptography: digital signatures](../../../cryptography/modules/06-digital-signatures/overview.en.md)
- [Container security](../05-container-security/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
- [Track glossary](../../glossary.en.md)
