---
title: "05 · A price service client"
lang: en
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


# 05 · A price service client 🟡

🌐 [Русский](05-price-client.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A client requests a price over HTTP. Requirements:

- A 200 response is JSON `{"price": <integer>}`.
- Any other status is an error.
- The request is cancelled with the caller's `context` and does not last for ever.
- The SKU may contain any characters.
- The client is called often: connections are reused.

## Code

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

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 15 · important · the `context` is accepted and unused**

`Get` knows nothing about `ctx`: the caller's cancellation has no effect. Build the request with `http.NewRequestWithContext` and make sure the `http.Client` has a `Timeout`.

**PR comment:** "Pass `ctx` to the request"

</details>

<details><summary>Problem 2</summary>

**Line 15 · important · the SKU is not encoded**

`&`, `#` and spaces change the meaning of the URL. Use `url.Values{...}.Encode()`.

**PR comment:** "Encode the parameter with `url.Values`"

</details>

<details><summary>Problem 3</summary>

**Line 20 · blocker · no status check and the body is not closed**

`http.Client` does not treat 500 as an error. An unclosed body prevents connection reuse and holds a goroutine: under load descriptors run out. Right after checking `err`, `defer response.Body.Close()`, then check `StatusCode`.

**PR comment:** "Blocker: leaked connections and 500 read as price 0"

</details>

<details><summary>Problem 4</summary>

**Line 24 · blocker · the decoding error is ignored**

A broken response becomes price `0`: the product is sold for free. Check the error and tell a missing field from zero (`*int64`).

**PR comment:** "Blocker: a garbled response gives price 0"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 11.** One `http.Client` passed in and reused is right: it is safe for concurrent use and keeps a connection pool. There is no need to create one per request.

</details>

<details><summary>Comments that do not count</summary>

A stray unexported field `price` in the response struct: `encoding/json` never fills it, it only confuses. Without a json tag it works thanks to case-insensitive name matching.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/priceclient/priceclient.go](code/fixed/priceclient/priceclient.go), [code/tests/priceclient/priceclient_test.go](code/tests/priceclient/priceclient_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/priceclient
```

</details>

<details><summary>Related materials</summary>

- [12 · HTTP services](../modules/12-http-services/overview.en.md)
- [10 · Synchronization and context](../modules/10-synchronization-and-context/overview.en.md)

</details>

<details><summary>Sources</summary>

- [net/http: Response.Body](https://pkg.go.dev/net/http#Response)
- [http.NewRequestWithContext](https://pkg.go.dev/net/http#NewRequestWithContext)
- [url.Values](https://pkg.go.dev/net/url#Values)

</details>
