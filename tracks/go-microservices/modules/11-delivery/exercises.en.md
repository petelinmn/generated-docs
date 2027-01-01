---
title: "Exercises: 11 · Delivery"
lang: en
track: go-microservices
kind: module
doc: exercises
slug: 11-delivery
part: 3
tags: [go, microservices, deployment, docker, kubernetes, canary-release]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Exercises: 11 · Delivery

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Stop numbers

**Task:** by the pause, the term of `Shutdown`, the term of the pod and the longest request, name the configuration errors.

<details>
<summary>Hint</summary>


Three independent checks.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"time"
)

type Timing struct {
	PreStop, Shutdown, Grace, LongestRequest time.Duration
}

func (t Timing) Problems() []string {
	var problems []string
	if t.PreStop == 0 {
		problems = append(problems, "no pause: requests still come to a stopping pod")
	}
	if t.PreStop+t.Shutdown >= t.Grace {
		problems = append(problems, "the system kills the pod before Shutdown ends")
	}
	if t.LongestRequest > t.Shutdown {
		problems = append(problems, "long requests will be cut off")
	}
	return problems
}

func main() {
	fmt.Printf("%q\n", Timing{0, 30 * time.Second, 30 * time.Second, 40 * time.Second}.Problems())
	fmt.Printf("%q\n", Timing{5 * time.Second, 25 * time.Second, 35 * time.Second, 20 * time.Second}.Problems())
}
```

```text
["no pause: requests still come to a stopping pod" "the system kills the pod before Shutdown ends" "long requests will be cut off"]
[]
```

Such a check is put into a test next to the manifest: someone increases a request timeout and forgets about the term of the pod.


</details>

## 2. Split a column

**Task:** `orders` has a column `address` as one string. `city` and `street` are needed. Make a plan without downtime.

<details>
<summary>Hint</summary>


What does the old version see after each step?


</details>

<details>
<summary>Solution</summary>

1. A migration: add `city`, `street`, both `NULL`.
2. A release: write to all three, read `address`.
3. A job: fill old rows in portions of 1000. What could not be parsed goes to a separate list.
4. A release: read the new ones, the old one on `NULL`.
5. Make sure that there is no `NULL` left. A release: write only the new ones.
6. In a week: remove `address`.

Before step 5 a rollback is safe: `address` is always filled.

</details>

## 3. Errors at every release

**Task:** during an update about 1% of requests get 502 for several seconds. The code handles `SIGTERM` and calls `Shutdown`. Where to look?

<details>
<summary>Hint</summary>


Compare the moment of `SIGTERM` and the moment when the load balancer learned about the leaving.


</details>

<details>
<summary>Solution</summary>

1. There is no pause: the service closed the port, and requests still come. Add `preStop: sleep: 5`.
2. The new pod is declared ready too early: there is no `readinessProbe` or it answers before the warm-up.
3. The load balancer in front of the cluster keeps a connection longer than the server: the server's `IdleTimeout` must be bigger than the balancer's.

The check: a constant load during `kubectl rollout restart`, the number of errors is zero.

</details>
