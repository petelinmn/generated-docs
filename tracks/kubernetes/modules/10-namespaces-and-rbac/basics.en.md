---
title: "Namespaces and RBAC: basics"
lang: en
track: kubernetes
kind: module
doc: basics
slug: 10-namespaces-and-rbac
part: 2
tags: [namespace, rbac, role, rolebinding, serviceaccount, authorization, can-i]
versions: "Kubernetes 1.37.0 (kind v0.34), kubectl 1.36.1"
status: draft
updated: 2026-11-23
---

# Namespaces and RBAC: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Service and networking](../06-services/overview.en.md) · **Time:** ~3 h

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

All examples were run in kind (Kubernetes 1.37.0), in the namespaces `learn-10a` and `learn-10b`.

## What this module is about

Different applications and teams live in one cluster. After [module 06](../06-services/basics.en.md) all objects lay in one namespace and were available to the administrator without restrictions. This module introduces boundaries: a namespace separates names, and RBAC (role-based access control) decides who may do what.

By the end of the module the reader can:

- create a namespace and explain which objects live in it and which do not;
- create a ServiceAccount, a Role and a RoleBinding with the minimum needed rights;
- check rights with `kubectl auth can-i` and read `Forbidden` messages;
- understand that a namespace is a boundary of names and rights but not a network security boundary.

## Why it matters

Different applications and teams live in one cluster. Without separation names clash and anyone can delete someone else's things. A namespace gives a separate name space and a point for limits, and RBAC determines who may perform which actions.

## Namespace

### What is there out of the box

```text
$ kubectl get ns
default  kube-node-lease  kube-public  kube-system  local-path-storage
```

- `default` — for objects without an explicit namespace;
- `kube-system` — cluster components ([module 02](../02-architecture/basics.en.md#what-is-visible-in-kind));
- `kube-public`, `kube-node-lease` — service ones (public cluster data and node heartbeat leases);
- `local-path-storage` — kind's storage provisioner ([module 08](../08-storage/basics.en.md)).

Your own namespace is created with one command; each one automatically has a label with its name:

```text
$ kubectl create ns learn-10a
$ kubectl get ns learn-10a --show-labels
learn-10a   Active   11s   kubernetes.io/metadata.name=learn-10a
```

### The name scope

An object name is unique only inside a namespace. Equal `ConfigMap`s in two namespaces are different objects:

```text
$ kubectl -n learn-10a create configmap cfg --from-literal=ns=a
$ kubectl -n learn-10b create configmap cfg --from-literal=ns=b
$ kubectl get cm cfg -A
error: a resource cannot be retrieved by name across all namespaces
```

You cannot search by name across all namespaces at once: you need `-n` or a list (`kubectl get cm -A`). A DNS call between namespaces needs `name.namespace` ([module 06](../06-services/expert.en.md#gotcha-the-short-name-works-only-in-its-own-namespace)).

### Not everything lives in a namespace

In our cluster 34 resource types belong to a namespace and 37 are cluster-scoped:

```text
$ kubectl api-resources --namespaced=false --no-headers | awk '{print $1}' | head -14
componentstatuses namespaces nodes persistentvolumes mutatingadmissionpolicies mutatingadmissionpolicybindings mutatingwebhookconfigurations validatingadmissionpolicies validatingadmissionpolicybindings validatingwebhookconfigurations customresourcedefinitions apiservices selfsubjectreviews tokenreviews
```

Nodes, PersistentVolumes ([module 08](../08-storage/basics.en.md#a-pod-that-uses-a-pvc)), the namespaces themselves, CRDs and others are not bound to a namespace.

### Deleting a namespace

Deleting a namespace deletes everything inside it:

```text
$ kubectl -n learn-10b run tmp --image=alpine:3.22 --restart=Never -- sleep 3600
$ kubectl delete ns learn-10b --wait=true
namespace "learn-10b" deleted
$ kubectl get ns learn-10b
Error from server (NotFound): namespaces "learn-10b" not found
```

That is why in the track's exercises everything goes into `learn-NN` and is removed with one command.

## RBAC: who may do what

### Subjects, roles, bindings

| Concept | What it is |
|---|---|
| Subject | a user, a group or a ServiceAccount |
| Role | a set of permissions in **one namespace** (a verb + a resource) |
| RoleBinding | binds a Role to subjects in a namespace |

Permissions are only granting: everything not granted is forbidden.

### ServiceAccount

Kubernetes users are an external entity (a certificate, a provider token), while an application in a pod runs as a **ServiceAccount**: an object in a namespace. Each namespace already has `default`:

```text
$ kubectl -n learn-10a get sa
NAME      AGE
default   47s
$ kubectl -n learn-10a create serviceaccount reader
```

### Role and RoleBinding

Let us allow reading pods and their logs:

```yaml
apiVersion: rbac.authorization.k8s.io/v1
kind: Role
metadata: {name: pod-reader}
rules:
  - apiGroups: [""]
    resources: ["pods", "pods/log"]
    verbs: ["get", "list", "watch"]
```

- `apiGroups: [""]` — the core API group (pods, services, ConfigMaps). A Deployment needs the group `apps`.
- `resources` — object types; `pods/log` is a subresource.
- `verbs` — actions (`get`, `list`, `watch`, `create`, `update`, `patch`, `delete`).

```bash
kubectl -n learn-10a create rolebinding read-pods --role=pod-reader --serviceaccount=learn-10a:reader
```

### Checking: kubectl auth can-i

`auth can-i` answers whether an action is allowed; `--as` performs the check on behalf of another subject:

```text
$ SA=system:serviceaccount:learn-10a:reader
$ kubectl -n learn-10a auth can-i list pods --as=$SA          # before the binding
no
$ kubectl -n learn-10a create rolebinding read-pods --role=pod-reader --serviceaccount=learn-10a:reader
$ kubectl -n learn-10a auth can-i list pods --as=$SA          # after the binding
yes
$ kubectl -n learn-10a auth can-i get pods/log --as=$SA
yes
$ kubectl -n learn-10a auth can-i delete pods --as=$SA
no
$ kubectl -n learn-10a auth can-i list secrets --as=$SA
no
$ kubectl -n learn-10a auth can-i list pods -n default --as=$SA
no
```

The role works only in `learn-10a` (`list pods -n default` — `no`) and only for the listed resources and verbs. The list of all of a subject's rights: `kubectl auth can-i --list --as=$SA`.

On a denial the message says exactly what is forbidden:

```text
$ kubectl get pods --as=$SA -n default
Error from server (Forbidden): pods is forbidden: User "system:serviceaccount:learn-10a:reader" cannot list resource "pods" in API group "" in the namespace "default"
```

### A ServiceAccount token in a pod

A pod started with `serviceAccountName: reader` gets a token and the cluster certificate in the directory `/var/run/secrets/kubernetes.io/serviceaccount` and uses them to call the API server:

```text
$ kubectl -n learn-10a exec apiclient -- ls /var/run/secrets/kubernetes.io/serviceaccount
ca.crt
namespace
token
-- requests from the pod with the ServiceAccount token reader --
list pods in own ns: 200
list pods in default: 403
list secrets own ns: 403
```

Pods in its own namespace are readable (`200`), a foreign namespace and secrets give `403`: the rights are exactly per the Role. By default every pod gets the token of its ServiceAccount (`default` if another is not set); how to opt out is in [advanced](advanced.en.md#serviceaccount-tokens).

## A scenario: a build bot that may only deploy

A build system must create and update Deployments in the namespace `learn-10a` and nothing else. The manifest `rbac.yaml` creates a ServiceAccount `ci-bot`, a Role `deployer` (group `apps`, resource `deployments`, verbs `get`, `list`, `create`, `patch`) and a RoleBinding:

```yaml
apiVersion: v1
kind: ServiceAccount
metadata: {name: ci-bot}
---
apiVersion: rbac.authorization.k8s.io/v1
kind: Role
metadata: {name: deployer}
rules:
  - apiGroups: ["apps"]
    resources: ["deployments"]
    verbs: ["get", "list", "create", "patch"]
---
apiVersion: rbac.authorization.k8s.io/v1
kind: RoleBinding
metadata: {name: ci-bot-deployer}
subjects:
  - {kind: ServiceAccount, name: ci-bot, namespace: learn-10a}
roleRef: {apiGroup: rbac.authorization.k8s.io, kind: Role, name: deployer}
```

Checking on behalf of the bot (`--as` substitutes the subject; `SA=system:serviceaccount:learn-10a:ci-bot`):

```text
$ kubectl -n learn-10a apply -f rbac.yaml
serviceaccount/ci-bot created
role.rbac.authorization.k8s.io/deployer created
rolebinding.rbac.authorization.k8s.io/ci-bot-deployer created
$ kubectl -n learn-10a auth can-i create deployments --as=$SA
yes
$ kubectl -n learn-10a auth can-i list pods --as=$SA
no
$ kubectl -n learn-10a auth can-i delete deployments --as=$SA
no
$ kubectl -n learn-10b auth can-i create deployments --as=$SA
no
$ kubectl -n learn-10a create deployment web --image=nginx:1.29 --as=$SA
deployment.apps/web created
$ kubectl -n learn-10a delete deployment web --as=$SA
Error from server (Forbidden): deployments.apps "web" is forbidden: User "system:serviceaccount:learn-10a:ci-bot" cannot delete resource "deployments" in API group "apps" in the namespace "learn-10a"
$ kubectl -n learn-10b create deployment web --image=nginx:1.29 --as=$SA
error: failed to create deployment: deployments.apps is forbidden: User "system:serviceaccount:learn-10a:ci-bot" cannot create resource "deployments" in API group "apps" in the namespace "learn-10b"
$ kubectl -n learn-10a get pods --as=$SA
Error from server (Forbidden): pods is forbidden: User "system:serviceaccount:learn-10a:ci-bot" cannot list resource "pods" in API group "" in the namespace "learn-10a"
```

### Walkthrough

- Rights are granted by enumeration: `create`, `get`, `list`, `patch` are allowed for Deployments. Anything not in the Role is forbidden, so `delete` answers `Forbidden`.
- The resource `deployments` belongs to the group `apps`, which is visible in the error text: `deployments.apps`, `API group "apps"`. For `pods` the group is empty (`API group ""`). A forgotten group in a Role is the most common cause of "the rights seem granted but it does not work".
- The Deployment was created, but the bot cannot read `pods`: controllers create Pods on their own behalf, and the bot's rights to Pods are not needed. A bot that must wait for readiness needs `get`/`list` on `pods` added as a separate rule.
- A Role works only in its own namespace: in `learn-10b` the same actions are forbidden. For the whole cluster a ClusterRole and a ClusterRoleBinding are needed ([advanced theory](advanced.en.md)).
- A `Forbidden` message contains the subject, verb, resource, group and namespace, i.e. exactly what must be added to the Role.

## How to choose rights

The principle of least privilege means: a subject is given exactly the verbs and resources without which the task cannot be done. The practical order is this. First determine which API calls the application or person makes: an application usually needs one or two resources, a deployment bot needs Deployments and possibly reading Pods. Then write a Role with these resources and verbs and check the result through `auth can-i --as=…` without running the process itself. If the application fails with `Forbidden`, the message hints at the missing right, and it is added precisely without widening the Role to `*`.

The pattern `verbs: ["*"]` and `resources: ["*"]` grants everything and defeats the point of RBAC: through such a subject any Secret of the namespace can be read and a Pod with an arbitrary ServiceAccount can be created. The `cluster-admin` role is meant for cluster administrators and is not given to applications. Excess rights must be looked for after launch too: `kubectl auth can-i --list --as=<subject>` shows everything allowed and lets you compare the list with real needs.

A Role and a RoleBinding live inside the namespace: deleting a namespace deletes the Role and the RoleBinding within it, so after recreating the environment the rights must be granted again. For repeatability they are kept in the same manifests as the application (more about this approach — [GitOps](../20-gitops/basics.en.md)).

## When to use what

| Task | Solution | Why |
|---|---|---|
| separate applications and environments | separate namespaces | unique names, shared quotas, rights |
| an application needs API access | its own ServiceAccount and a Role | minimum rights |
| a person needs access to one namespace | a Role and a RoleBinding | rights limited by scope |
| access to the whole cluster or to nodes | a ClusterRole and a ClusterRoleBinding | nodes and PVs have no namespace |
| isolate network traffic | NetworkPolicy ([module 17](../17-security/basics.en.md)) | a namespace does not restrict traffic |
| hard tenant isolation | separate clusters | shared kernel and control plane |

Comparison: in Linux the analogue is users and groups with file permissions ([Linux](../../../linux/overview.en.md)); in clouds — IAM roles. Kubernetes RBAC describes rights over API objects, not over files or cloud resources, so for cloud resources an application also needs a binding of a ServiceAccount to a cloud role.

## Try it yourself

1. Add the verb `delete` to the Role `deployer` and repeat the deletion on behalf of the bot. What changes?
2. Remove the group `apps` from the Role (`apiGroups: [""]`). What will `auth can-i create deployments` answer?
3. Check whether the bot can create a Deployment in the namespace `learn-10b`. Why?

<details>
<summary>Answers</summary>

1. The deletion will pass: the Role is changed in place and the RoleBinding stays, so the rights are picked up without recreating the bot.
2. `no`: the group `""` has no resource `deployments`, it lives in `apps`.
3. No (`no`): the RoleBinding was created in `learn-10a`, and the rights apply only there.

</details>

## Beginner mistakes

- ❌ Considering a namespace a security boundary → ✅ it is a boundary of names and policies; networking needs NetworkPolicy, running pods needs Pod Security.
- ❌ Searching for an object by name across all namespaces at once → ✅ `-n` or `-A` with a list.
- ❌ Granting rights on `pods` and being surprised logs are unavailable → ✅ `pods/log` is a separate subresource.
- ❌ Forgetting `apiGroups` → ✅ `deployments` need the group `apps`, `pods` the empty `""`.
- ❌ Running applications as the `default` ServiceAccount with extended rights → ✅ a separate ServiceAccount and a narrow role.

## Summary

- A namespace separates names and serves as the scope for rights and quotas; nodes, PVs and namespaces themselves do not belong to one.
- RBAC only permits: a Role lists verbs and resources, a RoleBinding binds the Role to subjects in a namespace.
- An application gets its own ServiceAccount with the minimum needed rights.
- `kubectl auth can-i --as=…` checks rights in advance, and a `Forbidden` message names the missing right.
- A namespace does not isolate the network: NetworkPolicy is needed for that.

**Next:** rights exist, but Pods can still take a whole node and run blind. [Module 11](../11-probes-and-resources/basics.en.md) introduces health checks and resource limits.

## Related materials

- Next: [advanced](advanced.en.md) — quotas, ClusterRole, built-in roles, tokens
- Previous module: [09 · Ingress and Gateway API](../09-ingress-and-gateway-api/overview.en.md)
- Authorization in a request: [02 · Kubernetes architecture](../02-architecture/advanced.en.md#the-request-path-through-the-api-server)
- Foundation: the [Linux track](../../../linux/overview.en.md)

## Sources

- [Namespaces](https://kubernetes.io/docs/concepts/overview/working-with-objects/namespaces/)
- [Using RBAC Authorization](https://kubernetes.io/docs/reference/access-authn-authz/rbac/)
- [Configure Service Accounts for Pods](https://kubernetes.io/docs/tasks/configure-pod-container/configure-service-account/)
- [Authorization overview](https://kubernetes.io/docs/reference/access-authn-authz/authorization/)
- [kubectl auth can-i](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_auth/kubectl_auth_can-i/)
