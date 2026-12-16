---
title: "10 · Первый успешный ответ"
lang: ru
track: golang
kind: code-review
doc: task
slug: 10-first-reply
part: 3
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 10 · Первый успешный ответ 🔴

🌐 **Русский** · [English](10-first-reply.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Запрос отправляется на несколько реплик. Требования:

- Возвращается первый **успешный** ответ.
- Если все реплики ответили ошибкой, возвращается ошибка.
- `context` вызывающего отменяет ожидание.
- После возврата остальные запросы отменяются, и ни одна горутина не остаётся висеть.
- Пустой список реплик — ошибка.

## Код

`firstreply.go`:

```go
package firstreply

import "context"

type Replica func(ctx context.Context) (string, error)

func First(ctx context.Context, replicas []Replica) (string, error) {
	results := make(chan string)

	for _, replica := range replicas {
		go func() {
			value, err := replica(context.Background())
			if err == nil {
				results <- value
			}
		}()
	}

	return <-results, nil
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 2 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 8 · блокер · проигравшие горутины зависают навсегда**

Канал без буфера читают один раз. Все остальные успешные горутины блокируются на отправке и не завершаются никогда: утечка на каждом вызове. Дай буфер `len(replicas)`.

**Комментарий к PR:** «Блокер: утечка горутин, нужен буфер»

</details>

<details><summary>Проблема 2</summary>

**Строка 12 · важно · контекст вызывающего не передаётся**

Реплики получают `Background` и не узнают об отмене; лишние запросы продолжают нагружать серверы. Сделай `ctx, cancel := context.WithCancel(ctx)`, `defer cancel()` и передавай его.

**Комментарий к PR:** «Передай отменяемый `ctx`»

</details>

<details><summary>Проблема 3</summary>

**Строка 19 · блокер · ожидание может не кончиться**

Если все реплики ответили ошибкой или список пуст, в канал никто не напишет. Отмена тоже не действует. Отправляй и ошибки, считай ответы и жди через `select` с `ctx.Done()`.

**Комментарий к PR:** «Блокер: зависает, если все реплики упали»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 10.** С Go 1.22 у каждой итерации своя переменная `replica`, поэтому горутины получают разные реплики. Передавать её аргументом больше не нужно.

</details>

<details><summary>Замечания вне счёта</summary>

Отправка запроса сразу на все реплики умножает нагрузку; часто вторую подключают с задержкой (hedged requests). Паника в реплике уронит процесс.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/firstreply/firstreply.go](code/fixed/firstreply/firstreply.go), [code/tests/firstreply/firstreply_test.go](code/tests/firstreply/firstreply_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/firstreply
```

</details>

<details><summary>Связанные материалы</summary>

- [09 · Горутины и каналы](../modules/09-goroutines-and-channels/overview.ru.md)
- [10 · Синхронизация и context](../modules/10-synchronization-and-context/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [context.WithCancel](https://pkg.go.dev/context#WithCancel)
- [Go Concurrency Patterns: Context](https://go.dev/blog/context)

</details>
