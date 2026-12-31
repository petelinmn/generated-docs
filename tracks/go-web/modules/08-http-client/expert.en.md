---
title: "08 · HTTP client: expert"
lang: en
track: go-web
kind: module
doc: expert
slug: 08-http-client
part: 2
tags: [go, http-client, timeouts, retries, connection-pool, ssrf]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# 08 · HTTP client: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## An address from a user

The stall downloads a picture by a link sent to it. The link may lead inside the network: to a database, a panel or the metadata service of a cloud. This is **SSRF** (server-side request forgery).

```go
package main

import (
	"errors"
	"fmt"
	"net"
	"net/http"
	"net/http/httptest"
	"net/netip"
	"syscall"
	"time"
)

var ErrPrivate = errors.New("private address is forbidden")

// publicOnly runs after DNS, so a name that points inside does not pass either.
func publicOnly(_, address string, _ syscall.RawConn) error {
	target, err := netip.ParseAddrPort(address)
	if err != nil {
		return err
	}
	ip := target.Addr().Unmap()
	if !ip.IsGlobalUnicast() || ip.IsPrivate() {
		return fmt.Errorf("%s: %w", ip, ErrPrivate)
	}
	return nil
}

func main() {
	inside := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, _ *http.Request) {
		fmt.Fprint(w, "secrets of the internal network")
	}))
	defer inside.Close()

	dialer := &net.Dialer{Timeout: time.Second, Control: publicOnly}
	safe := &http.Client{
		Timeout:   2 * time.Second,
		Transport: &http.Transport{DialContext: dialer.DialContext},
		CheckRedirect: func(_ *http.Request, via []*http.Request) error {
			if len(via) >= 3 {
				return errors.New("too many redirects")
			}
			return nil
		},
	}
	for _, url := range []string{inside.URL, "http://localhost:1", "http://169.254.169.254/latest/meta-data"} {
		_, err := safe.Get(url)
		fmt.Println(errors.Is(err, ErrPrivate))
	}
}
```

```text
true
true
true
```

Checking the address string is not enough: a name may point to `127.0.0.1`, and a redirect may lead inside. `Control` is called with the real IP before every connection, so it closes both cases. This client has no `Proxy` either: through a proxy the address of the proxy would be checked. A size limit and a list of allowed schemes and ports are needed too. `IsPrivate` does not know all service ranges (for example, `100.64.0.0/10`): extend it for your network.

## Redirects

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"
)

func main() {
	mux := http.NewServeMux()
	mux.Handle("/found", http.RedirectHandler("/end", http.StatusFound))
	mux.Handle("/kept", http.RedirectHandler("/end", http.StatusTemporaryRedirect))
	mux.HandleFunc("/end", func(w http.ResponseWriter, r *http.Request) { fmt.Fprint(w, r.Method) })
	server := httptest.NewServer(mux)
	defer server.Close()

	for _, path := range []string{"/found", "/kept"} {
		response, err := http.Post(server.URL+path, "text/plain", strings.NewReader("order"))
		if err != nil {
			panic(err)
		}
		method := make([]byte, 10)
		n, _ := response.Body.Read(method)
		response.Body.Close()
		fmt.Println(path, "arrived as", string(method[:n]))
	}
}
```

```text
/found arrived as GET
/kept arrived as POST
```

302 turns `POST` into `GET` without a body, 307 and 308 keep the method. The client follows no more than 10 redirects. `Authorization` is not sent to another domain. To see the 302 answer itself, return `http.ErrUseLastResponse` from `CheckRedirect`.

## Layers of the transport

`RoundTripper`s are stacked like server middleware: a token → a retry → metrics → the network. The rules of the interface: do not change the request (`Clone` first), close its body, do not interpret a status as an error, be safe for many goroutines.

## Gotchas

- `Timeout` also applies to reading the body: for large files and streams use a context deadline and `ResponseHeaderTimeout`.
- Cancelling the context after `Do` interrupts reading the body too: `cancel` is called after reading.
- The server might have closed an idle connection. The library repeats an idempotent request itself; a `POST` gets an error.
- DNS addresses are taken when connecting: long-living lines do not notice a move. `IdleConnTimeout` or a periodic `CloseIdleConnections` helps.
- `httptrace` shows where the time went: DNS, TCP, TLS, the first byte.
- `InsecureSkipVerify: true` turns off certificate checking. For your own certificate authority set `RootCAs`.

## Interview questions

<details>
<summary>Why must `http.DefaultClient` not be used?</summary>


It has no timeout: a hung server holds a goroutine forever.


</details>

<details>
<summary>Does `Do` return an error for the code 500?</summary>


No, an answer was received; the caller checks the status.


</details>

<details>
<summary>Why read a body that is not needed?</summary>


So that the connection returns to the pool.


</details>

<details>
<summary>Which requests may be repeated?</summary>


Idempotent ones, and a `POST` with an idempotency key.


</details>

<details>
<summary>Why is there randomness in the pause?</summary>


So that clients do not come at once.


</details>

<details>
<summary>What is a `RoundTripper`?</summary>


One request–answer exchange; a place for your layers and for fakes in tests.


</details>

<details>
<summary>Why are there many connections in `TIME_WAIT` under load?</summary>


`MaxIdleConnsPerHost` is small or bodies are not read to the end.


</details>

<details>
<summary>How do you protect from SSRF?</summary>


Check the IP at the moment of connecting, limit redirects, close the way out with the network.


</details>

<details>
<summary>How does `Timeout` differ from a context deadline?</summary>


The first is for all requests of the client, the second for an operation; the smaller applies.


</details>

<details>
<summary>How do you limit the load on a supplier?</summary>


`MaxConnsPerHost`, a rate limiter, a circuit breaker.


</details>

## Code review checklist

- The call has a deadline and a context.
- The body is closed, the size is limited.
- The status is checked, errors are translated into notions of the program.
- Retries are only safe ones, with a pause and a limit.
- A user's address is checked when connecting.
- Secrets do not get into the address and the log.

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [Contract and OpenAPI](../07-openapi/overview.en.md)
- [An HTTP client in Rust](../../../rust-web/modules/08-http-client/overview.en.md)

## Sources

- [net/http/httptrace](https://pkg.go.dev/net/http/httptrace)
- [OWASP: SSRF](https://cheatsheetseries.owasp.org/cheatsheets/Server_Side_Request_Forgery_Prevention_Cheat_Sheet.html)
- [net: Dialer](https://pkg.go.dev/net#Dialer)
