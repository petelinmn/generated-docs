---
title: "Упражнения: 11 · Поставка"
lang: ru
track: go-microservices
kind: module
doc: exercises
slug: 11-delivery
part: 3
tags: [go, microservices, deployment, docker, kubernetes, canary-release]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Упражнения: 11 · Поставка

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Числа остановки

**Задача:** по паузе, сроку `Shutdown`, сроку пода и самому долгому запросу назовите ошибки настройки.

<details>
<summary>Подсказка</summary>


Три независимые проверки.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"fmt"
	"time"
)

type Timing struct {
	PreStop, Shutdown, Grace, LongestRequest time.Duration
}

func (t Timing) Problems() []string {
	var problems []string
	if t.PreStop == 0 {
		problems = append(problems, "no pause: requests still come to a stopping pod")
	}
	if t.PreStop+t.Shutdown >= t.Grace {
		problems = append(problems, "the system kills the pod before Shutdown ends")
	}
	if t.LongestRequest > t.Shutdown {
		problems = append(problems, "long requests will be cut off")
	}
	return problems
}

func main() {
	fmt.Printf("%q\n", Timing{0, 30 * time.Second, 30 * time.Second, 40 * time.Second}.Problems())
	fmt.Printf("%q\n", Timing{5 * time.Second, 25 * time.Second, 35 * time.Second, 20 * time.Second}.Problems())
}
```

```text
["no pause: requests still come to a stopping pod" "the system kills the pod before Shutdown ends" "long requests will be cut off"]
[]
```

Такую проверку кладут в тест рядом с манифестом: кто-то увеличит таймаут запроса и забудет о сроке пода.


</details>

## 2. Разделить столбец

**Задача:** в `orders` есть столбец `address` одной строкой. Нужны `city` и `street`. Составьте план без простоя.

<details>
<summary>Подсказка</summary>


Что увидит старая версия после каждого шага?


</details>

<details>
<summary>Решение</summary>

1. Миграция: добавить `city`, `street`, оба `NULL`.
2. Выпуск: писать во все три, читать `address`.
3. Задание: заполнить старые строки порциями по 1000. Неразобранное — в отдельный список.
4. Выпуск: читать новые, при `NULL` — старый.
5. Убедиться, что `NULL` не осталось. Выпуск: писать только новые.
6. Через неделю: удалить `address`.

До шага 5 откат безопасен: `address` всегда заполнен.

</details>

## 3. Ошибки при каждом выпуске

**Задача:** при обновлении около 1% запросов получают 502 в течение нескольких секунд. Код обрабатывает `SIGTERM` и вызывает `Shutdown`. Где искать?

<details>
<summary>Подсказка</summary>


Сравните момент `SIGTERM` и момент, когда балансировщик узнал об уходе.


</details>

<details>
<summary>Решение</summary>

1. Нет паузы: сервис закрыл порт, а запросы ещё идут. Добавить `preStop: sleep: 5`.
2. Новый под объявлен готовым слишком рано: нет `readinessProbe` или она отвечает до прогрева.
3. Балансировщик перед кластером держит соединение дольше, чем сервер: `IdleTimeout` сервера должен быть больше, чем у балансировщика.

Проверка: постоянная нагрузка во время `kubectl rollout restart`, число ошибок — ноль.

</details>
