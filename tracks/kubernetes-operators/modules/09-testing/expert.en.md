---
title: "09 · Testing operators: expert"
lang: en
track: kubernetes-operators
kind: module
doc: expert
slug: 09-testing
part: 2
tags: [kubernetes, operator, testing, envtest, fake-client]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 09 · Testing operators: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~30 min

## The fake client builder

| Method | Purpose |
|---|---|
| `WithScheme` | known types |
| `WithObjects`, `WithLists`, `WithRuntimeObjects` | initial objects |
| `WithStatusSubresource` | types with the `status` subresource |
| `WithIndex` | an index for `MatchingFields` ([module 11](../11-performance-and-ha/overview.en.md)) |
| `WithInterceptorFuncs` | replacing requests |
| `WithRESTMapper` | mapping of kinds to resources |

## Behaviour compared

| Behaviour | Fake client | envtest | kind |
|---|---|---|---|
| CRD schema validation | no | yes | yes |
| defaults | no | yes | yes |
| `resourceVersion` conflict | yes | yes | yes |
| finalizers and `deletionTimestamp` | yes | yes | yes |
| RBAC | no | yes, for a separate user | yes |
| webhooks | no | yes | yes |
| deletion by an owner reference | no | no | yes |
| Deployment status, running Pods | no | no | yes |

## envtest parameters

| Parameter | Meaning |
|---|---|
| `KUBEBUILDER_ASSETS`, `BinaryAssetsDirectory` | the folder with `etcd`, `kube-apiserver`, `kubectl` |
| `CRDDirectoryPaths`, `ErrorIfCRDPathMissing` | which CRDs to install and whether to fail if they are missing |
| `WebhookInstallOptions` | webhook manifests; certificates are created automatically |
| `UseExistingCluster` | use the current cluster; careful, tests change it |

## Gotchas

- The fake client does not trigger the controller's watches: `Owns` and predicates are tested only by envtest.
- `newShop(…)` passed both to `WithObjects` and to the test is one pointer; the client keeps a copy, and the local object becomes stale.
- `t.Cleanup` runs in reverse order: stop the manager first, then the server, otherwise the shutdown drags on.
- Checking "there is no Deployment" right after creating a shop passes by accident: the operator may not have got to it. Wait for a sign that the pass is over, such as `observedGeneration`.
- A poll whose function returns a `NotFound` error stops at once: return `false, nil`.

## Interview questions

<details>
<summary>How does envtest differ from kind?</summary>


envtest has only the API server and etcd: no nodes, no built-in controllers, Pods do not run.


</details>

<details>
<summary>When is the fake client enough?</summary>


For branches of `Reconcile` and failures that do not depend on the schema or watching.


</details>

<details>
<summary>How to test the reaction to a server error?</summary>


An `interceptor.Funcs` interceptor returns the needed error.


</details>

<details>
<summary>Why does a test sometimes fail when it reads with the manager's client?</summary>


It reads the cache, which is updated with a delay.


</details>

<details>
<summary>How to test that a Deployment is deleted with its shop?</summary>


In envtest, the presence of a correct owner reference; the deletion itself only in a cluster.


</details>

<details>
<summary>What to check: calls or state?</summary>


State: the implementation may change.


</details>

<details>
<summary>How to test the operator's permissions?</summary>


envtest with a separate user and the generated role.


</details>

<details>
<summary>How to test `RequeueAfter`?</summary>


By the value of `Result`, and the deadline with a fake clock.


</details>

<details>
<summary>Why test several Kubernetes versions?</summary>


API behaviour and fields differ between versions; envtest downloads the one you need.


</details>

<details>
<summary>How to test that the operator did nothing?</summary>


Wait for a sign of a finished pass and compare `resourceVersion`.


</details>

## Code review checklist

- Every condition reason has a test.
- There is no `time.Sleep`, only polling with a timeout.
- State is checked, not calls.
- There is a test of a repeated pass and of a failure in the middle.
- Skipping envtest in CI cannot go unnoticed.
- Permissions are tested with a separate user.

## Related materials

- [Status and events](../07-status-and-events/overview.en.md)
- [RBAC and security](../08-rbac-and-security/overview.en.md)
- [Testing in Go](../../../golang/modules/07-testing/overview.en.md)

## Sources

- [Testing with envtest](https://book.kubebuilder.io/reference/envtest.html)
- [fake.ClientBuilder](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/client/fake#ClientBuilder)
- [Testing in kubebuilder: e2e](https://book.kubebuilder.io/reference/kind.html)
