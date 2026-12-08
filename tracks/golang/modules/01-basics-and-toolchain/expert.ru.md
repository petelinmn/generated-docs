---
title: "01 · Основы и инструменты: экспертная теория"
lang: ru
track: golang
kind: module
doc: expert
slug: 01-basics-and-toolchain
part: 1
tags: [golang, go-toolchain, variables, constants, control-flow]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 01 · Основы и инструменты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник объявлений

| Форма | Где допустима | Замечание |
|---|---|---|
| `var x T` | везде | нулевое значение |
| `var x = v` | везде | тип выводится |
| `x := v` | только внутри функций | хотя бы одна переменная слева новая |
| `const c = v` | везде | вычисляется при компиляции |
| `type N T` | везде | новый тип |
| `type A = T` | везде | псевдоним того же типа |

Размер `int` и `uint` зависит от платформы (32 или 64 бита). Порядок инициализации переменных пакета определяется зависимостями, а не порядком строк; затем выполняются функции `init()`.

Встроенные функции: `append`, `cap`, `clear`, `close`, `complex`, `copy`, `delete`, `imag`, `len`, `make`, `max`, `min`, `new`, `panic`, `print`, `println`, `real`, `recover`. С Go 1.26 `new` принимает и выражение: `new(42)` даёт `*int` со значением 42.

## Версия языка и инструментов

Строка `go 1.27` в `go.mod` задаёт версию языка: новые возможности доступны только с ней, а более старый toolchain такой модуль не соберёт (или, при `GOTOOLCHAIN=auto`, скачает нужный). `go mod init` в Go 1.26 и новее записывает предыдущую версию языка. Поддерживаются два последних выпуска Go.

Go обещает обратную совместимость программ версии 1; изменения поведения управляются настройками `GODEBUG` и версией в `go.mod`.

## Сборка под другие платформы

```bash
GOOS=linux GOARCH=arm64 go build -o app .
CGO_ENABLED=0 go build -trimpath -ldflags="-s -w" -o app .
go tool dist list        # all supported platform pairs
```

Кросс-компиляция чистого Go не требует других инструментов. `CGO_ENABLED=0` даёт статический файл без зависимости от C-библиотек, `-trimpath` убирает локальные пути, `-ldflags="-s -w"` уменьшает размер за счёт отладочной информации.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что такое нулевое значение?</summary>

Значение переменной без инициализатора: `0`, `false`, `""`, `nil`.

→ [основы](basics.ru.md#переменные-и-типы)

</details>

<details><summary>2. Что будет с неиспользованным импортом?</summary>

Ошибка компиляции.

→ [основы](basics.ru.md#строгий-компилятор)

</details>

<details><summary>3. Какие циклы есть в Go?</summary>

Только `for` в нескольких формах.

→ [основы](basics.ru.md#условия-и-циклы)

</details>

<details><summary>4. Нужен ли `break` в `switch`?</summary>

Нет, проваливания нет без `fallthrough`.

→ [основы](basics.ru.md#условия-и-циклы)

</details>

<details><summary>5. Чем нетипизированная константа отличается от переменной?</summary>

Имеет произвольную точность и получает тип по месту использования.

→ [продвинутая](advanced.ru.md#константы-и-iota)

</details>

<details><summary>6. Что происходит при переполнении `int8` во время выполнения?</summary>

Значение заворачивается без паники.

→ [продвинутая](advanced.ru.md#константы-и-iota)

</details>

<details><summary>7. Чем опасен `:=` внутри блока?</summary>

Может затенить внешнюю переменную.

→ [продвинутая](advanced.ru.md#затенение-переменных)

</details>

<details><summary>8. Как экспортировать имя из пакета?</summary>

Начать с заглавной буквы.

→ [продвинутая](advanced.ru.md#модуль-и-пакеты)

</details>

<details><summary>9. `type N T` против `type A = T`?</summary>

Новый тип против псевдонима.

→ [эксперт](expert.ru.md#справочник-объявлений)

</details>

<details><summary>10. Что задаёт строка `go` в `go.mod`?</summary>

Версию языка и минимальный toolchain.

→ [эксперт](expert.ru.md#версия-языка-и-инструментов)

</details>

<details><summary>11. Как собрать программу для Linux на Windows?</summary>

Задать `GOOS` и `GOARCH`.

→ [эксперт](expert.ru.md#сборка-под-другие-платформы)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [Типы и переменные в C#](../../../csharp/modules/02-types-and-variables/overview.ru.md)
- [Типы и структуры данных в Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- [Окружение Python](../../../python/modules/01-environment/overview.ru.md)

## Источники

- [Specification](https://go.dev/ref/spec)
- [Constants](https://go.dev/blog/constants)
- [Modules reference](https://go.dev/ref/mod)
- [Compile and install](https://pkg.go.dev/cmd/go)
- [Toolchains](https://go.dev/doc/toolchain)
- [Go 1.26 release notes](https://go.dev/doc/go1.26)
