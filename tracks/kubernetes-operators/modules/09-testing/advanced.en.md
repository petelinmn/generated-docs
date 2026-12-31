---
title: "09 · Testing operators: advanced"
lang: en
track: kubernetes-operators
kind: module
doc: advanced
slug: 09-testing
part: 2
tags: [kubernetes, operator, testing, envtest, fake-client]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 09 · Testing operators: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~30 min

## Fast envtest

| Technique | Effect |
|---|---|
| one server per package (`TestMain`) | the start is paid for once |
| a separate namespace per test | tests do not interfere, `t.Parallel()` is possible |
| a manager with the test's `DefaultNamespaces` | the operator does not touch the neighbours' objects |
| `SkipNameValidation` | allows several controllers with one name in a process |

A controller name is unique within a process: it is part of the metrics. A second manager with a `teashop` controller in the same test package gets the error `controller with name teashop already exists`:

```go
ctrl.Options{Controller: config.Controller{SkipNameValidation: ptr.To(true)}}
```

A namespace cannot be deleted in envtest: the controller that empties it is missing, and it stays `Terminating` forever. Instead of deleting create a new one with `GenerateName`.

## Permissions in envtest

By default the envtest client is an administrator, and a test does not notice missing permissions. Check them separately:

```go
user, err := env.AddUser(envtest.User{Name: "system:serviceaccount:teashop-system:teashop-controller-manager"}, nil)
// apply config/rbac/role.yaml and a binding with the admin client, then
mgr, err := ctrl.NewManager(user.Config(), options)
```

Now a forgotten RBAC marker breaks a test, not a release.

## Idempotency and failures in the middle

Two properties of an operator are tested almost the same way for any type:

- **a repeat is harmless**: after the second `Reconcile` the `resourceVersion` of child objects is unchanged;
- **a failure at step N does not break the system**: an interceptor returns an error on the N-th request, then a pass without failures leads to the same state as an immediately successful one.

## Time

Logic with `RequeueAfter` and deadlines is tested with a fake clock: a `Clock clock.PassiveClock` field in the struct (`k8s.io/utils/clock`) and `clocktesting.NewFakePassiveClock` in the test. The test moves the clock and looks at `Result` without waiting.

## What to run when

| Event | Set |
|---|---|
| a file save | functions and the fake client |
| a pull request | also envtest on the supported Kubernetes versions |
| a release | also kind: installation and an upgrade from the previous version |

## Related materials

- [Status and events](../07-status-and-events/overview.en.md)
- [RBAC and security](../08-rbac-and-security/overview.en.md)
- [Testing in Go](../../../golang/modules/07-testing/overview.en.md)

## Sources

- [envtest](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/envtest)
- [interceptor](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/client/interceptor)
- [clock/testing](https://pkg.go.dev/k8s.io/utils/clock/testing)
