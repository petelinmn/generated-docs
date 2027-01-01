---
title: "08 · Права и безопасность: базовая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: basics
slug: 08-rbac-and-security
part: 2
tags: [kubernetes, operator, rbac, security, pod-security]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 08 · Права и безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 07](../07-status-and-events/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Команда `make run` запускает оператор с правами разработчика, а это обычно администратор. В кластере оператор получит свою учётную запись, и всё, что не разрешено явно, закончится ошибкой `forbidden`. К концу модуля читатель умеет:

- выдать оператору ровно нужные права;
- проверить их до развёртывания;
- запустить контейнер без root.

## Модель: связка ключей

Управляющему сети чайных лавок дают связку ключей. Ключ от склада нужен каждый день, от сейфа — никогда. Если связку украдут, ущерб ограничен тем, что она открывает. Права оператора — такая же связка.

```mermaid
flowchart LR
  P[operator Pod] --> SA[ServiceAccount]
  SA --> B[ClusterRoleBinding]
  B --> R[ClusterRole: list of permissions]
  P -->|request| API[API server]
  API -->|"is it in the role?"| R
```

| Объект | Роль в схеме |
|---|---|
| `ServiceAccount` | учётная запись, от имени которой работает Pod |
| `Role`, `ClusterRole` | список разрешений: группа API, ресурс, глагол |
| `RoleBinding`, `ClusterRoleBinding` | кому выдана роль |

Устройство **RBAC** (role-based access control) подробно разобрано в [треке Kubernetes](../../../kubernetes/modules/10-namespaces-and-rbac/basics.ru.md). Главное здесь: разрешения только складываются, запрещающих правил нет.

## Подготовка

Проект `teashop` в состоянии после [модуля 07](../07-status-and-events/basics.ru.md) и кластер для разработки, где у вас права администратора. Программы сохраняйте в `demo/main.go` и запускайте `go run ./demo`.

## Права из маркеров

Над `Reconcile` стоят комментарии:

```go
// +kubebuilder:rbac:groups=shop.example.com,resources=teashops,verbs=get;list;watch
// +kubebuilder:rbac:groups=shop.example.com,resources=teashops/status,verbs=get;update;patch
// +kubebuilder:rbac:groups=apps,resources=deployments,verbs=get;list;watch;create;update;patch
// +kubebuilder:rbac:groups=events.k8s.io,resources=events,verbs=create;patch
```

Команда `make manifests` превращает их в файл роли:

```bash
cat config/rbac/role.yaml
```

```text
---
apiVersion: rbac.authorization.k8s.io/v1
kind: ClusterRole
metadata:
  name: manager-role
rules:
- apiGroups:
  - apps
  resources:
  - deployments
  verbs:
  - create
  - get
  - list
  - patch
  - update
  - watch
- apiGroups:
  - events.k8s.io
  resources:
  - events
  verbs:
  - create
  - patch
- apiGroups:
  - shop.example.com
  resources:
  - teashops
  verbs:
  - get
  - list
  - watch
- apiGroups:
  - shop.example.com
  resources:
  - teashops/status
  verbs:
  - get
  - patch
  - update
```

Каждому правилу соответствует строка кода:

| Код | Нужные глаголы |
|---|---|
| `r.Get` через кэш, `For`, `Owns` | `get`, `list`, `watch` |
| `CreateOrUpdate` | `create`, `update` |
| `r.Status().Patch` | `patch` на `teashops/status` |
| `r.Recorder.Eventf` | `create`, `patch` на `events` |

Кэш менеджера сначала получает список объектов, затем наблюдает за ним. Поэтому даже одному `Get` нужны `list` и `watch`. Подресурс `status` — отдельное право: оператор меняет статус магазина, но не его `spec`.

## Проверка прав

Создайте учётную запись и выдайте ей роль:

```bash
kubectl create namespace teashop-system
kubectl create serviceaccount teashop-controller-manager -n teashop-system
kubectl apply -f config/rbac/role.yaml
kubectl create clusterrolebinding teashop-manager --clusterrole=manager-role \
  --serviceaccount=teashop-system:teashop-controller-manager
```

```text
namespace/teashop-system created
serviceaccount/teashop-controller-manager created
clusterrole.rbac.authorization.k8s.io/manager-role created
clusterrolebinding.rbac.authorization.k8s.io/teashop-manager created
```

Параметр `--as` спрашивает сервер от чужого имени:

```bash
SA=system:serviceaccount:teashop-system:teashop-controller-manager
check() { printf '%-56s %s\n' "$*" "$(kubectl auth can-i "$@" --as=$SA -n default 2>/dev/null)"; }
check create deployments.apps
check delete deployments.apps
check get secrets
check update teashops.shop.example.com
check patch teashops.shop.example.com --subresource=status
```

```text
create deployments.apps                                  yes
delete deployments.apps                                  no
get secrets                                              no
update teashops.shop.example.com                         no
patch teashops.shop.example.com --subresource=status     yes
```

Права `delete` нет намеренно: Deployment удалит сборщик мусора кластера по ссылке на владельца ([модуль 06](../06-ownership-and-finalizers/basics.ru.md)).

## Reconcile под чужим именем

Проверка глаголов не гарантирует, что ничего не забыто. Надёжнее выполнить сам проход с правами оператора. Поле `Impersonate` делает для программы то же, что `--as` для `kubectl`:

```go
package main

import (
	"context"
	"fmt"

	appsv1 "k8s.io/api/apps/v1"
	corev1 "k8s.io/api/core/v1"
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

	cfg := ctrl.GetConfigOrDie()
	admin, err := client.New(cfg, client.Options{Scheme: scheme})
	must(err)
	cfg.Impersonate.UserName = "system:serviceaccount:teashop-system:teashop-controller-manager"
	operator, err := client.New(cfg, client.Options{Scheme: scheme})
	must(err)

	key := client.ObjectKey{Namespace: "default", Name: "rights"}
	metadata := metav1.ObjectMeta{Namespace: key.Namespace, Name: key.Name}
	_ = admin.Delete(ctx, &appsv1.Deployment{ObjectMeta: metadata})
	_ = admin.Delete(ctx, &shopv1.TeaShop{ObjectMeta: metadata})
	must(admin.Create(ctx, &shopv1.TeaShop{ObjectMeta: metadata, Spec: shopv1.TeaShopSpec{Image: "tea-shop:1.0"}}))

	r := &controller.TeaShopReconciler{Client: operator, Scheme: scheme, Recorder: events.NewFakeRecorder(10)}
	_, err = r.Reconcile(ctx, ctrl.Request{NamespacedName: key})
	fmt.Println("reconcile:", err)

	fmt.Println("list secrets:", operator.List(ctx, &corev1.SecretList{}))
	fmt.Println("delete deployment:", operator.Delete(ctx, &appsv1.Deployment{ObjectMeta: metadata}))
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
reconcile: <nil>
list secrets: secrets is forbidden: User "system:serviceaccount:teashop-system:teashop-controller-manager" cannot list resource "secrets" in API group "" at the cluster scope
delete deployment: deployments.apps "rights" is forbidden: User "system:serviceaccount:teashop-system:teashop-controller-manager" cannot delete resource "deployments" in API group "apps" in the namespace "default"
```

Проход завершился без ошибок: прав хватает. Два последних запроса запрещены, и сообщение сервера называет всё, что нужно для исправления: кто, глагол, ресурс, группу и пространство имён. Из него получается маркер, если право действительно нужно.

## Контейнер без root

Права в API — половина дела. Вторая — что может процесс на узле. Профиль безопасности `restricted` требует, чтобы контейнер не работал от root и не мог повысить привилегии. Включите его для пространства имён оператора и попробуйте создать обычный Pod. Файл `plain.yaml`:

```yaml
apiVersion: v1
kind: Pod
metadata:
  name: plain
  namespace: teashop-system
spec:
  containers:
    - name: manager
      image: tea-operator:1.0
```

```bash
kubectl label namespace teashop-system pod-security.kubernetes.io/enforce=restricted --overwrite
kubectl apply -f plain.yaml || true
```

```text
namespace/teashop-system labeled
Error from server (Forbidden): error when creating "plain.yaml": pods "plain" is forbidden: violates PodSecurity "restricted:latest": allowPrivilegeEscalation != false (container "manager" must set securityContext.allowPrivilegeEscalation=false), unrestricted capabilities (container "manager" must set securityContext.capabilities.drop=["ALL"]), runAsNonRoot != true (pod or container "manager" must set securityContext.runAsNonRoot=true), seccompProfile (pod or container "manager" must set securityContext.seccompProfile.type to "RuntimeDefault" or "Localhost")
```

Сервер перечислил все нарушения. Исправленный `safe.yaml`:

```yaml
apiVersion: v1
kind: Pod
metadata:
  name: safe
  namespace: teashop-system
spec:
  securityContext:
    runAsNonRoot: true
    seccompProfile:
      type: RuntimeDefault
  containers:
    - name: manager
      image: tea-operator:1.0
      securityContext:
        allowPrivilegeEscalation: false
        readOnlyRootFilesystem: true
        capabilities:
          drop: ["ALL"]
```

```bash
kubectl apply -f safe.yaml
```

```text
pod/safe created
```

Манифест Kubebuilder в `config/manager/manager.yaml` уже содержит эти настройки, а `Dockerfile` запускает оператор от пользователя `65532` в образе без оболочки. Подробнее о профилях — в [модуле о безопасности Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md).

## Когда использовать

| Вариант | Подходит | Не подходит |
|---|---|---|
| `ClusterRole` с точными правилами | оператор для всего кластера | — |
| `Role` в одном пространстве имён | оператор одной команды | ресурсы без пространства имён |
| `cluster-admin` | никогда для работающего оператора | быстрый способ «починить» `forbidden` |
| звёздочка `*` в глаголах или ресурсах | — | откроет и те ресурсы, которых ещё нет |

## Попробуйте сами

1. Уберите `list` и `watch` для `teashops` и запустите оператор в кластере. Что случится?

<details>
<summary>Ответ</summary>


Кэш не сможет заполниться: в журнале повторяется `forbidden … cannot list resource "teashops"`, а менеджер завершится по тайм-ауту синхронизации кэша (по умолчанию 2 минуты).


</details>

2. Оператор начал читать `ConfigMap` через `r.Get`. Какие права добавить?

<details>
<summary>Ответ</summary>


`get;list;watch` на `configmaps` в группе `""`: чтение идёт через кэш. Если нужен один известный объект, лучше ограничить кэш по имени или читать через `mgr.GetAPIReader()` — тогда хватит `get`.


</details>

3. Почему `check update teashops` вернул `no`, хотя оператор меняет магазин?

<details>
<summary>Ответ</summary>


Он меняет только подресурс `status`, а это отдельное право. `spec` принадлежит пользователю.


</details>

## Ошибки новичка

- ❌ Проверять оператор только через `make run` → ✅ прогонять проход с `Impersonate` или в кластере.
- ❌ Выдать `cluster-admin` после первого `forbidden` → ✅ прочитать сообщение и добавить один глагол.
- ❌ Изменить `config/rbac/role.yaml` руками → ✅ изменить маркер: файл перезапишет `make manifests`.
- ❌ `get;list` на все `secrets` → ✅ право на именованный `Secret` в своём пространстве имён.

## Итоги

- Pod работает от имени `ServiceAccount`, права описывает роль.
- Маркеры держат права рядом с кодом, которому они нужны.
- Чтение через кэш требует `get`, `list` и `watch`.
- `can-i --as` и `Impersonate` находят нехватку прав до развёртывания.
- Контейнер оператора проходит профиль `restricted`.

## Дальше

Проверки в этом модуле запускались вручную. Как превратить их в тесты, которые идут при каждом изменении, — в [модуле 09](../09-testing/overview.ru.md).

## Связанные материалы

- [Статус и события](../07-status-and-events/overview.ru.md)
- [Владение и финализаторы](../06-ownership-and-finalizers/overview.ru.md)
- [Пространства имён и RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)
- [Безопасность Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md)

## Источники

- [Using RBAC authorization](https://kubernetes.io/docs/reference/access-authn-authz/rbac/)
- [RBAC markers](https://book.kubebuilder.io/reference/markers/rbac.html)
- [Pod Security Standards](https://kubernetes.io/docs/concepts/security/pod-security-standards/)
