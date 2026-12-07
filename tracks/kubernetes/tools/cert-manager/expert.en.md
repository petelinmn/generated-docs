---
title: "cert-manager: expert theory"
lang: en
track: kubernetes
kind: library
doc: expert
slug: cert-manager
part: 2
tags: [cert-manager,tls,certificates,acme,crd]
versions: "cert-manager (documentation)"
status: draft
updated: 2026-12-07
---

# cert-manager: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

> ⚠️ Check: cert-manager was not installed in this session. The manifests and commands come from the official documentation and were not run; no output is shown.

## Resource reference

| Resource | Group | Purpose |
|---|---|---|
| `Issuer`, `ClusterIssuer` | `cert-manager.io/v1` | who issues |
| `Certificate` | `cert-manager.io/v1` | what to obtain |
| `CertificateRequest` | `cert-manager.io/v1` | a particular signing request |
| `Order`, `Challenge` | `acme.cert-manager.io/v1` | ACME steps |

| `Certificate` field | Purpose |
|---|---|
| `secretName` | the result Secret |
| `dnsNames`, `ipAddresses`, `uris`, `emailAddresses` | SANs |
| `commonName`, `subject` | subject fields |
| `duration`, `renewBefore`, `renewBeforePercentage` | lifetimes |
| `privateKey.algorithm`, `size`, `rotationPolicy` | the key |
| `usages`, `isCA` | purpose |
| `issuerRef` | a reference to the issuer |
| `secretTemplate` | labels and annotations of the Secret |

## Internals

Three components: the **controller** (all resource controllers), the **webhook** (validation and API version conversion) and the **cainjector** (injects the CA into webhook and CRD configurations). The `Certificate` controller generates a key and creates a `CertificateRequest`; the issuer controller signs it; the result is put into the Secret.

## Gotchas

- **Self-signed is not trust:** the root certificate must be distributed to clients.
- **Rotating the root** needs a period when clients trust both the old and the new one.
- **Deleting a `Certificate` leaves the Secret.**
- **The default `rotationPolicy` changed in v1.18** — check it when upgrading.
- **Let's Encrypt limits** apply per domain and account.

## Trade-offs and alternatives

- **Vault PKI:** more powerful, requires running Vault.
- **Cloud certificates:** simpler but not portable.
- **The built-in Kubernetes CSR API:** for the cluster's own certificates, without automatic renewal for applications.

## Interview questions

<details><summary>1. What is cert-manager?</summary>

A controller that issues and renews certificates from Kubernetes resources.

→ [basics](basics.en.md#issuing-a-certificate)

</details>

<details><summary>2. Which components make up cert-manager?</summary>

controller, webhook and cainjector.

→ [expert](expert.en.md#internals)

</details>

<details><summary>3. How to build an internal CA?</summary>

A self-signed issuer → a certificate with `isCA: true` → a `CA` issuer on its Secret.

→ [basics](basics.en.md#issuing-a-certificate)

</details>

<details><summary>4. Where must the CA key of a `ClusterIssuer` be?</summary>

In the cluster resource namespace, `cert-manager` by default.

→ [advanced](advanced.en.md#where-the-ca-keys-live)

</details>

<details><summary>5. When is DNS-01 needed?</summary>

For wildcards and when the cluster is not reachable from the internet.

→ [advanced](advanced.en.md#acme)

</details>

<details><summary>6. How to get a certificate for an Ingress automatically?</summary>

With the `cert-manager.io/cluster-issuer` annotation and a `tls` section.

→ [advanced](advanced.en.md#ingress-and-gateway)

</details>

<details><summary>7. When does renewal happen by default?</summary>

After 2/3 of the lifetime.

→ [advanced](advanced.en.md#renewal)

</details>

<details><summary>8. What happens when CRDs are deleted?</summary>

All resources of those types are deleted, including `Certificate`s.

→ [advanced](advanced.en.md#common-mistakes)

</details>

<details><summary>9. What remains after deleting a `Certificate`?</summary>

The Secret with the key and certificate.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. What is the role of a `CertificateRequest`?</summary>

A particular signing request processed by the issuer.

→ [expert](expert.en.md#internals)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [19 · CRDs and operators](../../modules/19-crd-and-operators/overview.en.md)
- [17 · Security](../../modules/17-security/overview.en.md)

## Sources

- [cert-manager: Concepts](https://cert-manager.io/docs/concepts/)
- [cert-manager: API reference](https://cert-manager.io/docs/reference/api-docs/)
