---
title: "07 · Статус и события: базовая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: basics
slug: 07-status-and-events
part: 2
tags: [kubernetes, operator, status, conditions, events]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 07 · Статус и события: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-first-operator/basics.ru.md), [модуль 05](../05-reconcile-patterns/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Оператор из [модуля 04](../04-first-operator/basics.ru.md) записывает в статус одно число — `readyReplicas`. Если магазин не открылся, по числу `0` не понять почему: ещё запускается, образ указан неверно или у оператора нет прав. К концу модуля читатель умеет:

- описывать состояние объекта условиями;
- показывать причину сбоя в `kubectl get`;
- писать события и не засорять ими кластер.

## Модель: табличка на двери и журнал смены

Представьте чайную лавку. На двери висит табличка: «Закрыто, ждём поставку». Она всегда одна и показывает положение дел сейчас. Внутри лежит журнал смены: «9:00 пришёл продавец», «9:20 привезли чай». Табличка — это статус, журнал — события.

```mermaid
flowchart LR
  S[spec: what is wanted] --> R[Reconcile]
  R --> C[status.conditions: state now]
  R --> E[events: what happened]
  C --> K[kubectl get, kubectl wait]
  E --> D[kubectl describe]
```

**Условие** (condition) — запись в статусе об одной стороне состояния. В Kubernetes у неё общий вид:

| Поле | Пример | Зачем |
|---|---|---|
| `type` | `Ready` | о чём речь; один тип — одна запись |
| `status` | `True`, `False`, `Unknown` | ответ на вопрос «выполнено ли» |
| `reason` | `InvalidImage` | причина одним словом, для программ |
| `message` | `tag latest is not allowed…` | пояснение для человека |
| `lastTransitionTime` | время | когда `status` сменился в последний раз |
| `observedGeneration` | `2` | к какой версии `spec` относится запись |

`Ready` — принятое имя главного условия: по нему судят, готов ли объект к работе.

## Подготовка

Проект `teashop` из [модуля 04](../04-first-operator/basics.ru.md) и доступный кластер для разработки. Оператор, запущенный через `make run`, остановите. Программы модуля сохраняйте в `demo/main.go` внутри проекта и запускайте `go run ./demo`.

## Как меняется условие

Условия хранятся списком, но менять список вручную не нужно: для этого есть `meta.SetStatusCondition`.

```go
package main

import (
	"fmt"
	"time"

	"k8s.io/apimachinery/pkg/api/meta"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
)

func main() {
	var conditions []metav1.Condition
	set := func(status metav1.ConditionStatus, reason string) {
		changed := meta.SetStatusCondition(&conditions, metav1.Condition{
			Type: "Ready", Status: status, Reason: reason,
		})
		c := meta.FindStatusCondition(conditions, "Ready")
		age := time.Since(c.LastTransitionTime.Time).Round(100 * time.Millisecond)
		fmt.Println(c.Status, c.Reason, "changed:", changed, "in this status for:", age)
		time.Sleep(200 * time.Millisecond)
	}
	set(metav1.ConditionFalse, "Progressing")
	set(metav1.ConditionFalse, "Progressing")
	set(metav1.ConditionFalse, "ApplyFailed")
	set(metav1.ConditionTrue, "AllReplicasReady")
	fmt.Println(len(conditions), meta.IsStatusConditionTrue(conditions, "Ready"))
}
```

```text
False Progressing changed: true in this status for: 0s
False Progressing changed: false in this status for: 200ms
False ApplyFailed changed: true in this status for: 400ms
True AllReplicasReady changed: true in this status for: 0s
1 true
```

Разбор:

- Вторая строка: значения те же, `changed` равно `false`. Записывать в кластер нечего.
- Третья: сменилась причина, но статус остался `False`. Отсчёт времени продолжается, поэтому по нему видно, как давно магазин не готов.
- Четвёртая: статус сменился на `True`, отсчёт начался заново.
- Запись в списке одна: функция нашла её по `type` и обновила.

## Статус магазина

Замените `api/v1/teashop_types.go`:

```go
package v1

import (
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
)

type TeaShopSpec struct {
	// +required
	// +kubebuilder:validation:MinLength=1
	Image string `json:"image"`

	// +optional
	// +kubebuilder:default=2
	// +kubebuilder:validation:Minimum=0
	// +kubebuilder:validation:Maximum=10
	Replicas *int32 `json:"replicas,omitempty"`
}

type TeaShopStatus struct {
	// +optional
	ReadyReplicas int32 `json:"readyReplicas"`

	// +optional
	ObservedGeneration int64 `json:"observedGeneration,omitempty"`

	// +optional
	// +listType=map
	// +listMapKey=type
	Conditions []metav1.Condition `json:"conditions,omitempty"`
}

// +kubebuilder:object:root=true
// +kubebuilder:subresource:status
// +kubebuilder:resource:shortName=ts
// +kubebuilder:printcolumn:name="Ready",type=string,JSONPath=`.status.conditions[?(@.type=="Ready")].status`
// +kubebuilder:printcolumn:name="Reason",type=string,JSONPath=`.status.conditions[?(@.type=="Ready")].reason`
// +kubebuilder:printcolumn:name="Replicas",type=integer,JSONPath=`.status.readyReplicas`

// TeaShop is one shop of the chain.
type TeaShop struct {
	metav1.TypeMeta `json:",inline"`

	// +optional
	metav1.ObjectMeta `json:"metadata,omitzero"`

	// +required
	Spec TeaShopSpec `json:"spec"`

	// +optional
	Status TeaShopStatus `json:"status,omitzero"`
}

// +kubebuilder:object:root=true

// TeaShopList contains a list of TeaShop.
type TeaShopList struct {
	metav1.TypeMeta `json:",inline"`
	metav1.ListMeta `json:"metadata,omitzero"`
	Items           []TeaShop `json:"items"`
}

func init() {
	SchemeBuilder.Register(func(s *runtime.Scheme) error {
		s.AddKnownTypes(SchemeGroupVersion, &TeaShop{}, &TeaShopList{})
		return nil
	})
}
```

Маркеры `listType=map` и `listMapKey=type` сообщают серверу, что список — это набор записей с ключом `type`: двух условий `Ready` быть не может. Три маркера `printcolumn` задают столбцы `kubectl get`.

## Оператор, который объясняет

Файл `internal/controller/teashop_controller.go`:

```go
package controller

import (
	"context"
	"errors"
	"fmt"
	"strings"

	appsv1 "k8s.io/api/apps/v1"
	corev1 "k8s.io/api/core/v1"
	"k8s.io/apimachinery/pkg/api/equality"
	"k8s.io/apimachinery/pkg/api/meta"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	"k8s.io/client-go/tools/events"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/controller/controllerutil"
	"sigs.k8s.io/controller-runtime/pkg/reconcile"

	shopv1 "example.com/teashop/api/v1"
)

// TeaShopReconciler keeps a Deployment for every TeaShop.
type TeaShopReconciler struct {
	client.Client
	Scheme   *runtime.Scheme
	Recorder events.EventRecorder
}

// +kubebuilder:rbac:groups=shop.example.com,resources=teashops,verbs=get;list;watch
// +kubebuilder:rbac:groups=shop.example.com,resources=teashops/status,verbs=get;update;patch
// +kubebuilder:rbac:groups=apps,resources=deployments,verbs=get;list;watch;create;update;patch
// +kubebuilder:rbac:groups=events.k8s.io,resources=events,verbs=create;patch

func (r *TeaShopReconciler) Reconcile(ctx context.Context, req ctrl.Request) (ctrl.Result, error) {
	var shop shopv1.TeaShop
	if err := r.Get(ctx, req.NamespacedName, &shop); err != nil {
		return ctrl.Result{}, client.IgnoreNotFound(err)
	}
	before := shop.DeepCopy()

	dep, applyErr := r.applyDeployment(ctx, &shop)
	ready := readyCondition(&shop, dep, applyErr)
	changed := meta.SetStatusCondition(&shop.Status.Conditions, ready)
	shop.Status.ObservedGeneration = shop.Generation
	if dep != nil {
		shop.Status.ReadyReplicas = dep.Status.ReadyReplicas
	}

	if !equality.Semantic.DeepEqual(before.Status, shop.Status) {
		if err := r.Status().Patch(ctx, &shop, client.MergeFrom(before)); err != nil {
			return ctrl.Result{}, errors.Join(applyErr, err)
		}
	}
	if changed {
		kind := corev1.EventTypeNormal
		if applyErr != nil {
			kind = corev1.EventTypeWarning
		}
		r.Recorder.Eventf(&shop, nil, kind, ready.Reason, "Reconcile", "%s", ready.Message)
	}
	return ctrl.Result{}, applyErr
}

var errLatestTag = errors.New("tag latest is not allowed, use an exact version")

func (r *TeaShopReconciler) applyDeployment(ctx context.Context, shop *shopv1.TeaShop) (*appsv1.Deployment, error) {
	if strings.HasSuffix(shop.Spec.Image, ":latest") {
		return nil, reconcile.TerminalError(errLatestTag) // a retry cannot help
	}
	dep := &appsv1.Deployment{ObjectMeta: metav1.ObjectMeta{Name: shop.Name, Namespace: shop.Namespace}}
	_, err := controllerutil.CreateOrUpdate(ctx, r.Client, dep, func() error {
		labels := map[string]string{"app": shop.Name}
		if dep.CreationTimestamp.IsZero() {
			dep.Spec.Selector = &metav1.LabelSelector{MatchLabels: labels}
		}
		dep.Spec.Replicas = shop.Spec.Replicas
		dep.Spec.Template.Labels = labels
		if len(dep.Spec.Template.Spec.Containers) == 0 {
			dep.Spec.Template.Spec.Containers = []corev1.Container{{Name: "web"}}
		}
		dep.Spec.Template.Spec.Containers[0].Image = shop.Spec.Image
		return controllerutil.SetControllerReference(shop, dep, r.Scheme)
	})
	return dep, err
}

func readyCondition(shop *shopv1.TeaShop, dep *appsv1.Deployment, err error) metav1.Condition {
	c := metav1.Condition{
		Type:               "Ready",
		Status:             metav1.ConditionFalse,
		ObservedGeneration: shop.Generation,
	}
	switch {
	case errors.Is(err, errLatestTag):
		c.Reason, c.Message = "InvalidImage", errLatestTag.Error()
	case err != nil:
		c.Reason, c.Message = "ApplyFailed", err.Error()
	case dep.Status.ObservedGeneration < dep.Generation || dep.Status.ReadyReplicas < *dep.Spec.Replicas:
		c.Reason = "Progressing"
		c.Message = fmt.Sprintf("%d of %d replicas are ready", dep.Status.ReadyReplicas, *dep.Spec.Replicas)
	default:
		c.Status, c.Reason, c.Message = metav1.ConditionTrue, "AllReplicasReady", "the shop is open"
	}
	return c
}

// SetupWithManager sets up the controller with the Manager.
func (r *TeaShopReconciler) SetupWithManager(mgr ctrl.Manager) error {
	return ctrl.NewControllerManagedBy(mgr).
		For(&shopv1.TeaShop{}).
		Owns(&appsv1.Deployment{}).
		Named("teashop").
		Complete(r)
}
```

Порядок в `Reconcile` важен:

1. Работа вынесена в `applyDeployment`, её ошибка не прерывает проход сразу.
2. `readyCondition` превращает итог работы в условие. Ошибка тоже становится условием — иначе пользователь о ней не узнает.
3. Статус записывается, только если изменился. Иначе запись вызвала бы событие, событие — новый проход, и так без конца.
4. Событие отправляется, когда условие изменилось.
5. В конце возвращается исходная ошибка: по ней очередь решает, повторять ли проход ([модуль 05](../05-reconcile-patterns/basics.ru.md)).

Тег `latest` здесь запрещён правилом сети магазинов. Повтор такую ошибку не исправит, поэтому она обёрнута в `reconcile.TerminalError`: проход повторится только после изменения объекта.

`Recorder` — отправитель событий. Его создаёт менеджер; добавьте строку в `cmd/main.go`:

```go
if err := (&controller.TeaShopReconciler{
	Client:   mgr.GetClient(),
	Scheme:   mgr.GetScheme(),
	Recorder: mgr.GetEventRecorder("teashop"),
}).SetupWithManager(mgr); err != nil {
```

Обновите сгенерированный код и CRD (или выполните `make generate manifests install`):

```bash
controller-gen object crd rbac:roleName=manager-role paths=./api/v1 paths=./internal/controller output:crd:artifacts:config=config/crd/bases
kubectl apply -f config/crd/bases
kubectl wait --for=condition=Established crd/teashops.shop.example.com
```

```text
customresourcedefinition.apiextensions.k8s.io/teashops.shop.example.com configured
customresourcedefinition.apiextensions.k8s.io/teashops.shop.example.com condition met
```

## Жизнь одного магазина

Программа вызывает `Reconcile` напрямую и показывает условие после каждого шага. События попадают в `FakeRecorder` — подставной отправитель для проверок. Готовность Pod изображает сама программа: она записывает статус Deployment.

```go
package main

import (
	"context"
	"fmt"

	appsv1 "k8s.io/api/apps/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	clientgoscheme "k8s.io/client-go/kubernetes/scheme"
	"k8s.io/client-go/tools/events"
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

	key := client.ObjectKey{Namespace: "default", Name: "status"}
	metadata := metav1.ObjectMeta{Namespace: key.Namespace, Name: key.Name}
	_ = c.Delete(ctx, &appsv1.Deployment{ObjectMeta: metadata})
	_ = c.Delete(ctx, &shopv1.TeaShop{ObjectMeta: metadata})
	must(c.Create(ctx, &shopv1.TeaShop{ObjectMeta: metadata, Spec: shopv1.TeaShopSpec{Image: "tea-shop:1.0"}}))

	recorder := events.NewFakeRecorder(10)
	r := &controller.TeaShopReconciler{Client: c, Scheme: scheme, Recorder: recorder}
	var shop shopv1.TeaShop
	pass := func(title string) {
		_, err := r.Reconcile(ctx, ctrl.Request{NamespacedName: key})
		must(c.Get(ctx, key, &shop))
		ready := shop.Status.Conditions[0]
		fmt.Printf("%s: Ready=%s %s (%s)\n", title, ready.Status, ready.Reason, ready.Message)
		fmt.Printf("  generation %d, observed %d, error: %v\n",
			shop.Generation, shop.Status.ObservedGeneration, err)
		select {
		case event := <-recorder.Events:
			fmt.Println("  event:", event)
		default:
			fmt.Println("  no event")
		}
	}

	pass("created")
	pass("repeated")

	var dep appsv1.Deployment // play the part of the Deployment controller
	must(c.Get(ctx, key, &dep))
	dep.Status.ObservedGeneration = dep.Generation
	dep.Status.Replicas, dep.Status.ReadyReplicas = 2, 2
	must(c.Status().Update(ctx, &dep))
	pass("pods are up")

	shop.Spec.Image = "tea-shop:latest"
	must(c.Update(ctx, &shop))
	pass("bad image")
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
created: Ready=False Progressing (0 of 2 replicas are ready)
  generation 1, observed 1, error: <nil>
  event: Normal Progressing 0 of 2 replicas are ready
repeated: Ready=False Progressing (0 of 2 replicas are ready)
  generation 1, observed 1, error: <nil>
  no event
pods are up: Ready=True AllReplicasReady (the shop is open)
  generation 1, observed 1, error: <nil>
  event: Normal AllReplicasReady the shop is open
bad image: Ready=False InvalidImage (tag latest is not allowed, use an exact version)
  generation 2, observed 2, error: terminal error: tag latest is not allowed, use an exact version
  event: Warning InvalidImage tag latest is not allowed, use an exact version
```

Разбор:

- Сразу после создания магазин не готов, и сообщение говорит, сколько реплик не хватает.
- Повторный проход не изменил условие, поэтому события нет.
- Когда реплики готовы, `Ready` становится `True`.
- С тегом `latest` поколение объекта стало `2`, и `observedGeneration` тоже `2`: статус относится к новому `spec`. Прежний Deployment продолжает работать.

Если `observedGeneration` меньше `metadata.generation`, оператор ещё не видел последнее изменение, и статусу верить рано.

## Что видит пользователь

```bash
kubectl get teashop status
kubectl wait --for=condition=Ready teashop/status --timeout=2s || echo "exit code $?"
kubectl get teashop status -o jsonpath='{.status.conditions[0].message}{"\n"}'
```

```text
NAME     READY   REASON         REPLICAS
status   False   InvalidImage   2
error: timed out waiting for the condition on teashops/status
exit code 1
tag latest is not allowed, use an exact version
```

Причина видна уже в `kubectl get`. Команда `kubectl wait` ждёт условие и подходит для скриптов развёртывания: ненулевой код останавливает скрипт.

## События

Событие (event) — отдельный объект Kubernetes с типом `Normal` или `Warning`, причиной и текстом. Эта программа запускает настоящий менеджер на пять секунд:

```go
package main

import (
	"context"
	"time"

	"github.com/go-logr/logr"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	clientgoscheme "k8s.io/client-go/kubernetes/scheme"
	ctrl "sigs.k8s.io/controller-runtime"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"

	shopv1 "example.com/teashop/api/v1"
	"example.com/teashop/internal/controller"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 5*time.Second)
	defer cancel()
	scheme := runtime.NewScheme()
	must(clientgoscheme.AddToScheme(scheme))
	must(shopv1.AddToScheme(scheme))
	mgr, err := ctrl.NewManager(ctrl.GetConfigOrDie(), ctrl.Options{
		Scheme: scheme, Logger: logr.Discard(), Metrics: metricsserver.Options{BindAddress: "0"},
	})
	must(err)
	must((&controller.TeaShopReconciler{
		Client: mgr.GetClient(), Scheme: scheme, Recorder: mgr.GetEventRecorder("teashop"),
	}).SetupWithManager(mgr))

	c := mgr.GetClient()
	metadata := metav1.ObjectMeta{Namespace: "default", Name: "events"}
	_ = c.Delete(ctx, &shopv1.TeaShop{ObjectMeta: metadata})
	must(c.Create(ctx, &shopv1.TeaShop{ObjectMeta: metadata, Spec: shopv1.TeaShopSpec{Image: "tea-shop:latest"}}))
	must(mgr.Start(ctx))
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```bash
kubectl get events --field-selector involvedObject.name=events -o custom-columns=TYPE:.type,REASON:.reason,MESSAGE:.message,FROM:.reportingComponent | uniq
```

```text
TYPE      REASON         MESSAGE                                           FROM
Warning   InvalidImage   tag latest is not allowed, use an exact version   teashop
```

Те же строки показывает `kubectl describe teashop events` в разделе `Events`. События хранятся недолго: по умолчанию сервер удаляет их через час. Поэтому строить на них логику нельзя — для этого есть статус.

## Когда использовать

| Способ | Подходит | Не подходит |
|---|---|---|
| условие | состояние, которого кто-то ждёт | история изменений |
| событие | заметный шаг или сбой | каждый проход, хранение надолго |
| журнал | отладка самого оператора | сообщения пользователю ресурса |
| метрика | графики и оповещения ([мониторинг в Kubernetes](../../../kubernetes/modules/16-observability/overview.ru.md)) | причина сбоя одного объекта |
| поле `phase` | старые API | новые API: одно слово не описывает несколько сторон сразу |

## Попробуйте сами

1. Отправляйте событие без проверки `changed` и вызовите `Reconcile` трижды. Что изменится?

<details>
<summary>Ответ</summary>


Каждый проход будет писать событие. В кластере одинаковые события склеиваются в серию, но список всё равно шумит, а запросы нагружают сервер.


</details>

2. В `spec` стоит `replicas: 0`. Каким будет условие, когда Deployment обработан?

<details>
<summary>Ответ</summary>


`Ready=True`: готовых реплик `0`, требуется `0`, условие `ReadyReplicas < Replicas` ложно. Если закрытый магазин не должен считаться готовым, добавьте отдельную причину.


</details>

3. Уберите из `readyCondition` ветку `err != nil`. Что случится при ошибке создания Deployment?

<details>
<summary>Ответ</summary>


Функция обратится к полям объекта, который сервер не принял: условие сообщит о `Progressing`, а настоящая причина останется только в журнале.


</details>

## Ошибки новичка

- ❌ Вернуть ошибку и не записать её в статус → ✅ сначала условие, потом `return err`.
- ❌ `Message` с временем или случайным идентификатором → ✅ одинаковая ситуация даёт одинаковый текст, иначе статус меняется на каждом проходе.
- ❌ Причина `Error: cannot pull image` → ✅ `reason` — одно слово вида `ImagePullFailed`, пояснение — в `message`.
- ❌ Записать секрет в сообщение → ✅ статус и события читают многие; пишите имя `Secret`, а не содержимое.

## Итоги

- Условие описывает состояние сейчас, событие — происшествие.
- `SetStatusCondition` сам следит за временем перехода.
- `observedGeneration` связывает статус с версией `spec`.
- Статус записывается только при изменении.
- Ошибка пользователя видна в `kubectl get`.

## Дальше

Оператор создаёт Deployment, меняет статус и пишет события. На всё это нужны права, и лишние права опасны. Как выдать ровно нужное — в [модуле 08](../08-rbac-and-security/overview.ru.md).

## Связанные материалы

- [Первый оператор](../04-first-operator/overview.ru.md)
- [Шаблоны согласования](../05-reconcile-patterns/overview.ru.md)
- [Наблюдаемость в Kubernetes](../../../kubernetes/modules/16-observability/overview.ru.md)

## Источники

- [API conventions: typical status properties](https://github.com/kubernetes/community/blob/master/contributors/devel/sig-architecture/api-conventions.md#typical-status-properties)
- [meta.SetStatusCondition](https://pkg.go.dev/k8s.io/apimachinery/pkg/api/meta#SetStatusCondition)
- [Event v1](https://kubernetes.io/docs/reference/kubernetes-api/cluster-resources/event-v1/)
