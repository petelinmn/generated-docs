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
updated: 2026-12-24
---

# 11 · Ввод-вывод и кодирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Данные программы живут в памяти, но входят и выходят они потоками байтов: файл, сетевое соединение, стандартный ввод. [Интерфейсы из модуля 04](../04-interfaces/basics.ru.md) `io.Reader` и `io.Writer` дают единый способ работать со всеми потоками. Модуль показывает чтение и запись потоков, файлы, JSON и время. К концу модуля читатель умеет:

- читать потоки через `io.Reader` и `bufio.Scanner`;
- писать и читать файлы, сбрасывать буфер `bufio.Writer`;
- кодировать и разбирать JSON структур с тегами;
- работать со временем и длительностями в Go.

## Модель: водопровод из труб одного диаметра

**Поток (stream)** — последовательность байтов, которую читают или пишут порциями. В Go два интерфейса — `io.Reader` (`Read(p []byte) (n int, err error)`) и `io.Writer` (`Write(p []byte) (n int, err error)`) — описывают всё: файл, соединение, строку в памяти, сжатие. Аналогия: трубы одного диаметра: любой источник подключается к любому приёмнику, а обёртки (`LimitReader`, `TeeReader`, `bufio.Reader`) — муфты и фильтры между ними. **Буфер** собирает мелкие записи в крупные; записанное через `bufio.Writer` попадает в файл только после `Flush`. **JSON** — текстовый формат обмена; в Go поля структуры связывают с ключами через **теги** (`json:"id"`).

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

## Сценарий: читатели-обёртки, поток JSON и время

Интерфейсы `io.Reader` и `io.Writer` из [модуля 04](../04-interfaces/basics.ru.md) составляются друг с другом, как кубики. Программа ограничивает читателя 5 байтами, подслушивает прочитанное, разбирает поток JSON из нескольких значений и работает со временем.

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

### Разбор

- `io.LimitReader` отдаёт не больше 5 байтов, `io.TeeReader` копирует прочитанное в `sb`: `io.Copy` прочитал `hello` (5 байтов), а остальное не тронуто. Такие обёртки не знают друг о друге, потому что работают через интерфейс `io.Reader`.
- `json.NewDecoder` читает значения по одному из любого читателя; `io.EOF` — штатный конец потока, а не ошибка.
- Шаблон времени записывается на примере опорной даты `Mon Jan 2 15:04:05 2006`: `2006-01-02 15:04` означает «год-месяц-день час:минута». Прибавив 36 часов к четвергу, получили пятницу.
- Строка со смещением `+03:00` — тот же момент, что `10:30 UTC`: `Equal` сравнивает моменты времени, а не представление. `Duration` печатается как `1h30m0s`, а `Minutes()` возвращает `90`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| прочитать файл целиком (небольшой) | `os.ReadFile` | цикл чтения |
| обработать большой файл построчно | `bufio.Scanner` / `bufio.Reader` | чтение целиком в память |
| передать данные между частями программы без промежуточных копий | `io.Copy`, `io.Pipe` | сбор в `[]byte` |
| обмен с другими системами в текстовом виде | `encoding/json` | `gob` (только для Go) |
| сериализация нескольких значений из потока | `json.NewDecoder(r)` | `json.Unmarshal` для всего тела |

Сравнение с аналогами: Потоки Go проще, чем `Stream` в [C#](../../../csharp/modules/12b-files-and-streams/overview.ru.md): два интерфейса с одним методом, а не иерархия классов. Теги `json` играют роль атрибутов [System.Text.Json](../../../csharp/modules/12c-system-text-json/overview.ru.md); в [Python](../../../python/modules/11-files-and-io/overview.ru.md) файлы — объекты с методами. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что случится с записью, если после `fmt.Fprintln(w, "x")` в `bufio.Writer` не вызвать `Flush`?
2. Какое значение получит поле `Email` после `json.Unmarshal` документа `{"id":8}` в `o`, если в `o` оно уже было `"a@b.c"`?
3. Что вернёт `p.Equal(t)` для одного и того же момента, записанного в разных часовых поясах?

<details>
<summary>Ответы</summary>

1. Строка останется в буфере и в файл не попадёт: `bufio.Writer` отдаёт данные только при заполнении буфера или `Flush` (в примере с файлом проверено: итог содержит `second` благодаря `Flush`).
2. Останется `"a@b.c"`: отсутствующие в JSON поля переменную не меняют.
3. `true`: `Equal` сравнивает момент времени, а `==` сравнило бы ещё и часовой пояс.

</details>

## Итоги

- `io.Reader` и `io.Writer` — общий язык для файлов, сети и памяти; обёртки (`LimitReader`, `TeeReader`, `bufio`) составляются друг с другом.
- `bufio.Scanner` читает построчно (лимит строки 64 КиБ), ошибку проверяют через `scanner.Err()` после цикла.
- `bufio.Writer` нужно сбросить `Flush`, а файл закрыть; ошибки закрытия и сброса не игнорируют.
- `json.Marshal` и `Unmarshal` работают через теги и видят только экспортируемые поля; лишние ключи игнорируются, отсутствующие не меняют поле.
- Шаблон времени записывают на опорной дате `2006-01-02 15:04:05`; моменты сравнивают через `Equal`, а промежутки — типом `time.Duration`.

**Дальше:** как превратить это в сетевой сервис — `net/http`, маршруты, промежуточные обработчики, — в [модуле 12](../12-http-services/basics.ru.md).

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
