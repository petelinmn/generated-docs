---
title: "Упражнения: 11 · Производительность и отказоустойчивость"
lang: ru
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

# Упражнения: 11 · Производительность и отказоустойчивость

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Магазины одного секрета

**Задача:** при изменении `Secret` нужно обработать все магазины, которые на него ссылаются полем `spec.secretName`. Как найти их быстро?

<details>
<summary>Подсказка</summary>


Индекс и функция `EnqueueRequestsFromMapFunc`.


</details>

<details>
<summary>Решение</summary>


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

Без индекса каждое изменение любого `Secret` перебирало бы все магазины.


</details>

## 2. Расчёт потоков

**Задача:** 3000 магазинов, проход ждёт внешнюю службу 200 мс, после перезапуска всё нужно обработать за минуту. Сколько потоков нужно и что проверить?

<details>
<summary>Решение</summary>


3000 × 0,2 с = 600 с работы; за 60 с — не меньше 10 потоков, с запасом 15. Служба получит до 75 запросов в секунду (15 / 0,2): проверить, что она это выдержит, и поставить ограничитель.


</details>

## 3. Две минуты простоя

**Задача:** при обновлении узла магазины не обрабатывались две минуты, хотя реплика одна и образ маленький. Предложите улучшения.

<details>
<summary>Подсказка</summary>


Из чего складывается время: запуск Pod, аренда, заполнение кэша.


</details>

<details>
<summary>Решение</summary>


Держать две реплики на разных узлах с `PodDisruptionBudget`; включить `LeaderElectionReleaseOnCancel`, чтобы не ждать 15 секунд; включить `EnableWarmup`, чтобы запасная реплика заполнила кэш заранее; урезать кэш отбором.


</details>
