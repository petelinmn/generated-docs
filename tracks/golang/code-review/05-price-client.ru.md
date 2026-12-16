---
title: "05 · Клиент сервиса цен"
lang: ru
track: golang
kind: code-review
doc: task
slug: 05-price-client
part: 2
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 05 · Клиент сервиса цен 🟡

🌐 **Русский** · [English](05-price-client.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Клиент запрашивает цену по HTTP. Требования:

- Ответ 200 — JSON `{"price": <целое>}`.
- Любой другой статус — ошибка.
- Запрос отменяется вместе с `context` вызывающего и не длится бесконечно.
- Артикул может содержать любые символы.
- Клиент вызывается часто: соединения переиспользуются.

## Код

`priceclient.go`:

```go
package priceclient

import (
	"context"
	"encoding/json"
	"net/http"
)

type Client struct {
	Base string
	HTTP *http.Client
}

func (c *Client) Price(ctx context.Context, sku string) (int64, error) {
	response, err := c.HTTP.Get(c.Base + "/price?sku=" + sku)
	if err != nil {
		return 0, err
	}

	var body struct {
		price int64
		Price int64
	}
	json.NewDecoder(response.Body).Decode(&body)
	return body.Price, nil
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 15 · важно · `context` принят и не используется**

`Get` не знает о `ctx`: отмена запроса вызывающим не действует. Создай запрос через `http.NewRequestWithContext` и проверь, что у `http.Client` задан `Timeout`.

**Комментарий к PR:** «Передай `ctx` в запрос»

</details>

<details><summary>Проблема 2</summary>

**Строка 15 · важно · артикул не кодируется**

`&`, `#`, пробел меняют смысл URL. Используй `url.Values{...}.Encode()`.

**Комментарий к PR:** «Кодируй параметр через `url.Values`»

</details>

<details><summary>Проблема 3</summary>

**Строка 20 · блокер · статус не проверяется, тело не закрывается**

`http.Client` не считает 500 ошибкой. А незакрытое тело не даёт переиспользовать соединение и держит горутину: под нагрузкой кончаются дескрипторы. Сразу после проверки `err` — `defer response.Body.Close()`, затем проверка `StatusCode`.

**Комментарий к PR:** «Блокер: утечка соединений и 500 как цена 0»

</details>

<details><summary>Проблема 4</summary>

**Строка 24 · блокер · ошибка декодирования игнорируется**

Битый ответ превращается в цену `0`: товар продаётся бесплатно. Проверь ошибку и отличи отсутствие поля от нуля (`*int64`).

**Комментарий к PR:** «Блокер: мусор в ответе даёт цену 0»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 11.** Один `http.Client`, переданный снаружи и переиспользуемый, — правильно: он безопасен для параллельного использования и держит пул соединений. Создавать новый на каждый запрос не нужно.

</details>

<details><summary>Замечания вне счёта</summary>

Лишнее неэкспортируемое поле `price` в структуре ответа: `encoding/json` его не заполняет, оно только путает. Нет json-тега — работает за счёт сравнения имён без учёта регистра.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/priceclient/priceclient.go](code/fixed/priceclient/priceclient.go), [code/tests/priceclient/priceclient_test.go](code/tests/priceclient/priceclient_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/priceclient
```

</details>

<details><summary>Связанные материалы</summary>

- [12 · HTTP-сервисы](../modules/12-http-services/overview.ru.md)
- [10 · Синхронизация и context](../modules/10-synchronization-and-context/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [net/http: Response.Body](https://pkg.go.dev/net/http#Response)
- [http.NewRequestWithContext](https://pkg.go.dev/net/http#NewRequestWithContext)
- [url.Values](https://pkg.go.dev/net/url#Values)

</details>
