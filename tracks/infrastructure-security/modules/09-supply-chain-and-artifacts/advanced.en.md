---
title: "Supply chain and artifacts: advanced"
lang: en
track: infrastructure-security
kind: module
doc: advanced
slug: 09-supply-chain-and-artifacts
part: 2
tags: [supply-chain-security, sbom, cyclonedx, cosign, slsa, provenance, digest-pinning, dependency-confusion, artifact-signing, ed25519]
versions: "Python 3.14, cryptography 51; CycloneDX 1.5, SLSA (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Supply chain and artifacts: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Provenance and SLSA

SLSA (Supply-chain Levels for Software Artifacts) is a set of build maturity levels. The core is **provenance**: a signed description "which builder, from which repository and commit built the artifact with this digest". The admission policy checks these fields:

```python
def check_provenance(p):
    prob = []
    if p.get("builder") not in ("trusted-ci",): prob.append("untrusted builder")
    if not p.get("source", "").startswith("git+https://git.example.com/"): prob.append("unexpected source repo")
    if p.get("subject") != digest: prob.append("subject digest mismatch")
    return prob or ["ok"]
print(check_provenance({"builder": "trusted-ci", "source": "git+https://git.example.com/app@refs/tags/v1.4.2", "subject": digest}))
print(check_provenance({"builder": "laptop", "source": "git+https://evil.example.net/app", "subject": digest}))
```

```text
['ok']
['untrusted builder', 'unexpected source repo']
```

An artifact from trusted CI and the expected repository passes; one built "on a laptop" from an outside source does not.

## Dependency confusion

If a resolver takes the highest version across all registries, an attacker publishes a package with an internal name and version `99.0` to an external registry. The safe rule: internal names resolve only from the internal registry.

```python
INTERNAL = {"acme-billing"}
def resolve(name, indexes):
    # naive resolver: highest version wins across all indexes
    best = max(indexes, key=lambda i: i["version"])
    return best["source"]
print("naive:", resolve("acme-billing", [{"source": "internal", "version": (1, 2)}, {"source": "public", "version": (99, 0)}]))
def resolve_safe(name, indexes):
    pool = [i for i in indexes if i["source"] == "internal"] if name in INTERNAL else indexes
    return max(pool, key=lambda i: i["version"])["source"]
print("safe:", resolve_safe("acme-billing", [{"source": "internal", "version": (1, 2)}, {"source": "public", "version": (99, 0)}]))
```

```text
naive: public
safe: internal
```

## Practices

- Lock files with hashes, regular deliberate updating ([vulnerability management](../10-vulnerability-management/overview.en.md)).
- Your own proxy registry with checks; forbid the build direct internet access.
- Image signing and verification at admission ([Kubernetes](../06-kubernetes-security/overview.en.md)).
- Build in an ephemeral isolated environment, short-lived credentials.
- An SBOM as an artifact of every build, stored next to the image.
- Protect the pipeline and repository: review, branch protection, signed commits ([CI/CD](../../../cicd/overview.en.md)).

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [SLSA specification](https://slsa.dev/spec/v1.0/)
- [CycloneDX specification](https://cyclonedx.org/specification/overview/)
- [Sigstore: Cosign documentation](https://docs.sigstore.dev/cosign/signing/overview/)
- [Package URL (purl) specification](https://github.com/package-url/purl-spec)
- [RFC 8032: Ed25519](https://www.rfc-editor.org/rfc/rfc8032)
- [Alex Birsan: Dependency Confusion](https://medium.com/@alex.birsan/dependency-confusion-4a5d60fec610)
