---
title: "08 · HTTP-клиент: экспертная теория"
lang: ru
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

# 08 · HTTP-клиент: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Адрес от пользователя

Лавка скачивает картинку по присланной ссылке. Ссылка может вести внутрь сети: к базе, панели или службе метаданных облака. Это **SSRF** (server-side request forgery).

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

Проверять строку адреса мало: имя может указывать на `127.0.0.1`, а перенаправление — увести внутрь. `Control` вызывается с настоящим IP перед каждым соединением, поэтому закрывает оба случая. Нет в этом клиенте и `Proxy`: через прокси проверялся бы адрес прокси. Ещё нужны предел размера и список разрешённых схем и портов. Проверка `IsPrivate` не знает обо всех служебных диапазонах (например, `100.64.0.0/10`): для своей сети дополните её.

## Перенаправления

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

302 превращает `POST` в `GET` без тела, 307 и 308 сохраняют метод. Клиент проходит не больше 10 перенаправлений. `Authorization` не отправляется на другой домен. Чтобы увидеть сам ответ 302, верните из `CheckRedirect` значение `http.ErrUseLastResponse`.

## Слои транспорта

`RoundTripper` складывают, как middleware сервера: токен → повтор → метрики → сеть. Правила интерфейса: не менять запрос (сначала `Clone`), закрывать его тело, не разбирать статус как ошибку, быть безопасным для многих горутин.

## Подвохи

- `Timeout` действует и на чтение тела: для больших файлов и потоков используйте срок контекста и `ResponseHeaderTimeout`.
- Отмена контекста после `Do` прерывает и чтение тела: `cancel` вызывают после чтения.
- Простаивающее соединение сервер мог закрыть. Библиотека сама повторит идемпотентный запрос; `POST` получит ошибку.
- Адреса DNS берутся при соединении: долго живущие линии не заметят переезд. Помогает `IdleConnTimeout` или периодический `CloseIdleConnections`.
- `httptrace` показывает, где потрачено время: DNS, TCP, TLS, первый байт.
- `InsecureSkipVerify: true` отключает проверку сертификата. Для своего центра сертификации задайте `RootCAs`.

## Вопросы с собеседований

<details>
<summary>Почему нельзя использовать `http.DefaultClient`?</summary>


У него нет таймаута: зависший сервер удержит горутину навсегда.


</details>

<details>
<summary>Возвращает ли `Do` ошибку при коде 500?</summary>


Нет, ответ получен; статус проверяет вызывающий.


</details>

<details>
<summary>Зачем читать тело, если оно не нужно?</summary>


Чтобы соединение вернулось в пул.


</details>

<details>
<summary>Какие запросы можно повторять?</summary>


Идемпотентные, а `POST` — с ключом идемпотентности.


</details>

<details>
<summary>Зачем случайность в паузе?</summary>


Чтобы клиенты не приходили одновременно.


</details>

<details>
<summary>Что такое `RoundTripper`?</summary>


Один обмен запрос–ответ; место для своих слоёв и подделок в тестах.


</details>

<details>
<summary>Почему под нагрузкой много соединений в `TIME_WAIT`?</summary>


Мал `MaxIdleConnsPerHost` или тело не дочитывают.


</details>

<details>
<summary>Как защититься от SSRF?</summary>


Проверять IP в момент соединения, ограничивать перенаправления, закрывать выход сетью.


</details>

<details>
<summary>Чем `Timeout` отличается от срока контекста?</summary>


Первый — на все запросы клиента, второй — на операцию; действует меньший.


</details>

<details>
<summary>Как ограничить нагрузку на поставщика?</summary>


`MaxConnsPerHost`, ограничитель частоты, размыкатель.


</details>

## Чек-лист code review

- У вызова есть срок и контекст.
- Тело закрыто, размер ограничен.
- Статус проверен, ошибки переведены в понятия программы.
- Повторы — только безопасные, с паузой и пределом.
- Адрес пользователя проверяется при соединении.
- Секреты не попадают в адрес и журнал.

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [Контракт и OpenAPI](../07-openapi/overview.ru.md)
- [HTTP-клиент в Rust](../../../rust-web/modules/08-http-client/overview.ru.md)

## Источники

- [net/http/httptrace](https://pkg.go.dev/net/http/httptrace)
- [OWASP: SSRF](https://cheatsheetseries.owasp.org/cheatsheets/Server_Side_Request_Forgery_Prevention_Cheat_Sheet.html)
- [net: Dialer](https://pkg.go.dev/net#Dialer)
