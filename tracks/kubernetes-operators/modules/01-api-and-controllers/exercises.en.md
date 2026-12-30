---
title: "Exercises: 01 · The API and the reconciliation loop"
lang: en
track: kubernetes-operators
kind: module
doc: exercises
slug: 01-api-and-controllers
part: 1
tags: [kubernetes, operator, controller, reconciliation, kubernetes-api]
versions: "Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# Exercises: 01 · The API and the reconciliation loop

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A reconciliation plan

**Task:** a function takes desired and actual objects (name → version) and returns what to create, update and delete.

<details>
<summary>Hint</summary>


Two passes and sorting the keys.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"maps"
	"slices"
)

// plan compares desired and actual objects by name and version.
func plan(desired, actual map[string]string) (create, update, remove []string) {
	for _, name := range slices.Sorted(maps.Keys(desired)) {
		current, ok := actual[name]
		switch {
		case !ok:
			create = append(create, name)
		case current != desired[name]:
			update = append(update, name)
		}
	}
	for _, name := range slices.Sorted(maps.Keys(actual)) {
		if _, ok := desired[name]; !ok {
			remove = append(remove, name)
		}
	}
	return create, update, remove
}

func main() {
	desired := map[string]string{"web": "v2", "api": "v1"}
	actual := map[string]string{"web": "v1", "old": "v1"}
	fmt.Println(plan(desired, actual))
	fmt.Println(plan(desired, desired))
}
```

```text
[api] [web] [old]
[] [] []
```


</details>

## 2. Is the status stale

**Task:** print `generation` and `observedGeneration` of a Deployment with one `kubectl` command.

<details>
<summary>Hint</summary>


`-o jsonpath`.


</details>

<details>
<summary>Solution</summary>


```bash
kubectl get deployment shop -o jsonpath='{.metadata.generation} {.status.observedGeneration}{"\n"}'
```

If the numbers differ, the controller has not processed the change yet.


</details>

## 3. A stuck object

**Task:** an object is not deleted. How to find the reason?

<details>
<summary>Hint</summary>


Look at `metadata`.


</details>

<details>
<summary>Solution</summary>


`kubectl get <type> <name> -o yaml`: if there are `deletionTimestamp` and `finalizers`, the controller named by the finalizer is awaited. Remove a finalizer by hand only knowing which cleanup will not happen.


</details>

## 4. Whose field

**Task:** find out who set the fields of an object.

<details>
<summary>Hint</summary>


`managedFields` are hidden by default.


</details>

<details>
<summary>Solution</summary>


```bash
kubectl get configmap owned -o yaml --show-managed-fields
```


</details>
