---
title: "cert-manager: advanced theory"
lang: en
track: kubernetes
kind: library
doc: advanced
slug: cert-manager
part: 2
tags: [cert-manager,tls,certificates,acme,crd]
versions: "cert-manager (documentation)"
status: draft
updated: 2026-12-07
---

# cert-manager: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

> ⚠️ Check: cert-manager was not installed in this session. The manifests and commands come from the official documentation and were not run; no output is shown.

## Where the CA keys live

For an `Issuer` the Secret with the CA key must be in the same namespace; for a `ClusterIssuer` in the cluster resource namespace (`cert-manager` by default).

## ACME

The ACME server checks that you control the domain:

| Challenge | How | When |
|---|---|---|
| HTTP-01 | a response at `http://<domain>/.well-known/acme-challenge/…` | a public Ingress |
| DNS-01 | a TXT record in DNS via the provider's API | wildcards, private clusters |

## Ingress and Gateway

The `cert-manager.io/cluster-issuer` annotation on an Ingress with a `tls` section creates a `Certificate` automatically. A similar integration exists for the Gateway API.

## Renewal

`spec.duration` is 90 days by default; without `renewBefore` renewal happens after 2/3 of the lifetime. `renewBeforePercentage` is recommended to avoid a loop if the issued lifetime is shorter than expected. A manual out-of-turn issue is `cmctl renew <name>`.

## Debugging

```bash
kubectl get certificate,certificaterequest,order,challenge -A
kubectl -n cert-manager logs deploy/cert-manager
```

## Common mistakes

- **The webhook is not ready right after installation:** creating resources temporarily fails.
- **Updating CRDs on a Helm release upgrade** must be checked against the release notes.
- **The wrong namespace for the CA Secret.**
- **Deleting CRDs deletes all `Certificate`s.**
- **Backups:** the key of your own CA must be kept.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [HTTPS with cert-manager](../../recipes/tls-with-cert-manager/overview.en.md)

## Sources

- [cert-manager: ACME](https://cert-manager.io/docs/configuration/acme/)
- [cert-manager: Securing Ingress resources](https://cert-manager.io/docs/usage/ingress/)
- [cert-manager: Certificate resources](https://cert-manager.io/docs/usage/certificate/)
- [cert-manager: Troubleshooting](https://cert-manager.io/docs/troubleshooting/)
