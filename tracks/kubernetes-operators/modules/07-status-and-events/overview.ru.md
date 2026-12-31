---
title: "07 · Статус и события"
lang: ru
track: kubernetes-operators
kind: module
doc: overview
slug: 07-status-and-events
part: 2
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, status, conditions, events]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 07 · Статус и события

🌐 **Русский** · [English](overview.en.md)

> Статус отвечает на вопрос «что с объектом сейчас», события — «что происходило». Хороший оператор объясняет сбой так, что в его журнал заглядывать не нужно.

## Коротко

Модуль разбирает условия (conditions) в `status`, поле `observedGeneration`, события Kubernetes и сообщения об ошибках.

## Ключевые идеи

- Состояние объекта описывают условия: тип, статус, причина, сообщение.
- `lastTransitionTime` меняется только при смене статуса, а не сообщения.
- `observedGeneration` показывает, к какой версии `spec` относится статус.
- Событие пишется при изменении, а не на каждом проходе.
- По условию можно ждать: `kubectl wait --for=condition=Ready`.

## Минимальный пример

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

## Когда использовать и когда нет

| Что сообщить | Где |
|---|---|
| текущее состояние, на которое опираются люди и программы | условие в `status` |
| что произошло и когда | событие |
| подробности для разработчика оператора | журнал |
| число ошибок и длительность проходов | метрики |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | условия, observedGeneration, события |
| [2. Продвинутая теория](advanced.ru.md) | набор условий, патч статуса, повторять ли ошибку |
| [3. Экспертная теория](expert.ru.md) | поля и ограничения, два API событий, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes-operators 07-status-and-events level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes-operators 07-status-and-events level 6` |

## Связанные материалы

- [Первый оператор](../04-first-operator/overview.ru.md)
- [Шаблоны согласования](../05-reconcile-patterns/overview.ru.md)
- [Наблюдаемость в Kubernetes](../../../kubernetes/modules/16-observability/overview.ru.md)
- [08 · Права и безопасность (Kubernetes operators)](../08-rbac-and-security/overview.ru.md)
- [09 · Тестирование операторов (Kubernetes operators)](../09-testing/overview.ru.md)
