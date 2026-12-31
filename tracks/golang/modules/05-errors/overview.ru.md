---
title: "05 · Ошибки"
lang: ru
track: golang
kind: module
doc: overview
slug: 05-errors
part: 1
levels: [1, 2, 3, 4]
tags: [golang, error-handling, wrapping, panic, recover]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# 05 · Ошибки

🌐 **Русский** · [English](overview.en.md)

> Ошибка в Go — обычное значение, которое возвращают и проверяют. Контекст добавляют обёртыванием `%w`, причину ищут через `errors.Is` и `errors.AsType`, а `panic` оставляют для программных ошибок.

## Коротко

Все приёмы, включая падение программы от паники в другой горутине, показаны запуском на Go 1.27.

## Ключевые идеи

- Исключений нет: ошибка — возвращаемое значение.
- `if err != nil` — явный путь управления.
- `%w` сохраняет причину, `%v` её скрывает.
- Сравнивают через `errors.Is`, а не `==`.
- `recover` работает только в отложенной функции той же горутины.

## Минимальный пример

```go
package main

import (
	"fmt"
	"strconv"
)

func parsePort(s string) (int, error) {
	n, err := strconv.Atoi(s)
	if err != nil {
		return 0, fmt.Errorf("port %q: %w", s, err) // add context, keep the cause
	}
	if n < 1 || n > 65535 {
		return 0, fmt.Errorf("port %d out of range", n)
	}
	return n, nil
}

func main() {
	for _, s := range []string{"8080", "http", "70000"} {
		port, err := parsePort(s)
		if err != nil {
			fmt.Println("error:", err)
			continue
		}
		fmt.Println("port:", port)
	}
}
```

```text
port: 8080
error: port "http": strconv.Atoi: parsing "http": invalid syntax
error: port 70000 out of range
```

## Когда использовать и когда нет

| Нужно | Средство |
|---|---|
| Просто сообщить | `errors.New`, `fmt.Errorf` |
| Вызывающий должен распознать случай | sentinel и `errors.Is` |
| Нужны данные об ошибке | свой тип и `errors.AsType` |
| Несколько ошибок сразу | `errors.Join` |
| Нарушен инвариант программы | `panic` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | значения ошибок, проверка, обёртывание |
| [2. Продвинутая теория](advanced.ru.md) | свои типы, Is и AsType, panic и recover |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn golang 05-errors level 5` |
| 6. Тесты | пока не создан — `/learn golang 05-errors level 6` |

## Связанные материалы

- [04 · Интерфейсы](../../modules/04-interfaces/overview.ru.md)
- [03 · Функции, структуры, методы](../../modules/03-functions-structs-methods/overview.ru.md)
- [Исключения в C#](../../../csharp/modules/08-exceptions/overview.ru.md)
- [Исключения в Python](../../../python/modules/06-exceptions-and-context-managers/overview.ru.md)
- [Тестирование в Go](../07-testing/overview.ru.md)
- [Ввод-вывод и кодирование в Go](../11-io-and-encoding/overview.ru.md)
- [Проектирование и идиомы Go](../19-design-and-idioms/overview.ru.md)
- [Обработка ошибок в Rust](../../../rust/modules/05-error-handling/overview.ru.md)
- [05 · Валидация и ошибки (Go web)](../../../go-web/modules/05-validation-and-errors/overview.ru.md)
