---
title: "Quiz: Supply chain"
lang: en
track: cicd
kind: module
doc: quiz
slug: 15-supply-chain
part: 3
tags: [ci,supply-chain,slsa,sbom,provenance,attestation,sigstore,cosign]
versions: "GitHub Actions, actions/attest@v4, cosign 3.1, Syft (anchore/sbom-action@v0), Docker BuildKit 0.31, SLSA 1.x"
status: draft
updated: 2026-12-04
---

# Quiz: Supply chain

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 An attacker swapped the release file and `SHA256SUMS`. What does `sha256sum -c` show?

- A) A signature warning
- B) `OK`: a checksum from the same source does not protect against a swap
- C) `FAILED`
- D) A format error

<details><summary>Answer</summary>

**B.** A signature or an attestation is needed.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How does an SBOM differ from provenance?

- A) SBOM is a signature, provenance is a package list
- B) Provenance is only for npm
- C) SBOM — what the artifact consists of; provenance — how and where it was built
- D) They are the same

<details><summary>Answer</summary>

**C.** Provenance has the base image with a digest and the builder.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is the purl `pkg:pypi/pip@25.0.1`?

- A) A download URL
- B) A package signature
- C) A path in the image
- D) An identifier of the pip package version 25.0.1 from PyPI

<details><summary>Answer</summary>

**D.** Scanners match an SBOM against vulnerability databases by purl.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which SLSA Build level requires only that provenance exists?

- A) L1
- B) L0
- C) L2
- D) L3

<details><summary>Answer</summary>

**A.** L2 — signed by the platform, L3 — a hardened platform.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Why is `price.py` not in the image SBOM?

- A) `mode=max` is needed
- B) An SBOM lists package manager packages, not individual files
- C) A scanner bug
- D) The file is too small

<details><summary>Answer</summary>

**B.** 47 packages: apk and pip.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 Which permissions does `actions/attest` need for a file?

- A) `packages: write`
- B) None
- C) `id-token: write`, `attestations: write`, `contents: read`
- D) `contents: write`

<details><summary>Answer</summary>

**C.** For an image also `packages: write`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does a keyless cosign signature keep instead of a key?

- A) A `COSIGN_KEY` secret
- B) Nothing
- C) The image hash in the tag
- D) A short-lived Fulcio certificate for the workflow identity and a Rekor entry

<details><summary>Answer</summary>

**D.** The key is one-time and thrown away.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How do you verify an image attestation in GHCR?

- A) `gh attestation verify oci://ghcr.io/acme/shop:1.5.0 -R acme/shop`
- B) `docker pull --verify`
- C) `sha256sum` of the image
- D) `gh release view`

<details><summary>Answer</summary>

**A.** The `oci://` prefix for images.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What is recommended instead of `actions/attest-build-provenance` in new workflows?

- A) Nothing: it has not changed
- B) `actions/attest`
- C) cosign
- D) `anchore/sbom-action`

<details><summary>Answer</summary>

**B.** Since v4 it is a wrapper over `actions/attest`.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 Where are attestations created for a private repository without Enterprise Cloud?

- A) In GHES
- B) In workflow artifacts
- C) Nowhere: the feature for private repositories needs Enterprise Cloud
- D) In the public Rekor

<details><summary>Answer</summary>

**C.** Public ones — on all plans.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why is an image signed by `@sha256:…` rather than by tag?

- A) cosign does not accept tags
- B) It is faster
- C) A tag is longer
- D) A tag can be moved to another image

<details><summary>Answer</summary>

**D.** A digest is a hash of the contents.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why is `--build-arg TOKEN=…` dangerous with `provenance: mode=max`?

- A) Build-arg values end up in the image provenance
- B) The build fails
- C) The token ends up in the SBOM
- D) It is not dangerous

<details><summary>Answer</summary>

**A.** Secrets go through secret mounts.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 `cosign verify --certificate-identity-regexp '.*' --certificate-oidc-issuer https://token.actions.githubusercontent.com`. What is the problem?

- A) A key is needed
- B) A signature from any GitHub workflow passes
- C) The issuer is wrong
- D) There is no problem

<details><summary>Answer</summary>

**B.** Verify a specific repository, workflow and branch.
→ [Expert theory](expert.en.md)

</details>
