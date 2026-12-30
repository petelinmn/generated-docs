---
title: "02 · client-go: продвинутая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: advanced
slug: 02-client-go
part: 1
tags: [kubernetes, client-go, informer, workqueue, controller, golang]
versions: "client-go 0.38, Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# 02 · client-go: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## Контроллер из частей

Все части вместе: для каждой «страницы товара» контроллер держит дочерний объект.

```go
package main

import (
	"context"
	"fmt"
	"log"
	"os"
	"strings"
	"time"

	corev1 "k8s.io/api/core/v1"
	apierrors "k8s.io/apimachinery/pkg/api/errors"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/client-go/informers"
	"k8s.io/client-go/kubernetes"
	"k8s.io/client-go/tools/cache"
	"k8s.io/client-go/tools/clientcmd"
	"k8s.io/client-go/util/workqueue"
)

const label = "app=tea-controller"

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 30*time.Second)
	defer cancel()
	config, err := clientcmd.BuildConfigFromFlags("", os.Getenv("KUBECONFIG"))
	if err != nil {
		log.Fatal(err)
	}
	client := kubernetes.NewForConfigOrDie(config)
	api := client.CoreV1().ConfigMaps("default")
	api.DeleteCollection(ctx, metav1.DeleteOptions{}, metav1.ListOptions{LabelSelector: label})

	factory := informers.NewSharedInformerFactoryWithOptions(client, 0,
		informers.WithNamespace("default"),
		informers.WithTweakListOptions(func(o *metav1.ListOptions) { o.LabelSelector = label }))
	informer := factory.Core().V1().ConfigMaps()
	lister := informer.Lister().ConfigMaps("default")

	queue := workqueue.NewTypedRateLimitingQueue(workqueue.DefaultTypedControllerRateLimiter[string]())
	enqueue := func(obj any) { // a child maps back to its parent
		if d, ok := obj.(cache.DeletedFinalStateUnknown); ok {
			obj = d.Obj
		}
		queue.Add(strings.TrimSuffix(obj.(*corev1.ConfigMap).Name, "-page"))
	}
	informer.Informer().AddEventHandler(cache.ResourceEventHandlerFuncs{
		AddFunc:    enqueue,
		UpdateFunc: func(_, obj any) { enqueue(obj) },
		DeleteFunc: enqueue,
	})
	factory.Start(ctx.Done())
	factory.WaitForCacheSync(ctx.Done())

	created := make(chan string, 10)
	reconcile := func(name string) error {
		parent, err := lister.Get(name)
		if apierrors.IsNotFound(err) {
			return nil // nothing to do for a deleted parent
		} else if err != nil {
			return err
		}
		if _, err := lister.Get(name + "-page"); err == nil {
			return nil
		}
		_, err = api.Create(ctx, &corev1.ConfigMap{
			ObjectMeta: metav1.ObjectMeta{Name: name + "-page", Labels: parent.Labels},
			Data:       map[string]string{"title": parent.Data["title"]},
		}, metav1.CreateOptions{})
		if apierrors.IsAlreadyExists(err) {
			return nil // the cache was behind
		}
		if err == nil {
			created <- name + "-page"
		}
		return err
	}
	go func() {
		for {
			key, shutdown := queue.Get()
			if shutdown {
				return
			}
			if err := reconcile(key); err != nil {
				queue.AddRateLimited(key)
			} else {
				queue.Forget(key)
			}
			queue.Done(key)
		}
	}()
	defer queue.ShutDown()

	api.Create(ctx, &corev1.ConfigMap{
		ObjectMeta: metav1.ObjectMeta{Name: "sencha", Labels: map[string]string{"app": "tea-controller"}},
		Data:       map[string]string{"title": "Sencha"},
	}, metav1.CreateOptions{})
	fmt.Println("created", <-created)

	api.Delete(ctx, "sencha-page", metav1.DeleteOptions{})
	fmt.Println("created again", <-created)
}
```

```text
created sencha-page
created again sencha-page
```

- События родителя и ребёнка приводят к одному ключу.
- `reconcile` читает актуальное состояние и идемпотентен.
- Удалённый вручную ребёнок восстановлен.
- `DeletedFinalStateUnknown` приходит, когда удаление было пропущено из-за разрыва.

В настоящем операторе связь с родителем задают через `ownerReferences`, а не через суффикс имени.

## Конфликты обновления

```go
package main

import (
	"context"
	"fmt"
	"log"
	"os"
	"sync"

	corev1 "k8s.io/api/core/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/client-go/kubernetes"
	"k8s.io/client-go/tools/clientcmd"
	"k8s.io/client-go/util/retry"
)

func main() {
	ctx := context.Background()
	config, err := clientcmd.BuildConfigFromFlags("", os.Getenv("KUBECONFIG"))
	if err != nil {
		log.Fatal(err)
	}
	api := kubernetes.NewForConfigOrDie(config).CoreV1().ConfigMaps("default")
	api.Delete(ctx, "counter", metav1.DeleteOptions{})
	api.Create(ctx, &corev1.ConfigMap{ObjectMeta: metav1.ObjectMeta{Name: "counter"},
		Data: map[string]string{"n": ""}}, metav1.CreateOptions{})

	var wg sync.WaitGroup
	for range 4 {
		wg.Go(func() {
			err := retry.RetryOnConflict(retry.DefaultRetry, func() error {
				cm, err := api.Get(ctx, "counter", metav1.GetOptions{}) // read inside the loop
				if err != nil {
					return err
				}
				cm.Data["n"] += "+"
				_, err = api.Update(ctx, cm, metav1.UpdateOptions{})
				return err
			})
			if err != nil {
				log.Fatal(err)
			}
		})
	}
	wg.Wait()
	cm, _ := api.Get(ctx, "counter", metav1.GetOptions{})
	fmt.Println(cm.Data["n"])
}
```

```text
++++
```

Объект читают **внутри** функции: повтор со старой копией снова получит конфликт.

## Dynamic-клиент

```go
package main

import (
	"context"
	"fmt"
	"log"
	"os"

	"k8s.io/apimachinery/pkg/apis/meta/v1/unstructured"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime/schema"
	"k8s.io/client-go/dynamic"
	"k8s.io/client-go/tools/clientcmd"
)

func main() {
	ctx := context.Background()
	config, err := clientcmd.BuildConfigFromFlags("", os.Getenv("KUBECONFIG"))
	if err != nil {
		log.Fatal(err)
	}
	resource := schema.GroupVersionResource{Version: "v1", Resource: "namespaces"}
	list, err := dynamic.NewForConfigOrDie(config).Resource(resource).List(ctx, metav1.ListOptions{})
	if err != nil {
		log.Fatal(err)
	}
	for _, item := range list.Items {
		phase, _, _ := unstructured.NestedString(item.Object, "status", "phase")
		if item.GetName() == "default" {
			fmt.Println(item.GetKind(), item.GetName(), phase)
		}
	}
}
```

```text
Namespace default Active
```

Он работает с любым ресурсом без сгенерированных типов: объект — это `map`. Цена — отсутствие проверки типов.

## fake-клиент для тестов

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

- Функции принимают интерфейс `kubernetes.Interface`.
- `Actions` показывает выполненные вызовы.
- fake не проверяет схему, не запускает admission и лишь частично повторяет поведение сервера; для этого нужен envtest.

## Нагрузка на API

`rest.Config.QPS` и `Burst` ограничивают клиента. Фильтры по namespace и меткам уменьшают кэш: informer без фильтра по Secret на большом кластере держит в памяти все секреты.

## Связанные материалы

- [API и цикл согласования](../01-api-and-controllers/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [Горутины и каналы](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)

## Источники

- [retry](https://pkg.go.dev/k8s.io/client-go/util/retry)
- [dynamic](https://pkg.go.dev/k8s.io/client-go/dynamic)
- [fake](https://pkg.go.dev/k8s.io/client-go/kubernetes/fake)
