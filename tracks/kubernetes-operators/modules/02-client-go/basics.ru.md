---
title: "02 · client-go: базовая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: basics
slug: 02-client-go
part: 1
tags: [kubernetes, client-go, informer, workqueue, controller, golang]
versions: "client-go 0.38, Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# 02 · client-go: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-api-and-controllers/basics.ru.md), [context](../../../golang/modules/10-synchronization-and-context/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Оператору «Лавки чая» нужно читать объекты кластера и узнавать об их изменениях. Опрашивать API в цикле дорого и медленно. К концу модуля читатель умеет:

- работать с объектами через типизированный клиент;
- получать изменения через watch;
- пользоваться informer и очередью задач.

## Модель: подписка и список дел

```mermaid
flowchart LR
  API["API server"] -->|"list + watch"| I["informer"]
  I --> C["local cache"]
  I -->|"event: key"| Q["work queue"]
  Q --> R["reconcile(key)"]
  R -->|"read"| C
  R -->|"write"| API
```

**Informer** получает полный список, затем поток изменений, и поддерживает копию объектов в памяти. **Очередь** хранит ключи объектов, которые надо обработать.

## Подготовка

Нужны Go 1.27 и API-сервер: envtest из [модуля 01](../01-api-and-controllers/basics.ru.md) или кластер kind. Путь к нему задаёт переменная `KUBECONFIG`.

```bash
go mod init learn && go get k8s.io/client-go@v0.38 k8s.io/api@v0.38 k8s.io/apimachinery@v0.38
```

Версия client-go `0.38` соответствует Kubernetes 1.38.

## Клиент

```go
package main

import (
	"context"
	"fmt"
	"log"
	"os"

	corev1 "k8s.io/api/core/v1"
	apierrors "k8s.io/apimachinery/pkg/api/errors"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/client-go/kubernetes"
	"k8s.io/client-go/tools/clientcmd"
)

func main() {
	ctx := context.Background()
	config, err := clientcmd.BuildConfigFromFlags("", os.Getenv("KUBECONFIG"))
	if err != nil {
		log.Fatal(err)
	}
	client, err := kubernetes.NewForConfig(config)
	if err != nil {
		log.Fatal(err)
	}
	maps := client.CoreV1().ConfigMaps("default")
	maps.DeleteCollection(ctx, metav1.DeleteOptions{}, metav1.ListOptions{LabelSelector: "app=tea-basic"})

	for _, name := range []string{"tea-green", "tea-black"} {
		_, err := maps.Create(ctx, &corev1.ConfigMap{
			ObjectMeta: metav1.ObjectMeta{Name: name, Labels: map[string]string{"app": "tea-basic"}},
			Data:       map[string]string{"stock": "10"},
		}, metav1.CreateOptions{})
		if err != nil {
			log.Fatal(err)
		}
	}

	list, err := maps.List(ctx, metav1.ListOptions{LabelSelector: "app=tea-basic"})
	if err != nil {
		log.Fatal(err)
	}
	for _, item := range list.Items {
		fmt.Println(item.Name, item.Data["stock"], item.ResourceVersion != "")
	}

	_, err = maps.Get(ctx, "tea-puer", metav1.GetOptions{})
	fmt.Println(apierrors.IsNotFound(err), err)
	_, err = maps.Create(ctx, &corev1.ConfigMap{ObjectMeta: metav1.ObjectMeta{Name: "tea-green"}}, metav1.CreateOptions{})
	fmt.Println(apierrors.IsAlreadyExists(err))
}
```

```text
tea-black 10 true
tea-green 10 true
true configmaps "tea-puer" not found
true
```

Разбор:

- `clientcmd.BuildConfigFromFlags` читает kubeconfig.
- `CoreV1().ConfigMaps("default")` — группа, версия, ресурс, namespace.
- Все вызовы принимают `context`.
- `IsNotFound` и `IsAlreadyExists` — нормальные ситуации контроллера.

## Watch

```go
package main

import (
	"context"
	"fmt"
	"log"
	"os"
	"time"

	corev1 "k8s.io/api/core/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/client-go/kubernetes"
	"k8s.io/client-go/tools/clientcmd"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 10*time.Second)
	defer cancel()
	config, err := clientcmd.BuildConfigFromFlags("", os.Getenv("KUBECONFIG"))
	if err != nil {
		log.Fatal(err)
	}
	maps := kubernetes.NewForConfigOrDie(config).CoreV1().ConfigMaps("default")
	maps.Delete(ctx, "watched", metav1.DeleteOptions{})

	watcher, err := maps.Watch(ctx, metav1.ListOptions{FieldSelector: "metadata.name=watched"})
	if err != nil {
		log.Fatal(err)
	}
	defer watcher.Stop()

	cm, _ := maps.Create(ctx, &corev1.ConfigMap{ObjectMeta: metav1.ObjectMeta{Name: "watched"},
		Data: map[string]string{"v": "1"}}, metav1.CreateOptions{})
	cm.Data["v"] = "2"
	maps.Update(ctx, cm, metav1.UpdateOptions{})
	maps.Delete(ctx, "watched", metav1.DeleteOptions{})

	for range 3 {
		event := <-watcher.ResultChan()
		object := event.Object.(*corev1.ConfigMap)
		fmt.Println(event.Type, object.Name, object.Data["v"])
	}
}
```

```text
ADDED watched 1
MODIFIED watched 2
DELETED watched 2
```

Сервер прислал три события по порядку. Соединение watch может оборваться в любой момент, и восстанавливать его с правильной версии вручную хлопотно — это делает informer.

## Informer

```go
package main

import (
	"context"
	"fmt"
	"log"
	"os"
	"time"

	corev1 "k8s.io/api/core/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/labels"
	"k8s.io/client-go/informers"
	"k8s.io/client-go/kubernetes"
	"k8s.io/client-go/tools/cache"
	"k8s.io/client-go/tools/clientcmd"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 30*time.Second)
	defer cancel()
	config, err := clientcmd.BuildConfigFromFlags("", os.Getenv("KUBECONFIG"))
	if err != nil {
		log.Fatal(err)
	}
	client := kubernetes.NewForConfigOrDie(config)
	api := client.CoreV1().ConfigMaps("default")
	selector := metav1.ListOptions{LabelSelector: "app=tea-informer"}
	api.DeleteCollection(ctx, metav1.DeleteOptions{}, selector)
	create := func(name string) {
		api.Create(ctx, &corev1.ConfigMap{ObjectMeta: metav1.ObjectMeta{Name: name,
			Labels: map[string]string{"app": "tea-informer"}}}, metav1.CreateOptions{})
	}
	create("before")

	factory := informers.NewSharedInformerFactoryWithOptions(client, 0,
		informers.WithNamespace("default"),
		informers.WithTweakListOptions(func(o *metav1.ListOptions) { o.LabelSelector = selector.LabelSelector }))
	informer := factory.Core().V1().ConfigMaps()

	seen := make(chan string, 10)
	informer.Informer().AddEventHandler(cache.ResourceEventHandlerFuncs{
		AddFunc:    func(obj any) { seen <- "add " + obj.(*corev1.ConfigMap).Name },
		DeleteFunc: func(obj any) { seen <- "delete " + obj.(*corev1.ConfigMap).Name },
	})
	factory.Start(ctx.Done())
	factory.WaitForCacheSync(ctx.Done())
	fmt.Println(<-seen)

	create("after")
	fmt.Println(<-seen)

	// reads go to the local cache, not to the API server
	cached, _ := informer.Lister().ConfigMaps("default").List(labels.Everything())
	fmt.Println("in cache:", len(cached))

	api.Delete(ctx, "before", metav1.DeleteOptions{})
	fmt.Println(<-seen)
}
```

```text
add before
add after
in cache: 2
delete before
```

Разбор:

- Первый `add` пришёл для уже существовавшего объекта: informer начинает со списка.
- `WaitForCacheSync` ждёт, пока кэш заполнится.
- `Lister` читает из памяти и не нагружает сервер.
- Кэш может чуть отставать от сервера.

## Очередь задач

```go
package main

import (
	"errors"
	"fmt"

	"k8s.io/client-go/util/workqueue"
)

func main() {
	queue := workqueue.NewTypedRateLimitingQueue(workqueue.DefaultTypedControllerRateLimiter[string]())
	queue.Add("default/shop")
	queue.Add("default/shop")
	queue.Add("default/shop")
	queue.Add("default/other")
	fmt.Println("queued:", queue.Len())

	attempts := 0
	reconcile := func(key string) error {
		if key == "default/shop" {
			attempts++
			if attempts < 3 {
				return errors.New("not ready")
			}
		}
		return nil
	}

	for done := 0; done < 2; {
		key, shutdown := queue.Get()
		if shutdown {
			return
		}
		if err := reconcile(key); err != nil {
			fmt.Println("retry", key, "after", err)
			queue.AddRateLimited(key) // exponential delay
		} else {
			fmt.Println("done", key, "requeues:", queue.NumRequeues(key))
			queue.Forget(key)
			done++
		}
		queue.Done(key)
	}
	queue.ShutDown()
}
```

```text
queued: 2
retry default/shop after not ready
done default/other requeues: 0
retry default/shop after not ready
done default/shop requeues: 2
```

Разбор:

- Три добавления одного ключа стали одной задачей.
- `AddRateLimited` возвращает ключ с растущей задержкой.
- `Forget` сбрасывает счётчик после успеха.
- `Done` обязателен после каждого `Get`.

## Когда использовать

**Informer нужен** долгоживущему процессу, который реагирует на изменения.

**Не нужен** разовой утилите: достаточно `List`.

| Способ | Нагрузка на сервер | Пропуски |
|---|---|---|
| опрос `List` | высокая | возможны промежуточные |
| `Watch` вручную | низкая | обрывы обрабатывать самим |
| informer | низкая, общий кэш | переподключение встроено |

## Попробуйте сами

<details>
<summary>Уберите `maps.Delete` в конце примера watch. Сколько событий придёт?</summary>


Два: `ADDED` и `MODIFIED`; цикл на три итерации зависнет в ожидании третьего.


</details>

<details>
<summary>Что будет, если не вызвать `queue.Done`?</summary>


Ключ останется в обработке: повторное добавление отложится и он не выдастся снова.


</details>

## Ошибки новичка

- ❌ Изменять объект из кэша → ✅ `DeepCopy`.
- ❌ Читать кэш до `WaitForCacheSync` → ✅ дождаться.
- ❌ Делать работу в обработчике событий → ✅ класть ключ в очередь.
- ❌ Считать `AlreadyExists` аварией → ✅ это нормально.

## Итоги

- Клиент — вызовы API, informer — кэш и события.
- Очередь отделяет события от обработки.
- Ключ вместо объекта заставляет читать актуальное состояние.

**Дальше:** пока оператор работает только со встроенными объектами. Свой тип `Shop` описывают в CRD — [модуль 03](../03-custom-resources/overview.ru.md).

## Связанные материалы

- [API и цикл согласования](../01-api-and-controllers/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [Горутины и каналы](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)

## Источники

- [client-go](https://pkg.go.dev/k8s.io/client-go)
- [Informers](https://pkg.go.dev/k8s.io/client-go/informers)
- [workqueue](https://pkg.go.dev/k8s.io/client-go/util/workqueue)
