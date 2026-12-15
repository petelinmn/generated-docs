---
title: "Exercises: pKI operations"
lang: en
track: infrastructure-security
kind: module
doc: exercises
slug: 13-pki-operations
part: 3
tags: [pki, certificate-authority, mtls, certificate-rotation, openssl, cert-manager, san, certificate-expiry, x509]
status: draft
updated: 2026-12-15
---

# Exercises: pKI operations

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Verification

Issue a certificate with SAN `a.internal` and verify with `b.internal`.

<details><summary>Hint</summary>

`-verify_hostname`.

</details>

<details><summary>Solution</summary>

`hostname mismatch`.

</details>

## 2. Lifetime

Check whether the certificate is valid for 10 and 40 more days with `-checkend`.

<details><summary>Hint</summary>

Seconds.

</details>

<details><summary>Solution</summary>

`-checkend $((10*86400))` — 0 (valid), `-checkend $((40*86400))` — non-zero code.

</details>

## 3. mTLS

What changes if a client certificate is issued by another CA?

<details><summary>Hint</summary>

The server knows only its own `-CAfile`.

</details>

<details><summary>Solution</summary>

The server rejects the client: the chain does not lead to a trusted root.

</details>

## 4. Plan

Describe an action plan for a suspected leak of an intermediate CA key.

<details><summary>Hint</summary>

Revocation and replacement.

</details>

<details><summary>Solution</summary>

Revoke the intermediate; issue a new one; reissue affected leaves; update trust and monitoring; review.

</details>
