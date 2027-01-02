---
title: "cert-manager: certificates in the cluster"
lang: en
track: kubernetes
kind: library
doc: overview
slug: cert-manager
part: 2
levels: [1, 2, 3, 4]
tags: [cert-manager,tls,certificates,acme,crd]
versions: "cert-manager (documentation)"
status: draft
updated: 2027-01-02
---

# cert-manager: certificates in the cluster

🌐 [Русский](overview.ru.md) · **English**

> Tool: `cert-manager` — a Kubernetes controller that issues and renews TLS certificates.

> ⚠️ Check: cert-manager was not installed in this session. The manifests and commands come from the official documentation and were not run; no output is shown.

## In short

cert-manager adds the resources `Issuer`, `ClusterIssuer` and `Certificate` to the cluster. You describe which certificate is needed and who issues it, and the controller creates a Secret of type `kubernetes.io/tls` and renews it in advance. The source can be self-signed, your own CA, ACME (Let's Encrypt), HashiCorp Vault and others. A step-by-step use for a service is in the recipe [HTTPS with cert-manager](../../recipes/tls-with-cert-manager/overview.en.md).

## Key ideas

- Declarative: a `Certificate` is the desired state, the Secret is the result.
- An `Issuer` is namespaced, a `ClusterIssuer` is cluster-wide.
- Renewal is automatic (by default after 2/3 of the lifetime).
- Public certificates use ACME with an HTTP-01 or DNS-01 challenge.
- Annotations on an Ingress spare you writing a `Certificate` by hand.
- Debugging follows the chain of resources and their conditions.

## Minimal example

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

## When to use and when not

| Situation | Solution |
|---|---|
| Many services with TLS, auto-renewed issuance needed | cert-manager |
| TLS terminates at a cloud load balancer | the provider's certificates |
| mTLS between all services | a service mesh |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | installation, Issuer and Certificate, checking status |
| [2. Advanced theory](advanced.en.md) | your own CA, ACME, Ingress, renewal and debugging |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes tools/cert-manager level 5` |
| 6. Tests | not created yet — `/learn kubernetes tools/cert-manager level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [HTTPS with cert-manager](../../recipes/tls-with-cert-manager/overview.en.md)
- [19 · CRDs and operators](../../modules/19-crd-and-operators/overview.en.md)
- [09 · Ingress and Gateway API](../../modules/09-ingress-and-gateway-api/overview.en.md)
- [kubeconform](../kubeconform/overview.en.md)
- [10 · Webhooks and API versions (Kubernetes operators)](../../../kubernetes-operators/modules/10-webhooks/overview.en.md)
