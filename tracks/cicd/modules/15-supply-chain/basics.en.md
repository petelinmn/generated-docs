---
title: "Supply chain: basics"
lang: en
track: cicd
kind: module
doc: basics
slug: 15-supply-chain
part: 3
tags: [ci,supply-chain,slsa,sbom,provenance,attestation,sigstore,cosign]
versions: "GitHub Actions, actions/attest@v4, cosign 3.1, Syft (anchore/sbom-action@v0), Docker BuildKit 0.31, SLSA 1.x"
status: draft
updated: 2026-12-28
---

# Supply chain: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [10 · Releases and versioning](../10-releases-and-versioning/basics.en.md) and [14 · Pipeline security](../14-pipeline-security/basics.en.md). The checksums were computed on the wheel of the `learn-calc` package from module 10; BuildKit 0.31 (Docker 29.6) created the SBOM and provenance, a Python script parses them.

## What this module is about

Code reaches a user through a chain of links: dependencies, base images, a build, a registry. Swapping any link breaks trust in the whole result even if your own code is clean. The module explains checksums, an SBOM (a list of components), provenance (the origin of a build) and the SLSA levels; the through scenario in Python shows why one checksum is not enough, how a signature of provenance closes the gap and how an SBOM answers the question "are we affected by a vulnerability". It builds on [module 14](../14-pipeline-security/basics.en.md) (pinning actions by SHA is a particular case of this topic) and [module 08](../08-containers-in-ci/basics.en.md) (images and a registry); the basics of hashes and signatures are in the [Cryptography](../../../cryptography/overview.en.md) track.

By the end of the module the reader can:

- name the links of a supply chain and typical attacks on them;
- check a file by a checksum and explain the limit of this check;
- explain what provenance is and why it is signed;
- use an SBOM to find affected components.

## What a supply chain is

Code passes many links, and any of them can be swapped:

```mermaid
flowchart LR
  A[Sources] --> B[Dependencies]
  B --> C[Build on a runner]
  C --> D[Artifact]
  D --> E[Registry]
  E --> F[Deployment]
```

| Link | Example attack |
|---|---|
| A dependency | a malicious package version, typosquatting (`reqeusts` instead of `requests`) |
| A base image | a swapped `python:3.12` tag |
| An action | the `v3` tag moved to a malicious commit ([14 · Pipeline security](../14-pipeline-security/basics.en.md#pinning-actions-to-a-sha)) |
| The build | malicious code on the runner edits the artifact |
| A registry, a mirror | the file is swapped after publication |

## Checksums

The simplest thing is to publish SHA-256 next to the files:

```console
$ cd dist && sha256sum *.whl > SHA256SUMS && cat SHA256SUMS
d03aeba4d54b1efe45618858a93a887feac1ae351d69d0b389c68d89a329a057 *learn_calc-1.5.0-py3-none-any.whl
$ sha256sum -c SHA256SUMS
learn_calc-1.5.0-py3-none-any.whl: OK
$ printf 'x' >> learn_calc-1.5.0-py3-none-any.whl      # tamper with the file
$ sha256sum -c SHA256SUMS; echo "exit=$?"
learn_calc-1.5.0-py3-none-any.whl: FAILED
sha256sum: WARNING: 1 computed checksum did NOT match
exit=1
```

A checksum catches any change to the file. But if an attacker can replace the file, they will replace `SHA256SUMS` too. You need proof of **who** created the file — a signature or an attestation.

## SBOM

An SBOM (Software Bill of Materials) is a list of an artifact's components. Formats: SPDX (the ISO/IEC 5962:2021 standard) and CycloneDX (the latest specification version is 1.7). BuildKit creates an SBOM when building an image:

```dockerfile
FROM python:3.12-alpine
WORKDIR /app
COPY price.py .
CMD ["python", "-c", "import price; print(price.total([(10.0, 2)]))"]
```

```console
$ docker buildx build --sbom=true --provenance=mode=max --output type=tar,dest=../out.tar .
$ tar -tf ../out.tar | grep -v /
provenance.json
sbom.spdx.json
```

Each component is described by a **purl** (package URL): `pkg:type/namespace/name@version`. By purl, vulnerability scanners match an SBOM against CVE databases.

## Provenance

Provenance is information about the build: who built it, from which sources and base images (with digests), with which parameters. Parsing both files:

```python
# inspect_att.py
"""Summarize the SBOM and provenance that BuildKit attached to a build."""
import collections
import json
import sys

sbom = json.load(open(sys.argv[1], encoding="utf-8"))
print("SBOM predicateType:", sbom["predicateType"])
spdx = sbom["predicate"]
print("SPDX version:", spdx["spdxVersion"], "| packages:", len(spdx["packages"]))
kinds = collections.Counter()
for pkg in spdx["packages"]:
    for ref in pkg.get("externalRefs", []):
        if ref["referenceType"] == "purl":
            kinds[ref["referenceLocator"].split("/")[0]] += 1
print("by purl type:", dict(kinds.most_common()))
for pkg in spdx["packages"]:
    if pkg["name"] in ("pip", "busybox", "openssl"):
        purl = next(r["referenceLocator"] for r in pkg.get("externalRefs", []) if r["referenceType"] == "purl")
        print("  ", purl)

prov = json.load(open(sys.argv[2], encoding="utf-8"))
print("provenance predicateType:", prov["predicateType"])
p = prov["predicate"]
bd = p.get("buildDefinition", {})
print("buildType:", bd.get("buildType", p.get("buildType")))
for dep in bd.get("resolvedDependencies", p.get("materials", []))[:3]:
    print("  material:", dep["uri"][:80], dep["digest"])
```

```console
$ python inspect_att.py att/sbom.spdx.json att/provenance.json
SBOM predicateType: https://spdx.dev/Document
SPDX version: SPDX-2.3 | packages: 47
by purl type: {'pkg:apk': 38, 'pkg:pypi': 1, 'pkg:generic': 1}
   pkg:apk/alpine/busybox@1.37.0-r31?arch=x86_64&distro=alpine-3.24.4
   pkg:pypi/pip@25.0.1
provenance predicateType: https://slsa.dev/provenance/v1
buildType: https://github.com/moby/buildkit/blob/master/docs/attestations/slsa-definitions.md
  material: pkg:docker/docker/buildkit-syft-scanner@stable-1 {'sha256': 'a190379321cf51fba8c284a1834555b55e7bf58d577d574db23370461defc430'}
  material: pkg:docker/python@3.12-alpine?platform=linux%2Famd64 {'sha256': 'c5ba3deef00c7758561a0f03c26f44f10589263d40e732b8748e0d1f38f6dd89'}
```

- The SBOM has 47 packages: 38 Alpine packages (`pkg:apk`) and pip from the base image. Our `price.py` is not a package, so it is not in the SBOM.
- The provenance follows the SLSA v1 schema; the materials include the base image `python:3.12-alpine` with an exact digest and the scanner that created the SBOM.

## SLSA

SLSA (Supply-chain Levels for Software Artifacts) is a specification of levels. The Build track (defined in SLSA 1.0; the current specification version is 1.2):

| Level | Requirement |
|---|---|
| Build L0 | nothing |
| Build L1 | the package has provenance showing how it was built |
| Build L2 | a build on a hosted platform that generates and signs the provenance itself |
| Build L3 | a hardened platform with strong protection against tampering with the build |

GitHub-hosted runners with `actions/attest` give provenance signed by the platform; L3 additionally needs isolating the build from user steps, for example with a reusable workflow that builds and signs.

## Common mistakes

- Checksums as a "signature".
- An SBOM is created, but nobody looks at it when a new vulnerability appears.
- Signing a tag rather than a digest.
- Attestations exist, but there is no verification at deployment.
- Secrets in build-args with `provenance: mode=max`.

## An analogy: a food supply chain

An egg passes a farm, a warehouse and a shop. A stamp on the egg (a checksum) shows that it was not swapped on the way but does not say who supplied it — if the stamp was forged together with the egg the deception is not visible. A signed certificate of the farm (provenance) links the egg to the producer. A list of ingredients on the package (an SBOM) allows checking instantly whether the product contains what was recalled.

```mermaid
flowchart LR
  S[source commit] --> B[build on runner]
  B --> A[artifact]
  B --> P[signed provenance: sha256 + commit + builder]
  A --> V{verify}
  P --> V
  V -->|hash and signature and commit match| OK[trust]
```

## A scenario: a checksum, a signature and an SBOM

First `verify_checksum` checks a file by `SHA256SUMS`: a swap of the file is detected but if both the file and the sum are swapped the check passes. Then `attest` creates a provenance record (the hash of the artifact, the commit, the builder) and signs it with the builder's key and `verify_attestation` checks the signature, the hash and the expected commit. The signature is modeled via `hmac` from the standard library — this is a simplification: real systems (Sigstore, cosign) use asymmetric keys. Finally an SBOM is a list of components in which a vulnerable one is looked up. The script `chain.py` uses only the standard library (Python 3.13); the vulnerability is fictitious:

```python
import hashlib
import hmac
import json

def sha256(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()

artifact = b"wheel contents v1.5.0"
published = {"learn_calc-1.5.0.whl": artifact, "SHA256SUMS": sha256(artifact).encode()}

def verify_checksum(files):
    return sha256(files["learn_calc-1.5.0.whl"]) == files["SHA256SUMS"].decode()

print("untouched:", verify_checksum(published))
tampered = dict(published, **{"learn_calc-1.5.0.whl": artifact + b"x"})
print("file changed:", verify_checksum(tampered))
evil = b"malicious wheel"
both = dict(published, **{"learn_calc-1.5.0.whl": evil, "SHA256SUMS": sha256(evil).encode()})
print("file AND checksum replaced:", verify_checksum(both), "<- a checksum alone proves nothing about who made it")

# Provenance signed with a key only the builder holds.
# HMAC stands in for a signature here: real systems use asymmetric keys (for example Sigstore).
BUILDER_KEY = b"builder-secret"
def attest(artifact_bytes, source_commit):
    body = json.dumps({"sha256": sha256(artifact_bytes), "commit": source_commit, "builder": "ci"}, sort_keys=True)
    return body, hmac.new(BUILDER_KEY, body.encode(), "sha256").hexdigest()
def verify_attestation(artifact_bytes, body, signature, expected_commit):
    good_sig = hmac.compare_digest(signature, hmac.new(BUILDER_KEY, body.encode(), "sha256").hexdigest())
    data = json.loads(body)
    return good_sig and data["sha256"] == sha256(artifact_bytes) and data["commit"] == expected_commit

body, sig = attest(artifact, "3f2a9c1")
print("genuine:", verify_attestation(artifact, body, sig, "3f2a9c1"))
forged = json.dumps({"sha256": sha256(evil), "commit": "3f2a9c1", "builder": "ci"}, sort_keys=True)
print("forged provenance for evil file:", verify_attestation(evil, forged, sig, "3f2a9c1"))
print("built from an unexpected commit:", verify_attestation(artifact, body, sig, "deadbee"))

# SBOM: a list of components makes "are we affected?" a lookup.
sbom = [("requests", "2.31.0"), ("urllib3", "1.26.5"), ("pytest", "8.3.0")]
advisories = {("urllib3", "1.26.5"): "CVE-XXXX-0001 (fictional)"}
print("affected:", [(n, v, advisories[(n, v)]) for n, v in sbom if (n, v) in advisories])
```

```text
untouched: True
file changed: False
file AND checksum replaced: True <- a checksum alone proves nothing about who made it
genuine: True
forged provenance for evil file: False
built from an unexpected commit: False
affected: [('urllib3', '1.26.5', 'CVE-XXXX-0001 (fictional)')]
```

### Walkthrough

- The checksum: a change of the file is detected (`file changed: False`) but when an intruder replaced both the file and `SHA256SUMS` the check returned `True`. A sum answers the question "is this the same file" and not "who created it".
- Provenance: a genuine record passes; a forged record for a malicious file does not pass because the signature belongs to another record and a new one cannot be created without the builder key (`forged provenance…: False`). The check of the expected commit also catches a build from another source state (`unexpected commit: False`).
- SBOM: instead of searching all repositories it is enough to look through lists of components. A declared vulnerability in `urllib3 1.26.5` immediately finds the affected project. A list is useful only while it is current so it is created in every build.

## When to use what

| Measure | Suits | Does not suit, better |
|---|---|---|
| a checksum | protection from accidental corruption, checking a download | protection from an intruder who can replace the sum too |
| a signature and provenance | published libraries and images | internal temporary builds |
| an SBOM | reaction to new vulnerabilities | the only protection measure: scanners are needed |
| pinned versions and hashes (a lock file) | reproducible builds | quick prototyping |

Comparison: SLSA is a maturity scale of build protection (levels of requirements for provenance and build isolation); Sigstore/cosign sign without managing long-lived keys; SBOM formats are SPDX and CycloneDX. More on limiting rights and pinning is in [pipeline security](../14-pipeline-security/basics.en.md).

## Try it yourself

1. Replace the artifact hash in `body` with another one keeping the old signature. Will the check pass?
2. Add one more component with a vulnerable version to `sbom`. What will the search return?
3. Why must the builder key not be stored in the repository?

<details>
<summary>Answers</summary>

1. No: the signature was computed for the original record and after replacing the body the signature check will not match.
2. A list of two records: the search returns all matches with known vulnerabilities.
3. Whoever gets the key can sign any provenance and the check loses meaning. That is why keys are stored in a protected store and better still short-lived signatures without a permanent key are used.

</details>

## Summary

- A supply chain consists of links: dependencies, images, a build, a registry; swapping any breaks trust.
- A checksum catches corruption but not a swap together with the sum.
- A signed provenance links an artifact, a commit and a builder.
- An SBOM turns the question "are we affected" into a search in a list.

**Next:** security also requires build infrastructure: where to run jobs if cloud runners are not enough is in the module [Self-hosted runners](../16-self-hosted-runners/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md): attestations, cosign, verification
- [Docker: multi-platform and supply chain](../../../docker/modules/15-multi-platform-and-supply-chain/advanced.en.md) — SBOM and provenance in buildx
- [09 · Quality gates](../09-quality-gates/advanced.en.md) — dependency checks

## Sources

- [SLSA: Security levels (v1.0)](https://slsa.dev/spec/v1.0/levels)
- [Docker Docs: Provenance attestations](https://docs.docker.com/build/metadata/attestations/slsa-provenance/)
- [Docker Docs: SBOM attestations](https://docs.docker.com/build/metadata/attestations/sbom/)
- [SPDX](https://spdx.dev/)
- [CycloneDX specification](https://cyclonedx.org/specification/overview/)
