---
title: "03 · Функции, структуры, методы: экспертная теория"
lang: ru
track: golang
kind: module
doc: expert
slug: 03-functions-structs-methods
part: 1
tags: [golang, functions, structs, methods, pointers, defer, closures]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 03 · Функции, структуры, методы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Набор методов

| Тип значения | Методы в наборе |
|---|---|
| `T` | с получателем `T` |
| `*T` | с получателем `T` и `*T` |

Это определяет, какие типы удовлетворяют интерфейсу (подробнее — в модуле об интерфейсах). Вызов `v.Deposit()` у адресуемой переменной компилятор сам превращает в `(&v).Deposit()`, но у значения из `map` так нельзя. Не смешивайте виды получателей у одного типа без причины.

## Значения методов

```go
package main

import "fmt"

type greeter struct{ name string }

func (g greeter) hello()  { fmt.Println("value:", g.name) }
func (g *greeter) shout() { fmt.Println("pointer:", g.name) }

func main() {
	g := greeter{"first"}
	hello := g.hello // the receiver is copied now
	shout := g.shout // the pointer &g is taken now
	g.name = "second"
	hello()
	shout()
}
```

```text
value: first
pointer: second
```

`g.hello` с получателем-значением копирует структуру в момент вычисления выражения, `g.shout` запоминает адрес.

## Сравнение, выравнивание и передача

- Структуры сравнимы `==`, если сравнимы все поля; со срезом или словарём внутри — нет.
- Порядок полей влияет на размер из-за выравнивания: `struct{bool; int64; bool}` занимает 24 байта на 64-битной платформе, а `struct{int64; bool; bool}` — 16.
- Передача большой структуры по значению копирует её. Указатель дешевле копирования, но может отправить объект в кучу и нагрузить GC: измеряйте.
- Стоимость `defer` в современных версиях мала; избегать его ради скорости почти никогда не нужно.
- Неэкспортируемое поле недоступно другим пакетам, включая сериализацию в JSON.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Есть ли перегрузка функций?</summary>

Нет.

→ [основы](basics.ru.md#функции)

</details>

<details><summary>2. Когда нужен получатель-указатель?</summary>

Чтобы менять объект или не копировать его.

→ [основы](basics.ru.md#структуры-и-методы)

</details>

<details><summary>3. Безопасно ли вернуть адрес локальной переменной?</summary>

Да.

→ [основы](basics.ru.md#указатели)

</details>

<details><summary>4. Когда вычисляются аргументы `defer`?</summary>

В момент выполнения `defer`.

→ [продвинутая](advanced.ru.md#defer)

</details>

<details><summary>5. В каком порядке выполняются отложенные вызовы?</summary>

Обратном.

→ [продвинутая](advanced.ru.md#defer)

</details>

<details><summary>6. Что захватывает замыкание?</summary>

Переменную.

→ [продвинутая](advanced.ru.md#замыкания)

</details>

<details><summary>7. Почему изменение `v` в `range` не меняет срез?</summary>

Это копия.

→ [продвинутая](advanced.ru.md#замыкания)

</details>

<details><summary>8. Чем встраивание отличается от наследования?</summary>

Нет подтипов и виртуальных вызовов.

→ [продвинутая](advanced.ru.md#встраивание)

</details>

<details><summary>9. Какие методы в наборе значения `T`?</summary>

Только с получателем `T`.

→ [эксперт](expert.ru.md#набор-методов)

</details>

<details><summary>10. Всегда ли указатель быстрее значения?</summary>

Нет, может увеличить нагрузку на GC.

→ [эксперт](expert.ru.md#сравнение-выравнивание-и-передача)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [02 · Срезы, словари, строки](../../modules/02-slices-maps-strings/overview.ru.md)
- [Управление потоком и методы в C#](../../../csharp/modules/03-control-flow-and-methods/overview.ru.md)
- [Интерфейсы, структуры, records в C#](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md)
- [Декораторы и замыкания в Python](../../../python/modules/10-decorators-and-closures/overview.ru.md)

## Источники

- [Function types](https://go.dev/ref/spec#Function_types)
- [Method sets](https://go.dev/ref/spec#Method_sets)
- [Defer statements](https://go.dev/ref/spec#Defer_statements)
- [Defer, panic and recover](https://go.dev/blog/defer-panic-and-recover)
- [Effective Go: embedding](https://go.dev/doc/effective_go#embedding)
- [Loop variables in Go 1.22](https://go.dev/blog/loopvar-preview)
