---
title: "11 · Поставка"
lang: ru
track: go-microservices
kind: module
doc: overview
slug: 11-delivery
part: 3
levels: [1, 2, 3, 4]
tags: [go, microservices, deployment, docker, kubernetes, canary-release]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 11 · Поставка

🌐 **Русский** · [English](overview.en.md)

> Программа на Go — один файл. Образ получается маленьким, а главная работа — выпускать новые версии так, чтобы покупатели не заметили.

## Коротко

Модуль ведёт сервис заказов от `go build` до постепенного выпуска в Kubernetes.

## Ключевые идеи

- Образ: один файл, без оболочки, обычный пользователь.
- Один образ проходит все среды, различаются настройки.
- «Жив» и «готов» — разные вопросы.
- Остановка — часть выпуска: сначала убрать из балансировки, потом закончить.
- Новая версия сначала видна немногим.

## Минимальный пример

Доля покупателей, которым включена новая цена:

```go
package main

import (
	"fmt"
	"hash/fnv"
)

// InCanary sends a constant share of customers to the new version: one customer always sees the same.
func InCanary(feature, customer string, percent uint32) bool {
	h := fnv.New32a()
	h.Write([]byte(feature + ":" + customer))
	return h.Sum32()%100 < percent
}

func main() {
	for _, percent := range []uint32{5, 25, 100} {
		count, left := 0, 0
		for id := range 10_000 {
			customer := fmt.Sprint("customer-", id)
			if InCanary("new-price", customer, percent) {
				count++
			} else if InCanary("new-price", customer, percent/5) {
				left++
			}
		}
		fmt.Printf("%d%% → %d customers, lost the feature: %d\n", percent, count, left)
	}
}
```

```text
5% → 512 customers, lost the feature: 0
25% → 2511 customers, lost the feature: 0
100% → 10000 customers, lost the feature: 0
```

Один и тот же покупатель всегда видит одно и то же, а при росте доли никто не теряет новое.

## Когда применять и когда нет

| Случай | Решение |
|---|---|
| несколько сервисов и команд | Kubernetes |
| один-два сервиса | облачный запуск контейнеров (Cloud Run и подобные) |
| одна машина | systemd или Docker Compose |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | маленький образ, запуск, манифест |
| [2. Продвинутая теория](advanced.ru.md) | проверки здоровья, остановка в Kubernetes, изменения базы |
| [3. Экспертная теория](expert.ru.md) | канарейка, флаги, память и процессоры, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-microservices 11-delivery level 5` |
| 6. Тесты | пока не создан — `/learn go-microservices 11-delivery level 6` |

## Связанные материалы

- [Каркас сервиса](../01-service-skeleton/overview.ru.md)
- [Тестирование](../10-testing/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
