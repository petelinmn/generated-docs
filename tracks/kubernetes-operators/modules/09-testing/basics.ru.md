---
title: "09 · Тестирование операторов: базовая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: basics
slug: 09-testing
part: 2
tags: [kubernetes, operator, testing, envtest, fake-client]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 09 · Тестирование операторов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 07](../07-status-and-events/basics.ru.md), [тестирование в Go](../../../golang/modules/07-testing/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

До сих пор оператор проверялся вручную: создать магазин, посмотреть вывод. Так не поймать ошибку, которая появится через месяц при правке соседней функции. К концу модуля читатель умеет:

- проверять решения оператора без кластера;
- изображать сбой API-сервера;
- запускать оператор против настоящего API-сервера внутри `go test`.

## Модель: репетиция открытия

Открытие чайной лавки репетируют по частям. Рецепт проверяют на кухне. Обслуживание — в пустом зале с подставными гостями. И один раз проводят настоящий пробный день.

```mermaid
flowchart TB
  E[kind: a whole cluster, minutes] --> N[envtest: a real API server, seconds]
  N --> F[fake client: objects in memory, milliseconds]
  F --> P[pure functions: no API at all]
```

| Уровень | Что настоящее | Чего нет |
|---|---|---|
| функция | ваша логика | API |
| подставной клиент (fake client) | `Reconcile` | проверка схемы, значения по умолчанию, наблюдение |
| envtest | API-сервер, etcd, CRD, наблюдение | узлы, встроенные контроллеры, запуск Pod |
| kind | всё | — |

Большинство тестов живёт внизу: они быстрые и точно указывают место ошибки.

## Подготовка

Проект `teashop` после [модуля 07](../07-status-and-events/basics.ru.md). Тест `teashop_controller_test.go`, созданный Kubebuilder, рассчитан на пустой `spec` и библиотеку Ginkgo; удалите его и `suite_test.go` — их заменят файлы ниже. На Windows для envtest нужен controller-runtime не ниже 0.25.3: `go get sigs.k8s.io/controller-runtime@v0.25.3`.

## Решение как функция

В модуле 07 выбор условия вынесен в `readyCondition`. Ей не нужен кластер. Файл `internal/controller/condition_test.go`:

```go
package controller

import (
	"errors"
	"testing"

	appsv1 "k8s.io/api/apps/v1"

	shopv1 "example.com/teashop/api/v1"
)

func TestReadyCondition(t *testing.T) {
	deployment := func(want, ready int32) *appsv1.Deployment {
		dep := &appsv1.Deployment{}
		dep.Spec.Replicas = &want
		dep.Status.ReadyReplicas = ready
		return dep
	}
	tests := []struct {
		name   string
		dep    *appsv1.Deployment
		err    error
		status string
		reason string
	}{
		{"all ready", deployment(2, 2), nil, "True", "AllReplicasReady"},
		{"one missing", deployment(2, 1), nil, "False", "Progressing"},
		{"bad image", nil, errLatestTag, "False", "InvalidImage"},
		{"server error", nil, errors.New("timeout"), "False", "ApplyFailed"},
	}
	for _, tt := range tests {
		t.Run(tt.name, func(t *testing.T) {
			c := readyCondition(&shopv1.TeaShop{}, tt.dep, tt.err)
			if string(c.Status) != tt.status || c.Reason != tt.reason {
				t.Errorf("got %s %s, want %s %s", c.Status, c.Reason, tt.status, tt.reason)
			}
		})
	}
}
```

```bash
go test ./internal/controller -run TestReadyCondition -v
```

```text
--- PASS: TestReadyCondition
    --- PASS: TestReadyCondition/all_ready
    --- PASS: TestReadyCondition/one_missing
    --- PASS: TestReadyCondition/bad_image
    --- PASS: TestReadyCondition/server_error
PASS
ok  	example.com/teashop/internal/controller
```

Новая причина сбоя — новая строка таблицы. Если для теста функции приходится создавать десять объектов, решение стоит отделить от запросов к API.

## Reconcile с подставным клиентом

**Подставной клиент** реализует тот же интерфейс `client.Client`, но хранит объекты в памяти. Файл `internal/controller/fake_test.go`:

```go
package controller

import (
	"context"
	"errors"
	"strings"
	"testing"

	appsv1 "k8s.io/api/apps/v1"
	"k8s.io/apimachinery/pkg/api/meta"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	clientgoscheme "k8s.io/client-go/kubernetes/scheme"
	"k8s.io/client-go/tools/events"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/client/fake"
	"sigs.k8s.io/controller-runtime/pkg/client/interceptor"

	shopv1 "example.com/teashop/api/v1"
)

var key = client.ObjectKey{Namespace: "default", Name: "main"}

func newShop(image string, replicas int32) *shopv1.TeaShop {
	return &shopv1.TeaShop{
		ObjectMeta: metav1.ObjectMeta{Namespace: key.Namespace, Name: key.Name},
		Spec:       shopv1.TeaShopSpec{Image: image, Replicas: &replicas},
	}
}

func newScheme(t *testing.T) *runtime.Scheme {
	t.Helper()
	scheme := runtime.NewScheme()
	if err := errors.Join(clientgoscheme.AddToScheme(scheme), shopv1.AddToScheme(scheme)); err != nil {
		t.Fatal(err)
	}
	return scheme
}

func TestReconcileCreatesDeployment(t *testing.T) {
	ctx := context.Background()
	scheme := newScheme(t)
	c := fake.NewClientBuilder().
		WithScheme(scheme).
		WithObjects(newShop("tea-shop:1.0", 3)).
		WithStatusSubresource(&shopv1.TeaShop{}).
		Build()
	r := &TeaShopReconciler{Client: c, Scheme: scheme, Recorder: events.NewFakeRecorder(10)}

	if _, err := r.Reconcile(ctx, ctrl.Request{NamespacedName: key}); err != nil {
		t.Fatal(err)
	}

	var dep appsv1.Deployment
	if err := c.Get(ctx, key, &dep); err != nil {
		t.Fatal(err)
	}
	if *dep.Spec.Replicas != 3 || dep.Spec.Template.Spec.Containers[0].Image != "tea-shop:1.0" {
		t.Errorf("unexpected spec: %+v", dep.Spec)
	}
	if owner := metav1.GetControllerOf(&dep); owner == nil || owner.Name != "main" {
		t.Errorf("unexpected owner: %v", owner)
	}
}

func TestReconcileReportsFailure(t *testing.T) {
	ctx := context.Background()
	scheme := newScheme(t)
	c := fake.NewClientBuilder().
		WithScheme(scheme).
		WithObjects(newShop("tea-shop:1.0", 3)).
		WithStatusSubresource(&shopv1.TeaShop{}).
		WithInterceptorFuncs(interceptor.Funcs{
			Create: func(ctx context.Context, c client.WithWatch, obj client.Object, opts ...client.CreateOption) error {
				if _, ok := obj.(*appsv1.Deployment); ok {
					return errors.New("quota exceeded")
				}
				return c.Create(ctx, obj, opts...)
			},
		}).
		Build()
	recorder := events.NewFakeRecorder(10)
	r := &TeaShopReconciler{Client: c, Scheme: scheme, Recorder: recorder}

	if _, err := r.Reconcile(ctx, ctrl.Request{NamespacedName: key}); err == nil {
		t.Fatal("the error must reach the queue")
	}

	var shop shopv1.TeaShop
	if err := c.Get(ctx, key, &shop); err != nil {
		t.Fatal(err)
	}
	ready := meta.FindStatusCondition(shop.Status.Conditions, "Ready")
	if ready == nil || ready.Reason != "ApplyFailed" {
		t.Errorf("unexpected condition: %+v", ready)
	}
	if event := <-recorder.Events; !strings.Contains(event, "Warning ApplyFailed") {
		t.Errorf("unexpected event: %s", event)
	}
}
```

```bash
go test ./internal/controller -run TestReconcile -v
```

```text
--- PASS: TestReconcileCreatesDeployment
--- PASS: TestReconcileReportsFailure
PASS
ok  	example.com/teashop/internal/controller
```

Разбор:

- `WithObjects` задаёт исходное состояние кластера, а тест сравнивает итоговое. Порядок запросов не проверяется: его можно менять, не ломая тесты.
- `WithStatusSubresource` обязателен: без него запись статуса закончится ошибкой `not found`.
- Второй тест подменяет создание Deployment через `interceptor.Funcs`. На настоящем сервере такой сбой пришлось бы ждать долго.
- Проверено всё, что увидит пользователь: ошибка дошла до очереди, причина есть в условии, событие отправлено.

## Чего подставной клиент не знает

Одинаковые запросы к подставному клиенту и к серверу:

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
	"sigs.k8s.io/controller-runtime/pkg/client/fake"

	shopv1 "example.com/teashop/api/v1"
)

func main() {
	scheme := runtime.NewScheme()
	must(clientgoscheme.AddToScheme(scheme))
	must(shopv1.AddToScheme(scheme))
	server, err := client.New(ctrl.GetConfigOrDie(), client.Options{Scheme: scheme})
	must(err)
	compare("fake", fake.NewClientBuilder().WithScheme(scheme).Build())
	compare("server", server)
}

func compare(name string, c client.Client) {
	ctx := context.Background()
	metadata := metav1.ObjectMeta{Namespace: "default", Name: "limits"}
	_ = c.Delete(ctx, &shopv1.TeaShop{ObjectMeta: metadata})

	shop := &shopv1.TeaShop{ObjectMeta: metadata, Spec: shopv1.TeaShopSpec{Image: "tea-shop:1.0"}}
	must(c.Create(ctx, shop))
	fmt.Println(name, "default replicas set:", shop.Spec.Replicas != nil, "uid set:", shop.UID != "")

	empty := &appsv1.Deployment{ObjectMeta: metav1.ObjectMeta{Namespace: "default", Name: "empty"}}
	fmt.Println(name, "accepts an empty Deployment:", c.Create(ctx, empty) == nil)
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
fake default replicas set: false uid set: false
fake accepts an empty Deployment: true
server default replicas set: true uid set: true
server accepts an empty Deployment: false
```

Подставной клиент не прочитал `default` и `minLength` из CRD и принял Deployment без контейнеров. Оператор, прошедший такие тесты, может упасть в кластере. Поэтому нужен следующий уровень.

## Настоящий API-сервер: envtest

**envtest** — пакет controller-runtime, который запускает на вашей машине два процесса: `etcd` и `kube-apiserver`. Программы скачивает `setup-envtest`:

```bash
go install sigs.k8s.io/controller-runtime/tools/setup-envtest@release-0.25
export KUBEBUILDER_ASSETS="$(setup-envtest use 1.38 -p path)"
```

Файл `internal/controller/envtest_test.go`:

```go
package controller

import (
	"context"
	"os"
	"path/filepath"
	"testing"
	"time"

	"github.com/go-logr/logr"
	appsv1 "k8s.io/api/apps/v1"
	apierrors "k8s.io/apimachinery/pkg/api/errors"
	"k8s.io/apimachinery/pkg/api/meta"
	"k8s.io/apimachinery/pkg/util/wait"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/envtest"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"
)

// startOperator runs a real API server and the operator until the test ends.
func startOperator(t *testing.T) client.Client {
	t.Helper()
	if os.Getenv("KUBEBUILDER_ASSETS") == "" {
		t.Skip("KUBEBUILDER_ASSETS is not set")
	}
	env := &envtest.Environment{
		CRDDirectoryPaths:     []string{filepath.Join("..", "..", "config", "crd", "bases")},
		ErrorIfCRDPathMissing: true,
	}
	cfg, err := env.Start()
	if err != nil {
		t.Fatal(err)
	}
	t.Cleanup(func() { _ = env.Stop() })

	scheme := newScheme(t)
	mgr, err := ctrl.NewManager(cfg, ctrl.Options{
		Scheme: scheme, Logger: logr.Discard(), Metrics: metricsserver.Options{BindAddress: "0"},
	})
	if err != nil {
		t.Fatal(err)
	}
	r := &TeaShopReconciler{Client: mgr.GetClient(), Scheme: scheme, Recorder: mgr.GetEventRecorder("teashop")}
	if err := r.SetupWithManager(mgr); err != nil {
		t.Fatal(err)
	}
	ctx, cancel := context.WithCancel(context.Background())
	stopped := make(chan struct{})
	go func() {
		defer close(stopped)
		if err := mgr.Start(ctx); err != nil {
			t.Error(err)
		}
	}()
	t.Cleanup(func() { cancel(); <-stopped }) // before env.Stop: cleanups run in reverse order

	c, err := client.New(cfg, client.Options{Scheme: scheme}) // reads past the cache
	if err != nil {
		t.Fatal(err)
	}
	return c
}

func eventually(t *testing.T, what string, check func(ctx context.Context) (bool, error)) {
	t.Helper()
	err := wait.PollUntilContextTimeout(context.Background(), 100*time.Millisecond, 10*time.Second, true, check)
	if err != nil {
		t.Fatalf("%s: %v", what, err)
	}
}

func TestOperator(t *testing.T) {
	ctx := context.Background()
	c := startOperator(t)

	t.Run("schema rejects 99 replicas", func(t *testing.T) {
		if err := c.Create(ctx, newShop("tea-shop:1.0", 99)); !apierrors.IsInvalid(err) {
			t.Fatalf("got %v, want Invalid", err)
		}
	})

	t.Run("deployment follows the shop", func(t *testing.T) {
		shop := newShop("tea-shop:1.0", 2)
		if err := c.Create(ctx, shop); err != nil {
			t.Fatal(err)
		}
		var dep appsv1.Deployment
		eventually(t, "deployment", func(ctx context.Context) (bool, error) {
			err := c.Get(ctx, key, &dep)
			return err == nil, client.IgnoreNotFound(err)
		})

		dep.Status.ObservedGeneration = dep.Generation // no Deployment controller here
		dep.Status.Replicas, dep.Status.ReadyReplicas = 2, 2
		if err := c.Status().Update(ctx, &dep); err != nil {
			t.Fatal(err)
		}
		eventually(t, "Ready=True", func(ctx context.Context) (bool, error) {
			err := c.Get(ctx, key, shop)
			return meta.IsStatusConditionTrue(shop.Status.Conditions, "Ready"), err
		})
	})
}
```

```bash
go test ./internal/controller -run TestOperator -v
```

```text
--- PASS: TestOperator
    --- PASS: TestOperator/schema_rejects_99_replicas
    --- PASS: TestOperator/deployment_follows_the_shop
PASS
ok  	example.com/teashop/internal/controller
```

Разбор:

- Сервер запущен один на весь тест: старт занимает несколько секунд.
- Первая проверка доказывает, что ограничение `Maximum=10` действительно есть в CRD.
- Во второй никто не вызывает `Reconcile`: его запускает менеджер по событию, как в кластере.
- Менеджер работает параллельно с тестом, поэтому результат ждут опросом (`eventually`), а не `time.Sleep`.
- Контроллера Deployment в envtest нет. Его роль играет тест: он сам записывает статус.

## Проверка в kind

Собранный образ, права и запуск Pod проверяет только кластер. Kubebuilder создаёт для этого папку `test/e2e` и команду:

```bash
make test-e2e   # creates a kind cluster, builds the image, deploys the operator, deletes the cluster
```

Достаточно нескольких сценариев: оператор запустился, магазин стал `Ready`, обновление прошло.

> ⚠️ Проверить: команда `make test-e2e` не запускалась — для неё нужны Docker и кластер kind.

## Когда использовать

| Инструмент | Подходит | Не подходит |
|---|---|---|
| тест функции | расчёты и выбор | взаимодействие с API |
| подставной клиент | ветвления, сбои | проверка CRD, прав, конфликтов наблюдения |
| envtest | схема, поток событий, вебхуки | поведение Pod, сборщик мусора |
| kind | приёмка перед выпуском | каждое сохранение файла |
| общий кластер разработки | ручная демонстрация | автоматические тесты: чужие объекты мешают |

## Попробуйте сами

1. Уберите `WithStatusSubresource`. Что покажет тест?

<details>
<summary>Ответ</summary>


`Reconcile` вернёт ошибку `teashops.shop.example.com "main" not found` при записи статуса: клиент не знает, что у типа есть подресурс.


</details>

2. Удалите маркер `Maximum=10` и выполните `make manifests test`. Какой уровень заметит это?

<details>
<summary>Ответ</summary>


Только envtest: магазин с 99 репликами будет создан, и подтест `schema rejects 99 replicas` упадёт.


</details>

3. Запустите тесты без `KUBEBUILDER_ASSETS`. Что случится?

<details>
<summary>Ответ</summary>


`TestOperator` будет пропущен, остальные пройдут. В CI такой пропуск опасен: проверяйте, что переменная задана.


</details>

## Ошибки новичка

- ❌ `time.Sleep(5 * time.Second)` перед проверкой → ✅ опрос с тайм-аутом: быстрее и надёжнее.
- ❌ Ждать в envtest готовых Pod → ✅ записать статус Deployment самому.
- ❌ Проверять, что вызван `Update` → ✅ проверять итоговое состояние объектов.
- ❌ Тестовый магазин читают клиентом менеджера → ✅ отдельный клиент: кэш менеджера отстаёт.

## Итоги

- Чистая функция проверяется таблицей случаев.
- Подставной клиент хорош для ветвлений и сбоев, но не знает схемы.
- envtest проверяет CRD и поток событий на настоящем API-сервере.
- Встроенных контроллеров и узлов в envtest нет.
- Кластер kind — для немногих приёмочных сценариев.

## Дальше

Схема CRD отсеивает неверные числа, но не умеет проверить правило, для которого нужен код, и не переводит старую версию объекта в новую. Этим занимаются вебхуки — [модуль 10](../10-webhooks/overview.ru.md).

## Связанные материалы

- [Статус и события](../07-status-and-events/overview.ru.md)
- [Права и безопасность](../08-rbac-and-security/overview.ru.md)
- [Тестирование в Go](../../../golang/modules/07-testing/overview.ru.md)

## Источники

- [Writing controller tests](https://book.kubebuilder.io/cronjob-tutorial/writing-tests.html)
- [fake client](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/client/fake)
- [Configuring envtest](https://book.kubebuilder.io/reference/envtest.html)
