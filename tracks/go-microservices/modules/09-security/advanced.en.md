---
title: "09 · Security: advanced"
lang: en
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

# 09 · Security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~40 min

## A customer's token

After a login the login server gives out a **JWT**, a signed note: who, for whom, until when. A service checks the signature with the public key and asks nobody.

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

Every line of the settings closes a hole of its own:

| Check | Without it |
|---|---|
| `WithValidMethods` | an attacker writes `alg: none` or signs with the public key as a password |
| `WithIssuer` | a token of another login server is accepted |
| `WithAudience` | a token issued for reviews opens orders |
| `WithExpirationRequired` | a token without an expiry is eternal |

Public keys are taken from the address `jwks_uri` of the login server and kept in memory; an unknown `kid` is a reason to refresh, but no more than once a minute.

The contents of a token are not encrypted: anyone can read them. An e-mail and an address are not put there.

## Rights of methods

The interceptor from the [overview](overview.en.md) compares the name of the service with the list. Two properties matter:

- A method that is not in the list is **closed**. A new method without rights does not work, and this is noticed in tests and not after a break-in.
- The codes differ: `Unauthenticated` means that we do not know who it is; `PermissionDenied` that we know and it is not allowed.

## A change without a restart

A certificate lives for hours, a program for weeks:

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

`GetCertificate` is asked at every new connection. Old connections live with the old one. On the client `GetClientCertificate` does the same. Renew at half of the lifetime: there is a reserve for a failure of the authority. If issuing failed, keep the previous one and raise an alarm.

Changing the **authority** is harder: first everyone trusts both, then certificates are issued by the new one, then the old one is removed.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| a check only at the gateway | anyone inside is almighty | in every service |
| a token for a day | once stolen, it works for a day | 5–15 minutes and a refresh |
| a token in the log | a leak | hide the header `Authorization` |
| secrets in variables without a change | cannot be revoked | a store and a lifetime |
| `==` for signatures | guessing by time | `hmac.Equal` |

## Related materials

- [gRPC](../02-grpc/overview.en.md)
- [Testing](../10-testing/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)
- [Security of microservices](../../../microservices/modules/10-security/overview.en.md)

## Sources

- [golang-jwt: parser options](https://pkg.go.dev/github.com/golang-jwt/jwt/v5#ParserOption)
- [RFC 8725: JWT Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
- [OWASP: Microservices security](https://cheatsheetseries.owasp.org/cheatsheets/Microservices_Security_Cheat_Sheet.html)
