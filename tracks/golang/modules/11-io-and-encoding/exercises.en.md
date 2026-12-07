---
title: "Exercises: 11 · I/O and encoding"
lang: en
track: golang
kind: module
doc: exercises
slug: 11-io-and-encoding
part: 2
tags: [golang, io, files, json, time]
versions: "Go 1.27; encoding/json, encoding/json/v2"
status: draft
updated: 2026-12-07
---

# Exercises: 11 · I/O and encoding

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Counting lines and words

**Task:** write a function taking an `io.Reader` that counts lines and words.

**Expected result:** `2 5`.

<details><summary>Hint</summary>

`bufio.Scanner` and `strings.Fields`.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"bufio"
	"fmt"
	"io"
	"strings"
)

func count(r io.Reader) (lines, words int, err error) {
	s := bufio.NewScanner(r)
	for s.Scan() {
		lines++
		words += len(strings.Fields(s.Text()))
	}
	return lines, words, s.Err()
}

func main() {
	lines, words, err := count(strings.NewReader("go is small\nand fast"))
	if err != nil {
		panic(err)
	}
	fmt.Println(lines, words)
}
```

```text
2 5
```

</details>

## 2. Strict parsing

**Task:** parse a JSON config rejecting unknown fields and trailing data.

**Expected result:** Three lines: `<nil>`, an unknown-field error, `trailing data`.

<details><summary>Hint</summary>

`DisallowUnknownFields` and a second `Decode` expecting `io.EOF`.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"encoding/json"
	"errors"
	"fmt"
	"io"
	"strings"
)

type Config struct {
	Port int `json:"port"`
}

func parse(s string) error {
	dec := json.NewDecoder(strings.NewReader(s))
	dec.DisallowUnknownFields()
	var c Config
	if err := dec.Decode(&c); err != nil {
		return err
	}
	if err := dec.Decode(&struct{}{}); !errors.Is(err, io.EOF) {
		return errors.New("trailing data")
	}
	return nil
}

func main() {
	for _, s := range []string{`{"port":80}`, `{"prot":80}`, `{"port":80} {}`} {
		fmt.Println(parse(s))
	}
}
```

```text
<nil>
json: unknown field "prot"
trailing data
```

</details>

## 3. A hashing copy

**Task:** copy data to output while counting its length.

**Expected result:** `payload` and `7`.

<details><summary>Hint</summary>

`io.TeeReader` or `io.MultiWriter`.

</details>

<details><summary>Solution</summary>

```go
package main

import (
	"fmt"
	"io"
	"os"
	"strings"
)

func main() {
	var counter strings.Builder
	n, err := io.Copy(io.MultiWriter(os.Stdout, &counter), strings.NewReader("payload"))
	if err != nil {
		panic(err)
	}
	fmt.Println()
	fmt.Println(n)
}
```

```text
payload
7
```

</details>
