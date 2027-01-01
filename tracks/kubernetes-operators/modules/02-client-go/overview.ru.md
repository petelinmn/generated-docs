---
title: "02 · client-go"
lang: ru
track: kubernetes-operators
kind: module
doc: overview
slug: 02-client-go
part: 1
levels: [1, 2, 3, 4]
tags: [kubernetes, client-go, informer, workqueue, controller, golang]
versions: "client-go 0.38, Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# 02 · client-go

🌐 **Русский** · [English](overview.en.md)

> client-go — официальная библиотека Go для API Kubernetes. Контроллер собирается из клиента, informer с локальным кэшем и очереди ключей.

## Коротко

Модуль разбирает типизированный клиент, watch, informer, очередь задач и собирает из них небольшой контроллер.

## Ключевые идеи

- Ошибки API распознают функциями `apierrors`.
- Informer держит локальный кэш и присылает события.
- В очередь кладут ключ объекта, а не сам объект.
- Очередь объединяет повторы и откладывает неудачи.
- Объекты из кэша нельзя менять без копии.

## Минимальный пример

```go
package main

import (
	"context"
	"fmt"
	"log"
	"os"

	corev1 "k8s.io/api/core/v1"
	apierrors "k8s.io/apimachinery/pkg/api/errors"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/client-go/kubernetes"
	"k8s.io/client-go/tools/clientcmd"
)

func main() {
	ctx := context.Background()
	config, err := clientcmd.BuildConfigFromFlags("", os.Getenv("KUBECONFIG"))
	if err != nil {
		log.Fatal(err)
	}
	client, err := kubernetes.NewForConfig(config)
	if err != nil {
		log.Fatal(err)
	}
	maps := client.CoreV1().ConfigMaps("default")
	maps.DeleteCollection(ctx, metav1.DeleteOptions{}, metav1.ListOptions{LabelSelector: "app=tea-basic"})

	for _, name := range []string{"tea-green", "tea-black"} {
		_, err := maps.Create(ctx, &corev1.ConfigMap{
			ObjectMeta: metav1.ObjectMeta{Name: name, Labels: map[string]string{"app": "tea-basic"}},
			Data:       map[string]string{"stock": "10"},
		}, metav1.CreateOptions{})
		if err != nil {
			log.Fatal(err)
		}
	}

	list, err := maps.List(ctx, metav1.ListOptions{LabelSelector: "app=tea-basic"})
	if err != nil {
		log.Fatal(err)
	}
	for _, item := range list.Items {
		fmt.Println(item.Name, item.Data["stock"], item.ResourceVersion != "")
	}

	_, err = maps.Get(ctx, "tea-puer", metav1.GetOptions{})
	fmt.Println(apierrors.IsNotFound(err), err)
	_, err = maps.Create(ctx, &corev1.ConfigMap{ObjectMeta: metav1.ObjectMeta{Name: "tea-green"}}, metav1.CreateOptions{})
	fmt.Println(apierrors.IsAlreadyExists(err))
}
```

```text
tea-black 10 true
tea-green 10 true
true configmaps "tea-puer" not found
true
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Скрипт или утилита | клиент client-go |
| Изучить устройство контроллеров | client-go: informer и очередь |
| Новый оператор | controller-runtime и Kubebuilder ([модуль 04](../04-first-operator/overview.ru.md)) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | клиенты, watch, informer, очередь задач |
| [2. Продвинутая теория](advanced.ru.md) | контроллер из частей, конфликты, `dynamic`, fake-клиент |
| [3. Экспертная теория](expert.ru.md) | устройство informer, ресинхронизация, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes-operators 02-client-go level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes-operators 02-client-go level 6` |

## Связанные материалы

- [API и цикл согласования](../01-api-and-controllers/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [Горутины и каналы](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)
- [11 · Производительность и отказоустойчивость (Kubernetes operators)](../11-performance-and-ha/overview.ru.md)
