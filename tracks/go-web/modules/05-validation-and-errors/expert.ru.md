---
title: "05 · Валидация и ошибки: экспертная теория"
lang: ru
track: go-web
kind: module
doc: expert
slug: 05-validation-and-errors
part: 2
tags: [golang, validation, error-handling, problem-details, json]
versions: "Go 1.27; validator 10.30"
status: draft
updated: 2026-12-31
---

# 05 · Валидация и ошибки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Отсутствие и нулевое значение

```go
package main

import (
	"encoding/json"
	"fmt"
)

type Patch struct {
	Price *int    `json:"price"`
	Note  *string `json:"note"`
}

type Flat struct {
	Price int `json:"price"`
}

func main() {
	for _, body := range []string{`{}`, `{"price":0}`, `{"price":null,"note":""}`} {
		var patch Patch
		var flat Flat
		json.Unmarshal([]byte(body), &patch)
		json.Unmarshal([]byte(body), &flat)
		price, note := "absent", "absent"
		if patch.Price != nil {
			price = fmt.Sprint(*patch.Price)
		}
		if patch.Note != nil {
			note = fmt.Sprintf("%q", *patch.Note)
		}
		fmt.Printf("%-26s flat=%d price=%s note=%s\n", body, flat.Price, price, note)
	}

	var p struct{ Name string }
	json.Unmarshal([]byte(`{"NAME":"case"}`), &p)
	fmt.Printf("%q\n", p.Name)
}
```

```text
{}                         flat=0 price=absent note=absent
{"price":0}                flat=0 price=0 note=absent
{"price":null,"note":""}   flat=0 price=absent note=""
"case"
```

- Обычное поле не отличает «не прислали» от 0.
- Указатель различает отсутствие и значение, но `null` и отсутствие дают одно и то же — `nil`.
- `encoding/json` сопоставляет имена **без учёта регистра**: `NAME` заполнил `Name`. Для частичного обновления, где `null` значит «очистить», нужен свой тип с `UnmarshalJSON`.

## Подвохи

- `required` у `int` отвергает ноль, у `bool` — `false`: для «можно 0» берут указатель или `gte=0`.
- `validator` не заходит в элементы среза без `dive`.
- Повторяющиеся ключи в JSON не являются ошибкой: побеждает последний.
- Числа в `any` становятся `float64`, и большие идентификаторы теряют точность; есть `UseNumber`.
- В Go есть новый пакет `encoding/json/v2` с более строгим поведением по умолчанию; проверяйте его статус в вашей версии.

## Вопросы с собеседований

<details>
<summary>400 или 422?</summary>


Не разобрано; разобрано, но неверно по смыслу.


</details>

<details>
<summary>Как ограничить тело?</summary>


`http.MaxBytesReader`.


</details>

<details>
<summary>Как запретить лишние поля?</summary>


`DisallowUnknownFields`.


</details>

<details>
<summary>`errors.Is` и `errors.As`?</summary>


Сравнение с конкретной ошибкой и извлечение по типу.


</details>

<details>
<summary>Зачем `%w`?</summary>


Сохранить цепочку.


</details>

<details>
<summary>Как отличить отсутствие поля от нуля?</summary>


Указатель.


</details>

<details>
<summary>Почему не отдавать `err.Error()`?</summary>


Утечка внутренних деталей.


</details>

<details>
<summary>Как проверить уникальность?</summary>


Ограничением базы и обработкой его ошибки.


</details>

<details>
<summary>Что делает `dive`?</summary>


Применяет правила к элементам.


</details>

<details>
<summary>Регистр имён в `encoding/json`?</summary>


Не учитывается.


</details>

## Чек-лист code review

- Есть лимит тела.
- Неизвестные поля отклоняются осознанно.
- Ошибки имеют один формат.
- Внутренние ошибки логируются, а не отдаются.
- Правила с данными подкреплены ограничениями базы.

## Связанные материалы

- [Запросы и ответы](../02-requests-and-responses/overview.ru.md)
- [Аутентификация и безопасность](../06-authentication/overview.ru.md)
- [Ошибки в Go](../../../golang/modules/05-errors/overview.ru.md)

## Источники

- [encoding/json: Unmarshal](https://pkg.go.dev/encoding/json#Unmarshal)
- [encoding/json/v2](https://pkg.go.dev/encoding/json/v2)
- [Working with errors in Go 1.13](https://go.dev/blog/go1.13-errors)
