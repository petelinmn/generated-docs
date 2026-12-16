---
title: "01 · Корзина и наценка"
lang: ru
track: golang
kind: code-review
doc: task
slug: 01-cart-total
part: 1
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 01 · Корзина и наценка 🟢

🌐 **Русский** · [English](01-cart-total.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Сервис заказов. Требования:

- Цены — целые копейки (`int64`). Количество приходит строкой из формы.
- `Total` возвращает сумму; нечисловое или неположительное количество — ошибка.
- `ApplyDiscount` уменьшает цену **каждой** позиции на `percent` процентов.
- `Count` возвращает, сколько раз встретился каждый артикул.

## Код

`carttotal.go`:

```go
package carttotal

import "strconv"

type Item struct {
	SKU   string
	Price int64
	Qty   string
}

func Total(items []Item) (int64, error) {
	var total int64
	for _, item := range items {
		qty, _ := strconv.Atoi(item.Qty)
		total += item.Price * int64(qty)
	}
	return total, nil
}

func ApplyDiscount(items []Item, percent int) {
	for _, item := range items {
		item.Price -= item.Price * int64(percent/100)
	}
}

func Count(items []Item) map[string]int {
	var counts map[string]int
	for _, item := range items {
		counts[item.SKU]++
	}
	return counts
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 4 блокера. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 14 · блокер · ошибка разбора выброшена**

`_` прячет ошибку: `"two"` превращается в `0`, и товар уходит бесплатно. Отрицательное количество тоже не проверяется. Верни ошибку с артикулом и проверь, что число положительное.

**Комментарий к PR:** «Блокер: ошибка `Atoi` игнорируется, сумма неверна»

</details>

<details><summary>Проблема 2</summary>

**Строка 22 · блокер · меняется копия элемента**

Переменная цикла `range` — копия структуры. Скидка применяется к ней и пропадает. Обращайся по индексу: `items[i].Price`.

**Комментарий к PR:** «Блокер: скидка не сохраняется, нужен `items[i]`»

</details>

<details><summary>Проблема 3</summary>

**Строка 22 · блокер · целочисленное деление до умножения**

`percent/100` равно `0` для любого процента меньше 100. Сначала умножай, потом дели: `price * int64(percent) / 100`.

**Комментарий к PR:** «Скидка всегда нулевая»

</details>

<details><summary>Проблема 4</summary>

**Строка 27 · блокер · запись в `nil`-карту**

Объявленная, но не созданная карта равна `nil`: читать из неё можно, а запись вызывает panic. Создай через `make`.

**Комментарий к PR:** «Блокер: panic на первой позиции»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 15.** Использовать копию `item` для **чтения** совершенно нормально. Явное преобразование `int64(qty)` обязательно: Go не смешивает `int` и `int64` сам.

</details>

<details><summary>Замечания вне счёта</summary>

Нет проверки диапазона `percent`. `Qty string` в доменной структуре — разбор лучше делать на границе, где читается форма.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/carttotal/carttotal.go](code/fixed/carttotal/carttotal.go), [code/tests/carttotal/carttotal_test.go](code/tests/carttotal/carttotal_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/carttotal
```

</details>

<details><summary>Связанные материалы</summary>

- [02 · Срезы, словари, строки](../modules/02-slices-maps-strings/overview.ru.md)
- [05 · Ошибки](../modules/05-errors/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [For statements with range clause](https://go.dev/ref/spec#For_range)
- [Go maps in action](https://go.dev/blog/maps)

</details>
