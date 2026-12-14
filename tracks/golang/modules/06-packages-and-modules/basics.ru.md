---
title: "06 · Пакеты и модули: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 06-packages-and-modules
part: 1
tags: [golang, packages, modules, versioning, workspaces]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-08
---

# 06 · Пакеты и модули: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Пакеты, модули и зависимости.

## Пакеты

Все файлы одной папки принадлежат одному пакету и видят имена друг друга. Имя пакета — короткое, строчное, без подчёркиваний; снаружи его пишут перед именем: `config.Port`. Поэтому не `config.ConfigPort`.

`main.go`:

```go
package main

import (
	"fmt"

	"learn/config"
)

func main() {
	fmt.Println("main:", config.Port)
}
```

`config/config.go`:

```go
// Package config holds settings.
package config

import "fmt"

var Port = defaultPort() // package variables are initialized first

func defaultPort() int {
	fmt.Println("config: variables")
	return 8080
}

func init() {
	fmt.Println("config: init")
}
```

```console
$ go run .
config: variables
config: init
main: 8080
```

Сначала инициализируются импортированные пакеты: переменные, затем `init()`. Импорт `_ "путь"` нужен только ради этого побочного эффекта (например, регистрации драйвера).

## go.mod и зависимости

`main.go`:

```go
package main

import (
	"fmt"

	"golang.org/x/sync/errgroup"
)

func main() {
	var group errgroup.Group
	group.Go(func() error { return nil })
	group.Go(func() error { return fmt.Errorf("second task failed") })
	fmt.Println(group.Wait())
}
```

`go.mod`:

```text
module example.com/app

go 1.27

require golang.org/x/sync v0.25.0
```

```console
$ go run .
second task failed
```

`go get путь@версия` добавляет или меняет требование, `go mod tidy` убирает лишние и дописывает недостающие. `go.sum` хранит контрольные суммы; оба файла коммитят.

## Почему эта зависимость здесь

```console
$ go mod why -m golang.org/x/sync
# golang.org/x/sync
example.com/app
golang.org/x/sync/errgroup
```

Полезны также `go list -m all` (все модули сборки), `go mod graph` и `go list -m -u all` (есть ли обновления).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы и инструменты](../../modules/01-basics-and-toolchain/overview.ru.md)
- [Модули и пакеты в Python](../../../python/modules/04-modules-and-packages/overview.ru.md)
- [Платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)
- [Упаковка Python](../../../python/modules/16-packaging/overview.ru.md)

## Источники

- [Modules reference](https://go.dev/ref/mod)
- [go.mod reference](https://go.dev/doc/modules/gomod-ref)
- [Managing dependencies](https://go.dev/doc/modules/managing-dependencies)
- [Workspaces tutorial](https://go.dev/doc/tutorial/workspaces)
- [Minimal version selection](https://go.dev/ref/mod#minimal-version-selection)
- [Package initialization](https://go.dev/ref/spec#Package_initialization)
