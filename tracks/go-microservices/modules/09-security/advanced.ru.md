---
title: "09 · Безопасность: продвинутая теория"
lang: ru
track: go-microservices
kind: module
doc: advanced
slug: 09-security
part: 3
tags: [go, microservices, security, mtls, jwt, authorization, zero-trust]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 09 · Безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~40 мин

## Токен покупателя

После входа сервер входа выдаёт **JWT** — подписанную записку: кто, для кого, до какого времени. Сервис проверяет подпись открытым ключом и никого не спрашивает.

```go
package main

import (
	"crypto/ecdsa"
	"crypto/elliptic"
	"crypto/rand"
	"errors"
	"fmt"
	"log"
	"time"

	"github.com/golang-jwt/jwt/v5"
)

type Claims struct {
	jwt.RegisteredClaims
	Scope string `json:"scope"`
}

func main() {
	key, err := ecdsa.GenerateKey(elliptic.P256(), rand.Reader)
	if err != nil {
		log.Fatal(err)
	}
	issue := func(audience string, lifetime time.Duration) Claims {
		return Claims{Scope: "orders:write", RegisteredClaims: jwt.RegisteredClaims{
			Issuer: "https://login.shop", Subject: "customer-7", Audience: jwt.ClaimStrings{audience},
			ExpiresAt: jwt.NewNumericDate(time.Now().Add(lifetime)),
		}}
	}
	sign := func(c Claims) string {
		text, err := jwt.NewWithClaims(jwt.SigningMethodES256, c).SignedString(key)
		if err != nil {
			log.Fatal(err)
		}
		return text
	}
	parser := jwt.NewParser(
		jwt.WithValidMethods([]string{"ES256"}), // the token does not choose how to be checked
		jwt.WithIssuer("https://login.shop"),
		jwt.WithAudience("orders"),
		jwt.WithExpirationRequired(),
	)
	check := func(name, token string) {
		var claims Claims
		_, err := parser.ParseWithClaims(token, &claims, func(*jwt.Token) (any, error) { return &key.PublicKey, nil })
		switch {
		case err == nil:
			fmt.Println(name, "→", claims.Subject, claims.Scope)
		case errors.Is(err, jwt.ErrTokenExpired):
			fmt.Println(name, "→ expired: log in again")
		default:
			fmt.Println(name, "→ refused:", err)
		}
	}
	good := sign(issue("orders", time.Minute))
	check("good", good)
	check("expired", sign(issue("orders", -time.Minute)))
	check("for another service", sign(issue("reviews", time.Minute)))
	check("changed", good[:len(good)-8]+"AAAAAAAA")
	unsigned, _ := jwt.NewWithClaims(jwt.SigningMethodNone, issue("orders", time.Minute)).SignedString(jwt.UnsafeAllowNoneSignatureType)
	check("without a signature", unsigned)
}
```

```text
good → customer-7 orders:write
expired → expired: log in again
for another service → refused: token has invalid claims: token has invalid audience
changed → refused: token signature is invalid: crypto/ecdsa: verification error
without a signature → refused: token signature is invalid: signing method none is invalid
```

Каждая строка настройки закрывает свою дыру:

| Проверка | Без неё |
|---|---|
| `WithValidMethods` | злоумышленник напишет `alg: none` или подпишет открытым ключом как паролем |
| `WithIssuer` | примется токен чужого сервера входа |
| `WithAudience` | токен, выданный для отзывов, откроет заказы |
| `WithExpirationRequired` | токен без срока вечен |

Открытые ключи берут по адресу `jwks_uri` сервера входа и хранят в памяти; незнакомый `kid` — повод обновить, но не чаще раза в минуту.

Содержимое токена не зашифровано: его прочитает любой. Почту и адрес туда не кладут.

## Права методов

Перехватчик из [обзора](overview.ru.md) сверяет имя сервиса со списком. Два свойства важны:

- Метод, которого нет в списке, **закрыт**. Новый метод без прав не заработает, и это заметят на тестах, а не после взлома.
- Коды разные: `Unauthenticated` — не знаем, кто это; `PermissionDenied` — знаем и нельзя.

## Смена без перезапуска

Сертификат живёт часы, программа — недели:

`main.go`:

```go
package main

import (
	"crypto/tls"
	"fmt"
	"io"
	"log"
	"net/http"
	"sync/atomic"
	"time"
)

func main() {
	authority, err := NewAuthority("shop")
	if err != nil {
		log.Fatal(err)
	}
	var current atomic.Pointer[tls.Certificate]
	renew := func() { // in production: when the file changes or by a timer at half of the lifetime
		cert, err := authority.Issue("stock", time.Hour)
		if err != nil {
			log.Print(err) // keep the old one
			return
		}
		current.Store(&cert)
	}
	renew()

	listener, err := tls.Listen("tcp", "127.0.0.1:0", &tls.Config{
		MinVersion:     tls.VersionTLS13,
		GetCertificate: func(*tls.ClientHelloInfo) (*tls.Certificate, error) { return current.Load(), nil },
	})
	if err != nil {
		log.Fatal(err)
	}
	server := &http.Server{Handler: http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) { io.WriteString(w, "ok") })}
	go server.Serve(listener)
	defer server.Close()

	serial := func() string {
		conn, err := tls.Dial("tcp", listener.Addr().String(), &tls.Config{RootCAs: authority.Pool()})
		if err != nil {
			log.Fatal(err)
		}
		defer conn.Close()
		return conn.ConnectionState().PeerCertificates[0].SerialNumber.String()
	}
	before := serial()
	same := serial() == before
	renew()
	fmt.Println("the same until renewed:", same, "| new without a restart:", serial() != before)
}
```

```text
the same until renewed: true | new without a restart: true
```

`GetCertificate` спрашивают при каждом новом соединении. Старые соединения живут со старым. На клиенте то же делает `GetClientCertificate`. Обновляют на половине срока: останется запас на сбой центра. Если выпуск не удался — оставляют прежний и бьют тревогу.

Сменить **центр** сложнее: сначала все доверяют обоим, затем выпускают от нового, затем убирают старый.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| проверка только на шлюзе | любой внутри всемогущ | в каждом сервисе |
| токен на сутки | украден — работает сутки | 5–15 минут и обновление |
| токен в журнале | утечка | скрывать заголовок `Authorization` |
| секреты в переменных без смены | не отозвать | хранилище и срок |
| `==` для подписей | подбор по времени | `hmac.Equal` |

## Связанные материалы

- [gRPC](../02-grpc/overview.ru.md)
- [Тестирование](../10-testing/overview.ru.md)
- [Вход и права](../../../identity/overview.ru.md)
- [Безопасность микросервисов](../../../microservices/modules/10-security/overview.ru.md)

## Источники

- [golang-jwt: parser options](https://pkg.go.dev/github.com/golang-jwt/jwt/v5#ParserOption)
- [RFC 8725: JWT Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
- [OWASP: Microservices security](https://cheatsheetseries.owasp.org/cheatsheets/Microservices_Security_Cheat_Sheet.html)
