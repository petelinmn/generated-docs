---
title: "02 · Срезы, словари, строки: экспертная теория"
lang: ru
track: golang
kind: module
doc: expert
slug: 02-slices-maps-strings
part: 1
tags: [golang, slices, maps, strings, runes]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 02 · Срезы, словари, строки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Рост ёмкости

```go
package main

import "fmt"

func main() {
	var s []int
	last := -1
	var caps []int
	for i := range 2000 {
		s = append(s, i)
		if cap(s) != last {
			last = cap(s)
			caps = append(caps, last)
		}
	}
	fmt.Println(caps)

	sized := make([]int, 0, 2000)
	fmt.Println(len(sized), cap(sized))
}
```

```text
[4 8 16 32 64 128 256 512 848 1280 1792 2560]
0 2000
```

Небольшие срезы удваиваются, большие растут медленнее; точные числа — деталь реализации и зависят от версии и размера элемента. Если размер известен, задавайте ёмкость в `make`: меньше выделений и копирований.

## Устройство и сложность

| Тип | Заголовок | Замечания |
|---|---|---|
| массив | сами элементы | копирование стоит O(n) |
| срез | указатель, длина, ёмкость | `append` амортизированно O(1) |
| строка | указатель, длина | неизменяема; подстрока не копирует |
| map | указатель на хеш-таблицу | поиск O(1) в среднем |

С Go 1.24 словари реализованы на основе Swiss Table. Словарь не уменьшает занятую память после удаления ключей: если он был огромным, пересоздайте его. Конкурентная запись и чтение `map` без синхронизации — фатальная ошибка программы, которую нельзя перехватить `recover` (подробнее — в модуле о горутинах).

> ⚠️ Проверить: 

## Утечки через подсрезы

Маленький срез или подстрока удерживают весь исходный массив: сборщик мусора не может освободить его часть.

```go
header := slices.Clone(bigFile[:16])   // keeps 16 bytes, not the whole file
name := strings.Clone(hugeLine[10:20]) // the same for strings
```

При удалении из среза указателей `slices.Delete` обнуляет освободившийся хвост, а самодельное `append(s[:i], s[i+1:]...)` этого не делает.

## Вопросы с собеседований

<details><summary>1. Чем массив отличается от среза?</summary>

Длина массива — часть типа, он копируется целиком; срез ссылается на массив.

→ [основы](basics.ru.md#массивы-и-срезы)

</details>

<details><summary>2. Как отличить отсутствие ключа от нулевого значения?</summary>

`v, ok := m[k]`.

→ [основы](basics.ru.md#словари)

</details>

<details><summary>3. Что возвращает `len` для строки?</summary>

Число байтов.

→ [основы](basics.ru.md#строки)

</details>

<details><summary>4. Почему `append` может изменить другой срез?</summary>

Они делят массив, пока хватает ёмкости.

→ [продвинутая](advanced.ru.md#общая-память)

</details>

<details><summary>5. Почему функция с `append` должна вернуть срез?</summary>

Заголовок передан копией.

→ [продвинутая](advanced.ru.md#передача-в-функции)

</details>

<details><summary>6. Что будет при записи в `nil` map?</summary>

Паника.

→ [продвинутая](advanced.ru.md#порядок-и-nil-у-map)

</details>

<details><summary>7. Определён ли порядок обхода map?</summary>

Нет.

→ [продвинутая](advanced.ru.md#порядок-и-nil-у-map)

</details>

<details><summary>8. Зачем задавать ёмкость в `make`?</summary>

Меньше выделений и копий.

→ [эксперт](expert.ru.md#рост-ёмкости)

</details>

<details><summary>9. Копирует ли подстрока байты?</summary>

Нет, ссылается на те же.

→ [эксперт](expert.ru.md#устройство-и-сложность)

</details>

<details><summary>10. Как подсрез вызывает утечку памяти?</summary>

Удерживает весь массив.

→ [эксперт](expert.ru.md#утечки-через-подсрезы)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Основы и инструменты](../../modules/01-basics-and-toolchain/overview.ru.md)
- [Коллекции и дженерики в C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md)
- [Структуры данных в Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- [Span и Memory в C#](../../../csharp/modules/12a-span-and-memory/overview.ru.md)

## Источники

- [Go slices: usage and internals](https://go.dev/blog/slices-intro)
- [Slice types](https://go.dev/ref/spec#Slice_types)
- [Map types](https://go.dev/ref/spec#Map_types)
- [Strings, bytes, runes](https://go.dev/blog/strings)
- [slices package](https://pkg.go.dev/slices)
- [maps package](https://pkg.go.dev/maps)
- [Swiss Tables](https://go.dev/blog/swisstable)
