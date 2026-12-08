---
title: "06 · Пакеты и модули: продвинутая теория"
lang: ru
track: golang
kind: module
doc: advanced
slug: 06-packages-and-modules
part: 1
tags: [golang, packages, modules, versioning, workspaces]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-08
---

# 06 · Пакеты и модули: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## internal

`main.go`:

```go
package main

import (
	"fmt"

	"learn/store/internal/codec"
)

func main() { fmt.Println(codec.Encode("x")) }
```

`store/internal/codec/codec.go`:

```go
package codec

func Encode(s string) string { return "<" + s + ">" }
```

```console
$ go build ./...
package learn
    main.go:6:2: use of internal package learn/store/internal/codec not allowed
```

Пакет внутри `store/internal/` могут импортировать только пакеты под `store/`. Это проверяет компилятор.

## Циклы импортов

`a/a.go`:

```go
package a

import "learn/b"

func A() { b.B() }
```

`b/b.go`:

```go
package b

import "learn/a"

func B() { a.A() }
```

```console
$ go build ./...
package learn/a
    imports learn/b from a.go
    imports learn/a from b.go: import cycle not allowed
```

Разорвать цикл можно, вынеся общий тип в третий пакет или объявив интерфейс на стороне потребителя.

## Версии модулей

Версии — семантические (`v1.4.2`), это теги в репозитории. Если разным зависимостям нужны разные версии одного модуля, берётся **наибольшая из требуемых** (minimal version selection) — но не самая новая из опубликованных. Несовместимая версия 2 получает новый путь: `example.com/lib/v2`, и может сосуществовать с v1.

Псевдоверсия вида `v0.0.0-20260101120000-abcdef123456` указывает на коммит без тега.

## replace и workspaces

`go.mod`:

```text
module example.com/app

go 1.27

require example.com/greet v0.0.0

replace example.com/greet => ./greet
```

`main.go`:

```go
package main

import (
	"fmt"

	"example.com/greet"
)

func main() { fmt.Println(greet.Hello("modules")) }
```

`greet/go.mod`:

```text
module example.com/greet

go 1.27
```

`greet/greet.go`:

```go
package greet

func Hello(name string) string { return "hello, " + name }
```

```console
$ go run .
hello, modules
```

`replace` действует только в главном модуле: зависящие от вас его не увидят. Для одновременной работы над несколькими модулями удобнее `go.work`, который не попадает в `go.mod`:

```bash
go work init ./app ./greet
```

> ⚠️ Проверить: 

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
