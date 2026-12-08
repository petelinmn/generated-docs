---
title: "18 · Reflect, unsafe и генерация кода: экспертная теория"
lang: ru
track: golang
kind: module
doc: expert
slug: 18-reflection-unsafe-and-codegen
part: 3
tags: [golang, reflection, unsafe, code-generation, build-tags, cgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 18 · Reflect, unsafe и генерация кода: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Три закона рефлексии

1. Из интерфейсного значения получается объект рефлексии (`TypeOf`, `ValueOf`).
2. Из объекта рефлексии получается интерфейсное значение (`Interface`).
3. Чтобы изменить значение через рефлексию, оно должно быть изменяемым (`CanSet`).

`ValueOf` получает копию аргумента, поэтому для изменения передают указатель и берут `Elem()`.

| Средство | Назначение |
|---|---|
| `Kind`, `Elem`, `Key`, `Len` | разбор типа |
| `NumField`, `Field`, `Fields` | поля структуры |
| `NumMethod`, `MethodByName`, `Methods` | методы |
| `Implements`, `AssignableTo` | проверки совместимости |
| `reflect.New`, `MakeSlice`, `MakeMap` | создание значений |
| `TypeFor[T]` | `Type` по параметру типа |
| `TypeAssert[T]` | достать значение без `Interface()` (Go 1.25) |
| `DeepEqual` | глубокое сравнение: `nil`-срез не равен пустому |

## unsafe: справочник

| Средство | Назначение |
|---|---|
| `Sizeof`, `Alignof`, `Offsetof` | раскладка; вычисляются при компиляции |
| `Pointer` | преобразование между любыми указателями |
| `Add` | арифметика указателей |
| `Slice`, `SliceData` | срез из указателя и обратно |
| `String`, `StringData` | то же для строк |

Главная ловушка: `uintptr` — это число, а не ссылка. Сохранив адрес в `uintptr`, вы не удерживаете объект, а рантайм может переместить стек.

## Директивы компилятора и анализ кода

| Директива | Действие |
|---|---|
| `//go:build` | условие включения файла |
| `//go:generate` | команда для `go generate` |
| `//go:embed` | вложить файлы в программу |
| `//go:noinline` | не встраивать функцию |
| `//go:linkname` | связать с чужим символом; только в крайнем случае |

Для генераторов, читающих исходный код, есть `go/parser`, `go/ast`, `go/types` и `golang.org/x/tools/go/packages`; на них же строят собственные проверки через `golang.org/x/tools/go/analysis`.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Чем `Kind` отличается от `Type`?</summary>

`Kind` — устройство, `Type` — конкретный тип.

→ [основы](basics.ru.md#тип-и-вид)

</details>

<details><summary>2. Кто читает теги структур?</summary>

Код через `reflect`.

→ [основы](basics.ru.md#поля-и-теги-структур)

</details>

<details><summary>3. Когда значение можно изменить?</summary>

Экспортированное и достигнутое через указатель.

→ [основы](basics.ru.md#изменение-значений)

</details>

<details><summary>4. Почему рефлексия дорога?</summary>

Проверки и поиск во время выполнения.

→ [основы](basics.ru.md#вызовы-и-стоимость)

</details>

<details><summary>5. Вызывает ли `go build` генераторы?</summary>

Нет.

→ [продвинутая](advanced.ru.md#go-generate)

</details>

<details><summary>6. Чем опасен `unsafe.String`?</summary>

Изменение байтов меняет «неизменяемую» строку.

→ [продвинутая](advanced.ru.md#unsafe)

</details>

<details><summary>7. Как включить файл только с тегом?</summary>

`//go:build tag`.

→ [продвинутая](advanced.ru.md#теги-сборки)

</details>

<details><summary>8. Что требуется для cgo?</summary>

Компилятор C и `CGO_ENABLED=1`.

→ [продвинутая](advanced.ru.md#cgo)

</details>

<details><summary>9. Третий закон рефлексии?</summary>

Изменять можно только изменяемое значение.

→ [эксперт](expert.ru.md#три-закона-рефлексии)

</details>

<details><summary>10. Почему `uintptr` не указатель?</summary>

GC его не видит.

→ [эксперт](expert.ru.md#unsafe-справочник)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [04 · Интерфейсы](../../modules/04-interfaces/overview.ru.md)
- [08 · Дженерики и итераторы](../../modules/08-generics-and-iterators/overview.ru.md)
- [11 · Ввод-вывод и кодирование](../../modules/11-io-and-encoding/overview.ru.md)
- [Рефлексия и генераторы кода в C#](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)

## Источники

- [reflect](https://pkg.go.dev/reflect)
- [The Laws of Reflection](https://go.dev/blog/laws-of-reflection)
- [unsafe](https://pkg.go.dev/unsafe)
- [Generating code](https://go.dev/blog/generate)
- [Build constraints](https://pkg.go.dev/cmd/go#hdr-Build_constraints)
- [Command cgo](https://pkg.go.dev/cmd/cgo)
