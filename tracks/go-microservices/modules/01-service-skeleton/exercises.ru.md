---
title: "Упражнения: 01 · Каркас сервиса"
lang: ru
track: go-microservices
kind: module
doc: exercises
slug: 01-service-skeleton
part: 1
tags: [go, microservices, configuration, graceful-shutdown]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Упражнения: 01 · Каркас сервиса

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Настройки с секретом

**Задача:** `DATABASE_URL` обязателен и не должен попасть в журнал; `BROKERS` — список через запятую.

<details>
<summary>Подсказка</summary>


Тип `Secret` с методом `String`.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"errors"
	"fmt"
	"strings"
)

type Secret string

func (Secret) String() string   { return "***" }
func (Secret) GoString() string { return "***" }

type Config struct {
	DatabaseURL Secret
	Brokers     []string
}

func Load(getenv func(string) string) (Config, error) {
	cfg := Config{DatabaseURL: Secret(getenv("DATABASE_URL")), Brokers: strings.FieldsFunc(getenv("BROKERS"), func(r rune) bool { return r == ',' })}
	var problems []error
	if cfg.DatabaseURL == "" {
		problems = append(problems, errors.New("DATABASE_URL: is required"))
	}
	if len(cfg.Brokers) == 0 {
		problems = append(problems, errors.New("BROKERS: at least one address"))
	}
	return cfg, errors.Join(problems...)
}

func main() {
	_, err := Load(func(string) string { return "" })
	fmt.Println(err)
	env := map[string]string{"DATABASE_URL": "postgres://shop:secret@db/orders", "BROKERS": "k1:9092,k2:9092"}
	cfg, err := Load(func(key string) string { return env[key] })
	fmt.Printf("%+v %v\n", cfg, err)
}
```

```text
DATABASE_URL: is required
BROKERS: at least one address
{DatabaseURL:*** Brokers:[k1:9092 k2:9092]} <nil>
```

Метод `GoString` закрывает и `%#v`. Настоящее значение берут явно: `string(cfg.DatabaseURL)`.


</details>

## 2. Найти ошибки

**Задача:** назовите четыре проблемы.

```go
func main() {
	db := mustConnect()
	defer db.Close()
	go consume(db)
	http.HandleFunc("/livez", func(w http.ResponseWriter, r *http.Request) {
		if db.Ping() != nil {
			w.WriteHeader(500)
		}
	})
	log.Fatal(http.ListenAndServe(":8080", nil))
}
```

<details>
<summary>Подсказка</summary>


Остановка, горутина, проверка, таймауты.


</details>

<details>
<summary>Решение</summary>

1. Нет мягкой остановки: SIGTERM обрывает всё; `defer` не выполнится из-за `log.Fatal`.
2. `consume` никто не ждёт, его ошибку не увидит никто.
3. `/livez` зависит от базы: её сбой перезапустит все копии.
4. Нет таймаутов: медленные клиенты займут соединения.

Исправление: `run(ctx)` с `errgroup`, проверка базы в `/readyz`, `http.Server` с `ReadHeaderTimeout`.

</details>

## 3. Порядок остановки

**Задача:** в сервисе HTTP API, потребитель Kafka, отправитель outbox, пул PostgreSQL и экспорт трасс. Напишите порядок остановки и обоснуйте.

<details>
<summary>Подсказка</summary>


Кто даёт работу, а кто её выполняет?


</details>

<details>
<summary>Решение</summary>

1. Не готов, пауза.
2. HTTP и потребитель — одновременно: оба источника работы.
3. Отправитель outbox: последний проход, пусть остальное заберёт соседняя копия.
4. Трассы и метрики: отправить остаток.
5. Пул PostgreSQL — последним.

На всё один общий срок меньше того, что даёт платформа.

</details>
