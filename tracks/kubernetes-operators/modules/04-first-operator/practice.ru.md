---
title: "Практикум: 04 · Первый оператор"
lang: ru
track: kubernetes-operators
kind: module
doc: practice
slug: 04-first-operator
part: 1
tags: [kubernetes, operator, kubebuilder, controller-runtime, reconcile]
versions: "Go 1.27, Kubebuilder 4.16, controller-runtime 0.25, Kubernetes 1.34"
status: draft
updated: 2027-01-02
---

# Практикум: 04 · Первый оператор

🌐 **Русский** · [English](practice.en.md)

Оператор создаётся с пустой папки, запускается на вашей машине и начинает управлять Deployment в кластере.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен кластер kind `learn` из [практикума Kubernetes](../../../kubernetes/modules/03-local-cluster-and-kubectl/practice.ru.md).

Ещё нужен Go 1.27. Kubebuilder ставится в папку проекта.

```bash
kubectl config use-context kind-learn                        # the learning cluster, not another one
kubectl create namespace learn-op4
kubectl config set-context --current --namespace=learn-op4
mkdir teashop && cd teashop
mkdir tools; GOBIN="$(pwd -W 2>/dev/null || pwd)/tools" go install sigs.k8s.io/kubebuilder/v4@v4.16.0 2>&1 | grep -v downloading; ls tools
```

```text
Switched to context "kind-learn".
namespace/learn-op4 created
Context "kind-learn" modified.
kubebuilder.exe
```

## Часть 1. Заготовка

```bash
tools/kubebuilder init --domain example.com --repo example.com/teashop > init.log 2>&1; tail -1 init.log
tools/kubebuilder create api --group tea --version v1 --kind TeaShop --resource --controller --make=false > api.log 2>&1
ls; ls api/v1 internal/controller
```

```text
$ kubebuilder create api
AGENTS.md
Dockerfile
Makefile
PROJECT
README.md
api
api.log
cmd
config
go.mod
go.sum
hack
init.log
internal
test
tools
api/v1:
groupversion_info.go
teashop_types.go
internal/controller:
suite_test.go
teashop_controller.go
teashop_controller_test.go
```

На Windows Kubebuilder пишет `host not supported`, но проект создаёт.

## Часть 2. Поля ресурса

```bash
cat > api/v1/teashop_types.go <<'EOT'
package v1

import (
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
)

// TeaShopSpec defines the desired state.
type TeaShopSpec struct {
	// +kubebuilder:validation:MinLength=1
	Image string `json:"image"`
	// +optional
	// +kubebuilder:default=2
	// +kubebuilder:validation:Minimum=0
	// +kubebuilder:validation:Maximum=10
	Replicas *int32 `json:"replicas,omitempty"`
}

// TeaShopStatus defines the observed state.
type TeaShopStatus struct {
	// +optional
	ReadyReplicas int32 `json:"readyReplicas"`
}

// +kubebuilder:object:root=true
// +kubebuilder:subresource:status
// +kubebuilder:resource:shortName=ts
// +kubebuilder:printcolumn:name="Ready",type=integer,JSONPath=`.status.readyReplicas`

// TeaShop is the Schema for the teashops API.
type TeaShop struct {
	metav1.TypeMeta   `json:",inline"`
	metav1.ObjectMeta `json:"metadata,omitempty"`

	Spec   TeaShopSpec   `json:"spec"`
	Status TeaShopStatus `json:"status,omitempty"`
}

// +kubebuilder:object:root=true

// TeaShopList contains a list of TeaShop.
type TeaShopList struct {
	metav1.TypeMeta `json:",inline"`
	metav1.ListMeta `json:"metadata,omitempty"`
	Items           []TeaShop `json:"items"`
}

func init() {
	SchemeBuilder.Register(func(s *runtime.Scheme) error {
		s.AddKnownTypes(SchemeGroupVersion, &TeaShop{}, &TeaShopList{})
		return nil
	})
}
EOT
```

## Часть 3. Логика

```bash
cat > internal/controller/teashop_controller.go <<'EOT'
package controller

import (
	"context"

	appsv1 "k8s.io/api/apps/v1"
	corev1 "k8s.io/api/core/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/controller/controllerutil"
	logf "sigs.k8s.io/controller-runtime/pkg/log"

	teav1 "example.com/teashop/api/v1"
)

// TeaShopReconciler reconciles a TeaShop object.
type TeaShopReconciler struct {
	client.Client
	Scheme *runtime.Scheme
}

// +kubebuilder:rbac:groups=tea.example.com,resources=teashops,verbs=get;list;watch
// +kubebuilder:rbac:groups=tea.example.com,resources=teashops/status,verbs=update
// +kubebuilder:rbac:groups=apps,resources=deployments,verbs=get;list;watch;create;update

// Reconcile makes the Deployment match the TeaShop.
func (r *TeaShopReconciler) Reconcile(ctx context.Context, req ctrl.Request) (ctrl.Result, error) {
	var shop teav1.TeaShop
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
	logf.FromContext(ctx).Info("deployment " + string(op))

	if shop.Status.ReadyReplicas != dep.Status.ReadyReplicas {
		shop.Status.ReadyReplicas = dep.Status.ReadyReplicas
		return ctrl.Result{}, r.Status().Update(ctx, &shop)
	}
	return ctrl.Result{}, nil
}

// SetupWithManager registers the controller.
func (r *TeaShopReconciler) SetupWithManager(mgr ctrl.Manager) error {
	return ctrl.NewControllerManagedBy(mgr).For(&teav1.TeaShop{}).Owns(&appsv1.Deployment{}).Named("teashop").Complete(r)
}
EOT
```

## Часть 4. Генерация

```bash
gen() { go run sigs.k8s.io/controller-tools/cmd/controller-gen@v0.22.0 "$@" 2>&1 | grep -v downloading; }
gen object paths=./api/v1
gen rbac:roleName=manager-role crd paths=./api/v1 paths=./internal/controller output:crd:artifacts:config=config/crd/bases
ls config/crd/bases
sed -n '/^rules/,$p' config/rbac/role.yaml
go vet ./api/... ./cmd/... && echo "compiles"
```

```text
tea.example.com_teashops.yaml
rules:
- apiGroups:
  - apps
  resources:
  - deployments
  verbs:
  - create
  - get
  - list
  - update
  - watch
- apiGroups:
  - tea.example.com
  resources:
  - teashops
  verbs:
  - get
  - list
  - watch
- apiGroups:
  - tea.example.com
  resources:
…
```

**Проверка:** комментарии `+kubebuilder` превратились в CRD и список прав.

## Часть 5. Запуск

```bash
kubectl apply -f config/crd/bases
kubectl wait --for=condition=Established crd/teashops.tea.example.com
go build -o manager.exe ./cmd
./manager.exe --metrics-bind-address=0 --health-probe-bind-address=127.0.0.1:0 > operator.log 2>&1 & OPERATOR=$!
until grep -q 'Starting workers' operator.log; do sleep 1; done; echo started
```

```text
Warning: unrecognized format "int32"
customresourcedefinition.apiextensions.k8s.io/teashops.tea.example.com created
customresourcedefinition.apiextensions.k8s.io/teashops.tea.example.com condition met
started
```

## Часть 6. Оператор работает

```bash
cat > shop.yaml <<'EOT'
apiVersion: tea.example.com/v1
kind: TeaShop
metadata: {name: main}
spec: {image: "nginx:1.29"}
EOT
kubectl apply -f shop.yaml; sleep 2
kubectl rollout status deployment/main | tail -1; sleep 1
kubectl get ts
kubectl get deployment main -o jsonpath='image={.spec.template.spec.containers[0].image} owner={.metadata.ownerReferences[0].kind}{"\n"}'
kubectl scale deployment main --replicas=5; sleep 2
kubectl get deployment main -o jsonpath='replicas={.spec.replicas}{"\n"}'
```

```text
teashop.tea.example.com/main created
deployment "main" successfully rolled out
NAME   READY
main   2
image=nginx:1.29 owner=TeaShop
deployment.apps/main scaled
replicas=2
```

**Проверка:** Deployment создал оператор. Ручное изменение числа копий он отменил: источник правды — `TeaShop`.

## Часть 7. Оператор остановлен

```bash
kill $OPERATOR; wait $OPERATOR 2>/dev/null
kubectl delete deployment main; sleep 2; kubectl get deployments
./manager.exe --metrics-bind-address=0 --health-probe-bind-address=127.0.0.1:0 > operator2.log 2>&1 & OPERATOR=$!
until kubectl get deployment main >/dev/null 2>&1; do sleep 1; done; kubectl get deployments -o name
grep -o 'deployment created' operator2.log
```

```text
deployment.apps "main" deleted from learn-op4 namespace
No resources found in learn-op4 namespace.
deployment.apps/main
deployment created
```

**Проверка:** пока оператор не работал, никто ничего не исправлял. После запуска он сверил всё заново, хотя события удаления не видел.

## Часть 8. Удаление

```bash
kubectl delete ts main; sleep 3; kubectl get deployments
```

```text
teashop.tea.example.com "main" deleted from learn-op4 namespace
No resources found in learn-op4 namespace.
```

**Проверка:** Deployment удалён вместе с владельцем, код для этого не понадобился.

## Убрать за собой

```bash
kill $OPERATOR
kubectl delete crd teashops.tea.example.com
kubectl config set-context --current --namespace=default
kubectl delete namespace learn-op4
cd .. && rm -r teashop
```

```text
customresourcedefinition.apiextensions.k8s.io "teashops.tea.example.com" deleted
Context "kind-learn" modified.
namespace "learn-op4" deleted
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
