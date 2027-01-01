---
title: "10 · Вебхуки и версии API: базовая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: basics
slug: 10-webhooks
part: 3
tags: [kubernetes, operator, webhooks, admission-control, crd-versioning]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 10 · Вебхуки и версии API: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-custom-resources/basics.ru.md), [модуль 09](../09-testing/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Схема CRD из [модуля 03](../03-custom-resources/basics.ru.md) проверяет поля одного объекта. Она не посчитает магазины в пространстве имён и не допишет к образу адрес реестра. А оператор увидит ошибку поздно: объект уже сохранён. К концу модуля читатель умеет:

- дополнять и отклонять объекты до сохранения;
- выбирать между схемой, политикой и вебхуком;
- вводить новую версию API, не ломая старые манифесты.

## Модель: приёмка на складе

Поставка чая проходит приёмку. Кладовщик сначала дописывает недостающее в накладную: номер склада. Затем контролёр сверяет её с правилами и либо ставит печать, либо возвращает груз. На полку попадает только принятое.

**Вебхук допуска** (admission webhook) — такой сотрудник, живущий вне API-сервера. Сервер отправляет ему объект по HTTPS и ждёт ответа.

```mermaid
flowchart LR
  U[kubectl apply] --> A[API server: access rights]
  A --> M[mutating webhook: complete]
  M --> S[schema and CEL]
  S --> V[validating webhook: accept or reject]
  V --> E[(etcd)]
  E --> O[operator: Reconcile]
```

| Вид | Что может | Порядок |
|---|---|---|
| изменяющий (mutating) | дописать и исправить поля | первый |
| проверяющий (validating) | принять, предупредить, отклонить | последний, видит итог |

## Подготовка

Проект `teashop` после [модуля 09](../09-testing/basics.ru.md) и переменная `KUBEBUILDER_ASSETS` из него же. В своём проекте заготовку вебхука создаёт команда `kubebuilder create webhook --group shop --version v1 --kind TeaShop --defaulting --programmatic-validation`.

## Два правила магазина

- Короткое имя образа дополняется адресом реестра: `tea-shop:1.0` → `registry.example.com/tea-shop:1.0`.
- В пространстве имён не больше двух магазинов. Один объект об этом ничего не знает: нужен список.

Файл `internal/webhook/v1/teashop_webhook.go`:

```go
package v1

import (
	"context"
	"fmt"
	"strings"

	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/webhook/admission"

	shopv1 "example.com/teashop/api/v1"
)

const (
	defaultRegistry = "registry.example.com"
	maxShops        = 2
)

// SetupTeaShopWebhookWithManager registers the webhooks of TeaShop.
func SetupTeaShopWebhookWithManager(mgr ctrl.Manager) error {
	return ctrl.NewWebhookManagedBy(mgr, &shopv1.TeaShop{}).
		WithDefaulter(&TeaShopDefaulter{}).
		WithValidator(&TeaShopValidator{Reader: mgr.GetClient()}).
		Complete()
}

// +kubebuilder:webhook:path=/mutate-shop-example-com-v1-teashop,mutating=true,failurePolicy=fail,sideEffects=None,groups=shop.example.com,resources=teashops,verbs=create;update,versions=v1,name=mteashop-v1.kb.io,admissionReviewVersions=v1

// TeaShopDefaulter adds the registry to a short image name.
type TeaShopDefaulter struct{}

func (d *TeaShopDefaulter) Default(_ context.Context, shop *shopv1.TeaShop) error {
	if !strings.Contains(shop.Spec.Image, "/") {
		shop.Spec.Image = defaultRegistry + "/" + shop.Spec.Image
	}
	return nil
}

// +kubebuilder:webhook:path=/validate-shop-example-com-v1-teashop,mutating=false,failurePolicy=fail,sideEffects=None,groups=shop.example.com,resources=teashops,verbs=create,versions=v1,name=vteashop-v1.kb.io,admissionReviewVersions=v1

// TeaShopValidator limits the number of shops in a namespace.
type TeaShopValidator struct {
	Reader client.Reader
}

func (v *TeaShopValidator) ValidateCreate(ctx context.Context, shop *shopv1.TeaShop) (admission.Warnings, error) {
	var shops shopv1.TeaShopList
	if err := v.Reader.List(ctx, &shops, client.InNamespace(shop.Namespace)); err != nil {
		return nil, err
	}
	if len(shops.Items) >= maxShops {
		return nil, fmt.Errorf("namespace %s already has %d shops, the limit is %d",
			shop.Namespace, len(shops.Items), maxShops)
	}
	if shop.Spec.Replicas != nil && *shop.Spec.Replicas == 1 {
		return admission.Warnings{"one replica: the shop closes during updates"}, nil
	}
	return nil, nil
}

func (v *TeaShopValidator) ValidateUpdate(context.Context, *shopv1.TeaShop, *shopv1.TeaShop) (admission.Warnings, error) {
	return nil, nil
}

func (v *TeaShopValidator) ValidateDelete(context.Context, *shopv1.TeaShop) (admission.Warnings, error) {
	return nil, nil
}
```

`Default` меняет полученный объект, `ValidateCreate` возвращает предупреждения и ошибку. Ошибка означает отказ, и её текст увидит пользователь. Обновление и удаление здесь не проверяются, поэтому в маркере проверяющего вебхука только `verbs=create`.

Маркеры `+kubebuilder:webhook` превращаются в манифест: он сообщает серверу, для каких запросов и по какому пути звать вебхук.

```bash
controller-gen webhook paths=./internal/webhook/v1 output:webhook:artifacts:config=config/webhook
grep -E '^kind|name:|path:|failurePolicy|operations|- (CREATE|UPDATE)|timeout' config/webhook/manifests.yaml
```

```text
kind: MutatingWebhookConfiguration
  name: mutating-webhook-configuration
      name: webhook-service
      path: /mutate-shop-example-com-v1-teashop
  failurePolicy: Fail
  name: mteashop-v1.kb.io
    operations:
    - CREATE
    - UPDATE
kind: ValidatingWebhookConfiguration
  name: validating-webhook-configuration
      name: webhook-service
      path: /validate-shop-example-com-v1-teashop
  failurePolicy: Fail
  name: vteashop-v1.kb.io
    operations:
    - CREATE
```

## Проверка на настоящем сервере

Сервер вызывает вебхук только по HTTPS с доверенным сертификатом. envtest создаёт сертификат сам, поэтому проверить всё можно без кластера. Программа `demo/main.go` запускает API-сервер, вебхук и создаёт три магазина:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"

	"github.com/go-logr/logr"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	clientgoscheme "k8s.io/client-go/kubernetes/scheme"
	"k8s.io/client-go/rest"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/envtest"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"
	"sigs.k8s.io/controller-runtime/pkg/webhook"

	shopv1 "example.com/teashop/api/v1"
	webhookv1 "example.com/teashop/internal/webhook/v1"
)

type printWarnings struct{}

func (printWarnings) HandleWarningHeaderWithContext(_ context.Context, _ int, _ string, text string) {
	fmt.Println("  warning:", text)
}

func main() {
	env := &envtest.Environment{
		CRDDirectoryPaths:     []string{"config/crd/bases"},
		WebhookInstallOptions: envtest.WebhookInstallOptions{Paths: []string{"config/webhook"}},
	}
	cfg, err := env.Start()
	must(err)
	defer func() { _ = env.Stop() }()

	scheme := runtime.NewScheme()
	must(errors.Join(clientgoscheme.AddToScheme(scheme), shopv1.AddToScheme(scheme)))
	hooks := env.WebhookInstallOptions
	mgr, err := ctrl.NewManager(cfg, ctrl.Options{
		Scheme: scheme, Logger: logr.Discard(), Metrics: metricsserver.Options{BindAddress: "0"},
		WebhookServer: webhook.NewServer(webhook.Options{
			Host: hooks.LocalServingHost, Port: hooks.LocalServingPort, CertDir: hooks.LocalServingCertDir,
		}),
	})
	must(err)
	must(webhookv1.SetupTeaShopWebhookWithManager(mgr))
	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()
	go func() { must(mgr.Start(ctx)) }()
	for mgr.GetWebhookServer().StartedChecker()(nil) != nil {
		time.Sleep(100 * time.Millisecond)
	}

	userConfig := rest.CopyConfig(cfg)
	userConfig.WarningHandlerWithContext = printWarnings{}
	c, err := client.New(userConfig, client.Options{Scheme: scheme})
	must(err)
	one := int32(1)
	for _, shop := range []*shopv1.TeaShop{
		{ObjectMeta: metav1.ObjectMeta{Name: "north"}, Spec: shopv1.TeaShopSpec{Image: "tea-shop:1.0"}},
		{ObjectMeta: metav1.ObjectMeta{Name: "south"}, Spec: shopv1.TeaShopSpec{Image: "ghcr.io/tea:1.0", Replicas: &one}},
		{ObjectMeta: metav1.ObjectMeta{Name: "west"}, Spec: shopv1.TeaShopSpec{Image: "tea-shop:1.0"}},
	} {
		shop.Namespace = "default"
		if err := c.Create(ctx, shop); err != nil {
			fmt.Println(shop.Name, "rejected:", err)
		} else {
			fmt.Println(shop.Name, "created, image", shop.Spec.Image)
		}
		time.Sleep(300 * time.Millisecond) // let the cache of the webhook catch up
	}
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
north created, image registry.example.com/tea-shop:1.0
  warning: one replica: the shop closes during updates
south created, image ghcr.io/tea:1.0
west rejected: admission webhook "vteashop-v1.kb.io" denied the request: namespace default already has 2 shops, the limit is 2
```

Разбор:

- `north` отправлен с коротким именем, а сохранён с полным: клиент получил объект после дополнения.
- У `south` адрес уже есть, вебхук его не тронул. Предупреждение не мешает созданию; `kubectl` печатает такие строки сам.
- `west` отклонён, и сообщение называет имя вебхука, правило и предел.

## В кластере

Нужны три вещи: `Service` перед Pod оператора, сертификат и его корень в поле `caBundle` манифеста. Kubebuilder рассчитан на [cert-manager](../../../kubernetes/tools/cert-manager/overview.ru.md): раскомментируйте разделы `[WEBHOOK]` и `[CERTMANAGER]` в `config/default/kustomization.yaml`.

Цена вебхука — доступность. С `failurePolicy: Fail` магазин нельзя создать, пока оператор не отвечает. С `Ignore` запись пройдёт, но без проверки. Поэтому вебхук отвечает быстро, запущен в двух экземплярах и касается только своего типа.

## Когда вебхук не нужен

Запрет тега `latest` смотрит только на сам объект. Для этого есть **ValidatingAdmissionPolicy** — правило на языке CEL, которое выполняет сам API-сервер. Файл `policy.yaml`:

```yaml
apiVersion: admissionregistration.k8s.io/v1
kind: ValidatingAdmissionPolicy
metadata:
  name: teashop-image
spec:
  failurePolicy: Fail
  matchConstraints:
    resourceRules:
      - apiGroups: ["shop.example.com"]
        apiVersions: ["v1"]
        operations: ["CREATE", "UPDATE"]
        resources: ["teashops"]
  validations:
    - expression: "!object.spec.image.endsWith(':latest')"
      messageExpression: "'use an exact version instead of ' + object.spec.image"
---
apiVersion: admissionregistration.k8s.io/v1
kind: ValidatingAdmissionPolicyBinding
metadata:
  name: teashop-image
spec:
  policyName: teashop-image
  validationActions: ["Deny"]
```

Файл `shop.yaml`:

```yaml
apiVersion: shop.example.com/v1
kind: TeaShop
metadata:
  name: fresh
spec:
  image: tea-shop:latest
```

```bash
kubectl apply -f policy.yaml
sleep 5   # the server picks up a new policy within seconds
kubectl apply -f shop.yaml || true
```

```text
validatingadmissionpolicy.admissionregistration.k8s.io/teashop-image created
validatingadmissionpolicybinding.admissionregistration.k8s.io/teashop-image created
The teashops "fresh" is invalid: : ValidatingAdmissionPolicy 'teashop-image' with binding 'teashop-image' denied request: use an exact version instead of tea-shop:latest
```

Ни сервера, ни сертификатов: политика и её привязка — обычные объекты.

## Новая версия API

Поле `image` со строкой неудобно: тег приходится вырезать. В `v2` оно станет структурой из `repository` и `tag`. Удалить `v1` нельзя: на неё опираются манифесты пользователей. Поэтому сервер отдаёт обе версии, а хранит одну и переводит между ними через **вебхук преобразования** (conversion webhook).

Одна версия назначается центральной — **hub**, остальные переводятся в неё и из неё. Для трёх версий хватит двух пар функций, а не трёх.

```mermaid
flowchart LR
  A[client v2] -->|v2| S[API server]
  S -->|/convert| W[webhook]
  W -->|v1| S
  S --> E[(etcd: v1)]
```

Файл `api/v2/teashop_types.go`; `groupversion_info.go` скопируйте из `api/v1`, заменив версию:

```go
package v2

import (
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"

	shopv1 "example.com/teashop/api/v1"
)

type Image struct {
	// +required
	// +kubebuilder:validation:MinLength=1
	Repository string `json:"repository"`

	// +required
	// +kubebuilder:validation:MinLength=1
	Tag string `json:"tag"`
}

type TeaShopSpec struct {
	// +required
	Image Image `json:"image"`

	// +optional
	// +kubebuilder:default=2
	// +kubebuilder:validation:Minimum=0
	// +kubebuilder:validation:Maximum=10
	Replicas *int32 `json:"replicas,omitempty"`
}

// +kubebuilder:object:root=true
// +kubebuilder:subresource:status
// +kubebuilder:resource:shortName=ts

// TeaShop is one shop of the chain.
type TeaShop struct {
	metav1.TypeMeta `json:",inline"`

	// +optional
	metav1.ObjectMeta `json:"metadata,omitzero"`

	// +required
	Spec TeaShopSpec `json:"spec"`

	// +optional
	Status shopv1.TeaShopStatus `json:"status,omitzero"`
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

Над типом `v1` добавьте маркер `// +kubebuilder:storageversion`: в этой версии объекты хранятся. Файл `internal/webhook/v2/conversion.go`:

```go
package v2

import (
	"context"
	"strings"

	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/webhook/conversion"

	shopv1 "example.com/teashop/api/v1"
	shopv2 "example.com/teashop/api/v2"
)

// SetupConversionWithManager registers the /convert endpoint; v1 is the hub.
func SetupConversionWithManager(mgr ctrl.Manager) error {
	return ctrl.NewWebhookManagedBy(mgr, &shopv1.TeaShop{}).
		WithConverter(conversion.NewHubSpokeConverter(&shopv1.TeaShop{},
			conversion.NewSpokeConverter(&shopv2.TeaShop{}, V1ToV2, V2ToV1))).
		Complete()
}

func V1ToV2(_ context.Context, src *shopv1.TeaShop, dst *shopv2.TeaShop) error {
	dst.ObjectMeta, dst.Status = src.ObjectMeta, src.Status
	dst.Spec.Replicas = src.Spec.Replicas
	repository, tag := src.Spec.Image, "latest"
	// a colon before the last slash belongs to the port of the registry
	if i := strings.LastIndex(repository, ":"); i > strings.LastIndex(repository, "/") {
		repository, tag = repository[:i], repository[i+1:]
	}
	dst.Spec.Image = shopv2.Image{Repository: repository, Tag: tag}
	return nil
}

func V2ToV1(_ context.Context, src *shopv2.TeaShop, dst *shopv1.TeaShop) error {
	dst.ObjectMeta, dst.Status = src.ObjectMeta, src.Status
	dst.Spec.Replicas = src.Spec.Replicas
	dst.Spec.Image = src.Spec.Image.Repository + ":" + src.Spec.Image.Tag
	return nil
}
```

```bash
controller-gen object crd paths=./api/v1 paths=./api/v2 output:crd:artifacts:config=config/crd/bases
grep -E '^  (- |  )name: v|served:|storage:' config/crd/bases/shop.example.com_teashops.yaml
```

```text
    name: v1
    served: true
    storage: true
  - name: v2
    served: true
    storage: false
```

Проверка создаёт магазин в `v1`, а читает и меняет в `v2`:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"

	"github.com/go-logr/logr"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	clientgoscheme "k8s.io/client-go/kubernetes/scheme"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/envtest"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"
	"sigs.k8s.io/controller-runtime/pkg/webhook"

	shopv1 "example.com/teashop/api/v1"
	shopv2 "example.com/teashop/api/v2"
	webhookv2 "example.com/teashop/internal/webhook/v2"
)

func main() {
	scheme := runtime.NewScheme()
	must(errors.Join(clientgoscheme.AddToScheme(scheme), shopv1.AddToScheme(scheme), shopv2.AddToScheme(scheme)))
	env := &envtest.Environment{
		Scheme:                scheme,
		CRDDirectoryPaths:     []string{"config/crd/bases"},
		WebhookInstallOptions: envtest.WebhookInstallOptions{IgnoreSchemeConvertible: true},
	}
	cfg, err := env.Start()
	must(err)
	defer func() { _ = env.Stop() }()
	hooks := env.WebhookInstallOptions
	mgr, err := ctrl.NewManager(cfg, ctrl.Options{
		Scheme: scheme, Logger: logr.Discard(), Metrics: metricsserver.Options{BindAddress: "0"},
		WebhookServer: webhook.NewServer(webhook.Options{
			Host: hooks.LocalServingHost, Port: hooks.LocalServingPort, CertDir: hooks.LocalServingCertDir,
		}),
	})
	must(err)
	must(webhookv2.SetupConversionWithManager(mgr))
	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()
	go func() { must(mgr.Start(ctx)) }()
	for mgr.GetWebhookServer().StartedChecker()(nil) != nil {
		time.Sleep(100 * time.Millisecond)
	}

	c, err := client.New(cfg, client.Options{Scheme: scheme})
	must(err)
	key := client.ObjectKey{Namespace: "default", Name: "main"}
	must(c.Create(ctx, &shopv1.TeaShop{
		ObjectMeta: metav1.ObjectMeta{Namespace: key.Namespace, Name: key.Name},
		Spec:       shopv1.TeaShopSpec{Image: "registry.example.com:5000/tea-shop:1.0"},
	}))

	var v2 shopv2.TeaShop
	must(c.Get(ctx, key, &v2))
	fmt.Printf("read as v2: %+v\n", v2.Spec.Image)

	v2.Spec.Image.Tag = "2.0"
	must(c.Update(ctx, &v2))
	var v1 shopv1.TeaShop
	must(c.Get(ctx, key, &v1))
	fmt.Println("read as v1:", v1.Spec.Image)
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
read as v2: {Repository:registry.example.com:5000/tea-shop Tag:1.0}
read as v1: registry.example.com:5000/tea-shop:2.0
```

Объект один. Порт в адресе реестра не принят за тег, а изменение тега в `v2` видно тем, кто читает `v1`.

## Когда использовать

| Способ | Подходит | Не подходит |
|---|---|---|
| схема и CEL в CRD | свойства одного объекта своего типа | чужие типы, другие объекты |
| `ValidatingAdmissionPolicy` | правила команды для любых типов | изменение объекта, список других объектов |
| вебхук | вычисления, другие объекты, внешние данные | то, что выражает CEL |
| проверка в `Reconcile` | то, что меняется со временем | отказ до сохранения |
| [Kyverno, Gatekeeper](../../../kubernetes/modules/17-security/overview.ru.md) | политики всего кластера без кода | логика одного оператора |

## Попробуйте сами

1. Создайте `south` с `replicas: 11`. Кто отклонит запрос?

<details>
<summary>Ответ</summary>


Схема CRD: `Maximum=10`. Проверяющий вебхук не вызывается: схема проверяется раньше.


</details>

2. Уберите в программе паузу 300 мс. Что может измениться?

<details>
<summary>Ответ</summary>


Вебхук читает кэш, а тот отстаёт. Третий магазин может пройти: вебхук увидит только один или ни одного. Предел, посчитанный так, не строгий.


</details>

3. Создайте в `v2` магазин и прочитайте через `kubectl get teashops.v1.shop.example.com`. Что вернётся?

<details>
<summary>Ответ</summary>


Тот же объект с `image` одной строкой: сервер вызвал преобразование.


</details>

## Ошибки новичка

- ❌ Создавать другие объекты в вебхуке → ✅ это работа `Reconcile`: запрос могут отклонить после вебхука или выполнить как `--dry-run`.
- ❌ `resources: ["*"]` в вебхуке → ✅ только свой тип: сломанный вебхук остановит весь кластер.
- ❌ Положиться на вебхук как единственную защиту → ✅ оператор всё равно проверяет объект: он мог быть создан раньше правила.
- ❌ Переименовать поле в той же версии → ✅ новая версия и преобразование.

## Итоги

- Изменяющий вебхук дополняет объект, проверяющий решает судьбу запроса.
- Сначала схема, затем CEL и политика, и только потом вебхук.
- Вебхуку нужны сертификат, быстрый ответ и продуманный `failurePolicy`.
- Хранится одна версия, остальные получаются через hub.
- Перевод туда и обратно не должен терять данные.

## Дальше

Вебхук и оператор читают кэш, а магазинов становится тысячи. Что происходит с памятью и скоростью и как запустить два экземпляра, не споря за объекты, — [модуль 11](../11-performance-and-ha/overview.ru.md).

## Связанные материалы

- [Свои ресурсы (CRD)](../03-custom-resources/overview.ru.md)
- [Тестирование операторов](../09-testing/overview.ru.md)
- [cert-manager](../../../kubernetes/tools/cert-manager/overview.ru.md)
- [Безопасность Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md)

## Источники

- [Dynamic admission control](https://kubernetes.io/docs/reference/access-authn-authz/extensible-admission-controllers/)
- [Validating admission policy](https://kubernetes.io/docs/reference/access-authn-authz/validating-admission-policy/)
- [Versions in CustomResourceDefinitions](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definition-versioning/)
