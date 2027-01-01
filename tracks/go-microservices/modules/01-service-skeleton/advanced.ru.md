---
title: "01 · Каркас сервиса: продвинутая теория"
lang: ru
track: go-microservices
kind: module
doc: advanced
slug: 01-service-skeleton
part: 1
tags: [go, microservices, configuration, graceful-shutdown]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 01 · Каркас сервиса: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~40 мин

## Несколько компонентов

Сервис редко состоит из одного HTTP-сервера: рядом потребитель сообщений, отправитель outbox, сервер метрик. Правило простое: **упал один — останавливаются все**, и платформа перезапускает сервис целиком.

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"

	"golang.org/x/sync/errgroup"
)

type component struct {
	name string
	run  func(ctx context.Context) error
}

func runAll(ctx context.Context, parts ...component) error {
	group, ctx := errgroup.WithContext(ctx)
	for _, part := range parts {
		group.Go(func() error {
			err := part.run(ctx)
			fmt.Println(part.name, "finished:", err)
			if err != nil {
				return fmt.Errorf("%s: %w", part.name, err)
			}
			return nil
		})
	}
	return group.Wait()
}

func main() {
	untilStop := func(ctx context.Context) error { <-ctx.Done(); return nil }
	err := runAll(context.Background(),
		component{"http", untilStop},
		component{"consumer", func(ctx context.Context) error {
			time.Sleep(50 * time.Millisecond)
			return errors.New("the broker closed the connection")
		}},
	)
	fmt.Println("service:", err)
}
```

```text
consumer finished: the broker closed the connection
http finished: <nil>
service: consumer: the broker closed the connection
```

`errgroup.WithContext` отменяет общий контекст при первой ошибке. HTTP-сервер увидел отмену и закончил сам. Полуживой сервис — HTTP отвечает, а сообщения не читаются — хуже упавшего: его никто не перезапустит.

Пакет: `go get golang.org/x/sync`.

## Версия в программе

`main.go`:

```go
package main

import (
	"fmt"
	"runtime/debug"
)

var version = "dev" // replaced by the linker

func main() {
	fmt.Println("version:", version)
	if info, ok := debug.ReadBuildInfo(); ok {
		fmt.Println("module:", info.Main.Path)
	}
}
```

```text
version: dev
module: shop
```

```bash
go build -ldflags "-X main.version=1.4.2" -o orders.exe . && ./orders.exe
```

```text
version: 1.4.2
module: shop
```

Ответ на вопрос «что сейчас работает» нужен в первую минуту аварии. Версию пишут в журнал запуска и в метрики. Без `-X` часть сведений даёт `debug.ReadBuildInfo`: при сборке внутри репозитория там есть номер коммита (`vcs.revision`).

## Структура папок

```text
orders/
├── cmd/orders/main.go      запуск: настройки, соединения, run
├── internal/
│   ├── orders/             правила заказа; не знает об HTTP и SQL
│   ├── httpapi/            обработчики
│   ├── postgres/           хранение
│   └── stockclient/        вызов склада
├── proto/                  контракты
└── Dockerfile
```

- `internal/` не даст другому сервису импортировать ваш код: компилятор запретит.
- Папки названы по делу, а не по виду: нет `models`, `utils`, `helpers`.
- Интерфейс объявляет тот, кто им пользуется: `orders` описывает нужный ему `Stock`.
- Маленькому сервису хватит трёх файлов в одной папке. Делите, когда тесно.

## Общая библиотека для сервисов

Каркас хочется вынести в общий пакет. Он удобен, пока мал: журнал, метрики, остановка. Когда туда попадают правила заказа, все сервисы приходится выпускать вместе — это [распределённый монолит](../../../microservices/modules/17-antipatterns/overview.ru.md). Копия в двадцать строк дешевле такой связи.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `os.Getenv` по всему коду | неизвестно, какие настройки нужны | прочитать один раз при запуске |
| пароль в журнале запуска | утечка | тип, который печатает `***` |
| горутина без ожидания | работа потеряна при остановке | `errgroup`, `WaitGroup.Go` |
| бесконечный повтор соединения при запуске | сервис «запускается» часами | предел времени и выход с ошибкой |
| порядок запуска сервисов | взаимное ожидание | каждый переживает отсутствие соседа |

## Связанные материалы

- [gRPC](../02-grpc/overview.ru.md)
- [HTTP-сервисы на Go](../../../golang/modules/12-http-services/overview.ru.md)
- [Надёжность веб-сервиса на Go](../../../go-web/modules/11-reliability/overview.ru.md)
- [Развёртывание микросервисов](../../../microservices/modules/12-deployment/overview.ru.md)

## Источники

- [errgroup](https://pkg.go.dev/golang.org/x/sync/errgroup)
- [Organizing a Go module](https://go.dev/doc/modules/layout)
- [runtime/debug: ReadBuildInfo](https://pkg.go.dev/runtime/debug#ReadBuildInfo)
