---
title: "Exercises: cert-manager"
lang: en
track: kubernetes
kind: library
doc: exercises
slug: cert-manager
part: 2
tags: [cert-manager,tls,certificates,acme,crd]
versions: "cert-manager (documentation)"
status: draft
updated: 2026-12-07
---

# Exercises: cert-manager

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were not run: cert-manager was not installed in this session.

## 1. 🟢 Describe a certificate

**Task:** write a `Certificate` for `api.learn.test` from the `ClusterIssuer` `learn-ca`.

**Expected result:** a manifest with `secretName`, `dnsNames`, `issuerRef`.

<details><summary>Hint</summary>

`kind: ClusterIssuer` in `issuerRef`.

</details>

<details><summary>Solution</summary>

```yaml
apiVersion: cert-manager.io/v1
kind: Certificate
metadata: {name: api}
spec:
  secretName: api-tls
  dnsNames: [api.learn.test]
  issuerRef: {name: learn-ca, kind: ClusterIssuer}
```

</details>

## 2. 🟡 Find the cause

**Task:** a `Certificate` is not ready. In which order do you inspect ACME resources?

**Expected result:** the list of resources in order.

<details><summary>Hint</summary>

the chain starts at the `Certificate`.

</details>

<details><summary>Solution</summary>

`Certificate` → `CertificateRequest` → `Order` → `Challenge`; then the logs of `deploy/cert-manager`.

</details>

## 3. 🔴 Renewal with a margin

**Task:** set renewal when a third of the lifetime remains, independent of the actual duration.

**Expected result:** a percentage field.

<details><summary>Hint</summary>

`renewBeforePercentage`.

</details>

<details><summary>Solution</summary>

```yaml
spec:
  renewBeforePercentage: 33
```

</details>
