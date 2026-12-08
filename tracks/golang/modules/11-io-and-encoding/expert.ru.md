---
title: "11 · Ввод-вывод и кодирование: экспертная теория"
lang: ru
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

# 11 · Ввод-вывод и кодирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## encoding/json и json/v2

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

В Go 1.27 появился пакет `encoding/json/v2`, а прежний `encoding/json` работает поверх него, сохраняя своё поведение. Новая версия строже: имена полей сравниваются с учётом регистра, дубликаты имён и некорректный UTF-8 отвергаются, `nil`-срез кодируется как `[]`. Переход — это смена поведения, а не только импорта: проверьте тестами.

## Выход из каталога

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

`filepath.Join` не защищает: он лишь упрощает путь. `os.Root` не даёт операциям выйти за пределы каталога, в том числе через символические ссылки.

> ⚠️ Проверить: 

## Встраивание файлов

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

`//go:embed` включает файлы в бинарник на этапе сборки. `embed.FS` реализует `fs.FS`, поэтому код, принимающий `fs.FS`, работает и с диском, и с архивом, и с тестовой `fstest.MapFS`.

## Справочник io

| Функция или тип | Назначение |
|---|---|
| `io.Copy` | перелить Reader в Writer |
| `io.ReadAll` | прочитать всё (следите за размером) |
| `io.ReadFull` | заполнить буфер целиком |
| `io.LimitReader` | ограничить объём |
| `io.TeeReader` | читать и одновременно копировать |
| `io.MultiWriter` | писать в несколько мест |
| `io.Pipe` | соединить писателя и читателя в памяти |

Контракт `Read`: может вернуть `n > 0` вместе с ошибкой, может прочитать меньше буфера. Контракт `Write`: если записано меньше, чем передано, должна быть ошибка. Реализации не должны сохранять переданный им срез.

## Вопросы с собеседований

<details><summary>1. Что значит `io.EOF`?</summary>

Данные закончились, это не сбой.

→ [основы](basics.ru.md#reader)

</details>

<details><summary>2. Зачем `scanner.Err()`?</summary>

`Scan` возвращает только `false`.

→ [основы](basics.ru.md#reader)

</details>

<details><summary>3. Что будет без `Flush`?</summary>

Часть данных останется в буфере и потеряется.

→ [основы](basics.ru.md#файлы)

</details>

<details><summary>4. Какие поля попадают в JSON?</summary>

Экспортируемые.

→ [основы](basics.ru.md#json)

</details>

<details><summary>5. Как не загрузить весь JSON в память?</summary>

`json.Decoder`.

→ [продвинутая](advanced.ru.md#потоковое-чтение-и-запись)

</details>

<details><summary>6. Чем опасны числа в `any`?</summary>

Теряют точность как `float64`.

→ [продвинутая](advanced.ru.md#числа-без-типа)

</details>

<details><summary>7. Как сравнить два `time.Time`?</summary>

`Equal`.

→ [продвинутая](advanced.ru.md#время)

</details>

<details><summary>8. Чем `json/v2` строже?</summary>

Регистр имён, дубликаты, UTF-8.

→ [эксперт](expert.ru.md#encodingjson-и-jsonv2)

</details>

<details><summary>9. Защищает ли `filepath.Join` от `..`?</summary>

Нет.

→ [эксперт](expert.ru.md#выход-из-каталога)

</details>

<details><summary>10. Что даёт `//go:embed`?</summary>

Файлы внутри бинарника.

→ [эксперт](expert.ru.md#встраивание-файлов)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
