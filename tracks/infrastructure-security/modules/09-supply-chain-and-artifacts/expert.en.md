---
title: "Supply chain and artifacts: expert"
lang: en
track: infrastructure-security
kind: module
doc: expert
slug: 09-supply-chain-and-artifacts
part: 2
tags: [supply-chain-security, sbom, cyclonedx, cosign, slsa, provenance, digest-pinning, dependency-confusion, artifact-signing, ed25519]
versions: "Python 3.14, cryptography 51; CycloneDX 1.5, SLSA (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Supply chain and artifacts: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Digest.** SHA-256 over content: changing any byte changes the value (verified). A reference `image@sha256:…` points to specific content; a tag is a mutable pointer.

**Signature.** Ed25519 (RFC 8032) signs a message (here the digest string); the signature is 64 bytes (verified). Verification with a foreign key or a changed message gives `InvalidSignature`. In practice the signature is tied to an identity (a short-lived certificate) and written to a transparency log — then no long-lived private key needs storing ([PKI](../13-pki-operations/overview.en.md)).

**SBOM.** The CycloneDX and SPDX formats describe components with versions and identifiers (purl); quality depends on the tool: transitive dependencies, statically linked code and system packages are easy to miss.

**Provenance.** A statement about the build is bound to the result's digest (`subject`); the policy compares builder, source and subject. The authenticity of provenance is ensured by the builder's signature, not by the file content itself.

**Dependency confusion.** The resolver flaw "the highest version wins" (verified: `naive: public`); the fix is binding names to a registry (`safe: internal`).

> ⚠️ Verify: real tools (cosign, Syft, Trivy, Grype, in-toto, registry SLSA checks) were not run: they are absent from the test environment. The SBOM format is simplified (CycloneDX 1.5 fields per documentation), the "advisories" in the example are educational, not from a real database. Check commands and formats of the real tools against their documentation.

## Reference

| Mechanism | Protects from | Limitation |
|---|---|---|
| digest | tag substitution | must be checked at deployment |
| lock file with hashes | package version swap | needs updating |
| SBOM | ignorance of composition | tool incompleteness |
| signature | publisher substitution | does not guarantee absence of vulnerabilities |
| provenance/SLSA | build in an unverified place | trust in the builder |
| binding names to a registry | dependency confusion | resolver configuration needed |
| a proxy registry | direct internet downloads | infrastructure upkeep |

## Gotchas

### Gotcha 1. A tag is mutable

`latest` and version tags can be reassigned; a digest cannot (verified: any change changes the hash).

### Gotcha 2. A signature ≠ security

A signed artifact may contain a vulnerability; a signature says "from whom", not "how good".

### Gotcha 3. The highest version wins

A resolver without name binding takes `99.0` from the public registry (verified: `naive: public`).

### Gotcha 4. An incomplete SBOM

Missed transitive dependencies give a false "clean".

### Gotcha 5. Provenance without checking

A document without comparing builder and source proves nothing (verified: `laptop` rejected).

### Gotcha 6. The signing private key

A leak lets anyone sign anything; use short-lived identities and a transparency log.

## Code review checklist

- [ ] Deployment by digest; `latest` tags are forbidden in production.
- [ ] Each build produces an SBOM stored with the artifact.
- [ ] Images and packages are signed; signature and provenance are checked at admission.
- [ ] Dependencies are pinned by lock files with hashes; updates are deliberate.
- [ ] Internal names are bound to the internal registry.
- [ ] The build is isolated, with short-lived credentials.
- [ ] The pipeline and repositories are protected by review and branch protection.

## Interview questions

**1. Why is a digest more reliable than a tag?**

<details><summary>Answer</summary>

A digest is a content hash, a tag can be reassigned.

</details>

**2. What is an SBOM and why?**

<details><summary>Answer</summary>

The list of an artifact's components: quickly find systems affected by a vulnerability.

</details>

**3. (Trick) (Trick) The artifact is signed. Does that mean it is safe?**

<details><summary>Answer</summary>

No: the signature confirms the source, not the absence of vulnerabilities.

</details>

**4. What happens when verifying a signature with a changed digest?**

<details><summary>Answer</summary>

`InvalidSignature` (verified).

</details>

**5. What is provenance?**

<details><summary>Answer</summary>

A signed description of what, where and by whom an artifact was built.

</details>

**6. (Trick) (Trick) How does dependency confusion work?**

<details><summary>Answer</summary>

Publishing in an external registry a package with an internal name and a higher version; a naive resolver takes it.

</details>

**7. How to defend against dependency confusion?**

<details><summary>Answer</summary>

Bind internal names to the internal registry.

</details>

**8. Why a lock file with hashes?**

<details><summary>Answer</summary>

Fixes the exact content of dependencies.

</details>

**9. (Trick) (Trick) Why can an SBOM be incomplete?**

<details><summary>Answer</summary>

Transitive dependencies, static linking and system packages are easy to miss.

</details>

**10. Why verify a signature at cluster admission?**

<details><summary>Answer</summary>

So that only artifacts of a trusted publisher reach production.

</details>

## Cheat sheet

```text
digest not a tag   an SBOM per build
signature + verification at admission   provenance (SLSA)
lock files with hashes   internal names → internal registry
isolated build   pipeline protection
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [SLSA specification](https://slsa.dev/spec/v1.0/)
- [CycloneDX specification](https://cyclonedx.org/specification/overview/)
- [Sigstore: Cosign documentation](https://docs.sigstore.dev/cosign/signing/overview/)
- [Package URL (purl) specification](https://github.com/package-url/purl-spec)
- [RFC 8032: Ed25519](https://www.rfc-editor.org/rfc/rfc8032)
- [Alex Birsan: Dependency Confusion](https://medium.com/@alex.birsan/dependency-confusion-4a5d60fec610)
