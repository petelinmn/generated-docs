---
title: "HTTPS: advanced theory"
lang: en
track: kubernetes
kind: recipe
doc: advanced
slug: tls-with-cert-manager
part: 2
tags: [tls,cert-manager,https,ingress,secret,certificates]
versions: "Kubernetes 1.37, cert-manager (docs)"
status: draft
updated: 2026-12-07
---

# HTTPS: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

> ⚠️ Check: cert-manager was not installed in this session. Everything about `Issuer`, `Certificate`, ACME and annotations comes from the official documentation and was not run.

## What cert-manager automates

Instead of the OpenSSL steps and `create secret tls` you describe the desired result:

```yaml
apiVersion: cert-manager.io/v1
kind: Issuer
metadata:
  name: selfsigned
  namespace: learn-rtls
spec:
  selfSigned: {}
---
apiVersion: cert-manager.io/v1
kind: Certificate
metadata:
  name: web
  namespace: learn-rtls
spec:
  secretName: web-tls          # cert-manager writes tls.crt and tls.key here
  dnsNames:
    - web.learn.test
  duration: 2160h              # 90 days
  renewBefore: 360h            # 15 days
  privateKey:
    rotationPolicy: Always
  issuerRef:
    name: selfsigned
    kind: Issuer
```

The controller creates the Secret `web-tls` and issues a new one `renewBefore` ahead of expiry. Checking the state:

```bash
kubectl -n learn-rtls get certificate
kubectl -n learn-rtls describe certificate web
```

## ACME and Let's Encrypt

```yaml
apiVersion: cert-manager.io/v1
kind: ClusterIssuer
metadata:
  name: letsencrypt-staging
spec:
  acme:
    # staging: generous limits, untrusted certificates
    server: https://acme-staging-v02.api.letsencrypt.org/directory
    email: admin@example.com
    privateKeySecretRef:
      name: letsencrypt-staging-account
    solvers:
      - http01:
          ingress:
            ingressClassName: nginx
```

For HTTP-01 the name must be reachable from the internet; wildcard certificates need a DNS-01 challenge.

## Ingress

```yaml
apiVersion: networking.k8s.io/v1
kind: Ingress
metadata:
  name: web
  annotations:
    cert-manager.io/cluster-issuer: letsencrypt-staging
spec:
  ingressClassName: nginx
  tls:
    - hosts: [web.example.com]
      secretName: web-tls       # cert-manager creates a Certificate for it
  rules:
    - host: web.example.com
      http:
        paths:
          - path: /
            pathType: Prefix
            backend:
              service: {name: web, port: {number: 80}}
```

## Debugging issuance

The chain of resources: `Certificate` → `CertificateRequest` → (ACME) `Order` → `Challenge`. Look at `describe` in order and at the controller logs.

## A broken Secret

`kubectl` checks that the pair really is a certificate and a key:

```console
$ printf 'not a certificate' > bad.crt; kubectl -n learn-rtls create secret tls broken --cert=bad.crt --key=tls.key
error: tls: failed to find any PEM data in certificate input
```

## Common mistakes

- **No SAN:** modern clients ignore the CN.
- **The name does not match** the one used to connect.
- **A `ClusterIssuer` in the `cert-manager.io/issuer` annotation** (or the reverse): the resource is not found.
- **Production Let's Encrypt for experiments:** you hit the limits.
- **The application does not reread files:** the new certificate appears in the Secret while the server keeps serving the old one until its configuration is reloaded.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [09 · Ingress and Gateway API](../../modules/09-ingress-and-gateway-api/overview.en.md)

## Sources

- [cert-manager: Certificate resources](https://cert-manager.io/docs/usage/certificate/)
- [cert-manager: SelfSigned](https://cert-manager.io/docs/configuration/selfsigned/)
- [cert-manager: ACME](https://cert-manager.io/docs/configuration/acme/)
- [cert-manager: Securing Ingress resources](https://cert-manager.io/docs/usage/ingress/)
