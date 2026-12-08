---
title: "11 · Ввод-вывод и кодирование: продвинутая теория"
lang: ru
track: golang
kind: module
doc: advanced
slug: 11-io-and-encoding
part: 2
tags: [golang, io, files, json, time]
versions: "Go 1.27; encoding/json, encoding/json/v2"
status: draft
updated: 2026-12-08
---

# 11 · Ввод-вывод и кодирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Потоковое чтение и запись

```go
package main

import (
	"encoding/json"
	"errors"
	"fmt"
	"io"
	"os"
	"strings"
)

type Item struct {
	Name string `json:"name"`
}

func main() {
	input := strings.NewReader(`{"name":"a"} {"name":"b"} {"name":"c","color":"red"}`)
	dec := json.NewDecoder(input)
	dec.DisallowUnknownFields()
	enc := json.NewEncoder(os.Stdout)
	for {
		var item Item
		if err := dec.Decode(&item); err != nil {
			if !errors.Is(err, io.EOF) {
				fmt.Println("error:", err)
			}
			break
		}
		enc.Encode(item)
	}
}
```

```text
{"name":"a"}
{"name":"b"}
error: json: unknown field "color"
```

Декодер читает по одному значению и не держит весь вход в памяти. Входные данные из сети ограничивайте (`io.LimitReader`, `http.MaxBytesReader`).

## Числа без типа

```go
package main

import (
	"encoding/json"
	"fmt"
	"strings"
)

func main() {
	var v map[string]any
	json.Unmarshal([]byte(`{"big":9007199254740993,"list":[1,"a"]}`), &v)
	fmt.Printf("%T %.0f\n", v["big"], v["big"])

	dec := json.NewDecoder(strings.NewReader(`{"big":9007199254740993}`))
	dec.UseNumber()
	dec.Decode(&v)
	fmt.Printf("%T %v\n", v["big"], v["big"])
}
```

```text
float64 9007199254740992
json.Number 9007199254740993
```

В `any` числа становятся `float64` и теряют точность после 2^53.

## Свой формат

```go
package main

import (
	"encoding/json"
	"fmt"
	"time"
)

type Money int64 // cents

func (m Money) MarshalJSON() ([]byte, error) {
	return fmt.Appendf(nil, `"%d.%02d"`, m/100, m%100), nil
}

type Line struct {
	Price Money     `json:"price"`
	At    time.Time `json:"at"`
}

func main() {
	data, _ := json.Marshal(Line{Price: 1999, At: time.Date(2026, 3, 1, 12, 0, 0, 0, time.UTC)})
	fmt.Println(string(data))
}
```

```text
{"price":"19.99","at":"2026-03-01T12:00:00Z"}
```

## Время

```go
package main

import (
	"fmt"
	"time"
)

func main() {
	t := time.Date(2026, 1, 31, 23, 30, 0, 0, time.UTC)
	fmt.Println(t.Format(time.RFC3339))
	fmt.Println(t.Format("02.01.2006 15:04")) // the layout is a reference date
	fmt.Println(t.AddDate(0, 1, 0).Format(time.DateOnly))
	fmt.Println(t.Add(90 * time.Minute).Sub(t))

	parsed, err := time.Parse(time.DateOnly, "2026-02-30")
	fmt.Println(parsed.IsZero(), err)

	same := t.In(time.FixedZone("UTC+3", 3*3600))
	fmt.Println(t == same, t.Equal(same))
}
```

```text
2026-01-31T23:30:00Z
31.01.2026 23:30
2026-03-03
1h30m0s
true parsing time "2026-02-30": day out of range
false true
```

Эталон — `Mon Jan 2 15:04:05 MST 2006`. Сравнивайте моменты через `Equal`, а не `==`. `AddDate` нормализует несуществующую дату: 31 января плюс месяц даёт начало марта. Измерять длительность — `time.Since(start)`: он использует монотонные часы.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [04 · Интерфейсы](../../modules/04-interfaces/overview.ru.md)
- [05 · Ошибки](../../modules/05-errors/overview.ru.md)
- [Файлы и потоки в C#](../../../csharp/modules/12b-files-and-streams/overview.ru.md)
- [System.Text.Json](../../../csharp/modules/12c-system-text-json/overview.ru.md)
- [Файлы и ввод-вывод в Python](../../../python/modules/11-files-and-io/overview.ru.md)

## Источники

- [io package](https://pkg.go.dev/io)
- [bufio package](https://pkg.go.dev/bufio)
- [os package](https://pkg.go.dev/os)
- [encoding/json](https://pkg.go.dev/encoding/json)
- [encoding/json/v2](https://pkg.go.dev/encoding/json/v2)
- [time package](https://pkg.go.dev/time)
- [Traversal-resistant file APIs](https://go.dev/blog/osroot)
- [embed package](https://pkg.go.dev/embed)
