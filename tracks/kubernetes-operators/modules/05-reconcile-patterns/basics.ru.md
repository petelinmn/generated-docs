---
title: "05 · Шаблоны согласования: базовая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: basics
slug: 05-reconcile-patterns
part: 2
tags: [kubernetes, operator, idempotency, optimistic-concurrency, server-side-apply]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 05 · Шаблоны согласования: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-first-operator/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Оператор из [модуля 04](../04-first-operator/basics.ru.md) работает, пока всё идёт по порядку. На деле `Reconcile` запускают по нескольку раз, оператор перезапускают посреди работы, а объекты тем временем меняют люди и другие контроллеры. К концу модуля читатель умеет:

- проверить, что повторный проход безвреден;
- обработать конфликт версий;
- понимать, когда и через сколько проход повторится.

## Модель: проход, который можно повторить

**Идемпотентность** (idempotency) — повторное выполнение даёт тот же результат, что и однократное. Проход «создай Deployment» не идемпотентен, «пусть Deployment будет таким» — идемпотентен.

```mermaid
flowchart TD
  Q[queue: default/idem] --> R[read current state]
  R --> D{differs?}
  D -->|no| E[done]
  D -->|yes| W[write]
  W -->|conflict or error| Q
```

## Подготовка

Проект `teashop` из модуля 04 с применённым CRD. Каждую программу модуля сохраните в `demo/main.go` внутри проекта и запустите `go run ./demo`; оператор при этом должен быть остановлен, чтобы не вмешивался. Если Go сообщает `updates to go.mod needed`, выполните `go mod tidy`.

## Повторный проход

`Reconcile` — обычный метод, его можно вызвать напрямую:

```go
package main

import (
	"context"
	"fmt"

	appsv1 "k8s.io/api/apps/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	clientgoscheme "k8s.io/client-go/kubernetes/scheme"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"

	shopv1 "example.com/teashop/api/v1"
	"example.com/teashop/internal/controller"
)

func main() {
	ctx := context.Background()
	scheme := runtime.NewScheme()
	must(clientgoscheme.AddToScheme(scheme))
	must(shopv1.AddToScheme(scheme))
	c, err := client.New(ctrl.GetConfigOrDie(), client.Options{Scheme: scheme})
	must(err)

	key := client.ObjectKey{Namespace: "default", Name: "idem"}
	meta := metav1.ObjectMeta{Namespace: key.Namespace, Name: key.Name}
	_ = c.Delete(ctx, &appsv1.Deployment{ObjectMeta: meta})
	_ = c.Delete(ctx, &shopv1.TeaShop{ObjectMeta: meta})
	must(c.Create(ctx, &shopv1.TeaShop{ObjectMeta: meta, Spec: shopv1.TeaShopSpec{Image: "tea-shop:1.0"}}))

	r := &controller.TeaShopReconciler{Client: c, Scheme: scheme}
	var dep appsv1.Deployment
	previous := ""
	for pass := 1; pass <= 3; pass++ {
		_, err := r.Reconcile(ctx, ctrl.Request{NamespacedName: key})
		must(err)
		must(c.Get(ctx, key, &dep))
		fmt.Println("pass", pass, "changed:", dep.ResourceVersion != previous)
		previous = dep.ResourceVersion
	}

	missing := ctrl.Request{NamespacedName: client.ObjectKey{Namespace: "default", Name: "nobody"}}
	res, err := r.Reconcile(ctx, missing)
	fmt.Println("missing object:", res.IsZero(), err)
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
pass 1 changed: true
pass 2 changed: false
pass 3 changed: false
missing object: true <nil>
```

Разбор:

- Первый проход создал Deployment: версия объекта изменилась.
- Второй и третий ничего не записали: `CreateOrUpdate` увидел, что изменений нет.
- Для удалённого объекта проход завершается успехом — повторять нечего.

Если бы здесь было `changed: true` каждый раз, оператор будил бы сам себя: запись порождает событие, событие — новый проход.

## Конфликт версий

У каждого объекта есть `resourceVersion`. Сервер принимает `Update` только для свежей версии — это **оптимистичная блокировка** (optimistic concurrency):

```go
package main

import (
	"context"
	"fmt"

	corev1 "k8s.io/api/core/v1"
	apierrors "k8s.io/apimachinery/pkg/api/errors"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/client-go/util/retry"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
)

func main() {
	ctx := context.Background()
	c, err := client.New(ctrl.GetConfigOrDie(), client.Options{})
	must(err)

	key := client.ObjectKey{Namespace: "default", Name: "counter"}
	cm := &corev1.ConfigMap{
		ObjectMeta: metav1.ObjectMeta{Namespace: key.Namespace, Name: key.Name},
		Data:       map[string]string{},
	}
	_ = c.Delete(ctx, cm.DeepCopy())
	must(c.Create(ctx, cm))

	var first, second corev1.ConfigMap
	must(c.Get(ctx, key, &first))
	must(c.Get(ctx, key, &second))

	first.Data = map[string]string{"sencha": "5"}
	must(c.Update(ctx, &first))
	second.Data = map[string]string{"assam": "2"}
	err = c.Update(ctx, &second)
	fmt.Println("stale update, conflict:", apierrors.IsConflict(err))

	must(retry.RetryOnConflict(retry.DefaultRetry, func() error {
		var fresh corev1.ConfigMap
		if err := c.Get(ctx, key, &fresh); err != nil {
			return err
		}
		fresh.Data["assam"] = "2"
		return c.Update(ctx, &fresh)
	}))
	var result corev1.ConfigMap
	must(c.Get(ctx, key, &result))
	fmt.Println(result.Data)
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
stale update, conflict: true
map[assam:2 sencha:5]
```

Вторая копия устарела после записи первой. `RetryOnConflict` повторяет функцию, и важно, что объект читается **внутри** неё: повтор со старой копией снова даст конфликт.

В контроллере часто достаточно вернуть ошибку: очередь запустит проход заново, и он прочтёт свежие данные.

## Повторы с паузой

Очередь увеличивает паузу для ключа, который снова и снова завершается ошибкой:

```go
package main

import (
	"fmt"

	"k8s.io/client-go/util/workqueue"
)

func main() {
	limiter := workqueue.DefaultTypedControllerRateLimiter[string]()
	for i := 0; i < 6; i++ {
		fmt.Print(limiter.When("default/main"), " ")
	}
	limiter.Forget("default/main")
	fmt.Println()
	fmt.Println("after Forget:", limiter.When("default/main"))
}
```

```text
5ms 10ms 20ms 40ms 80ms 160ms 
after Forget: 5ms
```

Пауза удваивается; после успеха счётчик сбрасывается.

## Когда что использовать

| Ситуация | Что вернуть |
|---|---|
| всё сделано | `ctrl.Result{}, nil` |
| сбой, надо повторить | `ctrl.Result{}, err` |
| ждём внешнее событие без уведомлений | `ctrl.Result{RequeueAfter: time.Minute}, nil` |
| повтор бессмыслен (неверный `spec`) | `reconcile.TerminalError(err)` |

## Попробуйте сами

<details>
<summary>В первой программе уберите проверку `if dep.CreationTimestamp.IsZero()` в контроллере. Изменится ли вывод?</summary>


Нет: селектор вычисляется одинаково каждый раз. Проверка защищает случай, когда правило построения меток изменится, а селектор существующего объекта менять нельзя.


</details>

<details>
<summary>Во второй программе прочитайте объект вне функции `RetryOnConflict`, а внутри только изменяйте и записывайте. Что будет?</summary>


Если копия свежая, всё пройдёт. Если устарела, все попытки дадут конфликт и вернётся ошибка.


</details>

## Ошибки новичка

- ❌ `Create` без проверки существования → ✅ `CreateOrUpdate` или apply.
- ❌ Случайное имя дочернего объекта → ✅ имя, вычисляемое из родителя.
- ❌ `time.Sleep` в `Reconcile` → ✅ `RequeueAfter`.
- ❌ Счётчики в памяти оператора → ✅ всё нужное читать из кластера.

## Итоги

- Проход должен быть повторяемым.
- Конфликт — штатный исход.
- Паузу повторов считает очередь.
- Ничего важного в памяти.

**Дальше:** что происходит с дочерними объектами и внешними ресурсами при удалении: [модуль 06](../06-ownership-and-finalizers/overview.ru.md).

## Связанные материалы

- [Первый оператор](../04-first-operator/overview.ru.md)
- [Владение и финализаторы](../06-ownership-and-finalizers/overview.ru.md)
- [client-go](../02-client-go/overview.ru.md)

## Источники

- [Kubebuilder: good practices](https://book.kubebuilder.io/reference/good-practices.html)
- [Kubernetes: resource versions](https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions)
- [retry](https://pkg.go.dev/k8s.io/client-go/util/retry)
