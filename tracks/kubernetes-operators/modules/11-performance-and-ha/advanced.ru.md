---
title: "11 · Производительность и отказоустойчивость: продвинутая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: advanced
slug: 11-performance-and-ha
part: 3
tags: [kubernetes, operator, performance, caching, leader-election]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 11 · Производительность и отказоустойчивость: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~40 мин

## Память кэша

Кэш хранит все объекты каждого типа, который хоть раз прочитали через клиент менеджера. Один `Get` для `Secret` или Pod загружает в память их все. Измерим три настройки на одном наборе `ConfigMap`:

```go
package main

import (
	"context"
	"encoding/json"
	"fmt"

	"github.com/go-logr/logr"
	corev1 "k8s.io/api/core/v1"
	"k8s.io/apimachinery/pkg/labels"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/cache"
	"sigs.k8s.io/controller-runtime/pkg/client"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"
)

func measure(name string, options cache.Options) {
	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()
	mgr, err := ctrl.NewManager(ctrl.GetConfigOrDie(), ctrl.Options{
		Logger: logr.Discard(), Metrics: metricsserver.Options{BindAddress: "0"}, Cache: options,
	})
	must(err)
	go func() { must(mgr.Start(ctx)) }()
	mgr.GetCache().WaitForCacheSync(ctx)
	var list corev1.ConfigMapList
	must(mgr.GetClient().List(ctx, &list, client.InNamespace("default")))
	data, err := json.Marshal(list.Items)
	must(err)
	fmt.Printf("%s: %d objects, %d KB\n", name, len(list.Items), (len(data)+512)/1024)
}

func main() {
	measure("everything", cache.Options{})
	measure("no managedFields", cache.Options{DefaultTransform: cache.TransformStripManagedFields()})
	measure("labelled only", cache.Options{
		DefaultTransform: cache.TransformStripManagedFields(),
		ByObject: map[client.Object]cache.ByObject{
			&corev1.ConfigMap{}: {Label: labels.SelectorFromSet(labels.Set{"load": "yes"})},
		},
	})
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
everything: 27 objects, 11 KB
no managedFields: 27 objects, 6 KB
labelled only: 20 objects, 4 KB
```

Абсолютные числа зависят от кластера, важна разница. `managedFields` — служебная запись о владельцах полей; у мелких объектов она занимает почти половину. Отбор по метке не загружает лишнее вовсе.

| Приём | Когда |
|---|---|
| `DefaultTransform: cache.TransformStripManagedFields()` | почти всегда: оператору это поле не нужно |
| `ByObject` с меткой | дочерние объекты помечены самим оператором |
| `DefaultNamespaces` | оператор одного пространства имён |
| свой `Transform` | из Pod нужны только статус и метки |
| `PartialObjectMetadata` | нужны только метаданные |
| `client.CacheOptions.DisableFor` | тип читают редко, а объектов много |

Объект, не попавший в отбор, для клиента не существует: `Get` вернёт `NotFound`, а `Create` — `AlreadyExists`.

## Что делать с долгой очередью

1. Посмотреть `workqueue_depth` и `controller_runtime_reconcile_time_seconds`: растёт очередь или сам проход.
2. Проход долгий из-за сети — добавить потоки и тайм-аут `ReconciliationTimeout`.
3. Проходов много, а менять нечего — отсеять события предикатом ([модуль 05](../05-reconcile-patterns/advanced.ru.md)).
4. После перезапуска обрабатываются все объекты сразу: включённая по умолчанию очередь с приоритетами пропускает настоящие изменения вперёд начального списка.

## Запросы к серверу

controller-runtime по умолчанию отключает ограничение запросов на стороне клиента (`QPS = -1`) и полагается на очередность самого API-сервера (API Priority and Fairness). Перегруженный сервер ответит `429`, и проход повторится с паузой. Для внешней службы такого механизма нет: ограничивайте её сами, например `golang.org/x/time/rate`.

## Надёжность

- Две реплики на разных узлах: `topologySpreadConstraints` и `PodDisruptionBudget`.
- Работа без лидера: вебхук отвечает на всех репликах, его не нужно ждать.
- Потеряв аренду, менеджер завершает процесс: это защита от двух лидеров. Перезапуск в этом случае нормален, но частые перезапуски говорят о медленном API-сервере или нехватке процессора.

## Связанные материалы

- [client-go](../02-client-go/overview.ru.md)
- [Шаблоны согласования](../05-reconcile-patterns/overview.ru.md)
- [Статус и события](../07-status-and-events/overview.ru.md)
- [Производительность Go](../../../golang/modules/17-performance-and-profiling/overview.ru.md)

## Источники

- [cache.Options](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/cache#Options)
- [API priority and fairness](https://kubernetes.io/docs/concepts/cluster-administration/flow-control/)
- [Metrics reference](https://book.kubebuilder.io/reference/metrics-reference.html)
