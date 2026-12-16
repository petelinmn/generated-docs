---
title: "06 · Обработчик голосования"
lang: ru
track: golang
kind: code-review
doc: task
slug: 06-vote-handler
part: 2
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 06 · Обработчик голосования 🟡

🌐 **Русский** · [English](06-vote-handler.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

HTTP-обработчик принимает голоса. Требования:

- Только `POST`; тело — JSON `{"option": "a"}`, не больше 1 КиБ.
- Варианты заданы при создании; неизвестный вариант — 400.
- Обработчик вызывается из многих горутин одновременно.
- При успехе — 204. Внутренние подробности клиенту не отдаются.

## Код

`votehandler.go`:

```go
package votehandler

import (
	"encoding/json"
	"io"
	"net/http"
)

type Poll struct {
	votes map[string]int
}

func NewPoll(options ...string) *Poll {
	votes := map[string]int{}
	for _, o := range options {
		votes[o] = 0
	}
	return &Poll{votes: votes}
}

func (p *Poll) ServeHTTP(w http.ResponseWriter, r *http.Request) {
	data, _ := io.ReadAll(r.Body)

	var vote struct {
		Option string `json:"option"`
	}
	if err := json.Unmarshal(data, &vote); err != nil {
		http.Error(w, err.Error(), http.StatusBadRequest)
	}

	p.votes[vote.Option]++
	w.WriteHeader(http.StatusNoContent)
}

func (p *Poll) Votes() map[string]int {
	return p.votes
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 22 · важно · тело читается без ограничения**

Клиент может прислать гигабайты, и всё окажется в памяти. Оберни `r.Body` в `http.MaxBytesReader`. Метод запроса тоже не проверяется: `GET` голосует так же, как `POST`.

**Комментарий к PR:** «Нужны `MaxBytesReader` и проверка метода»

</details>

<details><summary>Проблема 2</summary>

**Строка 28 · блокер · нет `return` после ошибки, и клиенту уходит текст ошибки**

`http.Error` только пишет ответ и не останавливает обработчик. Голос с пустым вариантом засчитывается, а в лог попадает «superfluous WriteHeader». Добавь `return` и отвечай общим сообщением.

**Комментарий к PR:** «Блокер: после 400 выполнение продолжается»

</details>

<details><summary>Проблема 3</summary>

**Строка 31 · блокер · карта без блокировки и без проверки варианта**

`net/http` обслуживает запросы в разных горутинах; одновременная запись в карту — фатальная ошибка, которую `recover` не перехватывает. И любой вариант из запроса создаёт новый ключ. Нужны `sync.Mutex` и проверка наличия ключа.

**Комментарий к PR:** «Блокер: concurrent map writes уронит процесс»

</details>

<details><summary>Проблема 4</summary>

**Строка 36 · важно · наружу отдаётся внутренняя карта**

Вызывающий может изменить счётчики, а чтение идёт одновременно с записью. Возвращай копию под блокировкой: `maps.Clone`.

**Комментарий к PR:** «Верни `maps.Clone` под мьютексом»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 21.** Закрывать `r.Body` в обработчике сервера не нужно: это делает `net/http`. Обязанность закрывать тело есть у **клиента** — для тела ответа.

</details>

<details><summary>Замечания вне счёта</summary>

Значения вариантов можно было бы задать при регистрации маршрута `POST /vote` (шаблоны с методом в `http.ServeMux`). Нет логирования ошибок.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/votehandler/votehandler.go](code/fixed/votehandler/votehandler.go), [code/tests/votehandler/votehandler_test.go](code/tests/votehandler/votehandler_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/votehandler
```

</details>

<details><summary>Связанные материалы</summary>

- [12 · HTTP-сервисы](../modules/12-http-services/overview.ru.md)
- [10 · Синхронизация и context](../modules/10-synchronization-and-context/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [http.MaxBytesReader](https://pkg.go.dev/net/http#MaxBytesReader)
- [http.Error](https://pkg.go.dev/net/http#Error)
- [Maps are not safe for concurrent use](https://go.dev/doc/faq#atomic_maps)

</details>
