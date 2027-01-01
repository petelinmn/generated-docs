---
title: "Exercises: 01 · Service skeleton"
lang: en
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

# Exercises: 01 · Service skeleton

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Settings with a secret

**Task:** `DATABASE_URL` is required and must not get to the log; `BROKERS` is a list separated by commas.

<details>
<summary>Hint</summary>


A type `Secret` with a method `String`.


</details>

<details>
<summary>Solution</summary>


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

The method `GoString` covers `%#v` too. The real value is taken explicitly: `string(cfg.DatabaseURL)`.


</details>

## 2. Find the mistakes

**Task:** name four problems.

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
<summary>Hint</summary>


Stopping, the goroutine, the check, timeouts.


</details>

<details>
<summary>Solution</summary>

1. There is no graceful shutdown: SIGTERM breaks everything off; `defer` does not run because of `log.Fatal`.
2. Nobody waits for `consume`, nobody sees its error.
3. `/livez` depends on the database: its failure restarts all copies.
4. There are no timeouts: slow clients take the connections.

The fix: `run(ctx)` with `errgroup`, the database check in `/readyz`, `http.Server` with `ReadHeaderTimeout`.

</details>

## 3. The order of stopping

**Task:** a service has an HTTP API, a Kafka consumer, an outbox sender, a PostgreSQL pool and trace export. Write the order of stopping and justify it.

<details>
<summary>Hint</summary>


Who gives work and who does it?


</details>

<details>
<summary>Solution</summary>

1. Not ready, a pause.
2. HTTP and the consumer at the same time: both are sources of work.
3. The outbox sender: the last pass, the rest is taken by a neighbouring copy.
4. Traces and metrics: send the rest.
5. The PostgreSQL pool is the last.

Everything has one common deadline smaller than the one the platform gives.

</details>
