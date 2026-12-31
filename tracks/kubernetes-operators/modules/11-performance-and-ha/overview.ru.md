---
title: "11 · Производительность и отказоустойчивость"
lang: ru
track: kubernetes-operators
kind: module
doc: overview
slug: 11-performance-and-ha
part: 3
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, performance, caching, leader-election]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 11 · Производительность и отказоустойчивость

🌐 **Русский** · [English](overview.en.md)

> Оператор читает из памяти, пишет на сервер и работает в одном активном экземпляре. Из этих трёх фактов следуют его скорость, расход памяти и поведение при сбоях.

## Коротко

Модуль разбирает кэш и его цену, индексы, параллельные проходы, выбор лидера и метрики.

## Ключевые идеи

- Чтение через клиент менеджера не создаёт запросов к серверу, но данные могут отстать.
- Поиск по полю требует индекса.
- По умолчанию проходы идут по одному; `MaxConcurrentReconciles` запускает несколько.
- Один объект никогда не обрабатывается двумя проходами одновременно.
- Второй экземпляр даёт быструю замену, а не вдвое большую скорость.

## Минимальный пример

```go
package main

import (
	"context"
	"fmt"
	"sync/atomic"
	"time"

	"github.com/go-logr/logr"
	corev1 "k8s.io/api/core/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/controller"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"
	"sigs.k8s.io/controller-runtime/pkg/predicate"
	"sigs.k8s.io/controller-runtime/pkg/reconcile"
)

const shops = 20

func run(workers int) {
	ctx, cancel := context.WithCancel(context.Background())
	mgr, err := ctrl.NewManager(ctrl.GetConfigOrDie(), ctrl.Options{
		Logger: logr.Discard(), Metrics: metricsserver.Options{BindAddress: "0"},
	})
	must(err)
	for i := range shops {
		_ = mgr.GetClient().Create(ctx, &corev1.ConfigMap{ObjectMeta: metav1.ObjectMeta{
			Namespace: "default", Name: fmt.Sprintf("load-%02d", i), Labels: map[string]string{"load": "yes"},
		}})
	}

	var done, active, peak atomic.Int64
	var start, finish time.Time
	must(ctrl.NewControllerManagedBy(mgr).
		Named(fmt.Sprintf("load-%d", workers)).
		For(&corev1.ConfigMap{}).
		WithEventFilter(predicate.NewPredicateFuncs(func(o client.Object) bool { return o.GetLabels()["load"] == "yes" })).
		WithOptions(controller.Options{MaxConcurrentReconciles: workers}).
		Complete(reconcile.Func(func(context.Context, reconcile.Request) (reconcile.Result, error) {
			if done.Load() == 0 && active.Load() == 0 {
				start = time.Now()
			}
			peak.Store(max(peak.Load(), active.Add(1)))
			time.Sleep(100 * time.Millisecond) // a call to an external service
			active.Add(-1)
			if done.Add(1) == shops {
				finish = time.Now()
				cancel()
			}
			return reconcile.Result{}, nil
		})))
	must(mgr.Start(ctx))
	fmt.Printf("workers: %d, at the same time: %d, total: %.1f s\n", workers, peak.Load(), finish.Sub(start).Seconds())
}

func main() {
	run(1)
	run(10)
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
workers: 1, at the same time: 1, total: 2.0 s
workers: 10, at the same time: 10, total: 0.2 s
```

## Когда использовать и когда нет

| Признак | Что менять |
|---|---|
| очередь растёт, проходы ждут внешнюю службу | `MaxConcurrentReconciles` |
| память растёт с размером кластера | отбор и урезание кэша |
| `List` перебирает тысячи объектов | индекс |
| узел с оператором обновляют | вторая реплика и выбор лидера |
| десятки магазинов, всё успевает | ничего |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | кэш, индекс, потоки, выбор лидера |
| [2. Продвинутая теория](advanced.ru.md) | память кэша, длинная очередь, надёжность |
| [3. Экспертная теория](expert.ru.md) | параметры, метрики, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes-operators 11-performance-and-ha level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes-operators 11-performance-and-ha level 6` |

## Связанные материалы

- [client-go](../02-client-go/overview.ru.md)
- [Шаблоны согласования](../05-reconcile-patterns/overview.ru.md)
- [Статус и события](../07-status-and-events/overview.ru.md)
- [Производительность Go](../../../golang/modules/17-performance-and-profiling/overview.ru.md)
