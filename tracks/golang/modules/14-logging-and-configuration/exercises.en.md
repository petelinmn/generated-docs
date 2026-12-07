---
title: "Exercises: 14 · Logging and configuration"
lang: en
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

# Exercises: 14 · Logging and configuration

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A logger from settings

**Task:** from `debug`, `info`, `warn` build a JSON logger of that level; an unknown value is an error.

**Expected result:** One `debug` record and an error for `loud`.

<details><summary>Hint</summary>

`slog.Level` has `UnmarshalText`.

</details>

<details><summary>Solution</summary>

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

## 2. A list flag

**Task:** a `-tag` flag that may be repeated.

**Expected result:** `[a b]`.

<details><summary>Hint</summary>

`set.Func` is called for each occurrence.

</details>

<details><summary>Solution</summary>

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

## 3. Asserting on logs

**Task:** write a JSON log to a buffer and read the `userId` field back.

**Expected result:** `INFO login 7`.

<details><summary>Hint</summary>

A `bytes.Buffer` and `json.Unmarshal`.

</details>

<details><summary>Solution</summary>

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
