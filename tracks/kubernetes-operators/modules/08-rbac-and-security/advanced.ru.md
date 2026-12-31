---
title: "08 · Права и безопасность: продвинутая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: advanced
slug: 08-rbac-and-security
part: 2
tags: [kubernetes, operator, rbac, security, pod-security]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 08 · Права и безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~40 мин

## Оператор одного пространства имён

Чтобы ограничить оператор, нужны две вещи: `Role` вместо `ClusterRole` и кэш, который не просит список по всему кластеру.

```go
package main

import (
	"context"
	"fmt"
	"time"

	"github.com/go-logr/logr"
	corev1 "k8s.io/api/core/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/cache"
	"sigs.k8s.io/controller-runtime/pkg/client"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 20*time.Second)
	defer cancel()
	mgr, err := ctrl.NewManager(ctrl.GetConfigOrDie(), ctrl.Options{
		Logger:  logr.Discard(),
		Metrics: metricsserver.Options{BindAddress: "0"},
		Cache: cache.Options{
			DefaultNamespaces: map[string]cache.Config{"teashop-system": {}},
		},
	})
	must(err)
	go func() { must(mgr.Start(ctx)) }()
	mgr.GetCache().WaitForCacheSync(ctx)

	for _, namespace := range []string{"teashop-system", "default"} {
		_ = mgr.GetClient().Create(ctx, &corev1.ConfigMap{
			ObjectMeta: metav1.ObjectMeta{Namespace: namespace, Name: "prices"},
		})
	}
	time.Sleep(time.Second)
	for _, namespace := range []string{"teashop-system", "default"} {
		var list corev1.ConfigMapList
		err := mgr.GetClient().List(ctx, &list, client.InNamespace(namespace))
		fmt.Println(namespace, len(list.Items), err)
	}
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
teashop-system 1 <nil>
default 0 unable to list: default because of unknown namespace for the cache
```

Во втором пространстве объект создан (программа работает с правами администратора), но кэш отказался его читать: его там не ведут. Без `DefaultNamespaces` кэш запросил бы список всего кластера и с одной `Role` получил бы `forbidden`.

Маркер `+kubebuilder:rbac:…,namespace=teashop-system` генерирует `Role` вместо `ClusterRole`.

## Скрытые пути к чужим правам

| Право | Что даёт на деле |
|---|---|
| создавать Pod или Deployment | запустить контейнер с любым `serviceAccountName` этого пространства имён и любым его `Secret` |
| `create` на `serviceaccounts/token` | получить токен чужой учётной записи |
| `escalate` или `bind` на роли | выдать себе больше прав |
| `impersonate` | действовать от чужого имени |
| `get`, `list` на `secrets` | прочитать токены и пароли; `list` отдаёт и содержимое |

Оператор, который создаёт Deployment по описанию пользователя, передаёт пользователю часть своих прав. Если магазин позволит указать `serviceAccountName`, любой, кто может создать магазин, запустит контейнер от имени чужой учётной записи. Не переносите такие поля из `spec` без проверки.

## Роли, создаваемые оператором

Сервер не даст выдать другому права, которых нет у тебя самого:

```bash
kubectl create clusterrole role-maker --verb=create,get --resource=roles.rbac.authorization.k8s.io > /dev/null
kubectl create clusterrolebinding role-maker --clusterrole=role-maker --user=maker > /dev/null
kubectl create role secret-reader --verb=get --resource=secrets --as=maker || true
```

```text
Error from server (Forbidden): roles.rbac.authorization.k8s.io "secret-reader" is forbidden: user "maker" (groups=["system:authenticated"]) is attempting to grant RBAC permissions not currently held:
{APIGroups:[""], Resources:["secrets"], Verbs:["get"]}
```

Оператору, который создаёт роли, приходится самому иметь все эти права или глагол `escalate`. Лучше обойтись заранее подготовленной `ClusterRole` и правом `bind` на неё по имени (`resourceNames`).

## Секреты

- Для `Secret` задайте кэшу пространство имён, метку или отключите кэш для этого типа (`client.CacheOptions.DisableFor`): иначе в памяти оператора окажутся все секреты кластера.
- `resourceNames` ограничивает `get`, `update`, `delete` по имени; для `list` и `watch` запрос должен содержать отбор `metadata.name=…`, для `create` ограничение не действует.

## Метрики и сеть

Kubebuilder отдаёт метрики по HTTPS и проверяет обращающегося через `TokenReview` и `SubjectAccessReview`: отсюда роль `metrics-auth-role`. Разрешения на чтение метрик выдаёт `metrics-reader`. Папка `config/network-policy` ограничивает, кто может подключиться к порту.

## Связанные материалы

- [Статус и события](../07-status-and-events/overview.ru.md)
- [Владение и финализаторы](../06-ownership-and-finalizers/overview.ru.md)
- [Пространства имён и RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)
- [Безопасность Kubernetes](../../../kubernetes/modules/17-security/overview.ru.md)

## Источники

- [Role based access control good practices](https://kubernetes.io/docs/concepts/security/rbac-good-practices/)
- [cache.Options](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/cache#Options)
- [Metrics in Kubebuilder](https://book.kubebuilder.io/reference/metrics.html)
