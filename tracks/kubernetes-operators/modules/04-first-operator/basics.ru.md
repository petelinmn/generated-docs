---
title: "04 · Первый оператор: базовая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: basics
slug: 04-first-operator
part: 1
tags: [kubernetes, operator, kubebuilder, controller-runtime, reconcile]
versions: "Go 1.27, Kubebuilder 4.16, controller-runtime 0.25, controller-gen 0.22, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 04 · Первый оператор: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-custom-resources/basics.ru.md), [модуль 02](../02-client-go/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

[CRD](../03-custom-resources/basics.ru.md) хранит объект «магазин», но сам по себе ничего не запускает. «Лавке чая» нужно, чтобы из объекта `TeaShop` появлялся работающий сайт и оставался таким, как описано. Это делает контроллер. К концу модуля читатель умеет:

- создать проект Kubebuilder;
- описать ресурс типами Go;
- написать `Reconcile`, создающий Deployment;
- запустить оператор и проверить его.

## Модель: сверять и исправлять

```mermaid
flowchart LR
  T[TeaShop: replicas 3] --> R[Reconcile]
  D[Deployment] --> R
  R -->|create or update| D
  R -->|readyReplicas| T
```

**Согласование** (reconciliation) — сравнить желаемое с имеющимся и исправить разницу. Функция не получает «что случилось»: только имя объекта. Поэтому она одинаково работает после создания, правки, чужого вмешательства и перезапуска.

## Подготовка

Нужны Go и `kubectl`, кластер — [kind](../../../kubernetes/overview.ru.md).

```bash
go install sigs.k8s.io/kubebuilder/v4@v4.16.0
mkdir teashop && cd teashop
kubebuilder init --domain example.com --repo example.com/teashop
kubebuilder create api --group shop --version v1 --kind TeaShop --resource --controller
```

> Kubebuilder официально поддерживает Linux и macOS. Под Windows 4.16 установился и создал проект, но пишет `host not supported: windows` при поиске внешних плагинов, а `create api` без `make` завершается ошибкой после создания файлов; флаг `--make=false` это убирает.

Что появилось:

| Путь | Что там |
|---|---|
| `api/v1/teashop_types.go` | типы ресурса |
| `internal/controller/teashop_controller.go` | `Reconcile` |
| `cmd/main.go` | запуск менеджера |
| `config/` | CRD, RBAC, Deployment самого оператора |

## Типы

В `teashop_types.go` заменить `Spec` и `Status` и добавить маркеры над `TeaShop`:

```go
// TeaShopSpec defines the desired state of TeaShop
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

// TeaShopStatus defines the observed state of TeaShop.
type TeaShopStatus struct {
	// +optional
	ReadyReplicas int32 `json:"readyReplicas"`
}

// +kubebuilder:object:root=true
// +kubebuilder:subresource:status
// +kubebuilder:resource:shortName=ts
// +kubebuilder:printcolumn:name="Ready",type=integer,JSONPath=`.status.readyReplicas`
// type TeaShop struct { ... }  stays as generated
```

**Маркер** — комментарий `// +kubebuilder:...`, который читает генератор `controller-gen`: из него получаются проверки схемы, значения по умолчанию, столбцы.

## Reconcile

В `teashop_controller.go`:

```go
func (r *TeaShopReconciler) Reconcile(ctx context.Context, req ctrl.Request) (ctrl.Result, error) {
	log := logf.FromContext(ctx)

	var shop shopv1.TeaShop
	if err := r.Get(ctx, req.NamespacedName, &shop); err != nil {
		return ctrl.Result{}, client.IgnoreNotFound(err)
	}

	dep := appsv1.Deployment{ObjectMeta: metav1.ObjectMeta{Name: shop.Name, Namespace: shop.Namespace}}
	op, err := controllerutil.CreateOrUpdate(ctx, r.Client, &dep, func() error {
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
		return controllerutil.SetControllerReference(&shop, &dep, r.Scheme)
	})
	if err != nil {
		return ctrl.Result{}, err
	}
	if op != controllerutil.OperationResultNone {
		log.Info("deployment "+string(op), "name", dep.Name)
	}

	if shop.Status.ReadyReplicas != dep.Status.ReadyReplicas {
		shop.Status.ReadyReplicas = dep.Status.ReadyReplicas
		if err := r.Status().Update(ctx, &shop); err != nil {
			return ctrl.Result{}, err
		}
	}
	return ctrl.Result{}, nil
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

Нужные импорты: `appsv1 "k8s.io/api/apps/v1"`, `corev1 "k8s.io/api/core/v1"`, `metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"`, `"sigs.k8s.io/controller-runtime/pkg/controller/controllerutil"`.

Разбор:

- Объекта нет (его удалили) — `IgnoreNotFound` превращает это в успех.
- `CreateOrUpdate` читает Deployment, вызывает функцию и пишет, только если что-то изменилось.
- Функция меняет лишь нужные поля: остальные, заполненные сервером, сохраняются.
- `SetControllerReference` записывает, что Deployment принадлежит этому `TeaShop`.
- `Owns` — изменения такого Deployment тоже запускают `Reconcile` владельца.

## Генерация и запуск

```bash
make generate manifests   # deepcopy, CRD, RBAC
make install              # apply CRD to the current cluster
make run                  # run the operator on your machine
```

> ⚠️ Проверить: цели `make` не запускались (на машине проверки нет `make`); ниже — эквивалентные команды, они выполнены.

Без `make` то же делают команды:

```bash
go run sigs.k8s.io/controller-tools/cmd/controller-gen@v0.22.0 object:headerFile=hack/boilerplate.go.txt paths=./api/v1
go run sigs.k8s.io/controller-tools/cmd/controller-gen@v0.22.0 rbac:roleName=manager-role crd paths=./api/v1 paths=./internal/controller output:crd:artifacts:config=config/crd/bases
kubectl apply -f config/crd/bases
go run ./cmd
```

`shop.yaml`:

```yaml
apiVersion: shop.example.com/v1
kind: TeaShop
metadata:
  name: main
spec:
  image: tea-shop:1.0
```

В другом терминале:

```bash
kubectl apply -f shop.yaml
kubectl get deploy main -o jsonpath='replicas={.spec.replicas} image={.spec.template.spec.containers[0].image} owner={.metadata.ownerReferences[0].kind}{"\n"}'
kubectl patch ts main --type=merge -p '{"spec":{"replicas":3}}'
kubectl scale deploy main --replicas=9
kubectl get deploy main -o jsonpath='replicas={.spec.replicas}{"\n"}'
```

```text
teashop.shop.example.com/main created
replicas=2 image=tea-shop:1.0 owner=TeaShop
teashop.shop.example.com/main patched
deployment.apps/main scaled
replicas=3
```

Ручное масштабирование до 9 отменено: источник правды — `TeaShop`. Проверка выполнена на временном API-сервере envtest; в нём нет подов и встроенных контроллеров, поэтому `readyReplicas` выставлялось вручную:

```bash
kubectl patch deploy main --subresource=status --type=merge -p '{"status":{"replicas":3,"readyReplicas":3}}'
kubectl get ts main
```

```text
NAME   READY
main   3
```

## Когда использовать

| Критерий | Оператор | Helm |
|---|---|---|
| исправляет чужие правки | постоянно | нет, до следующего `upgrade` |
| своя логика (резервные копии, переключения) | да | нет |
| что сопровождать | программу | шаблоны |

## Попробуйте сами

<details>
<summary>Удалите Deployment `main`. Что произойдёт?</summary>


Оператор получит событие по дочернему объекту и создаст Deployment заново.


</details>

<details>
<summary>Что изменится, если убрать `.Owns(...)`?</summary>


Правки и удаление Deployment не будут запускать `Reconcile`: расхождение исправится только при изменении самого `TeaShop` или повторной сверке кэша.


</details>

## Ошибки новичка

- ❌ Перезаписывать `dep.Spec` целиком → ✅ менять нужные поля, иначе каждый раз будет «изменение».
- ❌ Считать, что `Reconcile` вызывается по разу на событие → ✅ писать идемпотентно.
- ❌ Забыть маркер RBAC → ✅ в кластере будет `forbidden`, а `make run` с правами администратора это скроет.

## Итоги

- Оператор = CRD + контроллер.
- `Reconcile` сверяет и исправляет.
- Типы и маркеры порождают CRD и права.
- `Owns` следит за дочерними объектами.

**Дальше:** что делать с повторами, конфликтами и чужими полями: [модуль 05](../05-reconcile-patterns/overview.ru.md).

## Связанные материалы

- [Свои ресурсы](../03-custom-resources/overview.ru.md)
- [Шаблоны согласования](../05-reconcile-patterns/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)
- [Go](../../../golang/overview.ru.md)

## Источники

- [Kubebuilder: quick start](https://book.kubebuilder.io/quick-start.html)
- [Markers](https://book.kubebuilder.io/reference/markers.html)
- [controllerutil](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.0/pkg/controller/controllerutil)
