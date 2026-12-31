---
title: "05 · Шаблоны согласования"
lang: ru
track: kubernetes-operators
kind: module
doc: overview
slug: 05-reconcile-patterns
part: 2
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, idempotency, optimistic-concurrency, server-side-apply]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 05 · Шаблоны согласования

🌐 **Русский** · [English](overview.en.md)

> `Reconcile` вызывают повторно, с устаревшими данными и параллельно чужим правкам. Шаблоны модуля делают его устойчивым к этому.

## Коротко

Модуль разбирает идемпотентность, конфликты версий, повторы с паузой, server-side apply и фильтрацию событий.

## Ключевые идеи

- Повторный проход без изменений ничего не пишет.
- Обновление устаревшей копии отклоняется с конфликтом.
- Ошибка возвращает ключ в очередь с растущей паузой.
- Server-side apply записывает только свои поля.
- Предикаты отсекают лишние события.

## Минимальный пример

```go
package main

import (
	"fmt"

	appsv1 "k8s.io/api/apps/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/event"
	"sigs.k8s.io/controller-runtime/pkg/predicate"
)

func main() {
	object := func(generation int64, version string) client.Object {
		return &appsv1.Deployment{ObjectMeta: metav1.ObjectMeta{Generation: generation, ResourceVersion: version}}
	}
	p := predicate.GenerationChangedPredicate{}
	old := object(1, "100")
	fmt.Println("status only:", p.Update(event.UpdateEvent{ObjectOld: old, ObjectNew: object(1, "101")}))
	fmt.Println("spec change:", p.Update(event.UpdateEvent{ObjectOld: old, ObjectNew: object(2, "102")}))
}
```

```text
status only: false
spec change: true
```

## Когда использовать и когда нет

| Задача | Приём |
|---|---|
| изменить объект, который меняют и другие | server-side apply или patch |
| прочитать, посчитать и записать | `Update` с повтором при конфликте |
| проверить внешнюю систему позже | `RequeueAfter` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | идемпотентность, конфликты версий, повторы |
| [2. Продвинутая теория](advanced.ru.md) | server-side apply, предикаты, `RequeueAfter` |
| [3. Экспертная теория](expert.ru.md) | паузы очереди, подвохи, вопросы, чек-лист |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes-operators 05-reconcile-patterns level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes-operators 05-reconcile-patterns level 6` |

## Связанные материалы

- [Первый оператор](../04-first-operator/overview.ru.md)
- [Владение и финализаторы](../06-ownership-and-finalizers/overview.ru.md)
- [client-go](../02-client-go/overview.ru.md)
- [07 · Статус и события (Kubernetes operators)](../07-status-and-events/overview.ru.md)
- [11 · Производительность и отказоустойчивость (Kubernetes operators)](../11-performance-and-ha/overview.ru.md)
