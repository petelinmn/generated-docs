---
title: "Упражнения: 09 · Тестирование операторов"
lang: ru
track: kubernetes-operators
kind: module
doc: exercises
slug: 09-testing
part: 2
tags: [kubernetes, operator, testing, envtest, fake-client]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Упражнения: 09 · Тестирование операторов

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Повторный проход

**Задача:** напишите тест с подставным клиентом: второй `Reconcile` не меняет Deployment.

<details>
<summary>Подсказка</summary>


Сравните `ResourceVersion` до и после.


</details>

<details>
<summary>Решение</summary>


```go
package controller

import (
	"context"
	"testing"

	appsv1 "k8s.io/api/apps/v1"
	"k8s.io/client-go/tools/events"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client/fake"

	shopv1 "example.com/teashop/api/v1"
)

func TestSecondPassChangesNothing(t *testing.T) {
	ctx := context.Background()
	scheme := newScheme(t)
	c := fake.NewClientBuilder().
		WithScheme(scheme).
		WithObjects(newShop("tea-shop:1.0", 3)).
		WithStatusSubresource(&shopv1.TeaShop{}).
		Build()
	r := &TeaShopReconciler{Client: c, Scheme: scheme, Recorder: events.NewFakeRecorder(10)}

	var versions [2]string
	for i := range versions {
		if _, err := r.Reconcile(ctx, ctrl.Request{NamespacedName: key}); err != nil {
			t.Fatal(err)
		}
		var dep appsv1.Deployment
		if err := c.Get(ctx, key, &dep); err != nil {
			t.Fatal(err)
		}
		versions[i] = dep.ResourceVersion
	}
	if versions[0] != versions[1] {
		t.Errorf("the deployment was rewritten: %v", versions)
	}
}
```

```bash
go test ./internal/controller -run TestSecondPass -v
```

```text
--- PASS: TestSecondPassChangesNothing
PASS
ok  	example.com/teashop/internal/controller
```


</details>

## 2. Сбой записи статуса

**Задача:** запись статуса один раз завершается ошибкой. Какой итог должен быть после второго прохода и как это проверить?

<details>
<summary>Подсказка</summary>


В `interceptor.Funcs` есть функция `SubResourcePatch`.


</details>

<details>
<summary>Решение</summary>


Первый проход возвращает ошибку, второй записывает условие. В перехватчике завести счётчик: на первом вызове `SubResourcePatch` вернуть ошибку, дальше вызывать `c.SubResource(subResourceName).Patch(…)`. Проверить, что первый `Reconcile` вернул ошибку, второй — нет, а в статусе есть `Ready`.


</details>

## 3. Уровень теста

**Задача:** выберите уровень: а) причина `InvalidImage` для тега `latest`; б) оператор замечает удалённый Deployment и создаёт его заново; в) образ запускается не от root.

<details>
<summary>Решение</summary>


а) тест функции или подставной клиент; б) envtest: важно, что `Owns` заметил удаление; в) кластер kind с профилем `restricted`: пользователя контейнера проверяет узел.


</details>
