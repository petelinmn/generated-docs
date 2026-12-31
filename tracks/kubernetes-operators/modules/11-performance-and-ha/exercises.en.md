---
title: "Exercises: 11 · Performance and high availability"
lang: en
track: kubernetes-operators
kind: module
doc: exercises
slug: 11-performance-and-ha
part: 3
tags: [kubernetes, operator, performance, caching, leader-election]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Exercises: 11 · Performance and high availability

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Shops of one secret

**Task:** when a `Secret` changes, all shops that refer to it in `spec.secretName` must be processed. How to find them quickly?

<details>
<summary>Hint</summary>


An index and the `EnqueueRequestsFromMapFunc` function.


</details>

<details>
<summary>Solution</summary>


```go
mgr.GetFieldIndexer().IndexField(ctx, &shopv1.TeaShop{}, "spec.secretName", func(o client.Object) []string {
	return []string{o.(*shopv1.TeaShop).Spec.SecretName}
})

Watches(&corev1.Secret{}, handler.EnqueueRequestsFromMapFunc(func(ctx context.Context, o client.Object) []reconcile.Request {
	var shops shopv1.TeaShopList
	if err := r.List(ctx, &shops, client.InNamespace(o.GetNamespace()),
		client.MatchingFields{"spec.secretName": o.GetName()}); err != nil {
		return nil
	}
	var requests []reconcile.Request
	for _, shop := range shops.Items {
		requests = append(requests, reconcile.Request{NamespacedName: client.ObjectKeyFromObject(&shop)})
	}
	return requests
}))
```

Without the index every change of any `Secret` would go through all shops.


</details>

## 2. Counting workers

**Task:** 3000 shops, a pass waits 200 ms for an external service, and after a restart everything must be processed within a minute. How many workers are needed and what to check?

<details>
<summary>Solution</summary>


3000 × 0.2 s = 600 s of work; in 60 s that takes at least 10 workers, 15 with a margin. The service gets up to 75 requests per second (15 / 0.2): check that it can take that and add a limiter.


</details>

## 3. Two minutes of downtime

**Task:** during a node update shops were not processed for two minutes, although there is one replica and the image is small. Suggest improvements.

<details>
<summary>Hint</summary>


What the time consists of: starting the Pod, the lease, filling the cache.


</details>

<details>
<summary>Solution</summary>


Keep two replicas on different nodes with a `PodDisruptionBudget`; enable `LeaderElectionReleaseOnCancel` to avoid waiting 15 seconds; enable `EnableWarmup` so that the standby fills its cache in advance; trim the cache with a selection.


</details>
