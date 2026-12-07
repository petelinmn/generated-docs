---
title: "HTTPS: expert theory"
lang: en
track: kubernetes
kind: recipe
doc: expert
slug: tls-with-cert-manager
part: 2
tags: [tls,cert-manager,https,ingress,secret,certificates]
versions: "Kubernetes 1.37, cert-manager (docs)"
status: draft
updated: 2026-12-07
---

# HTTPS: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

> ⚠️ Check: cert-manager was not installed in this session. Everything about `Issuer`, `Certificate`, ACME and annotations comes from the official documentation and was not run.

## cert-manager reference

| Element | Purpose | Default |
|---|---|---|
| `Issuer` / `ClusterIssuer` | the source of certificates | — |
| issuer types | `selfSigned`, `ca`, `acme`, `vault`, `venafi`, external | — |
| `spec.secretName` | where to write the key and certificate | required |
| `spec.dnsNames`, `ipAddresses` | SANs | — |
| `spec.duration` | validity | 90 days |
| `spec.renewBefore` / `renewBeforePercentage` | when to renew | at 2/3 of the lifetime |
| `spec.usages` | key usages | digital signature, key encipherment, server auth |
| `spec.privateKey.rotationPolicy` | a new key on issue | changed in v1.18 |
| `spec.isCA` | a CA certificate | `false` |

The minimum `duration` is 1 hour, the minimum `renewBefore` 5 minutes, and `duration` must exceed `renewBefore`.

## Internals

cert-manager is a set of controllers and a webhook. The `Certificate` controller compares the desired description with the content of the Secret; on a mismatch or approaching expiry it creates a `CertificateRequest` handled by the controller of the corresponding issuer. For ACME `Order` and `Challenge` resources are created in addition. The finished certificate is written into the Secret, and `status.renewalTime` shows the next renewal.

## Gotchas

- **Deleting a `Certificate` does not delete the Secret** by default.
- **A `renewBefore` close to `duration`** causes a renewal loop.
- **Self-signed gives no trust:** clients need the root certificate distributed to them.
- **The cert-manager webhook must be reachable by the API server** — otherwise creating resources fails.
- **A mounted Secret updates with a delay,** and a `subPath` mount does not update at all.

## Trade-offs and alternatives

- **A cloud provider's certificates:** nothing to manage in the cluster, but cloud lock-in.
- **A service mesh:** automatic mTLS between services.
- **Manual management:** transparent, but easy to miss an expiry.

## Interview questions

<details><summary>1. What does a server in Kubernetes need for TLS?</summary>

A `kubernetes.io/tls` Secret with `tls.crt` and `tls.key`.

→ [basics](basics.en.md#the-secret)

</details>

<details><summary>2. Why does a client reject your certificate?</summary>

It does not trust the issuing CA or the name does not match the SAN.

→ [basics](basics.en.md#checking-as-a-client)

</details>

<details><summary>3. What does cert-manager do?</summary>

It issues and renews certificates from `Certificate` resources and writes them into Secrets.

→ [advanced](advanced.en.md#what-cert-manager-automates)

</details>

<details><summary>4. How does an `Issuer` differ from a `ClusterIssuer`?</summary>

In scope: a namespace or the whole cluster.

→ [expert](expert.en.md#cert-manager-reference)

</details>

<details><summary>5. How is domain ownership proved in ACME?</summary>

Through HTTP-01 or DNS-01; wildcards need DNS-01.

→ [advanced](advanced.en.md#acme-and-lets-encrypt)

</details>

<details><summary>6. Why use Let's Encrypt staging?</summary>

Not to hit the limits of the production server.

→ [advanced](advanced.en.md#common-mistakes)

</details>

<details><summary>7. Where to look if a certificate was not issued?</summary>

`Certificate`, then `CertificateRequest`, `Order`, `Challenge` and the logs.

→ [advanced](advanced.en.md#debugging-issuance)

</details>

<details><summary>8. The certificate was renewed but clients see the old one — why?</summary>

The server did not reread the files.

→ [advanced](advanced.en.md#common-mistakes)

</details>

<details><summary>9. What happens to the Secret when a `Certificate` is deleted?</summary>

By default it stays.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. When is a certificate renewed by default?</summary>

After 2/3 of its lifetime.

→ [expert](expert.en.md#cert-manager-reference)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [19 · CRDs and operators](../../modules/19-crd-and-operators/overview.en.md)
- [17 · Security](../../modules/17-security/overview.en.md)

## Sources

- [cert-manager: Certificate resources](https://cert-manager.io/docs/usage/certificate/)
- [Kubernetes: TLS Secrets](https://kubernetes.io/docs/concepts/configuration/secret/#tls-secrets)
