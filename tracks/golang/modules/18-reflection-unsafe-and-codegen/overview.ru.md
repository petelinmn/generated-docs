---
title: "18 · Reflect, unsafe и генерация кода"
lang: ru
track: golang
kind: module
doc: overview
slug: 18-reflection-unsafe-and-codegen
part: 3
levels: [1, 2, 3, 4]
tags: [golang, reflection, unsafe, code-generation, build-tags, cgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# 18 · Reflect, unsafe и генерация кода

🌐 **Русский** · [English](overview.en.md)

> Три выхода за пределы обычной системы типов: `reflect` изучает значения во время выполнения, генерация кода делает это заранее, а `unsafe` отключает проверки.

## Коротко

`reflect`, `go generate`, `unsafe` и теги сборки проверены запуском на Go 1.27. Примеры cgo не выполнялись: на машине нет компилятора C.

## Ключевые идеи

- Сначала интерфейсы и дженерики, потом `reflect`.
- Изменять через `reflect` можно только то, до чего дошли по указателю.
- Ошибки `reflect` — паники во время выполнения.
- Сгенерированный код хранят в репозитории.
- `unsafe` ломает гарантии языка.

## Минимальный пример

```go
package main

import (
	"fmt"
	"reflect"
	"strconv"
)

type Config struct {
	Host string `env:"HOST" default:"localhost"`
	Port int    `env:"PORT" default:"8000"`
	note string
}

// fill sets exported fields from the environment lookup or their default tag.
func fill(target any, lookup func(string) (string, bool)) error {
	v := reflect.ValueOf(target)
	if v.Kind() != reflect.Pointer || v.Elem().Kind() != reflect.Struct {
		return fmt.Errorf("want a pointer to a struct, got %T", target)
	}
	v = v.Elem()
	for field, value := range v.Fields() {
		name, ok := field.Tag.Lookup("env")
		if !ok {
			continue
		}
		raw, found := lookup(name)
		if !found {
			raw = field.Tag.Get("default")
		}
		switch value.Kind() {
		case reflect.String:
			value.SetString(raw)
		case reflect.Int:
			n, err := strconv.Atoi(raw)
			if err != nil {
				return fmt.Errorf("%s: %w", name, err)
			}
			value.SetInt(int64(n))
		default:
			return fmt.Errorf("%s: unsupported kind %v", name, value.Kind())
		}
	}
	return nil
}

func main() {
	env := map[string]string{"PORT": "9000"}
	lookup := func(k string) (string, bool) { v, ok := env[k]; return v, ok }

	var cfg Config
	fmt.Println(fill(&cfg, lookup))
	fmt.Printf("%+v\n", cfg)
	fmt.Println(fill(cfg, lookup))
}
```

```text
<nil>
{Host:localhost Port:9000 note:}
want a pointer to a struct, got main.Config
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Один алгоритм для разных типов | дженерики |
| Разное поведение | интерфейсы |
| Библиотека для произвольных структур | `reflect` |
| Скорость и проверка при компиляции | генерация кода |
| Интеграция с памятью на низком уровне | `unsafe`, с тестами |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | reflect и теги структур, go generate |
| [2. Продвинутая теория](advanced.ru.md) | unsafe, теги сборки, cgo |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn golang 18-reflection-unsafe-and-codegen level 5` |
| 6. Тесты | пока не создан — `/learn golang 18-reflection-unsafe-and-codegen level 6` |

## Связанные материалы

- [04 · Интерфейсы](../../modules/04-interfaces/overview.ru.md)
- [08 · Дженерики и итераторы](../../modules/08-generics-and-iterators/overview.ru.md)
- [11 · Ввод-вывод и кодирование](../../modules/11-io-and-encoding/overview.ru.md)
- [Рефлексия и генераторы кода в C#](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)
- [Макросы в Rust](../../../rust/modules/17-macros/overview.ru.md)
- [Unsafe и FFI в Rust](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md)
- [05 · sqlc (Go databases)](../../../go-databases/modules/05-sqlc/overview.ru.md)
