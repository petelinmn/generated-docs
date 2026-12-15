---
title: "Supply chain and artifacts: basics"
lang: en
track: infrastructure-security
kind: module
doc: basics
slug: 09-supply-chain-and-artifacts
part: 2
tags: [supply-chain-security, sbom, cyclonedx, cosign, slsa, provenance, digest-pinning, dependency-confusion, artifact-signing, ed25519]
versions: "Python 3.14, cryptography 51; CycloneDX 1.5, SLSA (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Supply chain and artifacts: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [container security](../05-container-security/basics.en.md), [cryptography: digital signatures](../../../cryptography/modules/06-digital-signatures/overview.en.md) · **Time:** ~2 h

The models were verified by running (Python 3.14, `cryptography` 51); the output was copied from the run.

## A digest instead of a tag

A tag (`1.4.2`, `latest`) can be reassigned to another image; a digest is a content hash and cannot be changed without changing the content. Deploy by digest.

```python
artifact = b"app-binary-v1.4.2"
digest = "sha256:" + hashlib.sha256(artifact).hexdigest()
print(digest[:23] + "...", "| len", len(digest))
tampered = b"app-binary-v1.4.2 "
print("tampered differs:", "sha256:" + hashlib.sha256(tampered).hexdigest() != digest)
```

```text
sha256:ada6f914b4389463... | len 71
tampered differs: True
```

A hash of 64 hexadecimal characters with the `sha256:` prefix (71 characters). Any change, even a space, gives a different digest.

## SBOM

A machine-readable list of components. A simplified document model in the CycloneDX style (the `purl` field is a universal package address) and matching against an (educational) list of vulnerabilities:

```python
sbom = {
    "bomFormat": "CycloneDX", "specVersion": "1.5", "version": 1,
    "components": [
        {"type": "library", "name": "requests", "version": "2.31.0", "purl": "pkg:pypi/requests@2.31.0"},
        {"type": "library", "name": "urllib3", "version": "1.26.5", "purl": "pkg:pypi/urllib3@1.26.5"},
        {"type": "library", "name": "certifi", "version": "2024.2.2", "purl": "pkg:pypi/certifi@2024.2.2"},
    ],
}
print("components:", len(sbom["components"]), "| first purl:", sbom["components"][0]["purl"])

# --- match SBOM against a toy advisory list ---
ADVISORIES = {("urllib3", "1.26.5"): "EXAMPLE-0001 (toy advisory for the demo)"}
for c in sbom["components"]:
    hit = ADVISORIES.get((c["name"], c["version"]))
    print(f"{c['name']}@{c['version']}:", hit or "no advisory")
```

```text
components: 3 | first purl: pkg:pypi/requests@2.31.0
requests@2.31.0: no advisory
urllib3@1.26.5: EXAMPLE-0001 (toy advisory for the demo)
certifi@2024.2.2: no advisory
```

When a new vulnerability appears, the SBOM shows in minutes which systems are affected.

## Artifact signature

The publisher signs the digest with a private key, the consumer verifies with the public one. Ed25519:

```python
key = Ed25519PrivateKey.generate()
sig = key.sign(digest.encode())
pub = key.public_key()
pub.verify(sig, digest.encode())
print("signature length:", len(sig), "| verify ok")
try:
    pub.verify(sig, ("sha256:" + hashlib.sha256(tampered).hexdigest()).encode())
except InvalidSignature:
    print("tampered digest: InvalidSignature")
other = Ed25519PrivateKey.generate().public_key()
try:
    other.verify(sig, digest.encode())
except InvalidSignature:
    print("wrong key: InvalidSignature")
```

```text
signature length: 64 | verify ok
tampered digest: InvalidSignature
wrong key: InvalidSignature
```

The signature is valid only for the original digest and only for the publisher's key: a tampered artifact or a foreign key is rejected.

> ⚠️ Verify: real tools (cosign, Syft, Trivy, Grype, in-toto, registry SLSA checks) were not run: they are absent from the test environment. The SBOM format is simplified (CycloneDX 1.5 fields per documentation), the "advisories" in the example are educational, not from a real database. Check commands and formats of the real tools against their documentation.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [SLSA specification](https://slsa.dev/spec/v1.0/)
- [CycloneDX specification](https://cyclonedx.org/specification/overview/)
- [Sigstore: Cosign documentation](https://docs.sigstore.dev/cosign/signing/overview/)
- [Package URL (purl) specification](https://github.com/package-url/purl-spec)
- [RFC 8032: Ed25519](https://www.rfc-editor.org/rfc/rfc8032)
- [Alex Birsan: Dependency Confusion](https://medium.com/@alex.birsan/dependency-confusion-4a5d60fec610)
