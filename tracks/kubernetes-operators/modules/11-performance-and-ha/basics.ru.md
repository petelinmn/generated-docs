---
title: "11 · Производительность и отказоустойчивость: базовая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: basics
slug: 11-performance-and-ha
part: 3
tags: [kubernetes, operator, performance, caching, leader-election]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 11 · Производительность и отказоустойчивость: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-client-go/basics.ru.md), [модуль 05](../05-reconcile-patterns/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

С десятью магазинами оператор успевает всё. С тысячей появляются вопросы: почему новый магазин ждёт минуту, куда ушла память и что будет, если Pod оператора удалят. К концу модуля читатель умеет:

- объяснить, откуда оператор читает данные и насколько они свежие;
- искать объекты по полю без перебора;
- запускать несколько проходов сразу;
- держать запасной экземпляр.

## Модель: диспетчер сети

Диспетчер не звонит в каждую лавку, чтобы узнать остатки. Перед ним доска, которую обновляют по мере поступления новостей. Смотреть на доску мгновенно, но она отстаёт на несколько секунд. Заказы принимают несколько операторов, но одной лавкой в каждый момент занят один из них. В соседней комнате сидит сменщик: он видит ту же доску, но не звонит, пока первый на месте.

```mermaid
flowchart LR
  API[API server] -->|watch| C[cache in memory]
  C -->|events| Q[queue]
  Q --> W1[worker 1]
  Q --> W2[worker 2]
  W1 & W2 -->|read| C
  W1 & W2 -->|write| API
```

| В кабинете | В операторе |
|---|---|
| доска | **кэш** (информер из [модуля 02](../02-client-go/basics.ru.md)) |
| операторы на телефоне | рабочие потоки, `MaxConcurrentReconciles` |
| сменщик | вторая реплика, ожидающая роли **лидера** |

## Подготовка

Проект `teashop` после [модуля 07](../07-status-and-events/basics.ru.md) и кластер для разработки. Программы сохраняйте в `demo/main.go` и запускайте `go run ./demo`.

## Чтение без запросов

Программа считает HTTP-запросы и читает один магазин 200 раз двумя способами:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"net/http"
	"sync/atomic"
	"time"

	"github.com/go-logr/logr"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	clientgoscheme "k8s.io/client-go/kubernetes/scheme"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"

	shopv1 "example.com/teashop/api/v1"
)

var requests atomic.Int64

type counter struct{ next http.RoundTripper }

func (c counter) RoundTrip(r *http.Request) (*http.Response, error) {
	requests.Add(1)
	return c.next.RoundTrip(r)
}

func main() {
	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()
	scheme := runtime.NewScheme()
	must(errors.Join(clientgoscheme.AddToScheme(scheme), shopv1.AddToScheme(scheme)))

	cfg := ctrl.GetConfigOrDie()
	cfg.Wrap(func(next http.RoundTripper) http.RoundTripper { return counter{next} })
	mgr, err := ctrl.NewManager(cfg, ctrl.Options{
		Scheme: scheme, Logger: logr.Discard(), Metrics: metricsserver.Options{BindAddress: "0"},
	})
	must(err)

	metadata := metav1.ObjectMeta{Namespace: "default", Name: "cached"}
	key := client.ObjectKey{Namespace: "default", Name: "cached"}
	_ = mgr.GetClient().Delete(ctx, &shopv1.TeaShop{ObjectMeta: metadata})
	must(mgr.GetClient().Create(ctx, &shopv1.TeaShop{ObjectMeta: metadata, Spec: shopv1.TeaShopSpec{Image: "tea-shop:1.0"}}))
	_, err = mgr.GetCache().GetInformer(ctx, &shopv1.TeaShop{}) // the controller does this in For()
	must(err)
	go func() { must(mgr.Start(ctx)) }()
	mgr.GetCache().WaitForCacheSync(ctx)

	measure := func(name string, reader client.Reader) {
		var shop shopv1.TeaShop
		before, start := requests.Load(), time.Now()
		for range 200 {
			must(reader.Get(ctx, key, &shop))
		}
		fmt.Printf("%s: %d requests, slower than 100 ms: %t\n",
			name, requests.Load()-before, time.Since(start) > 100*time.Millisecond)
	}
	measure("cache ", mgr.GetClient())
	measure("server", mgr.GetAPIReader())

	var shop shopv1.TeaShop
	must(mgr.GetClient().Get(ctx, key, &shop))
	shop.Spec.Image = "tea-shop:2.0"
	must(mgr.GetClient().Update(ctx, &shop))
	var stale, fresh shopv1.TeaShop
	must(mgr.GetClient().Get(ctx, key, &stale))
	time.Sleep(time.Second)
	must(mgr.GetClient().Get(ctx, key, &fresh))
	fmt.Println("right after the update:", stale.Spec.Image)
	fmt.Println("a second later:        ", fresh.Spec.Image)
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
cache : 0 requests, slower than 100 ms: false
server: 200 requests, slower than 100 ms: true
right after the update: tea-shop:1.0
a second later:         tea-shop:2.0
```

Разбор:

- `mgr.GetClient()` читает из памяти: ни одного запроса. `mgr.GetAPIReader()` каждый раз обращается к серверу.
- Запись всегда идёт на сервер. Сразу после неё кэш ещё хранит старое значение: новость об изменении не дошла.
- Поэтому нельзя записать объект и тут же прочитать его тем же клиентом, рассчитывая на новое значение. Берите результат из самой записи: `Update` и `Patch` заполняют переданный объект ответом сервера.

Отставание безопасно, если проход идемпотентен ([модуль 05](../05-reconcile-patterns/basics.ru.md)): когда новость придёт, проход повторится.

## Поиск по полю

Найти все прайс-листы поставщика можно перебором, но на тысячах объектов он дорог. **Индекс** — заранее построенная таблица «значение → объекты», которую кэш обновляет сам:

```go
package main

import (
	"context"
	"fmt"

	"github.com/go-logr/logr"
	corev1 "k8s.io/api/core/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"
)

func main() {
	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()
	mgr, err := ctrl.NewManager(ctrl.GetConfigOrDie(), ctrl.Options{
		Logger: logr.Discard(), Metrics: metricsserver.Options{BindAddress: "0"},
	})
	must(err)
	for i := range 6 {
		cm := &corev1.ConfigMap{
			ObjectMeta: metav1.ObjectMeta{Namespace: "default", Name: fmt.Sprintf("price-%d", i)},
			Data:       map[string]string{"supplier": []string{"assam", "darjeeling", "uji"}[i%3]},
		}
		_ = mgr.GetClient().Create(ctx, cm)
	}

	must(mgr.GetFieldIndexer().IndexField(ctx, &corev1.ConfigMap{}, "supplier", func(o client.Object) []string {
		if supplier := o.(*corev1.ConfigMap).Data["supplier"]; supplier != "" {
			return []string{supplier}
		}
		return nil
	}))
	go func() { must(mgr.Start(ctx)) }()
	mgr.GetCache().WaitForCacheSync(ctx)

	var found corev1.ConfigMapList
	must(mgr.GetClient().List(ctx, &found, client.InNamespace("default"), client.MatchingFields{"supplier": "uji"}))
	for _, cm := range found.Items {
		fmt.Println(cm.Name)
	}
	err = mgr.GetAPIReader().List(ctx, &found, client.MatchingFields{"supplier": "uji"})
	fmt.Println("server:", err)
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
price-2
price-5
server: "supplier" is not a known field selector: only "metadata.name", "metadata.namespace"
```

Разбор:

- Функция возвращает значения, по которым объект будут искать; их может быть несколько.
- `MatchingFields` находит объекты по индексу. Порядок результата не определён.
- Имя `supplier` известно только кэшу. Сервер про него не знает и отклоняет тот же запрос.

Индексы добавляют до запуска менеджера.

## Несколько проходов сразу

По умолчанию контроллер обрабатывает объекты по одному. Если проход ждёт внешнюю службу, очередь стоит. Здесь каждый проход ждёт 100 мс, объектов двадцать:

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

Десять потоков справились в десять раз быстрее, потому что проходы в основном ждали. Гонок внутри одного магазина не возникает: очередь не выдаёт ключ второму потоку, пока первый не закончил. Но поля самого `TeaShopReconciler` потоки делят: общий словарь без блокировки сломается.

В операторе настройка задаётся в `SetupWithManager`:

```go
return ctrl.NewControllerManagedBy(mgr).
	For(&shopv1.TeaShop{}).
	Owns(&appsv1.Deployment{}).
	WithOptions(controller.Options{MaxConcurrentReconciles: 5}).
	Complete(r)
```

## Запасной экземпляр

Два работающих оператора начали бы спорить за одни объекты. **Выбор лидера** (leader election) оставляет активным один: он держит объект `Lease` и регулярно продлевает его. Остальные ждут.

```go
package main

import (
	"context"
	"fmt"
	"time"

	"github.com/go-logr/logr"
	coordinationv1 "k8s.io/api/coordination/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/manager"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"
)

func start(ctx context.Context, name string) (elected <-chan struct{}, stopped chan struct{}) {
	retry := 500 * time.Millisecond
	mgr, err := ctrl.NewManager(ctrl.GetConfigOrDie(), ctrl.Options{
		Logger: logr.Discard(), Metrics: metricsserver.Options{BindAddress: "0"},
		LeaderElection:                true,
		LeaderElectionID:              "teashop.example.com",
		LeaderElectionNamespace:       "default",
		LeaderElectionReleaseOnCancel: true,
		RetryPeriod:                   &retry,
	})
	must(err)
	must(mgr.Add(manager.RunnableFunc(func(ctx context.Context) error { // starts only on the leader
		fmt.Println(name, "works")
		<-ctx.Done()
		return nil
	})))
	stopped = make(chan struct{})
	go func() {
		defer close(stopped)
		must(mgr.Start(ctx))
	}()
	return mgr.Elected(), stopped
}

func main() {
	c, err := client.New(ctrl.GetConfigOrDie(), client.Options{})
	must(err)
	lease := &coordinationv1.Lease{ObjectMeta: metav1.ObjectMeta{Namespace: "default", Name: "teashop.example.com"}}
	_ = c.Delete(context.Background(), lease)

	first, stopFirst := context.WithCancel(context.Background())
	second, stopSecond := context.WithCancel(context.Background())
	defer stopSecond()

	electedFirst, firstStopped := start(first, "first")
	<-electedFirst
	electedSecond, _ := start(second, "second")
	time.Sleep(2 * time.Second)
	fmt.Println("two seconds later the second still waits")

	stopFirst()
	<-firstStopped
	released := time.Now()
	<-electedSecond
	time.Sleep(100 * time.Millisecond)
	fmt.Println("took over within 2 s:", time.Since(released) < 2*time.Second)

	must(c.Get(context.Background(), client.ObjectKeyFromObject(lease), lease))
	fmt.Println("lease:", *lease.Spec.LeaseDurationSeconds, "s, transitions:", *lease.Spec.LeaseTransitions)
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
first works
two seconds later the second still waits
second works
took over within 2 s: true
lease: 15 s, transitions: 1
```

Разбор:

- Второй экземпляр запущен, но его работа не началась, пока первый держит `Lease`.
- Первый остановлен штатно и освободил `Lease` благодаря `LeaderElectionReleaseOnCancel`. Второй взялся за дело почти сразу.
- При внезапном падении никто ничего не освободит, и замена подождёт срок аренды — 15 секунд.

В проекте Kubebuilder всё это включает флаг `--leader-elect`, который уже стоит в `config/manager/manager.yaml`; `LeaderElectionReleaseOnCancel` там закомментирован. Он безопасен, только если после остановки менеджера программа сразу завершается.

## Когда использовать

| Приём | Подходит | Не подходит |
|---|---|---|
| кэш | обычные чтения в `Reconcile` | решение, где устаревшее значение приведёт к потере |
| `APIReader` | редкая точная проверка, один `Secret` | каждый проход |
| индекс | частый поиск по полю | разовый отбор: хватит меток |
| больше потоков | проходы ждут сеть | проходы спорят за один общий объект |
| две реплики | замена при обновлении узла | ускорение: работает всё равно одна |
| [GOMEMLIMIT и профилирование](../../../golang/modules/17-performance-and-profiling/overview.ru.md) | память уже измерена | догадки |

## Попробуйте сами

1. Поставьте `MaxConcurrentReconciles: 100` для двадцати объектов. Сколько займёт работа?

<details>
<summary>Ответ</summary>


Те же 0,1 с на проход, всего около 0,1 с: больше двадцати потоков занять нечем. На деле предел раньше поставит внешняя служба или API-сервер.


</details>

2. Уберите `LeaderElectionReleaseOnCancel`. Что изменится?

<details>
<summary>Ответ</summary>


Второй экземпляр подождёт, пока истечёт аренда: до 15 секунд вместо долей секунды.


</details>

3. Замените в первом примере паузу в секунду на цикл, который ждёт `tea-shop:2.0`. Стоит ли так делать в `Reconcile`?

<details>
<summary>Ответ</summary>


Нет. Проход займёт поток ожиданием. Когда кэш обновится, событие запустит новый проход само.


</details>

## Ошибки новичка

- ❌ Менять объект, полученный из `List` с отключённым копированием → ✅ `DeepCopy`: иначе изменится сам кэш.
- ❌ `time.Sleep` в `Reconcile` → ✅ `RequeueAfter`: поток освободится.
- ❌ Три реплики ради скорости → ✅ больше потоков; активна всё равно одна реплика.
- ❌ Хранить в структуре контроллера словарь без блокировки → ✅ состояние в кластере или `sync.Mutex`.

## Итоги

- Чтения идут из кэша, записи — на сервер; кэш немного отстаёт.
- Индекс превращает перебор в поиск.
- Потоки ускоряют ожидание, один объект всегда в одном потоке.
- Лидер один; штатная остановка передаёт роль сразу, авария — через срок аренды.

## Дальше

Оператор проверен, защищён и готов к нагрузке. Осталось доставить его в кластер и научиться обновлять, не ломая работающие магазины, — [модуль 12](../12-delivery/overview.ru.md).

## Связанные материалы

- [client-go](../02-client-go/overview.ru.md)
- [Шаблоны согласования](../05-reconcile-patterns/overview.ru.md)
- [Статус и события](../07-status-and-events/overview.ru.md)
- [Производительность Go](../../../golang/modules/17-performance-and-profiling/overview.ru.md)

## Источники

- [pkg/cache](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/cache)
- [controller.Options](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/controller#Options)
- [Leases](https://kubernetes.io/docs/concepts/architecture/leases/)
