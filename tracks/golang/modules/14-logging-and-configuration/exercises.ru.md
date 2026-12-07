---
title: "Упражнения: 14 · Логи и конфигурация"
lang: ru
track: golang
kind: module
doc: exercises
slug: 14-logging-and-configuration
part: 2
tags: [golang, logging, configuration, structured-logging, build]
versions: "Go 1.27; log/slog; flag"
status: draft
updated: 2026-12-07
---

# Упражнения: 14 · Логи и конфигурация

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Логгер из настроек

**Задача:** по строке `debug`, `info`, `warn` создайте JSON-логгер нужного уровня; неизвестное значение — ошибка.

**Ожидаемый результат:** Одна запись `debug` и ошибка для `loud`.

<details><summary>Подсказка</summary>

`slog.Level` умеет `UnmarshalText`.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"log/slog"
	"os"
)

func newLogger(name string) (*slog.Logger, error) {
	var level slog.Level
	if err := level.UnmarshalText([]byte(name)); err != nil {
		return nil, err
	}
	return slog.New(slog.NewJSONHandler(os.Stdout, &slog.HandlerOptions{Level: level, ReplaceAttr: noTime})), nil
}

func main() {
	logger, _ := newLogger("debug")
	logger.Debug("ready")
	_, err := newLogger("loud")
	fmt.Println(err)
}

// noTime drops the timestamp to keep the example output stable.
func noTime(groups []string, a slog.Attr) slog.Attr {
	if a.Key == slog.TimeKey && len(groups) == 0 {
		return slog.Attr{}
	}
	return a
}
```

```text
{"level":"DEBUG","msg":"ready"}
slog: level string "loud": unknown name
```

</details>

## 2. Флаг-список

**Задача:** флаг `-tag`, который можно повторять.

**Ожидаемый результат:** `[a b]`.

<details><summary>Подсказка</summary>

`set.Func` вызывается для каждого вхождения.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"flag"
	"fmt"
)

func main() {
	var tags []string
	set := flag.NewFlagSet("app", flag.ContinueOnError)
	set.Func("tag", "tag, repeatable", func(v string) error {
		tags = append(tags, v)
		return nil
	})
	set.Parse([]string{"-tag", "a", "-tag=b"})
	fmt.Println(tags)
}
```

```text
[a b]
```

</details>

## 3. Проверка записей лога

**Задача:** направьте JSON-лог в буфер и прочитайте поле `userId` из записи.

**Ожидаемый результат:** `INFO login 7`.

<details><summary>Подсказка</summary>

`bytes.Buffer` и `json.Unmarshal`.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"bytes"
	"encoding/json"
	"fmt"
	"log/slog"
)

func main() {
	var buf bytes.Buffer
	logger := slog.New(slog.NewJSONHandler(&buf, nil))
	logger.Info("login", "userId", 7)

	var record struct {
		Level  string `json:"level"`
		Msg    string `json:"msg"`
		UserID int    `json:"userId"`
	}
	if err := json.Unmarshal(buf.Bytes(), &record); err != nil {
		panic(err)
	}
	fmt.Println(record.Level, record.Msg, record.UserID)
}
```

```text
INFO login 7
```

</details>
