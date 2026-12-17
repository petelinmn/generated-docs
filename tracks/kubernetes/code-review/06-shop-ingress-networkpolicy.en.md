---
title: "06 · Publishing the shop: an Ingress and a NetworkPolicy"
lang: en
track: kubernetes
kind: code-review
doc: task
slug: 06-shop-ingress-networkpolicy
part: 3
tags: [code-review]
versions: "Kubernetes 1.34 manifests (kubeconform, PyYAML); nothing is applied to a cluster"
status: draft
updated: 2026-12-16
---


# 06 · Publishing the shop: an Ingress and a NetworkPolicy 🔴

🌐 [Русский](06-shop-ingress-networkpolicy.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

Publishing the shop to the outside and restricting network access to the API. The Services `shop-web` (port `80`) and `shop-api` (port `8080`) are already in the manifest.

Requirements:

- `https://shop.example.com/` goes to `shop-web`, `https://shop.example.com/api` to `shop-api`. The certificate is in the Secret `shop-tls`, the controller is the `nginx` class.
- Incoming traffic to the `shop-api` pods is allowed **only** from the `shop-web` pods and only on port `8080`.
- Outgoing traffic of the `shop-api` pods goes only to the database (`app: postgres`, port `5432`) and to the cluster DNS.

## Code

`manifest.yaml`:

```yaml
apiVersion: v1
kind: Service
metadata:
  name: shop-web
spec:
  selector:
    app: shop-web
  ports:
    - name: http
      port: 80
      targetPort: 8080
---
apiVersion: v1
kind: Service
metadata:
  name: shop-api
spec:
  selector:
    app: shop-api
  ports:
    - name: http
      port: 8080
      targetPort: 8080
---
apiVersion: networking.k8s.io/v1
kind: Ingress
metadata:
  name: shop
spec:
  tls:
    - hosts: ["www.example.com"]
      secretName: shop-tls
  rules:
    - host: shop.example.com
      http:
        paths:
          - path: /api
            pathType: Prefix
            backend:
              service:
                name: shop-api
                port:
                  number: 8080
          - path: /
            pathType: Prefix
            backend:
              service:
                name: shop-web
                port:
                  number: 8080
---
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata:
  name: shop-api
spec:
  podSelector:
    matchLabels:
      app: shop-api
  policyTypes: ["Ingress", "Egress"]
  ingress:
    - from:
        - podSelector: {}
      ports:
        - protocol: TCP
          port: 8080
  egress:
    - to:
        - podSelector:
            matchLabels:
              app: postgres
      ports:
        - protocol: TCP
          port: 5432
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**5 problems:** 3 blockers and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 26 · important · no `ingressClassName`**

Without a class, the Ingress is handled by the controller marked as the default class, and if there is none, nobody handles it: the resource exists, has no address and nothing works. The requirement is the `nginx` class, set explicitly in `spec.ingressClassName` (the `kubernetes.io/ingress.class` annotation is deprecated).

**PR comment:** "Set `ingressClassName: nginx`"

</details>

<details><summary>Problem 2</summary>

**Line 31 · important · the certificate is for another host name**

`tls.hosts` lists `www.example.com` while the rule serves `shop.example.com`. The controller does not use the `shop-tls` certificate for requests to `shop.example.com` and serves its default certificate, so the browser shows a warning. The hosts in `tls` and in the rules must match (and the certificate must cover them).

**PR comment:** "Put the host `shop.example.com` into `tls.hosts`"

</details>

<details><summary>Problem 3</summary>

**Line 50 · blocker · the backend points to a port the Service does not have**

The `shop-web` Service listens on port `80` (and forwards to `8080` on the pod), but the Ingress calls `shop-web:8080`. The Service has no port `8080`, the controller finds no backend and the home page answers `503`. A backend takes the port of the **Service**, not of the container; to avoid mixing the numbers, name the Service ports and refer to `port.name`.

**PR comment:** "Blocker: the `shop-web` Service port is `80`"

</details>

<details><summary>Problem 4</summary>

**Line 63 · blocker · incoming traffic is allowed from any pod**

An empty `podSelector: {}` selects all pods of the namespace. So the API is reachable by any compromised pod nearby, which breaks the requirement to accept traffic only from `shop-web`. The source must be set by a label: `matchLabels: { app: shop-web }`.

**PR comment:** "Blocker: allow only the pods `app: shop-web`"

</details>

<details><summary>Problem 5</summary>

**Line 74 · blocker · outgoing traffic is closed for DNS**

The policy limits outgoing traffic (`Egress`) to the database alone. DNS queries to `kube-dns` are outgoing too and are now blocked: the application cannot turn the name `postgres` into an address and fails on every request, even though the policy formally allows port `5432`. It needs a rule for `kube-dns` in `kube-system` on port `53` over UDP and TCP.

**PR comment:** "Blocker: add egress to `kube-dns` on port 53"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 37.** `/api` comes before `/` in the list, but the order does not matter: with `pathType: Prefix` the longest matching path wins, so `/api/orders` goes to `shop-api`. Port `8080` for `shop-api` is also right: for this Service the Service port equals the container port.

</details>

<details><summary>Comments that do not count</summary>

A NetworkPolicy works only with a network plugin that supports it (Calico, Cilium and others); otherwise the object is created but restricts nothing. A namespace-wide `default-deny` policy would also be a good addition.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/shop-ingress-networkpolicy/manifest.yaml](code/fixed/shop-ingress-networkpolicy/manifest.yaml), [code/tests/shop-ingress-networkpolicy.bats](code/tests/shop-ingress-networkpolicy.bats).

```bash
cd tracks/kubernetes/code-review/code
bats tests/shop-ingress-networkpolicy.bats
```

</details>

<details><summary>Related materials</summary>

- [Ingress and Gateway API](../modules/09-ingress-and-gateway-api/overview.en.md)
- [Service and networking](../modules/06-services/overview.en.md)
- [Pod and network security](../modules/17-security/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Kubernetes: Ingress](https://kubernetes.io/docs/concepts/services-networking/ingress/)
- [Kubernetes: Network Policies](https://kubernetes.io/docs/concepts/services-networking/network-policies/)
- [Kubernetes: Ingress TLS](https://kubernetes.io/docs/concepts/services-networking/ingress/#tls)
- [Kubernetes: DNS for Services and Pods](https://kubernetes.io/docs/concepts/services-networking/dns-pod-service/)

</details>
