---
title: "11 · I/O and encoding: basics"
lang: en
track: golang
kind: module
doc: basics
slug: 11-io-and-encoding
part: 2
tags: [golang, io, files, json, time]
versions: "Go 1.27; encoding/json, encoding/json/v2"
status: draft
updated: 2026-12-24
---

# 11 · I/O and encoding: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

A program's data lives in memory but enters and leaves as byte streams: a file, a network connection, standard input. The [interfaces from module 04](../04-interfaces/basics.en.md) `io.Reader` and `io.Writer` give a single way to work with all streams. The module shows reading and writing streams, files, JSON and time. By the end of the module the reader can:

- read streams through `io.Reader` and `bufio.Scanner`;
- write and read files and flush a `bufio.Writer`;
- encode and parse JSON of structs with tags;
- work with time and durations in Go.

## The model: plumbing of pipes of one diameter

A **stream** is a sequence of bytes that is read or written in portions. In Go two interfaces — `io.Reader` (`Read(p []byte) (n int, err error)`) and `io.Writer` (`Write(p []byte) (n int, err error)`) — describe everything: a file, a connection, a string in memory, compression. An analogy: pipes of one diameter: any source connects to any sink and wrappers (`LimitReader`, `TeeReader`, `bufio.Reader`) are couplings and filters between them. A **buffer** gathers small writes into large ones; what is written through a `bufio.Writer` reaches the file only after `Flush`. **JSON** is a text exchange format; in Go struct fields are tied to keys through **tags** (`json:"id"`).

```mermaid
flowchart LR
  F["file / network / string"] -->|"io.Reader"| W1["LimitReader"]
  W1 --> W2["bufio.Reader"]
  W2 --> D["json.Decoder"]
  D -->|"Decode(&v)"| S["struct Order"]
  S -->|"json.Marshal"| OUT["bytes"] -->|"io.Writer"| DST["file / http.ResponseWriter"]
```

## Reader

```go
package main

import (
	"bufio"
	"errors"
	"fmt"
	"io"
	"strings"
)

func main() {
	src := strings.NewReader("line one\nline two\nline three")

	scanner := bufio.NewScanner(src)
	n := 0
	for scanner.Scan() {
		n++
		fmt.Println(n, scanner.Text())
	}
	if err := scanner.Err(); err != nil { // Scan hides the error until here
		fmt.Println(err)
	}

	r := strings.NewReader("abcdefgh")
	buf := make([]byte, 3)
	for {
		n, err := r.Read(buf)
		if n > 0 { // use the data before looking at the error
			fmt.Printf("%q ", buf[:n])
		}
		if errors.Is(err, io.EOF) {
			break
		}
	}
	fmt.Println()
}
```

```text
1 line one
2 line two
3 line three
"abc" "def" "gh" 
```

By default a `Scanner` limits a line to 64 KiB; for longer lines enlarge the buffer with `Buffer` or use a `bufio.Reader`.

## Files

```go
package main

import (
	"bufio"
	"errors"
	"fmt"
	"os"
	"path/filepath"
)

func main() {
	dir, err := os.MkdirTemp("", "demo")
	if err != nil {
		panic(err)
	}
	defer os.RemoveAll(dir)
	path := filepath.Join(dir, "notes.txt")

	if err := os.WriteFile(path, []byte("first\n"), 0o600); err != nil {
		panic(err)
	}
	f, err := os.OpenFile(path, os.O_APPEND|os.O_WRONLY, 0)
	if err != nil {
		panic(err)
	}
	w := bufio.NewWriter(f)
	fmt.Fprintln(w, "second")
	if err := errors.Join(w.Flush(), f.Close()); err != nil { // without Flush the line is lost
		panic(err)
	}
	data, _ := os.ReadFile(path)
	fmt.Printf("%q\n", data)
}
```

```text
"first\nsecond\n"
```

## JSON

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

Extra fields are ignored by default, and absent ones leave the variable's previous value.

## A scenario: wrapper readers, a JSON stream and time

The interfaces `io.Reader` and `io.Writer` from [module 04](../04-interfaces/basics.en.md) compose with each other like blocks. The program limits a reader to 5 bytes, eavesdrops on what is read, parses a JSON stream of several values and works with time.

```go
package main

import (
	"encoding/json"
	"fmt"
	"io"
	"strings"
	"time"
)

func main() {
	// Readers compose: limit to 5 bytes and copy everything read into sb.
	var sb strings.Builder
	src := io.TeeReader(io.LimitReader(strings.NewReader("hello world"), 5), &sb)
	n, err := io.Copy(io.Discard, src)
	fmt.Println(n, err, sb.String())

	// A JSON stream: one value after another from any io.Reader.
	dec := json.NewDecoder(strings.NewReader(`{"id":1} {"id":2}`))
	for {
		var v struct{ ID int }
		if err := dec.Decode(&v); err == io.EOF {
			break
		} else if err != nil {
			panic(err)
		}
		fmt.Println("id", v.ID)
	}

	// Time: layouts use the reference date Mon Jan 2 15:04:05 2006.
	t := time.Date(2026, 12, 24, 10, 30, 0, 0, time.UTC)
	fmt.Println(t.Format("2006-01-02 15:04"), t.Add(36*time.Hour).Weekday())
	p, err := time.Parse(time.RFC3339, "2026-12-24T13:30:00+03:00")
	fmt.Println(p.Equal(t), p.UTC(), err)
	d, _ := time.ParseDuration("1h30m")
	fmt.Println(d, d.Minutes())
}
```

```text
5 <nil> hello
id 1
id 2
2026-12-24 10:30 Friday
true 2026-12-24 10:30:00 +0000 UTC <nil>
1h30m0s 90
```

### Walkthrough

- `io.LimitReader` yields no more than 5 bytes and `io.TeeReader` copies what is read into `sb`: `io.Copy` read `hello` (5 bytes) and the rest is untouched. Such wrappers know nothing about each other because they work through the interface `io.Reader`.
- `json.NewDecoder` reads values one by one from any reader; `io.EOF` is the normal end of the stream and not an error.
- A time layout is written by example of the reference date `Mon Jan 2 15:04:05 2006`: `2006-01-02 15:04` means "year-month-day hour:minute". Adding 36 hours to Thursday gave Friday.
- The string with the offset `+03:00` is the same moment as `10:30 UTC`: `Equal` compares moments in time and not the representation. A `Duration` is printed as `1h30m0s` and `Minutes()` returns `90`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| read a (small) file entirely | `os.ReadFile` | a read loop |
| process a big file line by line | `bufio.Scanner` / `bufio.Reader` | reading all into memory |
| pass data between parts of a program without intermediate copies | `io.Copy`, `io.Pipe` | collecting into `[]byte` |
| exchange with other systems in text form | `encoding/json` | `gob` (Go only) |
| deserializing several values from a stream | `json.NewDecoder(r)` | `json.Unmarshal` for the whole body |

Comparison with analogues: Go streams are simpler than `Stream` in [C#](../../../csharp/modules/12b-files-and-streams/overview.en.md): two interfaces with one method and not a class hierarchy. The `json` tags play the role of attributes of [System.Text.Json](../../../csharp/modules/12c-system-text-json/overview.en.md); in [Python](../../../python/modules/11-files-and-io/overview.en.md) files are objects with methods. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What happens to a write if `Flush` is not called on a `bufio.Writer` after `fmt.Fprintln(w, "x")`?
2. What value does the field `Email` get after `json.Unmarshal` of the document `{"id":8}` into `o` if it was already `"a@b.c"` in `o`?
3. What does `p.Equal(t)` return for one and the same moment written in different time zones?

<details>
<summary>Answers</summary>

1. The line stays in the buffer and does not reach the file: a `bufio.Writer` hands data on only when the buffer fills or on `Flush` (in the file example it is checked: the result contains `second` thanks to `Flush`).
2. It stays `"a@b.c"`: fields missing from the JSON do not change the variable.
3. `true`: `Equal` compares the moment in time while `==` would also compare the time zone.

</details>

## Summary

- `io.Reader` and `io.Writer` are a common language for files, network and memory; wrappers (`LimitReader`, `TeeReader`, `bufio`) compose with each other.
- `bufio.Scanner` reads line by line (a line limit of 64 KiB) and the error is checked through `scanner.Err()` after the loop.
- A `bufio.Writer` must be flushed with `Flush` and a file closed; the errors of closing and flushing are not ignored.
- `json.Marshal` and `Unmarshal` work through tags and see only exported fields; extra keys are ignored and missing ones leave the field unchanged.
- A time layout is written on the reference date `2006-01-02 15:04:05`; moments are compared with `Equal` and spans of time use the type `time.Duration`.

**Next:** how to turn this into a network service — `net/http`, routes and middleware — in [module 12](../12-http-services/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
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
