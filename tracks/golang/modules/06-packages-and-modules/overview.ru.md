---
title: "06 · Пакеты и модули"
lang: ru
track: golang
kind: module
doc: overview
slug: 06-packages-and-modules
part: 1
levels: [1, 2, 3, 4]
tags: [golang, packages, modules, versioning, workspaces]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-04
---

# 06 · Пакеты и модули

🌐 **Русский** · [English](overview.en.md)

> Пакет — это папка и единица инкапсуляции, модуль — дерево пакетов с `go.mod` и версией. Зависимости выбираются предсказуемо, а `internal` закрывает то, что не должно стать API.

## Коротко

Инициализация пакетов, правило `internal`, запрет циклов, подключение внешней зависимости и `replace` проверены командами `go` 1.27.

## Ключевые идеи

- Заглавная буква — экспорт; других модификаторов нет.
- Циклические импорты запрещены.
- `internal/` виден только внутри родительского дерева.
- Выбирается минимальная достаточная версия, а не самая новая.
- Мажорная версия 2 и выше — часть пути модуля.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Спрятать реализацию внутри модуля | `internal/` |
| Несколько команд в одном репозитории | `cmd/<имя>/main.go` |
| Править зависимость вместе с приложением | `go.work` |
| Временно подменить модуль | `replace` |
| Приватный репозиторий | `GOPRIVATE` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | пакеты, экспорт, go.mod, зависимости |
| [2. Продвинутая теория](advanced.ru.md) | internal, версии, replace, workspaces |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn golang 06-packages-and-modules level 5` |
| 6. Тесты | пока не создан — `/learn golang 06-packages-and-modules level 6` |

## Связанные материалы

- [01 · Основы и инструменты](../../modules/01-basics-and-toolchain/overview.ru.md)
- [Модули и пакеты в Python](../../../python/modules/04-modules-and-packages/overview.ru.md)
- [Платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)
- [Упаковка Python](../../../python/modules/16-packaging/overview.ru.md)
- [Логи и конфигурация в Go](../14-logging-and-configuration/overview.ru.md)
- [Проектирование и идиомы Go](../19-design-and-idioms/overview.ru.md)
- [Модули и крейты в Rust](../../../rust/modules/06-modules-and-crates/overview.ru.md)
