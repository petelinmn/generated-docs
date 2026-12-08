---
title: "11 · I/O and encoding: advanced"
lang: en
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

# 11 · I/O and encoding: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Streams, custom formats, the new JSON version and time.

## Streaming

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

The decoder reads one value at a time without holding the whole input. Limit data from the network (`io.LimitReader`, `http.MaxBytesReader`).

## Untyped numbers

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

Into `any`, numbers become `float64` and lose precision beyond 2^53.

## A custom format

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

## Time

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

The reference is `Mon Jan 2 15:04:05 MST 2006`. Compare instants with `Equal`, not `==`. `AddDate` normalizes a non-existent date: 31 January plus a month lands in early March. Measure durations with `time.Since(start)`: it uses the monotonic clock.

## Related materials

- [Expert theory](expert.en.md)
- [04 · Interfaces](../../modules/04-interfaces/overview.en.md)
- [05 · Errors](../../modules/05-errors/overview.en.md)
- [C# files and streams](../../../csharp/modules/12b-files-and-streams/overview.en.md)
- [System.Text.Json](../../../csharp/modules/12c-system-text-json/overview.en.md)
- [Python files and I/O](../../../python/modules/11-files-and-io/overview.en.md)

## Sources

- [io package](https://pkg.go.dev/io)
- [bufio package](https://pkg.go.dev/bufio)
- [os package](https://pkg.go.dev/os)
- [encoding/json](https://pkg.go.dev/encoding/json)
- [encoding/json/v2](https://pkg.go.dev/encoding/json/v2)
- [time package](https://pkg.go.dev/time)
- [Traversal-resistant file APIs](https://go.dev/blog/osroot)
- [embed package](https://pkg.go.dev/embed)
