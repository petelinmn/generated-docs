---
title: "07 · Status and events"
lang: en
track: kubernetes-operators
kind: module
doc: overview
slug: 07-status-and-events
part: 2
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, status, conditions, events]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 07 · Status and events

🌐 [Русский](overview.ru.md) · **English**

> Status answers "what is the object like now", events answer "what has been happening". A good operator explains a failure so that nobody needs to open its log.

## In short

The module covers conditions in `status`, the `observedGeneration` field, Kubernetes events and error messages.

## Key ideas

- An object's state is described by conditions: type, status, reason, message.
- `lastTransitionTime` changes only when the status changes, not the message.
- `observedGeneration` tells which version of `spec` the status refers to.
- An event is written on a change, not on every pass.
- A condition can be waited for: `kubectl wait --for=condition=Ready`.

## Minimal example

```go
package main

import (
	"fmt"
	"time"

	"k8s.io/apimachinery/pkg/api/meta"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
)

func main() {
	var conditions []metav1.Condition
	set := func(status metav1.ConditionStatus, reason string) {
		changed := meta.SetStatusCondition(&conditions, metav1.Condition{
			Type: "Ready", Status: status, Reason: reason,
		})
		c := meta.FindStatusCondition(conditions, "Ready")
		age := time.Since(c.LastTransitionTime.Time).Round(100 * time.Millisecond)
		fmt.Println(c.Status, c.Reason, "changed:", changed, "in this status for:", age)
		time.Sleep(200 * time.Millisecond)
	}
	set(metav1.ConditionFalse, "Progressing")
	set(metav1.ConditionFalse, "Progressing")
	set(metav1.ConditionFalse, "ApplyFailed")
	set(metav1.ConditionTrue, "AllReplicasReady")
	fmt.Println(len(conditions), meta.IsStatusConditionTrue(conditions, "Ready"))
}
```

```text
False Progressing changed: true in this status for: 0s
False Progressing changed: false in this status for: 200ms
False ApplyFailed changed: true in this status for: 400ms
True AllReplicasReady changed: true in this status for: 0s
1 true
```

## When to use it and when not

| What to report | Where |
|---|---|
| the current state people and programs rely on | a condition in `status` |
| what happened and when | an event |
| details for the operator's developer | the log |
| error counts and pass duration | metrics |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | conditions, observedGeneration, events |
| [2. Advanced](advanced.en.md) | the set of conditions, patching the status, whether to retry |
| [3. Expert](expert.en.md) | fields and limits, two event APIs, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes-operators 07-status-and-events level 5` |
| 6. Tests | not created yet — `/learn kubernetes-operators 07-status-and-events level 6` |

## Related materials

- [The first operator](../04-first-operator/overview.en.md)
- [Reconcile patterns](../05-reconcile-patterns/overview.en.md)
- [Observability in Kubernetes](../../../kubernetes/modules/16-observability/overview.en.md)
- [08 · RBAC and security (Kubernetes operators)](../08-rbac-and-security/overview.en.md)
- [09 · Testing operators (Kubernetes operators)](../09-testing/overview.en.md)
