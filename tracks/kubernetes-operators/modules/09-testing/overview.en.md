---
title: "09 · Testing operators"
lang: en
track: kubernetes-operators
kind: module
doc: overview
slug: 09-testing
part: 2
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, testing, envtest, fake-client]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 09 · Testing operators

🌐 [Русский](overview.ru.md) · **English**

> An operator is tested on three levels: logic without a cluster, a real API server without nodes, a full cluster. The higher the level, the fewer tests it needs.

## In short

The module covers tests of the operator's decisions, the fake client, envtest and a check in kind.

## Key ideas

- A decision moved to a pure function is tested in milliseconds.
- The fake client keeps objects in memory but does not validate the schema or set defaults.
- A client interceptor plays server failures.
- envtest is a real API server and etcd without nodes and built-in controllers.
- The image, permissions and Pod start are tested only by a cluster.

## Minimal example

```go
package controller

import (
	"errors"
	"testing"

	appsv1 "k8s.io/api/apps/v1"

	shopv1 "example.com/teashop/api/v1"
)

func TestReadyCondition(t *testing.T) {
	deployment := func(want, ready int32) *appsv1.Deployment {
		dep := &appsv1.Deployment{}
		dep.Spec.Replicas = &want
		dep.Status.ReadyReplicas = ready
		return dep
	}
	tests := []struct {
		name   string
		dep    *appsv1.Deployment
		err    error
		status string
		reason string
	}{
		{"all ready", deployment(2, 2), nil, "True", "AllReplicasReady"},
		{"one missing", deployment(2, 1), nil, "False", "Progressing"},
		{"bad image", nil, errLatestTag, "False", "InvalidImage"},
		{"server error", nil, errors.New("timeout"), "False", "ApplyFailed"},
	}
	for _, tt := range tests {
		t.Run(tt.name, func(t *testing.T) {
			c := readyCondition(&shopv1.TeaShop{}, tt.dep, tt.err)
			if string(c.Status) != tt.status || c.Reason != tt.reason {
				t.Errorf("got %s %s, want %s %s", c.Status, c.Reason, tt.status, tt.reason)
			}
		})
	}
}
```

```bash
go test ./internal/controller -run TestReadyCondition -v
```

```text
--- PASS: TestReadyCondition
    --- PASS: TestReadyCondition/all_ready
    --- PASS: TestReadyCondition/one_missing
    --- PASS: TestReadyCondition/bad_image
    --- PASS: TestReadyCondition/server_error
PASS
ok  	example.com/teashop/internal/controller
```

## When to use it and when not

| What is tested | With |
|---|---|
| choosing a condition, computing fields | an ordinary function test |
| the reaction to a server failure | the fake client with an interceptor |
| the schema, watching, repeated passes | envtest |
| the image, the start, an upgrade | kind |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | function tests, the fake client, envtest |
| [2. Advanced](advanced.en.md) | fast envtest, permissions, failures in the middle |
| [3. Expert](expert.en.md) | levels compared, parameters, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes-operators 09-testing level 5` |
| 6. Tests | not created yet — `/learn kubernetes-operators 09-testing level 6` |

## Related materials

- [Status and events](../07-status-and-events/overview.en.md)
- [RBAC and security](../08-rbac-and-security/overview.en.md)
- [Testing in Go](../../../golang/modules/07-testing/overview.en.md)
- [10 · Webhooks and API versions (Kubernetes operators)](../10-webhooks/overview.en.md)
