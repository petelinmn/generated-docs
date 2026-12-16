---
title: "02 · История действий"
lang: ru
track: golang
kind: code-review
doc: task
slug: 02-history-buffer
part: 1
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 02 · История действий 🟢

🌐 **Русский** · [English](02-history-buffer.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Редактор хранит историю действий. Требования:

- `Add` добавляет действие и **не меняет** переданный срез и другие срезы, построенные из него.
- `Recent` возвращает последние `n` действий; изменения результата не влияют на историю. Если действий меньше `n` — все.
- `Without` возвращает действия без указанного, исходный срез не меняется.

## Код

`historybuffer.go`:

```go
package historybuffer

func Add(history []string, action string) []string {
	return append(history, action)
}

func Recent(history []string, n int) []string {
	return history[len(history)-n:]
}

func Without(history []string, action string) []string {
	result := history[:0]
	for _, a := range history {
		if a != action {
			result = append(result, a)
		}
	}
	return result
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 2 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 4 · блокер · `append` пишет в общий массив**

Если ёмкости хватает, `append` не копирует, а пишет в тот же массив. Два вызова от одного среза перетирают друг друга. Ограничь ёмкость (`slices.Clip`) или копируй.

**Комментарий к PR:** «Блокер: ветки истории перетирают друг друга»

</details>

<details><summary>Проблема 2</summary>

**Строка 8 · важно · подсрез открывает внутренний массив и паникует при большом `n`**

Результат смотрит в тот же массив: изменение результата меняет историю, а маленький хвост удерживает в памяти всю историю. При `n > len` индекс отрицательный — panic. Ограничь `n` и верни `slices.Clone`.

**Комментарий к PR:** «Паника при `n` больше длины; верни копию»

</details>

<details><summary>Проблема 3</summary>

**Строка 12 · блокер · фильтрация портит исходный срез**

`history[:0]` — приём фильтрации **на месте**: он переписывает исходный массив. По требованию источник не меняется, значит нужен новый срез.

**Комментарий к PR:** «Блокер: `history` после вызова испорчена»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 13.** `range` вычисляет срез один раз перед циклом, поэтому `append` внутри не удлиняет обход. Проблема здесь не в цикле, а в том, куда пишет `append`.

</details>

<details><summary>Замечания вне счёта</summary>

История растёт без ограничения. Для фильтрации есть `slices.DeleteFunc`, но он тоже меняет исходный срез.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/historybuffer/historybuffer.go](code/fixed/historybuffer/historybuffer.go), [code/tests/historybuffer/historybuffer_test.go](code/tests/historybuffer/historybuffer_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/historybuffer
```

</details>

<details><summary>Связанные материалы</summary>

- [02 · Срезы, словари, строки](../modules/02-slices-maps-strings/overview.ru.md)
- [15 · Память и сборщик мусора](../modules/15-memory-and-gc/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Go Slices: usage and internals](https://go.dev/blog/slices-intro)
- [slices.Clip](https://pkg.go.dev/slices#Clip)

</details>
