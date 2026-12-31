---
title: "01 · API и цикл согласования: базовая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: basics
slug: 01-api-and-controllers
part: 1
tags: [kubernetes, operator, controller, reconciliation, kubernetes-api]
versions: "Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# 01 · API и цикл согласования: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [архитектура Kubernetes](../../../kubernetes/modules/02-architecture/basics.ru.md), [Deployment](../../../kubernetes/modules/05-deployments/basics.ru.md), [CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

«Лавку чая» развёртывают в Kubernetes, и часть её обслуживания повторяется вручную. Оператор должен делать это сам. Прежде чем писать код, нужно понять модель, по которой работает весь Kubernetes. К концу модуля читатель умеет:

- читать объект API и различать `metadata`, `spec`, `status`;
- объяснить, что делает контроллер;
- писать идемпотентное согласование.

## Модель: термостат

Термостату задают температуру, и он сам включает и выключает нагрев. Ему не нужно знать, почему стало холоднее: достаточно сравнить желаемое с действительным.

```mermaid
flowchart LR
  U["user"] -->|"spec"| API["API server (etcd)"]
  API -->|"watch"| C["controller"]
  C -->|"create / update / delete"| API
  C -->|"status"| API
```

Такой повторяющийся цикл называют **согласованием** (reconciliation), а программу, выполняющую его, — **контроллером**. **Оператор** — контроллер со своими типами ресурсов и знаниями о конкретном приложении.

## Объект

| Часть | Содержимое | Кто пишет |
|---|---|---|
| `apiVersion`, `kind` | тип | клиент |
| `metadata` | имя, namespace, метки, `uid`, `resourceVersion`, `generation` | клиент и сервер |
| `spec` | желаемое состояние | пользователь |
| `status` | наблюдаемое состояние | контроллер |

## API без контроллеров

Для опытов не нужен кластер: **envtest** из controller-runtime запускает только `etcd` и `kube-apiserver`.

```bash
go run sigs.k8s.io/controller-runtime/tools/setup-envtest@release-0.25 use -p path
```

Команда скачивает бинарные файлы и печатает путь к ним. Выводы трека получены на таком сервере версии 1.38. Те же команды работают в кластере kind, но там контроллеры сразу изменят объекты.

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: shop
  labels:
    app: shop
spec:
  replicas: 3
  selector:
    matchLabels:
      app: shop
  template:
    metadata:
      labels:
        app: shop
    spec:
      containers:
        - name: web
          image: nginx:1.29
```

```bash
kubectl delete deployment shop --ignore-not-found > /dev/null
kubectl apply -f shop.yaml
kubectl get deployment shop -o jsonpath='spec.replicas={.spec.replicas} generation={.metadata.generation}{"\n"}'
kubectl get deployment shop -o jsonpath='status={.status}{"\n"}'
kubectl get pods
```

```text
deployment.apps/shop created
spec.replicas=3 generation=1
status={}
No resources found in default namespace.
```

Разбор:

- Объект принят и получил `generation`.
- `status` пуст, подов нет: выполнять желаемое некому. В настоящем кластере это делают контроллеры Deployment и ReplicaSet.

Всё это — обычный HTTP API:

```bash
MSYS_NO_PATHCONV=1 kubectl get --raw /apis/apps/v1 | grep -o '"name":"deployments[^"]*"'
MSYS_NO_PATHCONV=1 kubectl get --raw /api/v1/namespaces/default | grep -o '"kind":"[A-Za-z]*"'
```

```text
"name":"deployments"
"name":"deployments/scale"
"name":"deployments/status"
"kind":"Namespace"
```

## Уровень, а не событие

```go
package main

import (
	"fmt"
	"slices"
)

type Shop struct{ Replicas int } // desired state (spec)

type Cluster struct {
	pods []string
	next int
}

// Reconcile looks at the current level, not at what has happened.
func Reconcile(desired Shop, c *Cluster) {
	for len(c.pods) < desired.Replicas {
		c.next++
		c.pods = append(c.pods, fmt.Sprintf("web-%d", c.next))
		fmt.Println("  create", c.pods[len(c.pods)-1])
	}
	for len(c.pods) > desired.Replicas {
		fmt.Println("  delete", c.pods[len(c.pods)-1])
		c.pods = c.pods[:len(c.pods)-1]
	}
}

func main() {
	cluster := &Cluster{}
	shop := Shop{Replicas: 2}

	fmt.Println("first run")
	Reconcile(shop, cluster)

	fmt.Println("a pod died")
	cluster.pods = slices.Delete(cluster.pods, 0, 1)
	Reconcile(shop, cluster)

	fmt.Println("nothing changed")
	Reconcile(shop, cluster)

	fmt.Println("two edits happened, only the last one matters")
	shop.Replicas = 5
	shop.Replicas = 1
	Reconcile(shop, cluster)
	fmt.Println(cluster.pods)
}
```

```text
first run
  create web-1
  create web-2
a pod died
  create web-3
nothing changed
two edits happened, only the last one matters
  delete web-3
[web-2]
```

Разбор:

- Функция получает только желаемое и действительное.
- Гибель пода исправилась тем же кодом, что и первый запуск.
- Повторный вызов без изменений ничего не делает — это **идемпотентность**.
- Промежуточное значение 5 контроллер не увидел и не должен был.

Реакция на события («под удалён — создай») ломается, когда событие пропущено: контроллер перезапускался или соединение оборвалось.

## Когда использовать

**Оператор подходит**, когда эксплуатация требует решений: порядок обновления, восстановление из копии, переключение ролей.

**Не подходит**, когда достаточно применить манифесты.

| Средство | Что делает | После установки |
|---|---|---|
| Helm, Kustomize | формируют манифесты | ничего не следит |
| GitOps | держит кластер равным репозиторию | следит за манифестами |
| Оператор | выполняет свою логику | следит за смыслом |

## Попробуйте сами

<details>
<summary>Что сделает `Reconcile` из примера, если `Replicas = 0`?</summary>


Удалит все поды: уровень равен нулю.


</details>

<details>
<summary>Почему `status` не хранят в `spec`?</summary>


Их пишут разные участники с разными правами; обновление статуса не должно менять желаемое состояние.


</details>

## Ошибки новичка

- ❌ «Создать» без проверки, есть ли уже → ✅ сравнить и создать недостающее.
- ❌ Хранить состояние в памяти контроллера → ✅ читать из кластера.
- ❌ Ждать внутри согласования → ✅ вернуться позже.
- ❌ Писать наблюдаемое в `spec` → ✅ в `status`.

## Итоги

- API хранит намерения, контроллеры их выполняют.
- Согласование смотрит на уровень.
- Идемпотентность обязательна.

**Дальше:** как программа на Go читает объекты и узнаёт об изменениях — [модуль 02](../02-client-go/overview.ru.md).

## Связанные материалы

- [CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)
- [Архитектура Kubernetes](../../../kubernetes/modules/02-architecture/overview.ru.md)
- [Deployment](../../../kubernetes/modules/05-deployments/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)

## Источники

- [Objects in Kubernetes](https://kubernetes.io/docs/concepts/overview/working-with-objects/)
- [Controllers](https://kubernetes.io/docs/concepts/architecture/controller/)
- [envtest](https://book.kubebuilder.io/reference/envtest.html)
