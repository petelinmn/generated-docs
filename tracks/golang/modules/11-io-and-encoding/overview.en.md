---
title: "11 · I/O and encoding"
lang: en
track: golang
kind: module
doc: overview
slug: 11-io-and-encoding
part: 2
levels: [1, 2, 3, 4]
tags: [golang, io, files, json, time]
versions: "Go 1.27; encoding/json, encoding/json/v2"
status: draft
updated: 2026-12-07
---

# 11 · I/O and encoding

🌐 [Русский](overview.ru.md) · **English**

> All I/O in Go rests on two interfaces — `io.Reader` and `io.Writer`. Files, network, compression and JSON snap together like building blocks.

## In short

Stream reading, files, the differences between `encoding/json` and `json/v2`, time and protection against directory escape are shown by running Go 1.27.

## Key ideas

- Accept an `io.Reader`, not a file name.
- `Read` may return both data and an error.
- Buffered writes must be flushed.
- Only exported fields reach JSON.
- A time layout is written as a reference date.

## Minimal example

```go
package main

import (
	"encoding/json"
	"fmt"
)

type Order struct {
	ID    int      `json:"id"`
	Email string   `json:"email,omitempty"`
	Tags  []string `json:"tags"`
	Paid  bool     `json:"paid"`
	note  string   // unexported: invisible to encoding
}

func main() {
	data, err := json.Marshal(Order{ID: 7, Tags: []string{"new"}, note: "x"})
	fmt.Println(string(data), err)

	var o Order
	err = json.Unmarshal([]byte(`{"id":8,"paid":true,"extra":1}`), &o)
	fmt.Printf("%+v %v\n", o, err)

	err = json.Unmarshal([]byte(`{"id":"eight"}`), &o)
	fmt.Println(err)
}
```

```text
{"id":7,"tags":["new"],"paid":false} <nil>
{ID:8 Email: Tags:[] Paid:true note:} <nil>
json: cannot unmarshal string into Go struct field Order.id of type int
```

## When to use and when not

| Task | Use |
|---|---|
| A small file at once | `os.ReadFile` |
| A large file line by line | `bufio.Scanner` |
| Copying without loading into memory | `io.Copy` |
| A stream of JSON objects | `json.Decoder` |
| User-supplied paths | `os.Root` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | Reader and Writer, files, JSON |
| [2. Advanced theory](advanced.en.md) | streaming, json/v2, time, safe paths |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 11-io-and-encoding level 5` |
| 6. Tests | not created yet — `/learn golang 11-io-and-encoding level 6` |

## Related materials

- [04 · Interfaces](../../modules/04-interfaces/overview.en.md)
- [05 · Errors](../../modules/05-errors/overview.en.md)
- [C# files and streams](../../../csharp/modules/12b-files-and-streams/overview.en.md)
- [System.Text.Json](../../../csharp/modules/12c-system-text-json/overview.en.md)
- [Python files and I/O](../../../python/modules/11-files-and-io/overview.en.md)
- [Go HTTP services](../12-http-services/overview.en.md)
- [Go reflection, unsafe and code generation](../18-reflection-unsafe-and-codegen/overview.en.md)
- [Rust I/O and serde](../../../rust/modules/14-io-and-serde/overview.en.md)
