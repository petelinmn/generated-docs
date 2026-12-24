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
updated: 2026-12-24
---

# 06 · Пакеты и модули: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Все программы до сих пор помещались в один файл. Когда код растёт, его делят на пакеты, а проекты с зависимостями собирают в модули. В [модуле 05](../05-errors/basics.ru.md) ошибки возвращались из функций одного пакета; здесь код раскладывается по папкам, и возникают вопросы видимости и версий. К концу модуля читатель умеет:

- создавать пакеты и импортировать их по пути модуля;
- объяснять, что экспортируется (первая буква заглавная) и что скрыто;
- ограничивать публичный API папкой `internal`;
- добавлять зависимости и читать `go.mod`, `go.sum`, `go mod why`.

## Модель: здание, этажи и пропуск

**Пакет (package)** — папка, в которой все файлы `.go` имеют одно имя пакета и видят имена друг друга. **Модуль (module)** — дерево пакетов с общим файлом `go.mod`; модуль версионируется целиком. Аналогия: модуль — здание, пакеты — этажи, а видимость — пропуск: заглавная буква разрешает вход снаружи, строчная оставляет имя внутри этажа. Папка `internal` — служебные помещения, которые закрыты для чужих зданий. **Зависимость (dependency)** — другой модуль в `go.mod` с версией; `go.sum` хранит контрольные суммы, чтобы сборка получила ровно те же файлы.

```mermaid
flowchart TB
  subgraph M["module example.com/shop"]
    MAIN["main"] --> SHOP["shop (public)"]
    MAIN --> ST["internal/store"]
    SHOP --> ST
  end
  EXT["another module"] -->|"import shop: ok"| SHOP
  EXT -.->|"import internal/store: error"| ST
  M -->|"go.mod + go.sum"| DEP["golang.org/x/sync v0.25.0"]
```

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

## Сценарий: свой пакет, `internal` и видимость

Проект магазина из трёх частей: корневой `main`, публичный пакет `shop` и внутренний `internal/store`. Структура и файлы (модуль `example.com/shop`, Go 1.27):

```text
shop/
├── go.mod                  module example.com/shop
├── main.go
├── shop/shop.go            package shop (public)
└── internal/store/store.go package store (only for this module)
```

`main.go`:

```go
package main

import (
	"fmt"

	"example.com/shop/internal/store"
	"example.com/shop/shop"
)

func main() {
	s := store.New()
	s.Add("apple", 3)
	fmt.Println(shop.Describe(s), s.Count())
}
```

`internal/store/store.go`:

```go
// Package store keeps item counts.
package store

type Store struct {
	items map[string]int // lower case: not visible outside the package
}

func New() *Store { return &Store{items: map[string]int{}} }

func (s *Store) Add(name string, n int) { s.items[name] += n }

func (s *Store) Count() int {
	total := 0
	for _, n := range s.items {
		total += n
	}
	return total
}
```

`shop/shop.go`:

```go
// Package shop describes a store.
package shop

import (
	"fmt"

	"example.com/shop/internal/store"
)

func Describe(s *store.Store) string { return fmt.Sprintf("store with %d items", s.Count()) }
```

```console
$ go run .
store with 3 items 3
```

Если из пакета `main` обратиться к неэкспортируемому полю (`store.New().items`), сборка падёт:

```text
.\bad.go:5:41: store.New().items undefined (cannot refer to unexported field items)
```

Другой модуль не может импортировать `internal`:

```text
main.go:3:8: use of internal package example.com/shop/internal/store not allowed
```

### Разбор

- Видимость задаёт регистр первой буквы: `Describe`, `New`, `Add` экспортируются, `items` — нет. Поэтому поле нельзя изменить мимо методов.
- Папка `internal` ограничивает импорт: пакеты внутри неё доступны только коду внутри родительского дерева (здесь — модуля `example.com/shop`). Это способ не превратить любой пакет в публичный API.
- Путь импорта — это путь модуля плюс папка (`example.com/shop/internal/store`), а не имя пакета.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| код нужен только внутри проекта | пакет в `internal/` | публичный пакет (любое имя потом придётся поддерживать) |
| переиспользовать код в других проектах | отдельный публичный модуль с версиями | копирование файлов |
| скрыть детали реализации | строчные имена полей и функций | всё экспортировать |
| несколько связанных модулей на одной машине | рабочее пространство `go.work` | `replace` в каждом `go.mod` |
| узнать, зачем нужна зависимость | `go mod why -m` | удалять наугад |

Сравнение с аналогами: Пакеты Go ближе к пространствам имён [C#](../../../csharp/modules/01-dotnet-platform/overview.ru.md), но видимость задаёт регистр, а не ключевые слова `public` и `internal`. В отличие от [Python](../../../python/modules/04-modules-and-packages/overview.ru.md), нет `__init__.py` и циклических импортов нельзя. Версии зависимостей в `go.mod` — как у [Python-пакетов](../../../python/modules/16-packaging/overview.ru.md), но выбирается минимальная подходящая версия. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что будет, если переименовать функцию `Describe` в `describe` и вызвать её из `main`?
2. Что произойдёт, если пакет `a` импортирует пакет `b`, а `b` — `a`?
3. Что делает `go mod tidy`?

<details>
<summary>Ответы</summary>

1. Сборка упадёт: `undefined: shop.describe (but have Describe)`: строчное имя видно только внутри пакета `shop`.
2. Сборка упадёт с ошибкой `import cycle not allowed`: циклические импорты в Go запрещены; общую часть выносят в третий пакет.
3. Удаляет из `go.mod` неиспользуемые зависимости и добавляет недостающие, по импортам в коде.

</details>

## Итоги

- Пакет — папка с одним именем пакета; имя пишут коротким, строчным, без подчёркиваний, а в вызове оно стоит перед именем (`config.Port`).
- Имя экспортируется, если оно начинается с заглавной буквы; строчные имена скрыты внутри пакета.
- Пакеты внутри `internal/` может импортировать только код из родительского дерева.
- Импортируемые пакеты инициализируются первыми: сначала переменные, затем `init()`.
- `go.mod` хранит имя модуля и зависимости, `go.sum` — контрольные суммы; `go mod tidy` приводит их в порядок, `go mod why` объясняет зависимость.

**Дальше:** как проверять, что код работает, — табличные тесты, бенчмарки и фаззинг — в [модуле 07](../07-testing/basics.ru.md).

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
