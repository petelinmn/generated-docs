---
title: "11 · I/O and encoding: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 11-io-and-encoding
part: 2
tags: [golang, io, files, json, time]
versions: "Go 1.27; encoding/json, encoding/json/v2"
status: draft
updated: 2026-12-08
---

# 11 · I/O and encoding: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). json/v2, safe paths and embedding.

## encoding/json and json/v2

```go
package main

import (
	"encoding/json"
	jsonv2 "encoding/json/v2"
	"fmt"
)

type User struct {
	Name string   `json:"name"`
	Tags []string `json:"tags"`
}

func main() {
	var empty User
	v1, _ := json.Marshal(empty)
	v2, _ := jsonv2.Marshal(empty)
	fmt.Println("v1:", string(v1))
	fmt.Println("v2:", string(v2))

	for _, input := range []string{`{"NAME":"x"}`, `{"name":"a","name":"b"}`} {
		var a, b User
		err1 := json.Unmarshal([]byte(input), &a)
		err2 := jsonv2.Unmarshal([]byte(input), &b)
		fmt.Println(input)
		fmt.Printf("  v1: %q %v\n  v2: %q %v\n", a.Name, err1, b.Name, err2)
	}
}
```

```text
v1: {"name":"","tags":null}
v2: {"name":"","tags":[]}
{"NAME":"x"}
  v1: "x" <nil>
  v2: "" <nil>
{"name":"a","name":"b"}
  v1: "b" <nil>
  v2: "a" jsontext: duplicate object member name "name"
```

Go 1.27 added the `encoding/json/v2` package, and the old `encoding/json` now runs on top of it while keeping its behaviour. The new version is stricter: field names match case-sensitively, duplicate names and invalid UTF-8 are rejected, a `nil` slice encodes as `[]`. Switching changes behaviour, not just an import: verify with tests.

## Directory escape

```go
package main

import (
	"fmt"
	"os"
	"path/filepath"
)

func main() {
	base, _ := os.MkdirTemp("", "base")
	defer os.RemoveAll(base)
	public := filepath.Join(base, "public")
	os.Mkdir(public, 0o700)
	os.WriteFile(filepath.Join(base, "secret.txt"), []byte("secret"), 0o600)
	os.WriteFile(filepath.Join(public, "hello.txt"), []byte("hello"), 0o600)

	root, err := os.OpenRoot(public)
	if err != nil {
		panic(err)
	}
	defer root.Close()

	for _, name := range []string{"hello.txt", "../secret.txt"} {
		data, err := root.ReadFile(name)
		fmt.Printf("%s: %q %v\n", name, data, err)
	}
	naive, _ := os.ReadFile(filepath.Join(public, "../secret.txt"))
	fmt.Printf("filepath.Join: %q\n", naive)
}
```

```text
hello.txt: "hello" <nil>
../secret.txt: "" openat ../secret.txt: path escapes from parent
filepath.Join: "secret"
```

`filepath.Join` is no protection: it only simplifies the path. `os.Root` keeps operations inside the directory, symbolic links included.

> ⚠️ Check: Behaviour with symbolic links was not checked here.

## Embedding files

`main.go`:

```go
package main

import (
	"embed"
	"fmt"
	"io/fs"
)

//go:embed templates
var templates embed.FS

func main() {
	fs.WalkDir(templates, ".", func(path string, d fs.DirEntry, err error) error {
		if !d.IsDir() {
			data, _ := templates.ReadFile(path)
			fmt.Printf("%s: %s", path, data)
		}
		return err
	})
}
```

`templates/mail.txt`:

```text
Hello from inside the binary
```

```console
$ go run .
templates/mail.txt: Hello from inside the binary
```

`//go:embed` puts files into the binary at build time. `embed.FS` implements `fs.FS`, so code accepting an `fs.FS` works with a disk, an archive or the testing `fstest.MapFS`.

## io reference

| Function or type | Purpose |
|---|---|
| `io.Copy` | pour a Reader into a Writer |
| `io.ReadAll` | read everything (mind the size) |
| `io.ReadFull` | fill a buffer completely |
| `io.LimitReader` | cap the amount |
| `io.TeeReader` | read and copy at once |
| `io.MultiWriter` | write to several places |
| `io.Pipe` | join a writer and a reader in memory |

The `Read` contract: it may return `n > 0` together with an error, and may read less than the buffer. The `Write` contract: writing less than given requires an error. Implementations must not retain the slice passed in.

## Interview questions

<details><summary>1. What does `io.EOF` mean?</summary>

The data ended; it is not a failure.

→ [basics](basics.en.md#reader)

</details>

<details><summary>2. Why `scanner.Err()`?</summary>

`Scan` only returns `false`.

→ [basics](basics.en.md#reader)

</details>

<details><summary>3. What happens without `Flush`?</summary>

Buffered data is lost.

→ [basics](basics.en.md#files)

</details>

<details><summary>4. Which fields reach JSON?</summary>

Exported ones.

→ [basics](basics.en.md#json)

</details>

<details><summary>5. How to avoid loading all JSON?</summary>

`json.Decoder`.

→ [advanced](advanced.en.md#streaming)

</details>

<details><summary>6. What is risky about numbers in `any`?</summary>

Precision is lost as `float64`.

→ [advanced](advanced.en.md#untyped-numbers)

</details>

<details><summary>7. How to compare two `time.Time`?</summary>

`Equal`.

→ [advanced](advanced.en.md#time)

</details>

<details><summary>8. How is `json/v2` stricter?</summary>

Name case, duplicates, UTF-8.

→ [expert](expert.en.md#encodingjson-and-jsonv2)

</details>

<details><summary>9. Does `filepath.Join` protect against `..`?</summary>

No.

→ [expert](expert.en.md#directory-escape)

</details>

<details><summary>10. What does `//go:embed` give?</summary>

Files inside the binary.

→ [expert](expert.en.md#embedding-files)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
