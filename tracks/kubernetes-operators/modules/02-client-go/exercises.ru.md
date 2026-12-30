---
title: "Упражнения: 02 · client-go"
lang: ru
track: kubernetes-operators
kind: module
doc: exercises
slug: 02-client-go
part: 1
tags: [kubernetes, client-go, informer, workqueue, controller, golang]
versions: "client-go 0.38, Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# Упражнения: 02 · client-go

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Нужен API-сервер.

## 1. Счётчик объектов

**Задача:** выведите число ConfigMap в каждом namespace.

<details>
<summary>Подсказка</summary>


`ConfigMaps("")` означает все namespace.


</details>

<details>
<summary>Решение</summary>


```go
list, err := client.CoreV1().ConfigMaps("").List(ctx, metav1.ListOptions{})
if err != nil {
	return err
}
counts := map[string]int{}
for _, item := range list.Items {
	counts[item.Namespace]++
}
```


</details>

## 2. Создать или обновить

**Задача:** функция приводит ConfigMap к заданным данным.

<details>
<summary>Подсказка</summary>


`Get`, при `IsNotFound` — `Create`, иначе `Update` внутри `RetryOnConflict`.


</details>

<details>
<summary>Решение</summary>


```go
func apply(ctx context.Context, api typedcorev1.ConfigMapInterface, desired *corev1.ConfigMap) error {
	return retry.RetryOnConflict(retry.DefaultRetry, func() error {
		current, err := api.Get(ctx, desired.Name, metav1.GetOptions{})
		if apierrors.IsNotFound(err) {
			_, err = api.Create(ctx, desired, metav1.CreateOptions{})
			return err
		}
		if err != nil {
			return err
		}
		current.Data = desired.Data
		_, err = api.Update(ctx, current, metav1.UpdateOptions{})
		return err
	})
}
```


</details>

## 3. Только изменения spec

**Задача:** в `UpdateFunc` отсеивайте события без изменения желаемого состояния.

<details>
<summary>Подсказка</summary>


`generation` растёт только у ресурсов, поддерживающих его.


</details>

<details>
<summary>Решение</summary>


```go
UpdateFunc: func(old, obj any) {
	before, after := old.(*appsv1.Deployment), obj.(*appsv1.Deployment)
	if before.Generation != after.Generation {
		enqueue(after)
	}
},
```


</details>

## 4. Тест на fake-клиенте

**Задача:** проверьте, что повторный `ensure` возвращает «уже существует».

<details>
<summary>Подсказка</summary>


`fake.NewClientset` и `apierrors.IsAlreadyExists`.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"context"
	"fmt"

	corev1 "k8s.io/api/core/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/client-go/kubernetes"
	"k8s.io/client-go/kubernetes/fake"
)

func ensure(ctx context.Context, client kubernetes.Interface, name string) error {
	_, err := client.CoreV1().ConfigMaps("default").Create(ctx,
		&corev1.ConfigMap{ObjectMeta: metav1.ObjectMeta{Name: name}}, metav1.CreateOptions{})
	return err
}

func main() {
	client := fake.NewClientset() // objects live in memory
	fmt.Println(ensure(context.Background(), client, "a"))
	fmt.Println(ensure(context.Background(), client, "a"))
	for _, action := range client.Actions() {
		fmt.Println(action.GetVerb(), action.GetResource().Resource)
	}
}
```

```text
<nil>
configmaps "a" already exists
create configmaps
create configmaps
```


</details>
