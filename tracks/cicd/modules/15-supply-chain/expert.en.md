---
title: "Supply chain: expert"
lang: en
track: cicd
kind: module
doc: expert
slug: 15-supply-chain
part: 3
tags: [ci,supply-chain,slsa,sbom,provenance,attestation,sigstore,cosign]
versions: "GitHub Actions, actions/attest@v4, cosign 3.1, Syft (anchore/sbom-action@v0), Docker BuildKit 0.31, SLSA 1.x"
status: draft
updated: 2026-12-04
---

# Supply chain: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md).

## Reference

| Tool | Version | Purpose |
|---|---|---|
| `actions/attest` | v4 | provenance, SBOM and custom attestations; inputs `subject-path`, `subject-name`, `subject-digest`, `subject-checksums`, `sbom-path`, `predicate-type`, `predicate`/`predicate-path`, `push-to-registry` |
| `actions/attest-build-provenance` | v4 | a wrapper over `actions/attest` |
| `gh attestation verify` | GitHub CLI | verifying a file or an `oci://` image; `-R owner/repo`, `--predicate-type` |
| cosign | v3.1 | signing and verifying images and blobs; keyless via Fulcio and Rekor |
| `sigstore/cosign-installer` | v4 | installing cosign in a workflow |
| Syft / `anchore/sbom-action` | Syft 1.57, action v0 | SBOM; formats `spdx`, `spdx-json`, `cyclonedx`, `cyclonedx-json` |
| BuildKit attestations | `--sbom`, `--provenance=mode=min\|max` | SBOM (the `docker/buildkit-syft-scanner` generator) and SLSA provenance (schema v1 by default) |

GitHub attestation availability: public repositories — all plans; private and internal — GitHub Enterprise Cloud; GitHub Enterprise Server — not supported.

Workflow permissions: `id-token: write`, `attestations: write`, `contents: read`; for images — `packages: write`.

## Internals

- **An attestation** is an in-toto envelope: `subject` (the artifact name and digest), `predicateType` (for example, `https://slsa.dev/provenance/v1` or `https://spdx.dev/Document`) and `predicate` (the contents). The envelope is signed.
- **GitHub's signature**: for public repositories — the public Sigstore instance (a Rekor entry), for private ones — GitHub's own instance.
- **Binding to the contents**: verification looks up the attestation by the file digest, so it does not matter where the file was downloaded from.
- **Keyless**: the Fulcio certificate contains the workflow identity (the workflow file path and ref) and the OIDC issuer; verification compares them with the expected values. The Rekor entry confirms the signing time, so an expired short-lived certificate does not break verification.

## Gotchas

### Signing a tag

`cosign sign ghcr.io/acme/shop:1.5.0` — the signature belongs to the image the tag pointed to at signing time; a consumer verifying by tag may get a different image. Sign and verify `@sha256:…`.

### Provenance mode=max and secrets

`mode=max` adds the build definition, the Dockerfile and source maps to the provenance — and build-arg values. `--build-arg TOKEN=…` ends up in the image metadata. Secrets go only through `--secret` and `RUN --mount=type=secret`.

### A checksum from the same source

`SHA256SUMS` next to the file in the same release protects against corruption during download, but not against a swapped release. A signature or an attestation binds the artifact to an identity.

### The SBOM does not see your code

An image SBOM contains package manager packages (apk, pip, npm), not your files: `price.py` is not in the SBOM. SBOM scanning looks for vulnerabilities in dependencies; your code is checked by SAST and review.

### A broad identity in verification

`--certificate-identity-regexp '.*'` or checking only the issuer admits a signature from **any** GitHub workflow. Verify a specific repository, workflow file and branch.

### An attestation without verification

Attestations are created automatically, but no deployment step verifies them — there is no protection. Verification must be mandatory: `gh attestation verify` in the deploy job or an admission policy in the cluster.

## Trade-offs and alternatives

- **GitHub attestations** — built in, no infrastructure of your own; private repositories need Enterprise Cloud.
- **cosign keyless** — an open standard, works in any CI with OIDC; signatures are public in Rekor (for private projects — your own Sigstore instance).
- **cosign with a key** (KMS) — no dependency on Fulcio; the cost is key management.
- **A SLSA generator / a build reusable workflow** — build isolation for Build L3.
- **Notary v2 (notation)** — an alternative signature for OCI artifacts.

## Interview questions

<details><summary>1. What is a supply chain attack?</summary>

Swapping not your code but what and with what it is built: a dependency, a base image, an action, a build machine or a finished artifact on its way to the user.

→ [basics](basics.en.md#what-a-supply-chain-is)

</details>

<details><summary>2. What does a checksum guarantee and what not?</summary>

That the file has not changed since it was computed. But not who built it: if an attacker swaps both the file and `SHA256SUMS`, the check passes. You need a signature or an attestation.

→ [basics](basics.en.md#checksums)

</details>

<details><summary>3. What is an SBOM and why is it needed?</summary>

A list of an artifact's components with versions and identifiers (purl). It lets you find whether a new vulnerability affects your images and check licenses.

→ [basics](basics.en.md#sbom)

</details>

<details><summary>4. How does provenance differ from an SBOM?</summary>

An SBOM says what the artifact consists of. Provenance says how and where it was built: the builder, the sources and their digests, the parameters, the base images.

→ [basics](basics.en.md#provenance)

</details>

<details><summary>5. What levels does the SLSA Build track have?</summary>

L0 — nothing; L1 — provenance exists; L2 — a build on a hosted platform that generates and signs provenance itself; L3 — a hardened platform with tamper protection.

→ [basics](basics.en.md#slsa)

</details>

<details><summary>6. How do you create an attestation for an artifact in GitHub Actions?</summary>

`actions/attest@v4` with `subject-path` (a file) or `subject-name` + `subject-digest` (an image); permissions `id-token: write`, `attestations: write`, `contents: read`, plus `packages: write` for an image.

→ [advanced](advanced.en.md#artifact-attestations)

</details>

<details><summary>7. How do you verify an attestation?</summary>

`gh attestation verify <file> -R owner/repo` or `oci://ghcr.io/…` for an image; it checks the signature and that the artifact was built in this repository.

→ [advanced](advanced.en.md#verification)

</details>

<details><summary>8. What is cosign keyless signing?</summary>

There is no key: Fulcio issues a short-lived certificate for the workflow's OIDC identity, the signature is recorded in the public Rekor log. You verify the identity (workflow and branch) and the issuer.

→ [advanced](advanced.en.md#cosign-signing)

</details>

<details><summary>9. Why sign by digest rather than by tag?</summary>

A tag is mutable: a signature under a tag could end up on another image. A digest is a hash of the contents.

→ [expert](expert.en.md#signing-a-tag)

</details>

<details><summary>10. How does `provenance: mode=max` differ from `min`?</summary>

`max` adds the LLB build definition, the Dockerfile and source maps; build-arg values end up in the provenance, so secrets go only through secret mounts.

→ [expert](expert.en.md#provenance-modemax-and-secrets)

</details>

<details><summary>11. What does an attestation give if the file was not downloaded from GitHub?</summary>

Verification is bound to the contents (the digest), not to where it was downloaded: a mirror or a cache does not matter, a swapped content is detected.

→ [expert](expert.en.md#internals)

</details>

<details><summary>12. Where are GitHub attestations available?</summary>

In public repositories — on all plans; in private and internal ones — with GitHub Enterprise Cloud; not supported in GHES.

→ [expert](expert.en.md#reference)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [Docker: multi-platform and supply chain](../../../docker/modules/15-multi-platform-and-supply-chain/expert.en.md)
- [14 · Pipeline security](../14-pipeline-security/expert.en.md)

## Sources

- [SLSA: Security levels (v1.0)](https://slsa.dev/spec/v1.0/levels)
- [GitHub Docs: Using artifact attestations](https://docs.github.com/en/actions/how-tos/secure-your-work/use-artifact-attestations/use-artifact-attestations)
- [actions/attest-build-provenance releases](https://github.com/actions/attest-build-provenance/releases)
- [Sigstore: Overview](https://docs.sigstore.dev/about/overview/)
- [Docker Docs: Provenance attestations](https://docs.docker.com/build/metadata/attestations/slsa-provenance/)
- [in-toto attestation framework](https://github.com/in-toto/attestation)
