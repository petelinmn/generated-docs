---
title: "11 · Delivery"
lang: en
track: go-microservices
kind: module
doc: overview
slug: 11-delivery
part: 3
levels: [1, 2, 3, 4]
tags: [go, microservices, deployment, docker, kubernetes, canary-release]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 11 · Delivery

🌐 [Русский](overview.ru.md) · **English**

> A Go program is one file. The image comes out small, and the main work is releasing new versions so that customers do not notice.

## In brief

The module leads the order service from `go build` to a gradual release in Kubernetes.

## Key ideas

- The image: one file, no shell, an ordinary user.
- One image goes through all environments, settings differ.
- "Alive" and "ready" are different questions.
- A stop is part of a release: first out of balancing, then finish.
- A new version is first seen by a few.

## Minimal example

The share of customers for whom the new price is on:

```go
package main

import (
	"fmt"
	"hash/fnv"
)

// InCanary sends a constant share of customers to the new version: one customer always sees the same.
func InCanary(feature, customer string, percent uint32) bool {
	h := fnv.New32a()
	h.Write([]byte(feature + ":" + customer))
	return h.Sum32()%100 < percent
}

func main() {
	for _, percent := range []uint32{5, 25, 100} {
		count, left := 0, 0
		for id := range 10_000 {
			customer := fmt.Sprint("customer-", id)
			if InCanary("new-price", customer, percent) {
				count++
			} else if InCanary("new-price", customer, percent/5) {
				left++
			}
		}
		fmt.Printf("%d%% → %d customers, lost the feature: %d\n", percent, count, left)
	}
}
```

```text
5% → 512 customers, lost the feature: 0
25% → 2511 customers, lost the feature: 0
100% → 10000 customers, lost the feature: 0
```

One and the same customer always sees the same, and nobody loses the new as the share grows.

## When to use it and when not

| Case | Decision |
|---|---|
| several services and teams | Kubernetes |
| one or two services | cloud running of containers (Cloud Run and the like) |
| one machine | systemd or Docker Compose |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a small image, running, a manifest |
| [2. Advanced](advanced.en.md) | health checks, stopping in Kubernetes, database changes |
| [3. Expert](expert.en.md) | a canary, flags, memory and processors, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-microservices 11-delivery level 5` |
| 6. Tests | not created yet — `/learn go-microservices 11-delivery level 6` |

## Related materials

- [The service skeleton](../01-service-skeleton/overview.en.md)
- [Testing](../10-testing/overview.en.md)
- [Docker](../../../docker/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
