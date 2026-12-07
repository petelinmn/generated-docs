---
title: "Упражнения: 11 · Ввод-вывод и кодирование"
lang: ru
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

# Упражнения: 11 · Ввод-вывод и кодирование

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Подсчёт строк и слов

**Задача:** напишите функцию, принимающую `io.Reader` и считающую строки и слова.

**Ожидаемый результат:** `2 5`.

<details><summary>Подсказка</summary>

`bufio.Scanner` и `strings.Fields`.

</details>

<details><summary>Решение</summary>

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

## 2. Строгий разбор

**Задача:** разберите JSON конфигурации, отвергая неизвестные поля и лишние данные после объекта.

**Ожидаемый результат:** Три строки: `<nil>`, ошибка про поле, `trailing data`.

<details><summary>Подсказка</summary>

`DisallowUnknownFields` и второй `Decode`, ожидающий `io.EOF`.

</details>

<details><summary>Решение</summary>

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

## 3. Считающий Writer

**Задача:** скопируйте данные в вывод, одновременно посчитав их длину.

**Ожидаемый результат:** `payload` и `7`.

<details><summary>Подсказка</summary>

`io.TeeReader` или `io.MultiWriter`.

</details>

<details><summary>Решение</summary>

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
