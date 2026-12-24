---
title: "14 · Логи и конфигурация: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 14-logging-and-configuration
part: 2
tags: [golang, logging, configuration, structured-logging, build]
versions: "Go 1.27; log/slog; flag"
status: draft
updated: 2026-12-24
---

# 14 · Логи и конфигурация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Сервис из [модуля 12](../12-http-services/basics.ru.md) и [модуля 13](../13-databases/basics.ru.md) пока пишет в стандартный вывод и содержит настройки в коде. В работе нужны журнал, из которого можно искать события, и настройки, которые меняют без перекомпиляции. Модуль показывает стандартные средства Go. К концу модуля читатель умеет:

- писать структурированный журнал через `log/slog` с уровнями и полями;
- избегать ошибки с нечётным числом аргументов (`!BADKEY`);
- разбирать флаги командной строки пакетом `flag`;
- читать переменные окружения и отличать пустое значение от отсутствующего.

## Модель: бортовой журнал и пульт настроек

**Структурированный журнал (structured log)** хранит событие как сообщение плюс пары «ключ — значение» (`id=42 name="Ann Lee"`), а не склеенную строку: по таким записям можно искать и считать, например «все ошибки по заказу 7». **Обработчик (handler)** решает формат: текстовый для людей, JSON для систем сбора. **Уровень (level)** — важность записи (`Debug`, `Info`, `Warn`, `Error`); записи ниже порога отбрасываются. Настройки приходят из трёх источников: значения по умолчанию, **переменные окружения** и **флаги** командной строки; последний источник выигрывает.

```mermaid
flowchart LR
  D["defaults in code"] --> E["environment APP_ADDR"] --> F["flags -addr"]
  F --> CFG["Config"]
  CFG --> SVC["service"]
  SVC -->|"log.Info(msg, key, value)"| H["slog handler: text or JSON"] --> OUT["stdout / collector"]
```

## Структурные логи

```go
package main

import (
	"errors"
	"log/slog"
	"os"
	"time"
)

func main() {
	opts := &slog.HandlerOptions{ReplaceAttr: noTime}
	text := slog.New(slog.NewTextHandler(os.Stdout, opts))
	text.Info("user created", "id", 42, "name", "Ann Lee")
	text.Debug("not printed: the default level is Info")

	jsonLog := slog.New(slog.NewJSONHandler(os.Stdout, opts))
	jsonLog.Error("payment failed", "order", 7, "error", errors.New("card declined"))

	request := jsonLog.With("requestId", "abc") // attributes added to every record
	request.Warn("slow", slog.Group("db", slog.String("table", "users"), slog.Duration("took", 2*time.Second)))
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
level=INFO msg="user created" id=42 name="Ann Lee"
{"level":"ERROR","msg":"payment failed","order":7,"error":"card declined"}
{"level":"WARN","msg":"slow","requestId":"abc","db":{"table":"users","took":2000000000}}
```

Функция `noTime` убирает метку времени, чтобы вывод примеров не менялся; в настоящем сервисе она не нужна.

## Пары ключ-значение

```go
package main

import (
	"log/slog"
	"os"
)

func main() {
	logger := slog.New(slog.NewTextHandler(os.Stdout, &slog.HandlerOptions{ReplaceAttr: noTime}))
	logger.Info("missing value", "id")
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
level=INFO msg="missing value" !BADKEY=id
```

Потерянное значение не вызывает ошибки компиляции, но `go vet` его находит:

`main.go`:

```go
package main

import "log/slog"

func main() {
	slog.Info("missing value", "id")
}
```

```console
$ go vet .
main.go:6:2: call to slog.Info missing a final value
```

`slog.String`, `slog.Int` и другие конструкторы `Attr` исключают такую ошибку.

## Флаги

`main.go`:

```go
package main

import (
	"flag"
	"fmt"
	"time"
)

func main() {
	addr := flag.String("addr", ":8000", "listen address")
	timeout := flag.Duration("timeout", 5*time.Second, "request timeout")
	verbose := flag.Bool("v", false, "verbose output")
	flag.Parse()

	fmt.Println(*addr, *timeout, *verbose, flag.Args())
}
```

```console
$ go run . -addr :9000 --timeout=2s -v file.txt -late
:9000 2s true [file.txt -late]
```

Разбор флагов заканчивается на первом обычном аргументе: `-late` остался в `Args()`.

## Переменные окружения

```go
package main

import (
	"fmt"
	"os"
	"strings"
)

func main() {
	os.Setenv("EMPTY", "")
	os.Unsetenv("ABSENT")
	for _, name := range []string{"EMPTY", "ABSENT"} {
		value, ok := os.LookupEnv(name)
		fmt.Printf("%s %q set=%v\n", name, value, ok)
	}
	fmt.Println(os.Expand("${A}-$B", func(k string) string { return strings.ToLower(k) }))
}
```

```text
EMPTY "" set=true
ABSENT "" set=false
a-b
```

`os.Getenv` не отличает пустую переменную от отсутствующей; `os.LookupEnv` отличает.

## Сценарий: загрузка настроек в порядке приоритета

Типичная схема сервиса: значения по умолчанию, поверх них переменные окружения, поверх них флаги командной строки. Функция `load` получает аргументы и функцию чтения окружения параметрами, поэтому её легко проверить без настоящего окружения ([модуль 07](../07-testing/basics.ru.md)).

```go
package main

import (
	"flag"
	"fmt"
	"io"
	"log/slog"
	"os"
	"time"
)

type Config struct {
	Addr    string
	Timeout time.Duration
	Debug   bool
}

// load applies defaults, then the environment, then flags: the last one wins.
func load(args []string, getenv func(string) string) (Config, error) {
	cfg := Config{Addr: ":8000", Timeout: 5 * time.Second}
	if v := getenv("APP_ADDR"); v != "" {
		cfg.Addr = v
	}
	if v := getenv("APP_TIMEOUT"); v != "" {
		d, err := time.ParseDuration(v)
		if err != nil {
			return cfg, fmt.Errorf("APP_TIMEOUT: %w", err)
		}
		cfg.Timeout = d
	}

	fs := flag.NewFlagSet("app", flag.ContinueOnError)
	fs.SetOutput(io.Discard) // the caller prints errors
	fs.StringVar(&cfg.Addr, "addr", cfg.Addr, "listen address")
	fs.DurationVar(&cfg.Timeout, "timeout", cfg.Timeout, "request timeout")
	fs.BoolVar(&cfg.Debug, "debug", cfg.Debug, "debug logging")
	if err := fs.Parse(args); err != nil {
		return cfg, err
	}
	return cfg, nil
}

func main() {
	log := slog.New(slog.NewTextHandler(os.Stdout, &slog.HandlerOptions{
		ReplaceAttr: func(g []string, a slog.Attr) slog.Attr {
			if a.Key == slog.TimeKey && len(g) == 0 {
				return slog.Attr{}
			}
			return a
		},
	}))
	env := map[string]string{"APP_ADDR": ":9000", "APP_TIMEOUT": "2s"}
	getenv := func(k string) string { return env[k] }

	cfg, err := load(nil, func(string) string { return "" })
	log.Info("defaults", "addr", cfg.Addr, "timeout", cfg.Timeout, "err", err)

	cfg, err = load(nil, getenv)
	log.Info("env", "addr", cfg.Addr, "timeout", cfg.Timeout, "err", err)

	cfg, err = load([]string{"-addr", ":7000", "-debug"}, getenv)
	log.Info("flags", "addr", cfg.Addr, "timeout", cfg.Timeout, "debug", cfg.Debug, "err", err)

	_, err = load([]string{"-timeout", "soon"}, getenv)
	log.Error("bad flag", "err", err)
}
```

```text
level=INFO msg=defaults addr=:8000 timeout=5s err=<nil>
level=INFO msg=env addr=:9000 timeout=2s err=<nil>
level=INFO msg=flags addr=:7000 timeout=2s debug=true err=<nil>
level=ERROR msg="bad flag" err="invalid value \"soon\" for flag -timeout: parse error"
```

### Разбор

- Начальные значения флагов берутся из уже собранной конфигурации (`cfg.Addr`, `cfg.Timeout`), поэтому флаг переопределяет окружение, а окружение — значения по умолчанию: `:8000` → `:9000` → `:7000`.
- `flag.NewFlagSet` с `ContinueOnError` возвращает ошибку вместо завершения программы, поэтому разбор настроек проверяется тестом; вывод справки отключён, а ошибку печатает вызывающий.
- `time.ParseDuration` принимает `2s`, `1h30m`; неверное значение (`soon`) превращается в ошибку с контекстом (`%w`), и `slog` печатает её структурированно.
- Логгер создаётся один раз и передаётся явно; поля записываются парами «ключ–значение», а время отключено только ради стабильного вывода примера.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| журнал, который читают программы | `log/slog` с JSON-обработчиком | `fmt.Println` |
| журнал для разработчика в консоли | `slog` с текстовым обработчиком | JSON без форматирования |
| настройка для запуска и контейнера | переменные окружения | флаги (неудобно задавать в манифесте) |
| утилита командной строки | флаги `flag` | чтение окружения |
| секреты (пароли, ключи) | переменные окружения или хранилище секретов | флаг (виден в списке процессов) |

Сравнение с аналогами: `slog` соответствует `ILogger` с шаблонами сообщений в [.NET](../../../csharp/modules/13-di-config-logging/overview.ru.md), но поля передаются парами; для наблюдаемости системы в целом смотрите [observability в .NET](../../../csharp/modules/22-observability/overview.ru.md) и [system design](../../../system-design/modules/14-observability-and-slo/overview.ru.md). Сборка образа с настройками — в [Docker](../../../docker/modules/07-multi-stage-and-buildkit/overview.ru.md). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что напечатает `slog.Info("missing value", "id")` и как поймать ошибку до запуска?
2. Чем `os.Getenv` отличается от `os.LookupEnv`?
3. Какой адрес получит сервис, если задана переменная `APP_ADDR=:9000` и запуск с флагом `-addr :7000`?

<details>
<summary>Ответы</summary>

1. Запись `... !BADKEY=id`: нечётное число аргументов не ломает компиляцию. `go vet` сообщает `call to slog.Info missing a final value`; от ошибки защищают `slog.String`, `slog.Int` и другие конструкторы `Attr`.
2. `Getenv` возвращает пустую строку и для пустой, и для отсутствующей переменной; `LookupEnv` дополнительно возвращает `ok`, по которому их различают.
3. `:7000`: флаг разбирается последним и переопределяет окружение (проверено в сценарии).

</details>

## Итоги

- `log/slog` пишет события как сообщение и пары «ключ — значение»; обработчик выбирает формат (текст или JSON), уровень отсекает мелкие записи.
- Аргументы после сообщения идут парами; нечётное число даёт `!BADKEY`, ловится `go vet`, а `slog.String` и другие `Attr` исключают ошибку.
- Пакет `flag` разбирает флаги и останавливается на первом аргументе без флага; `NewFlagSet` с `ContinueOnError` удобен для проверки.
- `os.LookupEnv` отличает пустую переменную от отсутствующей; приоритет: значения по умолчанию, окружение, флаги.
- Логгер и конфигурацию создают один раз и передают явно, а секреты не передают флагами.

**Дальше:** как Go управляет памятью — стек, куча и сборщик мусора — в [модуле 15](../15-memory-and-gc/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [12 · HTTP-сервисы](../../modules/12-http-services/overview.ru.md)
- [06 · Пакеты и модули](../../modules/06-packages-and-modules/overview.ru.md)
- [Наблюдаемость в .NET](../../../csharp/modules/22-observability/overview.ru.md)
- [Конфигурация и логи в .NET](../../../csharp/modules/13-di-config-logging/overview.ru.md)
- [Многоэтапная сборка](../../../docker/modules/07-multi-stage-and-buildkit/overview.ru.md)
- [Наблюдаемость и SLO](../../../system-design/modules/14-observability-and-slo/overview.ru.md)

## Источники

- [log/slog](https://pkg.go.dev/log/slog)
- [Structured logging with slog](https://go.dev/blog/slog)
- [flag](https://pkg.go.dev/flag)
- [os](https://pkg.go.dev/os#LookupEnv)
- [Command go: build flags](https://pkg.go.dev/cmd/go#hdr-Compile_packages_and_dependencies)
- [Command link](https://pkg.go.dev/cmd/link)
