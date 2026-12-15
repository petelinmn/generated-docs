---
title: "Exercises: supply chain and artifacts"
lang: en
track: infrastructure-security
kind: module
doc: exercises
slug: 09-supply-chain-and-artifacts
part: 2
tags: [supply-chain-security, sbom, cyclonedx, cosign, slsa, provenance, digest-pinning, dependency-confusion, artifact-signing, ed25519]
status: draft
updated: 2026-12-15
---

# Exercises: supply chain and artifacts

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Digest

Compute the digests of two artifact versions and confirm they differ.

<details><summary>Hint</summary>

`hashlib.sha256`.

</details>

<details><summary>Solution</summary>

`sha256(b'v1')` and `sha256(b'v1 ')` give different values.

</details>

## 2. Signature

Sign a digest and verify the signature with a foreign key.

<details><summary>Hint</summary>

`Ed25519PrivateKey`.

</details>

<details><summary>Solution</summary>

`InvalidSignature`.

</details>

## 3. Provenance

Add a condition to the check: the commit must be on a protected branch or tag.

<details><summary>Hint</summary>

The `source` field.

</details>

<details><summary>Solution</summary>

Check that `source` ends with `@refs/tags/…` or `@refs/heads/main`; otherwise `unprotected ref`.

</details>

## 4. Dependencies

Describe how to protect a build from dependency confusion in Python.

<details><summary>Hint</summary>

Registry and hashes.

</details>

<details><summary>Solution</summary>

One trusted index (proxy) for all packages, `--require-hashes` with a lock file, internal names reserved in the external registry.

</details>
