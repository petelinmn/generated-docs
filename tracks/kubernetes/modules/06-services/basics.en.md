---
title: "Service and networking: basics"
lang: en
track: kubernetes
kind: module
doc: basics
slug: 06-services
part: 1
tags: [service, clusterip, dns, endpointslice, load-balancing, port-forward]
versions: "Kubernetes 1.37.0 (kind v0.34, CoreDNS, kube-proxy iptables), kubectl 1.36.1"
status: draft
updated: 2026-12-24
---

# Service and networking: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/) · [6. Tests](code/tests/)

**Prerequisites:** [05 · Deployment and ReplicaSet](../05-deployments/overview.en.md) · **Time:** ~2 h

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

All examples were run in kind (Kubernetes 1.37.0), namespace `learn-06`: `kubectl create namespace learn-06`.

## What this module is about

[Module 05](../05-deployments/basics.en.md) taught how to run several replicas of an application, but each has its own IP address, and it changes at every Pod replacement. Clients need a permanent address and traffic distribution between live replicas. A Service solves this task.

By the end of the module the reader can:

- describe a Service and link it to Pods through `selector` and `targetPort`;
- explain how the cluster finds a Service by its DNS name;
- read an EndpointSlice to understand who stands behind a Service;
- find the cause when a Service does not answer: a typo in the selector, a wrong port, unready Pods.

## Why it matters

A pod gets an IP when created and loses it when deleted. If application A calls application B by a pod IP, everything breaks at the first rollout. A Service solves this: it has a permanent address and name, and the current pods hide behind it.

## The application for experiments

**Code:** [`examples/01-app.yaml`](code/examples/01-app.yaml)

A Deployment of 3 replicas. Each pod replies with its own host name, so you can see which instance answered:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata: {name: web}
spec:
  replicas: 3
  selector: {matchLabels: {app: web}}
  template:
    metadata: {labels: {app: web}}
    spec:
      containers:
        - name: nginx
          image: nginx:1.29
          ports:
            - {name: http, containerPort: 80}
          command: ["sh", "-c", "echo \"hello from $(hostname)\" > /usr/share/nginx/html/index.html; exec nginx -g 'daemon off;'"]
---
apiVersion: v1
kind: Pod
metadata: {name: client}
spec:
  containers:
    - {name: c, image: alpine:3.22, command: ["sleep", "3600"]}
```

Here the container port is named `http`: a Service can refer to the name. The `client` pod is needed to reach the Service from inside the cluster.

## The Service manifest

**Code:** [`examples/02-service.yaml`](code/examples/02-service.yaml)

```yaml
apiVersion: v1
kind: Service
metadata:
  name: web
spec:
  selector:
    app: web
  ports:
    - name: http
      port: 80
      targetPort: http
```

- `selector` — the labels of pods that traffic goes to (they must match the pod template labels).
- `port` — the port of the Service itself.
- `targetPort` — the container port (a number or a port name).
- The default type is `ClusterIP`.

```text
$ kubectl -n learn-06 get svc web -o wide
NAME   TYPE        CLUSTER-IP     EXTERNAL-IP   PORT(S)   AGE   SELECTOR
web    ClusterIP   10.96.37.242   <none>        80/TCP    1s    app=web
```

The ClusterIP `10.96.37.242` is taken from the range `10.96.0.0/16` (`--service-cluster-ip-range` of the API server in kind, [module 02](../02-architecture/expert.en.md#the-request-pipeline)).

## Endpoints: which pods are behind a Service

Kubernetes keeps a list of ready pod addresses for the Service:

```text
$ kubectl -n learn-06 get endpointslices -l kubernetes.io/service-name=web
NAME        ADDRESSTYPE   PORTS   ENDPOINTS                             AGE
web-574j6   IPv4          80      10.244.0.34,10.244.0.35,10.244.0.33   1s
$ kubectl -n learn-06 get endpoints web
Warning: v1 Endpoints is deprecated in v1.33+; use discovery.k8s.io/v1 EndpointSlice
NAME   ENDPOINTS                                      AGE
web    10.244.0.33:80,10.244.0.34:80,10.244.0.35:80   1s
```

These are the IPs of three pods. The `Endpoints` object is deprecated (a warning in the output), the current object is `EndpointSlice`. If the endpoints are empty, the Service has no suitable ready pods.

## Balancing

**Code:** [`examples/03-balancing-and-dns.sh`](code/examples/03-balancing-and-dns.sh)

Ten requests from the `client` pod by the Service name:

```text
$ for i in $(seq 1 10); do kubectl -n learn-06 exec client -- wget -qO- -T 3 http://web; done | sort | uniq -c
      3 hello from web-8678fd4948-5p9dp
      2 hello from web-8678fd4948-7xm64
      5 hello from web-8678fd4948-hb7n7
```

The requests spread unevenly over three pods (3, 2 and 5): the pod choice is random, not round-robin. With more requests the distribution evens out.

## DNS: finding a Service by name

**Code:** [`examples/03-balancing-and-dns.sh`](code/examples/03-balancing-and-dns.sh)

CoreDNS gives every Service the name `<service>.<namespace>.svc.cluster.local`. All four forms work from a pod in the same namespace:

```text
web -> hello from web-8678fd4948-7xm64
web.learn-06 -> hello from web-8678fd4948-7xm64
web.learn-06.svc -> hello from web-8678fd4948-hb7n7
web.learn-06.svc.cluster.local -> hello from web-8678fd4948-hb7n7
```

The short name `web` works thanks to the pod's DNS settings:

```text
$ kubectl -n learn-06 exec client -- cat /etc/resolv.conf
search learn-06.svc.cluster.local svc.cluster.local cluster.local
nameserver 10.96.0.10
options ndots:5
```

`nameserver 10.96.0.10` is the ClusterIP of CoreDNS itself, `search` is the list of suffixes appended to a short name. From a **different** namespace the short name does not work: you need `web.learn-06` (details in the [expert theory](expert.en.md#gotcha-the-short-name-works-only-in-its-own-namespace)).

```text
$ kubectl -n learn-06 exec client -- nslookup web.learn-06.svc.cluster.local
Name:	web.learn-06.svc.cluster.local
Address: 10.96.37.242
```

## Stable address

Let us delete all pods of the Deployment: their IPs change, the ClusterIP does not.

```text
$ kubectl -n learn-06 get svc web -o jsonpath='{.spec.clusterIP}{"\n"}'
10.96.37.242
$ kubectl -n learn-06 delete pod -l app=web --now
$ kubectl -n learn-06 get svc web -o jsonpath='{.spec.clusterIP}{"\n"}'
10.96.37.242
$ kubectl -n learn-06 get endpoints web
NAME   ENDPOINTS                                      AGE
web    10.244.0.39:80,10.244.0.40:80,10.244.0.41:80   63s
```

The Service address stayed the same, while the endpoints were updated (they were `.33`, `.34`, `.35`, they became `.39`, `.40`, `.41`).

## Access from your machine: port-forward

A ClusterIP is visible only inside the cluster. For experiments use port forwarding to a Service:

```text
$ kubectl -n learn-06 port-forward svc/web 18080:80 &
$ curl -s localhost:18080
hello from web-8678fd4948-5tgw5
```

`port-forward` to a Service picks one of the pods and connects you to it; it is a debugging tool, not a way to publish an application.

## A scenario: a Service does not answer

The shop team deployed a Deployment `web` (2 replicas) and a Service `web`, but a client Pod gets a refusal. The file contains two errors at once: a typo in the Service selector (`webb` instead of `web`) and a wrong `targetPort: 8080` (nginx listens on port 80, named `http` in the Pod):

```yaml
apiVersion: v1
kind: Service
metadata: {name: web}
spec:
  selector: {app: webb}          # typo
  ports:
    - {name: http, port: 80, targetPort: 8080}   # wrong port
```

Diagnosis goes from the Service to the Pods:

```text
$ kubectl -n learn-s06 get endpointslices -l kubernetes.io/service-name=web
NAME        ADDRESSTYPE   PORTS     ENDPOINTS   AGE
web-tv2pv   IPv4          <unset>   <unset>     2s
$ kubectl -n learn-s06 exec client -- wget -qO- -T 3 http://web
wget: can't connect to remote host (10.96.48.223): Connection refused
$ kubectl -n learn-s06 describe svc web | grep -E "Selector|Endpoints|TargetPort"
Selector:                 app=webb
TargetPort:               8080/TCP
Endpoints:
```

After fixing the selector to `app: web`:

```text
$ kubectl -n learn-s06 get endpointslices -l kubernetes.io/service-name=web
NAME        ADDRESSTYPE   PORTS   ENDPOINTS                 AGE
web-tv2pv   IPv4          8080    10.244.0.26,10.244.0.27   13s
$ kubectl -n learn-s06 exec client -- wget -qO- -T 3 http://web
wget: can't connect to remote host (10.96.48.223): Connection refused
```

After fixing the port to `targetPort: http` (by the container port's name):

```text
$ kubectl -n learn-s06 get endpointslices -l kubernetes.io/service-name=web --no-headers
web-tv2pv   IPv4   80   10.244.0.26,10.244.0.27   1m
$ kubectl -n learn-s06 exec client -- wget -qO- -T 3 http://web | grep -o "<title>.*</title>"
<title>Welcome to nginx!</title>
```

### Walkthrough

- With the typo in the selector the list of addresses is empty (`<unset>`): no Pod matches the selector. The client-side error is `Connection refused`. An empty `ENDPOINTS` is the first sign of a wrong `selector`.
- After fixing the selector addresses appeared, but the connection is still refused: traffic goes to port 8080, which nobody listens on. This is another cause of the same symptoms: the `PORTS` column says so (`8080`).
- Specifying `targetPort: http` refers to the port's name in the Pod and spares one from desynchronising numbers: when the container's port changes the Service need not be changed.
- The diagnosis rule: `get endpointslices` (are there addresses and which ports) → `describe svc` (selector, ports) → `get pods --show-labels` (do labels match) → a call from a Pod in the cluster.

## Unready Pods

A Service sends traffic only to ready Pods. A check: a readiness probe with a non-existent path `/nope` was added to the Deployment. A few seconds later the new Pod is `0/1 Running`, and the address slice marks it with a readiness flag:

```text
$ kubectl -n learn-s06 get endpointslices -l kubernetes.io/service-name=web \
    -o jsonpath='{range .items[0].endpoints[*]}{.addresses[0]} ready={.conditions.ready}{"\n"}{end}'
10.244.0.26 ready=true
10.244.0.27 ready=true
10.244.0.29 ready=false
```

Six requests in a row from the client succeeded: the unready Pod `10.244.0.29` got no traffic and the old two replicas kept answering. The old `Endpoints` object shows the same separation with the fields `addresses` and `notReadyAddresses`. So a Pod that failed the readiness check does not break the service — this is the protection on which safe updates rest ([module 11](../11-probes-and-resources/basics.en.md)).

## When to use what

| Task | Type | Why |
|---|---|---|
| calls between services inside the cluster | `ClusterIP` (the default) | a stable virtual address and DNS name |
| access from outside for debugging | `kubectl port-forward` | temporary, no publishing |
| simple access from outside on a node port | `NodePort` | opens a port on every node |
| a public address in a cloud | `LoadBalancer` | the cloud creates a balancer |
| HTTP routing by hosts and paths | Ingress or Gateway API ([module 09](../09-ingress-and-gateway-api/basics.en.md)) | one entry for many services |
| direct access to each Pod (StatefulSet) | a headless Service (`clusterIP: None`) | DNS returns the Pods' addresses |
| an external service under an internal name | `ExternalName` | a CNAME to an external address |

Comparison: in Docker Compose services find each other by name in an internal network but live on one host. A Kubernetes Service gives the same at the cluster level and adds balancing and readiness accounting. Cloud load balancers and a service mesh (Istio, Linkerd) are built on top of this model ([microservices track](../../../microservices/overview.en.md)).

## Try it yourself

1. Deliberately make a typo in the Service `selector`. What do `get endpointslices` and the client call show?
2. Fix the selector but leave the wrong `targetPort`. What is the symptom and where is its cause?
3. Add a readiness check with a non-existent path to the Deployment. Will the unready Pod receive traffic?
4. Why does `ping web` from a Pod not work while `wget` works?

<details>
<summary>Answers</summary>

1. `ENDPOINTS <unset>` and `Connection refused`: no Pod matches the selector.
2. There are addresses (the `PORTS` column shows `8080`), but the call also gives `Connection refused`: nobody listens on port 8080 in the container. The cause is the wrong `targetPort`.
3. No: in the address slice it is marked `ready=false`, and requests go only to the two ready Pods.
4. A ClusterIP is a virtual address: it exists only as redirect rules for the Service's TCP/UDP ports, there is no ICMP reply (ping), and a connection to port 80 is redirected to a Pod.

</details>

## Beginner mistakes

- ❌ Calling pods by IP → ✅ use the Service name: a pod's IP changes.
- ❌ Pinging a ClusterIP → ✅ it is a virtual address: `ping` loses 100% of packets (check a port, for example with `wget` or `nc`).
- ❌ A typo in `selector` or a wrong `targetPort` → ✅ the connection is refused (`Connection refused`); check `get endpoints`.
- ❌ Expecting the short name to work from another namespace → ✅ use `service.namespace`.
- ❌ Exposing an application outside through a ClusterIP → ✅ you need NodePort, LoadBalancer or Ingress.

## Summary

- A Service gives a group of Pods a permanent address and the DNS name `<service>.<namespace>.svc.cluster.local`.
- Pods are chosen by `selector`; `port` is the Service's port, `targetPort` is the container's port (a number or a name).
- A Service's list of addresses is an EndpointSlice: an empty list points to a typo in the selector, a foreign port to a wrong `targetPort`.
- Only ready Pods receive traffic; unready ones are marked `ready=false`.
- A ClusterIP is visible only inside the cluster; traffic is brought out by NodePort, LoadBalancer or Ingress.

**Next:** applications need settings and secrets that are not baked into the image. [Module 07](../07-config-and-secrets/basics.en.md) shows ConfigMap and Secret and ways to pass them into a Pod.

## Related materials

- Next: [advanced](advanced.en.md) — NodePort, LoadBalancer, headless, failures
- Previous module: [05 · Deployment and ReplicaSet](../05-deployments/overview.en.md)
- Networking components: [02 · Kubernetes architecture](../02-architecture/overview.en.md)
- Foundation: the [Linux track](../../../linux/overview.en.md)

## Sources

- [Service](https://kubernetes.io/docs/concepts/services-networking/service/)
- [EndpointSlices](https://kubernetes.io/docs/concepts/services-networking/endpoint-slices/)
- [DNS for Services and Pods](https://kubernetes.io/docs/concepts/services-networking/dns-pod-service/)
- [Connecting Applications with Services](https://kubernetes.io/docs/tutorials/services/connect-applications-service/)
- [Use Port Forwarding to Access Applications](https://kubernetes.io/docs/tasks/access-application-cluster/port-forward-access-application-cluster/)
