---
title: "06 · Владение и финализаторы: базовая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: basics
slug: 06-ownership-and-finalizers
part: 2
tags: [kubernetes, operator, owner-references, finalizers, garbage-collection]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 06 · Владение и финализаторы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 05](../05-reconcile-patterns/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Магазин удаляют. Вместе с ним должны уйти Deployment и прочие объекты, а также DNS-запись у внешнего провайдера. О первых кластер может позаботиться сам, о записи он не знает. К концу модуля читатель умеет:

- назначить владельца дочернему объекту;
- задержать удаление финализатором;
- очистить внешний ресурс и разобраться с зависшим объектом.

## Модель: два способа убрать за собой

```mermaid
flowchart TD
  X[kubectl delete teashop] --> F{finalizers?}
  F -->|yes| M[deletionTimestamp set, object stays]
  M --> C[operator cleans up and removes finalizer]
  C --> G
  F -->|no| G[object removed]
  G --> GC[garbage collector removes owned objects]
```

## Подготовка

Тот же проект и API-сервер, что в модуле 05. Программы запускаются так же: `go run ./demo`.

## Ссылка на владельца

**Ссылка на владельца** (owner reference) — запись в метаданных дочернего объекта: кому он принадлежит. Владельцем здесь служит ConfigMap, чтобы пример не зависел от CRD:

```go
package main

import (
	"context"
	"errors"
	"fmt"

	corev1 "k8s.io/api/core/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/client-go/kubernetes/scheme"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/controller/controllerutil"
)

func configMap(namespace, name string) *corev1.ConfigMap {
	return &corev1.ConfigMap{ObjectMeta: metav1.ObjectMeta{Namespace: namespace, Name: name}}
}

func main() {
	ctx := context.Background()
	c, err := client.New(ctrl.GetConfigOrDie(), client.Options{})
	must(err)
	for _, name := range []string{"shop", "other", "menu"} {
		_ = c.Delete(ctx, configMap("default", name))
	}

	shop := configMap("default", "shop")
	other := configMap("default", "other")
	must(c.Create(ctx, shop))
	must(c.Create(ctx, other))

	menu := configMap("default", "menu")
	must(controllerutil.SetControllerReference(shop, menu, scheme.Scheme))
	must(c.Create(ctx, menu))
	ref := menu.OwnerReferences[0]
	fmt.Println("owner:", ref.Kind, ref.Name, "uid matches:", ref.UID == shop.UID)
	fmt.Println("controller:", *ref.Controller, "blockOwnerDeletion:", *ref.BlockOwnerDeletion)

	err = controllerutil.SetControllerReference(other, menu, scheme.Scheme)
	var owned *controllerutil.AlreadyOwnedError
	fmt.Println("second controller rejected:", errors.As(err, &owned))

	foreign := configMap("kube-system", "menu")
	fmt.Println(controllerutil.SetControllerReference(shop, foreign, scheme.Scheme))
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
owner: ConfigMap shop uid matches: true
controller: true blockOwnerDeletion: true
second controller rejected: true
cross-namespace owner references are disallowed, owner's namespace default, obj's namespace kube-system
```

Разбор:

- Ссылка хранит не только имя, но и `uid`: новый объект с тем же именем не унаследует чужие дочерние.
- `controller: true` — этот владелец управляет объектом; второго такого назначить нельзя.
- Владелец из другого пространства имён запрещён.

**Сборщик мусора** (garbage collector) кластера удаляет объекты, чей владелец исчез. Это отдельный контроллер: на временном API-сервере envtest его нет, поэтому в модуле 04 Deployment оставался после удаления `TeaShop`.

> ⚠️ Проверить: каскадное удаление в настоящем кластере (kind) здесь не запускалось; поведение описано по документации.

## Финализатор

**Финализатор** (finalizer) — строка в `metadata.finalizers`. Пока список не пуст, удаление не завершается: сервер только ставит `deletionTimestamp`.

```go
package main

import (
	"context"
	"errors"
	"fmt"

	corev1 "k8s.io/api/core/v1"
	apierrors "k8s.io/apimachinery/pkg/api/errors"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/controller/controllerutil"
)

const finalizer = "shop.example.com/dns"

// dns stands for a system outside the cluster.
type dns struct {
	records map[string]bool
	down    bool
}

func (d *dns) delete(name string) error {
	if d.down {
		return errors.New("dns is unavailable")
	}
	delete(d.records, name) // deleting a missing record is not an error
	return nil
}

func reconcile(ctx context.Context, c client.Client, d *dns, key client.ObjectKey) error {
	var shop corev1.ConfigMap
	if err := c.Get(ctx, key, &shop); err != nil {
		return client.IgnoreNotFound(err)
	}
	if !shop.DeletionTimestamp.IsZero() {
		if !controllerutil.ContainsFinalizer(&shop, finalizer) {
			return nil
		}
		if err := d.delete(shop.Name); err != nil {
			return err
		}
		controllerutil.RemoveFinalizer(&shop, finalizer)
		return c.Update(ctx, &shop)
	}
	if controllerutil.AddFinalizer(&shop, finalizer) {
		if err := c.Update(ctx, &shop); err != nil {
			return err
		}
	}
	d.records[shop.Name] = true
	return nil
}

func main() {
	ctx := context.Background()
	c, err := client.New(ctrl.GetConfigOrDie(), client.Options{})
	must(err)
	key := client.ObjectKey{Namespace: "default", Name: "tea"}
	shop := &corev1.ConfigMap{ObjectMeta: metav1.ObjectMeta{Namespace: key.Namespace, Name: key.Name}}

	var old corev1.ConfigMap
	if c.Get(ctx, key, &old) == nil { // leftovers of a previous run
		old.Finalizers = nil
		must(c.Update(ctx, &old))
		_ = c.Delete(ctx, &old)
	}
	must(c.Create(ctx, shop))

	d := &dns{records: map[string]bool{}}
	must(reconcile(ctx, c, d, key))
	fmt.Println("records:", d.records)

	must(c.Delete(ctx, shop))
	var current corev1.ConfigMap
	must(c.Get(ctx, key, &current))
	fmt.Println("still there, deleting:", !current.DeletionTimestamp.IsZero())

	d.down = true
	fmt.Println("reconcile:", reconcile(ctx, c, d, key))

	d.down = false
	must(reconcile(ctx, c, d, key))
	err = c.Get(ctx, key, &current)
	fmt.Println("records:", d.records, "object gone:", apierrors.IsNotFound(err))
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
records: map[tea:true]
still there, deleting: true
reconcile: dns is unavailable
records: map[] object gone: true
```

Разбор:

- Финализатор добавляется **до** создания внешней записи: иначе объект успеют удалить, и запись останется навсегда.
- После `Delete` объект ещё читается: это сигнал начать очистку.
- Пока DNS недоступен, проход возвращает ошибку, финализатор остаётся, очередь повторит.
- Удаление несуществующей записи не ошибка: проход можно повторять.
- Как только финализатор снят, объект исчезает.

В настоящем операторе это та же логика внутри `Reconcile`, а имя финализатора включает ваш домен.

## Когда использовать

| Критерий | Ссылка на владельца | Финализатор |
|---|---|---|
| кто удаляет | кластер | ваш код |
| работает без оператора | да | нет, удаление зависнет |
| внешние ресурсы | нет | да |

## Попробуйте сами

<details>
<summary>Уберите во второй программе `AddFinalizer`. Что выведет «still there»?</summary>


`Get` после `Delete` вернёт `NotFound`, `must` завершит программу с паникой: объект исчез сразу, а DNS-запись осталась.


</details>

<details>
<summary>Поменяйте местами создание записи и добавление финализатора. Когда это опасно?</summary>


Если оператор упадёт между этими шагами, а объект удалят, очищать будет некому.


</details>

## Ошибки новичка

- ❌ Снять финализатор до очистки → ✅ после успешной очистки.
- ❌ Считать «не найдено» при очистке ошибкой → ✅ это успех.
- ❌ Финализатор там, где хватает ссылки на владельца → ✅ меньше кода — меньше зависаний.
- ❌ Удалить оператор раньше его ресурсов → ✅ сначала ресурсы.

## Итоги

- Ссылка на владельца — для объектов кластера.
- Финализатор — для всего остального.
- Очистка идемпотентна.
- Зависшее удаление означает неснятый финализатор.

**Дальше:** как сообщить пользователю, что происходит с его объектом: [модуль 07](../07-status-and-events/overview.ru.md).

## Связанные материалы

- [Шаблоны согласования](../05-reconcile-patterns/overview.ru.md)
- [Первый оператор](../04-first-operator/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)

## Источники

- [Owners and dependents](https://kubernetes.io/docs/concepts/overview/working-with-objects/owners-dependents/)
- [Finalizers](https://kubernetes.io/docs/concepts/overview/working-with-objects/finalizers/)
- [Kubebuilder: using finalizers](https://book.kubebuilder.io/reference/using-finalizers.html)
