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
updated: 2026-12-04
---

# Supply chain: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [10 · Releases and versioning](../10-releases-and-versioning/basics.en.md) and [14 · Pipeline security](../14-pipeline-security/basics.en.md). The checksums were computed on the wheel of the `learn-calc` package from module 10; BuildKit 0.31 (Docker 29.6) created the SBOM and provenance, a Python script parses them.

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
