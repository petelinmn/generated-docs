---
title: "06 · Пакеты и модули: экспертная теория"
lang: ru
track: golang
kind: module
doc: expert
slug: 06-packages-and-modules
part: 1
tags: [golang, packages, modules, versioning, workspaces]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-08
---

# 06 · Пакеты и модули: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Прокси, контрольные суммы и приватные модули

| Переменная | Назначение | По умолчанию |
|---|---|---|
| `GOPROXY` | откуда скачивать модули | `https://proxy.golang.org,direct` |
| `GOSUMDB` | база контрольных сумм | `sum.golang.org` |
| `GOPRIVATE` | пути без прокси и без проверки в sumdb | пусто |
| `GOFLAGS` | флаги по умолчанию для команд `go` | пусто |
| `GOMODCACHE` | кэш модулей | `$GOPATH/pkg/mod` |

`go mod verify` сверяет кэш с `go.sum`, `go mod vendor` копирует зависимости в репозиторий. Опубликованную версию нельзя «переписать»: прокси и sumdb запомнят первую. Плохую версию отзывают директивой `retract` в новом выпуске. Известные уязвимости ищет `govulncheck`.

> ⚠️ Проверить: 

## Директивы go.mod

| Директива | Что делает |
|---|---|
| `module` | путь модуля |
| `go` | версия языка и минимальный toolchain |
| `toolchain` | предпочтительный toolchain |
| `require` | зависимости; `// indirect` — не импортируются напрямую |
| `replace`, `exclude` | подмена и запрет версий, только в главном модуле |
| `retract` | отзыв своих версий |
| `tool` | инструменты разработки, запускаемые `go tool` |
| `godebug` | настройки поведения |
| `ignore` | папки, исключённые из шаблонов вроде `./...` (Go 1.25) |

## Сведения о сборке

`main.go`:

```go
package main

import (
	"fmt"
	"runtime/debug"
)

var version = "dev" // overridden at build time

func main() {
	fmt.Println("version:", version)
	if info, ok := debug.ReadBuildInfo(); ok {
		fmt.Println("module:", info.Main.Path, "built with", info.GoVersion)
	}
}
```

```console
$ go run -ldflags "-X main.version=1.4.2" .
version: 1.4.2
module: learn built with go1.27.0
```

`debug.ReadBuildInfo` знает версии зависимостей, а при сборке из репозитория `go build` записывает и ревизию VCS. Посмотреть это в готовом файле: `go version -m app`.

## Вопросы с собеседований

<details><summary>1. Чем пакет отличается от модуля?</summary>

Пакет — папка кода, модуль — версионируемое дерево пакетов.

→ [основы](basics.ru.md#пакеты)

</details>

<details><summary>2. В каком порядке инициализация?</summary>

Импорты, переменные, `init`, затем `main`.

→ [основы](basics.ru.md#пакеты)

</details>

<details><summary>3. Что в `go.sum`?</summary>

Контрольные суммы модулей.

→ [основы](basics.ru.md#gomod-и-зависимости)

</details>

<details><summary>4. Кто может импортировать `a/internal/x`?</summary>

Пакеты под `a/`.

→ [продвинутая](advanced.ru.md#internal)

</details>

<details><summary>5. Как разорвать цикл импортов?</summary>

Третий пакет или интерфейс у потребителя.

→ [продвинутая](advanced.ru.md#циклы-импортов)

</details>

<details><summary>6. Что такое minimal version selection?</summary>

Берётся наибольшая из требуемых версий.

→ [продвинутая](advanced.ru.md#версии-модулей)

</details>

<details><summary>7. Что меняется в пути у v2?</summary>

Добавляется `/v2`.

→ [продвинутая](advanced.ru.md#версии-модулей)

</details>

<details><summary>8. Видят ли ваш `replace` зависящие модули?</summary>

Нет.

→ [продвинутая](advanced.ru.md#replace-и-workspaces)

</details>

<details><summary>9. Для чего `GOPRIVATE`?</summary>

Приватные модули без прокси и sumdb.

→ [эксперт](expert.ru.md#прокси-контрольные-суммы-и-приватные-модули)

</details>

<details><summary>10. Как задать версию при сборке?</summary>

`-ldflags "-X main.version=..."`.

→ [эксперт](expert.ru.md#сведения-о-сборке)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
