---
title: "11 · Ввод-вывод и кодирование: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 11-io-and-encoding
part: 2
tags: [golang, io, files, json, time]
versions: "Go 1.27; encoding/json, encoding/json/v2"
status: draft
updated: 2026-12-08
---

# 11 · Ввод-вывод и кодирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Потоки, файлы и JSON.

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

`Scanner` по умолчанию ограничивает строку 64 КиБ; для длинных строк увеличьте буфер методом `Buffer` или используйте `bufio.Reader`.

## Файлы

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

Лишние поля по умолчанию игнорируются, а отсутствующие оставляют прежнее значение переменной.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
