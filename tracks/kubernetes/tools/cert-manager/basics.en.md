---
title: "cert-manager: basic theory"
lang: en
track: kubernetes
kind: library
doc: basics
slug: cert-manager
part: 2
tags: [cert-manager,tls,certificates,acme,crd]
versions: "cert-manager (documentation)"
status: draft
updated: 2026-12-07
---

# cert-manager: basic theory

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

For a first acquaintance.

> ⚠️ Check: cert-manager was not installed in this session. The manifests and commands come from the official documentation and were not run; no output is shown.

## Installation

The simplest way is the static release manifest (take the version number from the releases page):

```bash
kubectl apply -f https://github.com/cert-manager/cert-manager/releases/download/<version>/cert-manager.yaml
kubectl -n cert-manager get pods
```

Helm is supported too. CRDs and the components controller, webhook and cainjector are installed.

## Issuing a certificate

First an issuer is needed. For a local check your own CA built from self-signed fits:

```yaml
apiVersion: cert-manager.io/v1
kind: ClusterIssuer
metadata: {name: selfsigned}
spec:
  selfSigned: {}
---
apiVersion: cert-manager.io/v1
kind: Certificate
metadata: {name: learn-ca, namespace: cert-manager}
spec:
  isCA: true
  commonName: learn-ca
  secretName: learn-ca-key
  privateKey: {algorithm: ECDSA, size: 256}
  issuerRef: {name: selfsigned, kind: ClusterIssuer}
---
apiVersion: cert-manager.io/v1
kind: ClusterIssuer
metadata: {name: learn-ca}
spec:
  ca:
    secretName: learn-ca-key    # for ClusterIssuer: a Secret in the cert-manager namespace
```

Then the certificate itself:

```yaml
apiVersion: cert-manager.io/v1
kind: Certificate
metadata: {name: web, namespace: default}
spec:
  secretName: web-tls
  dnsNames: [web.default.svc, web.learn.test]
  duration: 2160h
  renewBefore: 360h
  issuerRef: {name: learn-ca, kind: ClusterIssuer}
```

## Checking

```bash
kubectl get clusterissuers
kubectl get certificate web
kubectl describe certificate web
kubectl get secret web-tls
```

When the `Ready` condition of the `Certificate` is true, the Secret is filled.

## Related materials

- [Advanced theory](advanced.en.md)
- [19 · CRDs and operators](../../modules/19-crd-and-operators/overview.en.md)

## Sources

- [cert-manager: Installation](https://cert-manager.io/docs/installation/)
- [cert-manager: SelfSigned](https://cert-manager.io/docs/configuration/selfsigned/)
- [cert-manager: CA](https://cert-manager.io/docs/configuration/ca/)
