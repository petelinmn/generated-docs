---
title: "HTTPS with cert-manager"
lang: en
track: kubernetes
kind: recipe
doc: overview
slug: tls-with-cert-manager
part: 2
levels: [1, 2, 3, 4]
tags: [tls,cert-manager,https,ingress,secret,certificates]
versions: "Kubernetes 1.37, cert-manager (docs)"
status: draft
updated: 2027-01-02
---

# HTTPS with cert-manager

🌐 [Русский](overview.ru.md) · **English**

> Recipe: HTTPS for a service in Kubernetes — first by hand (a CA, a certificate, a `kubernetes.io/tls` Secret), then automating issue and renewal with cert-manager.

## In short

TLS in Kubernetes comes down to a Secret with the keys `tls.crt` and `tls.key`: the server (nginx in a pod or an Ingress controller) reads it. Doing it by hand once is easy and maintaining it is hard: certificates expire. **cert-manager** is a controller that, from a `Certificate` resource, obtains a certificate from an `Issuer` (your own CA, self-signed, ACME/Let's Encrypt), puts it into that Secret and renews it in advance. The manual part is verified in kind, Kubernetes 1.37.0.

> ⚠️ Check: cert-manager was not installed in this session. Everything about `Issuer`, `Certificate`, ACME and annotations comes from the official documentation and was not run.

## Key ideas

- A Secret of type `kubernetes.io/tls` with `tls.crt` and `tls.key`.
- The name in the certificate (SAN) must match the name the client uses.
- A client trusts a certificate only if it trusts the issuing CA.
- An `Issuer` is namespaced, a `ClusterIssuer` is cluster-wide.
- A `Certificate` describes the desired certificate; cert-manager keeps the Secret current.
- Test Let's Encrypt against staging: the production server has strict limits.

## Minimal example

```console
$ openssl req -x509 -newkey rsa:2048 -nodes -keyout ca.key -out ca.crt -days 365 -subj '/CN=Learn CA' 2>/dev/null && echo 'CA created'
CA created
$ openssl req -newkey rsa:2048 -nodes -keyout tls.key -out tls.csr -subj '/CN=web.learn.test' 2>/dev/null && echo 'CSR created'
CSR created
$ printf 'subjectAltName=DNS:web.learn.test\n' > san.ext
$ openssl x509 -req -in tls.csr -CA ca.crt -CAkey ca.key -CAcreateserial -out tls.crt -days 90 -extfile san.ext 2>/dev/null && echo 'certificate signed'
certificate signed
$ openssl x509 -in tls.crt -noout -subject -issuer -ext subjectAltName
subject=CN=web.learn.test
issuer=CN=Learn CA
X509v3 Subject Alternative Name: 
    DNS:web.learn.test
```

```console
$ kubectl -n learn-rtls create secret tls web-tls --cert=tls.crt --key=tls.key
secret/web-tls created
$ kubectl -n learn-rtls create configmap nginx-conf --from-file=default.conf=nginx.conf
configmap/nginx-conf created
$ kubectl -n learn-rtls apply -f web.yaml
pod/web created
service/web created
pod/client created
$ kubectl -n learn-rtls wait --for=condition=ready pod/web pod/client --timeout=180s
pod/web condition met
pod/client condition met
```

```console
$ kubectl -n learn-rtls cp client.py client:/tmp/client.py && kubectl -n learn-rtls cp ca.crt client:/tmp/ca.crt
$ kubectl -n learn-rtls exec client -- python /tmp/client.py web.learn.test
verification failed: unable to get local issuer certificate
$ kubectl -n learn-rtls exec client -- python /tmp/client.py web.learn.test /tmp/ca.crt
hello over TLS
$ kubectl -n learn-rtls exec client -- python /tmp/client.py other.learn.test /tmp/ca.crt
verification failed: Hostname mismatch, certificate is not valid for 'other.learn.test'.
```

## When to use and when not

| Situation | Approach |
|---|---|
| A one-off test | a certificate by hand |
| A public domain | cert-manager with ACME |
| Internal services | cert-manager with a `CA` issuer |
| A cloud load balancer terminates TLS | the provider's certificates |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a TLS secret and HTTPS by hand, what cert-manager automates |
| [2. Advanced theory](advanced.en.md) | Issuer and Certificate, Ingress annotations, renewal, debugging |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes recipes/tls-with-cert-manager level 5` |
| 6. Tests | not created yet — `/learn kubernetes recipes/tls-with-cert-manager level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [09 · Ingress and Gateway API](../../modules/09-ingress-and-gateway-api/overview.en.md)
- [07 · Configuration and secrets](../../modules/07-config-and-secrets/overview.en.md)
- [cert-manager](../../tools/cert-manager/overview.en.md)
