---
title: "02 · Запросы и ответы: экспертная теория"
lang: ru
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

# 02 · Запросы и ответы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Подвохи encoding/json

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

- Имена сопоставляются без учёта регистра: `NAME` заполнил `name`.
- Отсутствующие ключи не трогают поле: `age` остался 30.
- `nil`-срез кодируется как `null`, пустой — как `[]`.
- Числа в `any` становятся `float64` и теряют точность выше 2^53; помогает `Decoder.UseNumber` или типизированное поле.

В Go 1.25 появился экспериментальный пакет `encoding/json/v2` с другими значениями по умолчанию; его статус в конкретной версии нужно проверять по заметкам к выпуску.

## Ошибка кодирования после заголовка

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

Статус уже отправлен, а тело пустое. Важные ответы сначала кодируют в буфер, и только потом пишут статус.

## Отличить «нет поля» от нуля

Для частичного обновления (PATCH) используют указатели: `Quantity *int`. `nil` — поля не было, указатель на 0 — прислан ноль. Явный `null` от отсутствия указатель не отличает: для этого нужен свой тип с `UnmarshalJSON`.

## Справочник тегов и интерфейсов

| Тег / интерфейс | Действие |
|---|---|
| `json:"name"` | имя ключа |
| `json:"-"` | пропустить |
| `omitempty` | не писать пустое (`false`, `0`, `""`, `nil`, пустые коллекции) |
| `omitzero` | не писать нулевое значение, в том числе `time.Time{}` |
| `,string` | число как строка |
| `Marshaler`, `Unmarshaler` | свой формат |
| `encoding.TextMarshaler` | текстовое представление |

## Безопасность входных данных

- Лимит тела и числа частей multipart.
- Имя файла не участвует в пути; тип проверяют по содержимому (`http.DetectContentType`).
- Для доступа к файлам по пути из запроса — `os.Root`, который не выпускает за пределы папки.
- Структуру запроса не совмещают с моделью базы: иначе клиент задаст лишние поля (mass assignment).

## Вопросы с собеседований

<details>
<summary>Почему поле не попало в JSON?</summary>


Оно неэкспортируемое или помечено `-`.


</details>

<details>
<summary>Чем `Decoder` отличается от `Unmarshal`?</summary>


`Decoder` читает поток и умеет запрещать неизвестные поля; `Unmarshal` работает с готовым `[]byte`.


</details>

<details>
<summary>Как ограничить размер тела?</summary>


`http.MaxBytesReader`.


</details>

<details>
<summary>Как отличить отсутствие поля от нуля?</summary>


Указатель.


</details>

<details>
<summary>Во что разбирается число в `any`?</summary>


В `float64`.


</details>

<details>
<summary>Чем `omitempty` отличается от `omitzero`?</summary>


`omitzero` проверяет нулевое значение типа (или метод `IsZero`), поэтому работает для структур.


</details>

<details>
<summary>Почему после `WriteHeader` нельзя вернуть 500?</summary>


Статус уже отправлен.


</details>

<details>
<summary>Нужно ли закрывать `r.Body` в обработчике?</summary>


Нет, сервер закрывает его сам; клиент обязан закрывать `response.Body`.


</details>

<details>
<summary>Что делает `ParseMultipartForm(32<<20)`?</summary>


Держит до 32 МБ в памяти, остальное — на диск.


</details>

<details>
<summary>Как остановить поток при уходе клиента?</summary>


Следить за `r.Context().Done()`.


</details>

## Чек-лист code review

- Тело ограничено.
- Ошибки разбора не раскрывают внутренности.
- Значения проверены после разбора.
- Структура запроса отделена от модели.
- Имя файла и путь не берутся из запроса напрямую.
- Исходящие вызовы имеют таймаут и контекст.

## Связанные материалы

- [net/http изнутри](../01-net-http/overview.ru.md)
- [Ввод-вывод и кодирование](../../../golang/modules/11-io-and-encoding/overview.ru.md)
- [Ошибки](../../../golang/modules/05-errors/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [JSON and Go](https://go.dev/blog/json)
- [os.Root](https://pkg.go.dev/os#Root)
- [http.DetectContentType](https://pkg.go.dev/net/http#DetectContentType)
