---
title: "02 · Requests and responses: expert"
lang: en
track: go-web
kind: module
doc: expert
slug: 02-requests-and-responses
part: 1
tags: [golang, net-http, json, multipart, validation]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 02 · Requests and responses: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## encoding/json gotchas

```go
package main

import (
	"encoding/json"
	"fmt"
)

type User struct {
	Name     string   `json:"name"`
	Age      int      `json:"age"`
	password string   // unexported: invisible to encoding/json
	Tags     []string `json:"tags"`
	Nick     *string  `json:"nick"`
}

func main() {
	user := User{Name: "Old", Age: 30}
	err := json.Unmarshal([]byte(`{"NAME":"Anna","password":"x","extra":1}`), &user)
	fmt.Printf("%v %s age=%d password=%q\n", err, user.Name, user.Age, user.password)

	out, _ := json.Marshal(User{})
	fmt.Println(string(out))
	out, _ = json.Marshal(User{Tags: []string{}})
	fmt.Println(string(out))

	var value map[string]any
	json.Unmarshal([]byte(`{"id": 9007199254740993}`), &value)
	fmt.Printf("%T %.0f\n", value["id"], value["id"])
}
```

```text
<nil> Anna age=30 password=""
{"name":"","age":0,"tags":null,"nick":null}
{"name":"","age":0,"tags":[],"nick":null}
float64 9007199254740992
```

- Names are matched case-insensitively: `NAME` filled `name`.
- Missing keys leave a field alone: `age` stayed 30.
- A `nil` slice is encoded as `null`, an empty one as `[]`.
- Numbers in `any` become `float64` and lose precision above 2^53; `Decoder.UseNumber` or a typed field helps.

Go 1.25 introduced an experimental `encoding/json/v2` package with different defaults; its status in a particular version should be checked in the release notes.

## An encoding error after the header

```go
package main

import (
	"encoding/json"
	"fmt"
	"math"
	"net/http"
	"net/http/httptest"
	"strings"
)

func main() {
	rec := httptest.NewRecorder()
	rec.WriteHeader(http.StatusOK)
	err := json.NewEncoder(rec).Encode(map[string]float64{"price": math.NaN()})
	fmt.Println(rec.Code, strings.TrimSpace(rec.Body.String()) == "", err)
}
```

```text
200 true json: unsupported value: NaN
```

The status has been sent and the body is empty. Important responses are encoded into a buffer first and only then is the status written.

## Telling "no field" from zero

For partial updates (PATCH) pointers are used: `Quantity *int`. `nil` means the field was absent, a pointer to 0 means zero was sent. A pointer cannot tell an explicit `null` from absence: that needs your own type with `UnmarshalJSON`.

## Reference of tags and interfaces

| Tag / interface | Effect |
|---|---|
| `json:"name"` | key name |
| `json:"-"` | skip |
| `omitempty` | do not write empty values (`false`, `0`, `""`, `nil`, empty collections) |
| `omitzero` | do not write a zero value, including `time.Time{}` |
| `,string` | a number as a string |
| `Marshaler`, `Unmarshaler` | your own format |
| `encoding.TextMarshaler` | a text representation |

## Input safety

- A limit on the body and on the number of multipart parts.
- The file name takes no part in the path; the type is checked by contents (`http.DetectContentType`).
- For access to files by a path from the request — `os.Root`, which does not let you out of the folder.
- The request struct is not combined with the database model: otherwise the client sets extra fields (mass assignment).

## Interview questions

<details>
<summary>Why did a field not appear in JSON?</summary>


It is unexported or marked `-`.


</details>

<details>
<summary>How does `Decoder` differ from `Unmarshal`?</summary>


`Decoder` reads a stream and can forbid unknown fields; `Unmarshal` works with a ready `[]byte`.


</details>

<details>
<summary>How to limit the body size?</summary>


`http.MaxBytesReader`.


</details>

<details>
<summary>How to tell an absent field from zero?</summary>


A pointer.


</details>

<details>
<summary>What does a number become in `any`?</summary>


A `float64`.


</details>

<details>
<summary>How does `omitempty` differ from `omitzero`?</summary>


`omitzero` checks the zero value of the type (or an `IsZero` method), so it works for structs.


</details>

<details>
<summary>Why can't a 500 be returned after `WriteHeader`?</summary>


The status has been sent.


</details>

<details>
<summary>Must `r.Body` be closed in a handler?</summary>


No, the server closes it; a client must close `response.Body`.


</details>

<details>
<summary>What does `ParseMultipartForm(32<<20)` do?</summary>


Keeps up to 32 MB in memory, the rest goes to disk.


</details>

<details>
<summary>How to stop a stream when the client leaves?</summary>


Watch `r.Context().Done()`.


</details>

## Code review checklist

- The body is limited.
- Decoding errors do not reveal internals.
- Values are validated after decoding.
- The request struct is separate from the model.
- File names and paths are not taken from the request directly.
- Outgoing calls have a timeout and a context.

## Related materials

- [Inside net/http](../01-net-http/overview.en.md)
- [IO and encoding](../../../golang/modules/11-io-and-encoding/overview.en.md)
- [Errors](../../../golang/modules/05-errors/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [JSON and Go](https://go.dev/blog/json)
- [os.Root](https://pkg.go.dev/os#Root)
- [http.DetectContentType](https://pkg.go.dev/net/http#DetectContentType)
