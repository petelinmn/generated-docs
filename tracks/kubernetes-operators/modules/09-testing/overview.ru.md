---
title: "09 · Тестирование операторов"
lang: ru
track: kubernetes-operators
kind: module
doc: overview
slug: 09-testing
part: 2
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, testing, envtest, fake-client]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 09 · Тестирование операторов

🌐 **Русский** · [English](overview.en.md)

> Оператор проверяют на трёх уровнях: логика без кластера, настоящий API-сервер без узлов, полный кластер. Чем выше уровень, тем меньше тестов на нём нужно.

## Коротко

Модуль разбирает тесты решений оператора, подставной клиент, envtest и проверку в kind.

## Ключевые идеи

- Решение, вынесенное в чистую функцию, проверяется за миллисекунды.
- Подставной клиент хранит объекты в памяти, но не проверяет схему и не ставит значения по умолчанию.
- Перехватчик клиента изображает сбои сервера.
- envtest — это настоящие API-сервер и etcd без узлов и встроенных контроллеров.
- Образ, права и запуск Pod проверяет только кластер.

## Минимальный пример

```go
package controller

import (
	"errors"
	"testing"

	appsv1 "k8s.io/api/apps/v1"

	shopv1 "example.com/teashop/api/v1"
)

func TestReadyCondition(t *testing.T) {
	deployment := func(want, ready int32) *appsv1.Deployment {
		dep := &appsv1.Deployment{}
		dep.Spec.Replicas = &want
		dep.Status.ReadyReplicas = ready
		return dep
	}
	tests := []struct {
		name   string
		dep    *appsv1.Deployment
		err    error
		status string
		reason string
	}{
		{"all ready", deployment(2, 2), nil, "True", "AllReplicasReady"},
		{"one missing", deployment(2, 1), nil, "False", "Progressing"},
		{"bad image", nil, errLatestTag, "False", "InvalidImage"},
		{"server error", nil, errors.New("timeout"), "False", "ApplyFailed"},
	}
	for _, tt := range tests {
		t.Run(tt.name, func(t *testing.T) {
			c := readyCondition(&shopv1.TeaShop{}, tt.dep, tt.err)
			if string(c.Status) != tt.status || c.Reason != tt.reason {
				t.Errorf("got %s %s, want %s %s", c.Status, c.Reason, tt.status, tt.reason)
			}
		})
	}
}
```

```bash
go test ./internal/controller -run TestReadyCondition -v
```

```text
--- PASS: TestReadyCondition
    --- PASS: TestReadyCondition/all_ready
    --- PASS: TestReadyCondition/one_missing
    --- PASS: TestReadyCondition/bad_image
    --- PASS: TestReadyCondition/server_error
PASS
ok  	example.com/teashop/internal/controller
```

## Когда использовать и когда нет

| Что проверяем | Чем |
|---|---|
| выбор условия, расчёт полей | обычный тест функции |
| реакция на сбой сервера | подставной клиент с перехватчиком |
| схема, права, наблюдение, повторные проходы | envtest |
| образ, запуск, обновление | kind |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | тест функции, подставной клиент, envtest |
| [2. Продвинутая теория](advanced.ru.md) | быстрый envtest, права, сбои посередине |
| [3. Экспертная теория](expert.ru.md) | сравнение уровней, параметры, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes-operators 09-testing level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes-operators 09-testing level 6` |

## Связанные материалы

- [Статус и события](../07-status-and-events/overview.ru.md)
- [Права и безопасность](../08-rbac-and-security/overview.ru.md)
- [Тестирование в Go](../../../golang/modules/07-testing/overview.ru.md)
- [10 · Вебхуки и версии API (Kubernetes operators)](../10-webhooks/overview.ru.md)
