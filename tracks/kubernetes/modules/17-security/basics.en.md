---
title: "Pod and network security: basics"
lang: en
track: kubernetes
kind: module
doc: basics
slug: 17-security
part: 3
tags: [networkpolicy, default-deny, securitycontext, pod-security-admission, runasnonroot]
versions: "Kubernetes 1.37.0 (kind v0.34, kindnet), kubectl 1.36.1"
status: draft
updated: 2026-11-23
---

# Pod and network security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Pod](../04-pods/overview.en.md), [06 · Service and networking](../06-services/overview.en.md) · **Time:** ~2 h

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

All examples were run in kind (Kubernetes 1.37.0, network plugin kindnet), namespaces `learn-17`, `learn-17-other` and `learn-17-psa`.

## What this module is about

The cluster is shared, and by default any Pod can reach any other, and the process in a container runs as root with a wide set of privileges. [Module 10](../10-namespaces-and-rbac/basics.en.md) limited who can manage API objects. This module limits what the Pods themselves do: the network, process rights and admission to a namespace.

By the end of the module the reader can:

- close network access with a NetworkPolicy ("deny all" and allow what is needed);
- set a `securityContext` with minimal process rights;
- enable Pod Security Admission in a namespace and understand rejections by their message;
- bring a manifest to the `restricted` level.

## Why it matters

A cluster is a shared environment. If one pod is compromised, by default it can reach any other pod, and the process inside runs as root with a wide set of privileges. Basic security hygiene means limiting the network, the process rights and which pods are admitted to a namespace at all.

## NetworkPolicy: limiting the network

Setup: `server` (nginx with the label `app=server` and a Service), two clients in the same namespace — `client-ok` (label `role=frontend`) and `client-bad` (`role=other`), and `outsider` in another namespace `learn-17-other`. Access is checked with `wget` and a 3-second timeout.

**Without policies** all three clients reached the server:

```text
client-ok -> OK
client-bad -> OK
outsider -> OK
```

### default deny

A policy selects pods through `podSelector`. An empty selector selects all pods of the namespace; without `ingress` rules it forbids all incoming traffic:

```yaml
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata: {name: default-deny-ingress}
spec:
  podSelector: {}
  policyTypes: [Ingress]
```

```text
client-ok -> wget: download timed out   (BLOCKED)
client-bad -> wget: download timed out  (BLOCKED)
outsider -> wget: download timed out    (BLOCKED)
```

The rule: **once a pod is selected by at least one policy of type `Ingress`, only the incoming traffic listed in the policies is allowed.**

### Allow what is needed

```yaml
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata: {name: allow-frontend}
spec:
  podSelector: {matchLabels: {app: server}}
  policyTypes: [Ingress]
  ingress:
  - from:
    - podSelector: {matchLabels: {role: frontend}}
    ports: [{protocol: TCP, port: 80}]
```

```text
client-ok -> OK
client-bad -> BLOCKED
outsider -> BLOCKED
```

Policies are **additive**: what at least one of them allows is allowed. You cannot forbid on top of an allowance.

> ⚠️ Verify: policies are enforced by the network plugin (CNI); in kind it is kindnet, and it applied them. The behavior in a cluster whose plugin lacks NetworkPolicy support was not checked in the experiments.

## securityContext: process rights

By default a container runs as root:

```text
$ kubectl -n learn-17 exec client-ok -- sh -c 'id; grep CapEff /proc/1/status; touch /x && echo rootfs-writable'
uid=0(root) gid=0(root) groups=0(root),10(wheel)
CapEff:	00000000a80425fb
rootfs-writable
```

A hardened variant:

```yaml
apiVersion: v1
kind: Pod
metadata: {name: secure}
spec:
  securityContext:                     # pod level
    runAsNonRoot: true
    runAsUser: 10001
    runAsGroup: 10001
    fsGroup: 10001
    seccompProfile: {type: RuntimeDefault}
  containers:
  - name: c
    image: busybox:1.37
    command: ["sleep","3600"]
    securityContext:                   # container level
      allowPrivilegeEscalation: false
      readOnlyRootFilesystem: true
      capabilities: {drop: [ALL]}
    volumeMounts: [{name: tmp, mountPath: /tmp}]
  volumes: [{name: tmp, emptyDir: {}}]
```

```text
$ kubectl -n learn-17-psa exec secure -- id
uid=10001 gid=10001 groups=10001
$ kubectl -n learn-17-psa exec secure -- sh -c 'touch /x; touch /tmp/ok && echo tmp-writable'
touch: /x: Read-only file system
tmp-writable
$ kubectl -n learn-17-psa exec secure -- sh -c 'grep -E "CapEff|NoNewPrivs" /proc/1/status'
CapEff:	0000000000000000
NoNewPrivs:	1
```

- `runAsNonRoot` + `runAsUser` — the process is not root.
- `readOnlyRootFilesystem` — you can write only to mounted volumes (here an `emptyDir` on `/tmp`).
- `capabilities.drop: [ALL]` — zero capabilities (`CapEff: 0`) instead of the default 14 privileges.
- `allowPrivilegeEscalation: false` — the process cannot gain more rights than it has (`NoNewPrivs: 1`).

If you set `runAsNonRoot: true` for an image that starts as root, the container does not start:

```text
$ kubectl -n learn-17 get pod nonroot-fail
NAME           READY   STATUS                       RESTARTS   AGE
nonroot-fail   0/1     CreateContainerConfigError   0          6s
  Warning  Failed  kubelet  Error: container has runAsNonRoot and image will run as root (pod: "nonroot-fail_learn-17(…)", container: c)
```

## Pod Security Admission: control at the entrance

PSA is a built-in admission controller. It is enabled with **namespace labels**:

```text
$ kubectl label ns learn-17-psa \
    pod-security.kubernetes.io/enforce=baseline \
    pod-security.kubernetes.io/warn=restricted \
    pod-security.kubernetes.io/audit=restricted
```

- **Levels** (Pod Security Standards): `privileged` (no restrictions), `baseline` (forbids the obviously dangerous), `restricted` (strict practice).
- **Modes:** `enforce` — reject the pod, `warn` — a warning to the user, `audit` — a record in the audit log.

What happened in the experiment:

```text
$ kubectl -n learn-17-psa run priv --image=nginx:1.29 --overrides='{…"securityContext":{"privileged":true}…}'
Error from server (Forbidden): pods "priv" is forbidden: violates PodSecurity "baseline:latest": privileged (container "priv" must not set securityContext.privileged=true)

$ kubectl -n learn-17-psa run plain --image=nginx:1.29
Warning: would violate PodSecurity "restricted:latest": allowPrivilegeEscalation != false (…), unrestricted capabilities (…), runAsNonRoot != true (…), seccompProfile (…)
pod/plain created
```

The privileged pod was rejected (`baseline` — `enforce`), the ordinary one was created but with a `restricted` warning (`warn`). The warning shows exactly what to fix.

## A scenario: a namespace at the restricted level

The strictest level is enabled in a namespace: `kubectl label ns learn-17-r pod-security.kubernetes.io/enforce=restricted`. The manifest `secure.yaml` contains two Pods: `plain` without restrictions and `hardened`, in which the process rights are reduced to the minimum:

```yaml
apiVersion: v1
kind: Pod
metadata: {name: plain}
spec:
  containers:
    - name: app
      image: busybox:1.37
      imagePullPolicy: IfNotPresent
      command: ["sleep", "3600"]
---
apiVersion: v1
kind: Pod
metadata: {name: hardened}
spec:
  securityContext:
    runAsNonRoot: true
    runAsUser: 10001
    seccompProfile: {type: RuntimeDefault}
  containers:
    - name: app
      image: busybox:1.37
      imagePullPolicy: IfNotPresent
      command: ["sleep", "3600"]
      securityContext:
        allowPrivilegeEscalation: false
        readOnlyRootFilesystem: true
        capabilities: {drop: ["ALL"]}
```

```text
$ kubectl -n learn-17-r apply -f secure.yaml
pod/hardened created
Error from server (Forbidden): error when creating "secure.yaml": pods "plain" is forbidden: violates PodSecurity "restricted:latest": allowPrivilegeEscalation != false (container "app" must set securityContext.allowPrivilegeEscalation=false), unrestricted capabilities (container "app" must set securityContext.capabilities.drop=["ALL"]), runAsNonRoot != true (pod or container "app" must set securityContext.runAsNonRoot=true), seccompProfile (pod or container "app" must set securityContext.seccompProfile.type to "RuntimeDefault" or "Localhost")
$ kubectl -n learn-17-r get pods
NAME       READY   STATUS    RESTARTS   AGE
hardened   1/1     Running   0          6s
$ kubectl -n learn-17-r exec hardened -- id
uid=10001 gid=0(root) groups=0(root)
$ kubectl -n learn-17-r exec hardened -- touch /x
touch: /x: Read-only file system
$ kubectl -n learn-17-r exec hardened -- sh -c 'echo ok > /tmp/x'
sh: can't create /tmp/x: Read-only file system
```

### Walkthrough

- `plain` was rejected entirely: the `Forbidden` message lists all violations at once — four items (no privilege escalation, dropped capabilities, running not as root, a seccomp profile) — and for each names which field must be set. This is a ready list of fixes.
- `hardened` was admitted because it sets all four fields. Thanks to `runAsNonRoot` and `runAsUser: 10001` the process runs as an unprivileged user (`uid=10001`), and `capabilities.drop: ["ALL"]` removes all additional kernel privileges.
- The group `gid=0(root)` does not mean privileges: the uid is non-zero, so the process has no root rights. This is the default until `runAsGroup` is set.
- `readOnlyRootFilesystem: true` is not part of the `restricted` requirements but protects additionally: even writing to `/tmp` is impossible. An application that needs a temporary directory mounts an `emptyDir` at `/tmp`.
- A simplified model: PSA checks Pods at creation time. Pods that already run stay when a level is enabled, and the check fires at the next creation (including a Deployment rollout).

## How to introduce restrictions without downtime

Enabling `enforce` at once on a running namespace is risky: the next Deployment rollout will be rejected if the Pod template violates the level. The safe order has three steps. At the first, the `warn` and `audit` modes of the target level are set: Pods keep running, and on every manifest apply the user gets a warning with a list of violations. At the second, the manifests are fixed by this list: a `securityContext` is added, `emptyDir` is attached for writable directories, images that need root are replaced with ones that have an unprivileged user. At the third, `enforce` is enabled, and now new violations are impossible.

Network policies are introduced just as carefully, because a "deny all" policy cuts off needed traffic too. First describe which applications talk to which (a service diagram and access logs help), then apply the deny and the allows at the same time in one manifest. Policies work only with a network plugin that supports them: in kind it is kindnet, and in other clusters support must be checked separately.

These measures reduce the damage from a compromise but do not replace updating images, checking dependencies and careful secret management ([module 07](../07-config-and-secrets/basics.en.md)).

## When to use what

| Threat | Measure | Where |
|---|---|---|
| a compromised Pod walks around the cluster | NetworkPolicy: deny all, allow what is needed | namespace |
| a process with root rights in a container | `runAsNonRoot`, `capabilities.drop` | `securityContext` |
| privileged Pods starting | Pod Security Admission `baseline` or `restricted` | namespace labels |
| writing to the image filesystem | `readOnlyRootFilesystem` and `emptyDir` | `securityContext`, volumes |
| API access under foreign rights | RBAC and separate ServiceAccounts ([module 10](../10-namespaces-and-rbac/basics.en.md)) | RBAC |
| custom rules are needed (no `latest`, mandatory labels) | Kyverno or Gatekeeper | admission policies |

Comparison: in Linux the same ideas are implemented by ordinary non-root users, `capabilities`, seccomp and a network firewall ([Linux](../../../linux/overview.en.md)). Kubernetes gathers them into declarative manifest fields and checks them at object creation rather than by the image author's good will. The overall picture of infrastructure security is given by the [infrastructure security track](../../../infrastructure-security/overview.en.md).

## Try it yourself

1. Apply `hardened` with an `emptyDir` mounted at `/tmp`. Will writing a file to `/tmp` work?
2. Remove the `allowPrivilegeEscalation` field from `hardened`. What will the API server answer?
3. Why are `runAsNonRoot` and `runAsUser` both set in `hardened`?

<details>
<summary>Answers</summary>

1. Yes: `echo ok > /tmp/x && cat /tmp/x` prints `ok` because `/tmp` is now a separate writable volume.
2. A rejection `Forbidden: violates PodSecurity "restricted:latest": allowPrivilegeEscalation != false (container "app" must set securityContext.allowPrivilegeEscalation=false)`.
3. `runAsNonRoot` is a check: the Pod does not start if the image runs as root. `runAsUser` is an explicit uid, so an image without a specified user also gets an unprivileged one; an image with the user `root` would not start with `runAsNonRoot` alone.

</details>

## Beginner mistakes

- ❌ Assuming the network is "closed by default" without policies → ✅ it is open; `default-deny` closes it.
- ❌ Creating `default-deny` and forgetting to allow the needed traffic → ✅ first a map of connections, then policies.
- ❌ `readOnlyRootFilesystem: true` without an `emptyDir` for `/tmp` → ✅ mount a writable volume.
- ❌ `runAsNonRoot: true` for an image that runs as root → ✅ set `runAsUser` or take an image without root.
- ❌ Enabling `enforce: restricted` without checking existing applications → ✅ `warn`/`audit` first.

## Summary

- By default the cluster network is flat: a NetworkPolicy first closes everything, then opens the needed connections.
- `securityContext` removes excess process rights: not root, no privilege escalation, no extra capabilities, with a seccomp profile.
- Pod Security Admission applies the levels `privileged`, `baseline`, `restricted` by namespace labels; the rejection message lists the violations.
- The `restricted` level is achievable for ordinary applications if they do not need root and writing to the root filesystem.
- The measures complement each other and do not replace RBAC.

**Next:** security is covered, and the scheduler's question remains: which nodes Pods land on. [Module 18](../18-scheduling/basics.en.md) shows node selectors, taints and tolerations.

## Related materials

- Next: [advanced theory](advanced.en.md) — namespaceSelector, egress, PSA modes, ValidatingAdmissionPolicy
- Networking and Service: [06 · Service and networking](../06-services/overview.en.md)
- API access rights: [10 · Namespaces and RBAC](../10-namespaces-and-rbac/overview.en.md)
- Pod and containers: [04 · Pod](../04-pods/overview.en.md)

## Sources

- [Network Policies](https://kubernetes.io/docs/concepts/services-networking/network-policies/)
- [Configure a Security Context for a Pod or Container](https://kubernetes.io/docs/tasks/configure-pod-container/security-context/)
- [Pod Security Admission](https://kubernetes.io/docs/concepts/security/pod-security-admission/)
- [Pod Security Standards](https://kubernetes.io/docs/concepts/security/pod-security-standards/)
