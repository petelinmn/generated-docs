---
title: "Supply chain"
lang: en
track: cicd
kind: module
doc: overview
slug: 15-supply-chain
part: 3
levels: [1, 2, 3, 4]
tags: [ci,supply-chain,slsa,sbom,provenance,attestation,sigstore,cosign]
versions: "GitHub Actions, actions/attest@v4, cosign 3.1, Syft (anchore/sbom-action@v0), Docker BuildKit 0.31, SLSA 1.x"
status: draft
updated: 2026-12-28
---

# Supply chain

🌐 [Русский](overview.ru.md) · **English**

> How to prove that an artifact was built from your code by your pipeline and not swapped on the way: checksums, SBOM, provenance, signatures and SLSA levels.

## In short

The **software supply chain** is everything code passes through on its way to the user: dependencies, base images, actions, the runner, the registry. Protection is built from three kinds of metadata: an **SBOM** (what the artifact consists of), **provenance** (how and where it was built) and **signatures** (who asserts it). **SLSA** defines build maturity levels. In GitHub Actions this is `actions/attest`, `gh attestation verify` and keyless cosign.

## Key ideas

- A checksum catches corruption, but not a swap together with the checksum file.
- An SBOM answers "does the vulnerability in library X affect us".
- Provenance links an artifact to a repository, a commit and a workflow.
- Keyless signing: the workflow's OIDC identity + a short-lived certificate + a public log.
- You must verify before use — at deployment — not only create.
- Signing and verification are by digest, not by tag.

## Minimal example

```yaml
- uses: actions/attest@v4
  with:
    subject-path: dist/*.whl
```

With `id-token: write` and `attestations: write` permissions this creates signed provenance for the package. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| You publish packages or images for others | attestations + SBOM + verification by consumers |
| A regulated industry, SBOM requirements | an SBOM for every release |
| An internal service deployed from your own CI | at least — images by digest and BuildKit provenance |
| A learning project | checksums are enough |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | what a supply chain is, checksums, SBOM, provenance, SLSA levels |
| [2. Advanced theory](advanced.en.md) | GitHub artifact attestations, keyless cosign signing, SBOM in CI, verification before deployment |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd 15-supply-chain level 5` |
| 6. Tests | not created yet — `/learn cicd 15-supply-chain level 6` |

## Related materials

- Images: [Docker: multi-platform and supply chain](../../../docker/modules/15-multi-platform-and-supply-chain/overview.en.md)
- Before: [14 · Pipeline security](../14-pipeline-security/overview.en.md), [10 · Releases and versioning](../10-releases-and-versioning/overview.en.md)
- Next: [16 · Self-hosted runners](../16-self-hosted-runners/overview.en.md)
- [pre-commit](../../tools/pre-commit/overview.en.md)
- [Docker image to GHCR](../../recipes/docker-image-to-ghcr/overview.en.md)
- Application security: [Dependencies and supply chain](../../../application-security/modules/10-supply-chain/overview.en.md)
