---
title: "11 · Ввод-вывод и кодирование"
lang: ru
track: golang
kind: module
doc: overview
slug: 11-io-and-encoding
part: 2
levels: [1, 2, 3, 4]
tags: [golang, io, files, json, time]
versions: "Go 1.27; encoding/json, encoding/json/v2"
status: draft
updated: 2026-12-07
---

# 11 · Ввод-вывод и кодирование

🌐 **Русский** · [English](overview.en.md)

> Весь ввод-вывод Go держится на двух интерфейсах — `io.Reader` и `io.Writer`. Файлы, сеть, сжатие и JSON соединяются как детали конструктора.

## Коротко

Чтение потоков, файлы, различия `encoding/json` и `json/v2`, время и защита от выхода из каталога показаны запуском на Go 1.27.

## Ключевые идеи

- Принимайте `io.Reader`, а не имя файла.
- `Read` может вернуть и данные, и ошибку.
- Буферизованную запись нужно сбросить (`Flush`).
- В JSON попадают только экспортируемые поля.
- Формат времени задаётся эталонной датой.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Что взять |
|---|---|
| Маленький файл целиком | `os.ReadFile` |
| Большой файл по строкам | `bufio.Scanner` |
| Копирование без загрузки в память | `io.Copy` |
| Поток JSON-объектов | `json.Decoder` |
| Пути от пользователя | `os.Root` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | Reader и Writer, файлы, JSON |
| [2. Продвинутая теория](advanced.ru.md) | потоки, json/v2, время, безопасные пути |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn golang 11-io-and-encoding level 5` |
| 6. Тесты | пока не создан — `/learn golang 11-io-and-encoding level 6` |

## Связанные материалы

- [04 · Интерфейсы](../../modules/04-interfaces/overview.ru.md)
- [05 · Ошибки](../../modules/05-errors/overview.ru.md)
- [Файлы и потоки в C#](../../../csharp/modules/12b-files-and-streams/overview.ru.md)
- [System.Text.Json](../../../csharp/modules/12c-system-text-json/overview.ru.md)
- [Файлы и ввод-вывод в Python](../../../python/modules/11-files-and-io/overview.ru.md)
- [HTTP-сервисы на Go](../12-http-services/overview.ru.md)
- [Reflect, unsafe и генерация кода в Go](../18-reflection-unsafe-and-codegen/overview.ru.md)
- [Ввод-вывод и serde в Rust](../../../rust/modules/14-io-and-serde/overview.ru.md)
