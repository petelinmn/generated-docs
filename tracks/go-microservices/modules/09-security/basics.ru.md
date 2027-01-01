---
title: "09 · Безопасность: базовая теория"
lang: ru
track: go-microservices
kind: module
doc: basics
slug: 09-security
part: 3
tags: [go, microservices, security, mtls, jwt, authorization, zero-trust]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 09 · Безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [сертификаты](../../../cryptography/modules/08-pki-and-certificates/overview.ru.md), [вход и права в Go](../../../go-web/modules/06-authentication/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Сервис отзывов взломали через старую библиотеку. Он стоит в той же сети, что склад и банк, а те отвечают любому, кто дозвонился. Теперь чужой человек резервирует товар и возвращает деньги. К концу модуля читатель умеет:

- включить взаимную проверку сертификатов;
- узнать имя вызвавшего сервиса;
- отказать тому, кому нельзя.

## Модель: пропуск с фотографией

В обычном здании охранник стоит у входа: вошёл — ходи где хочешь. В здании с **нулевым доверием** (zero trust) пропуск проверяют у каждой двери. Пропуск выдаёт одно бюро, подделать его нельзя, он действует недолго.

| В здании | В программе |
|---|---|
| бюро пропусков | центр сертификации (CA) |
| пропуск | сертификат с именем сервиса |
| проверка у двери | TLS с двух сторон, **mTLS** |
| список «кому можно в архив» | права методов |

Обычный TLS проверяет только сервер. В mTLS пропуск показывают оба.

```mermaid
sequenceDiagram
  participant O as заказы
  participant S as склад
  O->>S: соединение
  S->>O: мой сертификат
  O->>S: мой сертификат
  Note over O,S: каждый проверил подпись общего центра
  O->>S: зарезервируй сенчу
```

## Подготовка

Сертификаты для урока выпускает маленький центр. Сохраните файл рядом с `main.go`:

`certs.go`:

```go
package main

import (
	"crypto/ecdsa"
	"crypto/elliptic"
	"crypto/rand"
	"crypto/tls"
	"crypto/x509"
	"crypto/x509/pkix"
	"math/big"
	"net"
	"net/url"
	"time"
)

// Authority is a certificate authority for the lesson. In production it is cert-manager or SPIRE.
type Authority struct {
	cert *x509.Certificate
	key  *ecdsa.PrivateKey
}

func NewAuthority(name string) (*Authority, error) {
	key, err := ecdsa.GenerateKey(elliptic.P256(), rand.Reader)
	if err != nil {
		return nil, err
	}
	template := &x509.Certificate{
		SerialNumber: big.NewInt(1), Subject: pkix.Name{CommonName: name},
		NotBefore: time.Now().Add(-time.Minute), NotAfter: time.Now().Add(24 * time.Hour),
		IsCA: true, BasicConstraintsValid: true, KeyUsage: x509.KeyUsageCertSign,
	}
	der, err := x509.CreateCertificate(rand.Reader, template, template, key.Public(), key)
	if err != nil {
		return nil, err
	}
	cert, err := x509.ParseCertificate(der)
	return &Authority{cert, key}, err
}

func (a *Authority) Pool() *x509.CertPool {
	pool := x509.NewCertPool()
	pool.AddCert(a.cert)
	return pool
}

// Issue gives a service a certificate with its name, for example spiffe://shop/orders.
func (a *Authority) Issue(service string, lifetime time.Duration) (tls.Certificate, error) {
	key, err := ecdsa.GenerateKey(elliptic.P256(), rand.Reader)
	if err != nil {
		return tls.Certificate{}, err
	}
	serial, _ := rand.Int(rand.Reader, big.NewInt(1<<62))
	template := &x509.Certificate{
		SerialNumber: serial,
		NotBefore:    time.Now().Add(-time.Minute), NotAfter: time.Now().Add(lifetime),
		KeyUsage:    x509.KeyUsageDigitalSignature,
		ExtKeyUsage: []x509.ExtKeyUsage{x509.ExtKeyUsageServerAuth, x509.ExtKeyUsageClientAuth},
		URIs:        []*url.URL{{Scheme: "spiffe", Host: "shop", Path: "/" + service}},
		IPAddresses: []net.IP{net.IPv4(127, 0, 0, 1)},
	}
	der, err := x509.CreateCertificate(rand.Reader, template, a.cert, key.Public(), a.key)
	return tls.Certificate{Certificate: [][]byte{der}, PrivateKey: key}, err
}
```

Имя сервиса записано адресом `spiffe://shop/orders`: так принято в стандарте SPIFFE. В рабочей среде этот файл не нужен, выпуском занимаются cert-manager, SPIRE или сетка сервисов.

## Взаимная проверка

`main.go`:

```go
package main

import (
	"crypto/tls"
	"fmt"
	"io"
	"log"
	"net"
	"net/http"
	"strings"
	"time"
)

func callerOf(r *http.Request) string { // the name is proved by the certificate
	for _, uri := range r.TLS.PeerCertificates[0].URIs {
		if uri.Scheme == "spiffe" && uri.Host == "shop" {
			return strings.TrimPrefix(uri.Path, "/")
		}
	}
	return ""
}

func main() {
	authority, err := NewAuthority("shop")
	if err != nil {
		log.Fatal(err)
	}
	stockCert, _ := authority.Issue("stock", time.Hour)
	listener, err := tls.Listen("tcp", "127.0.0.1:0", &tls.Config{
		Certificates: []tls.Certificate{stockCert},
		ClientAuth:   tls.RequireAndVerifyClientCert, // both sides show a certificate
		ClientCAs:    authority.Pool(),
		MinVersion:   tls.VersionTLS13,
	})
	if err != nil {
		log.Fatal(err)
	}
	server := &http.Server{ErrorLog: log.New(io.Discard, "", 0), Handler: http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if caller := callerOf(r); caller != "orders" {
			http.Error(w, caller+" may not reserve goods", http.StatusForbidden)
			return
		}
		fmt.Fprintln(w, "reserved")
	})}
	go server.Serve(listener)
	defer server.Close()

	call := func(who string, certs ...tls.Certificate) {
		client := http.Client{Timeout: time.Second, Transport: &http.Transport{TLSClientConfig: &tls.Config{
			RootCAs: authority.Pool(), Certificates: certs,
		}}}
		resp, err := client.Get("https://" + listener.Addr().String())
		if err != nil {
			if _, ok := err.(net.Error); ok {
				err = fmt.Errorf("%s", err.Error()[strings.LastIndex(err.Error(), ": ")+2:])
			}
			fmt.Printf("%s: %v\n", who, err)
			return
		}
		defer resp.Body.Close()
		body, _ := io.ReadAll(resp.Body)
		fmt.Printf("%s: %d %s", who, resp.StatusCode, body)
	}
	ordersCert, _ := authority.Issue("orders", time.Hour)
	reviewsCert, _ := authority.Issue("reviews", time.Hour)
	stranger, _ := NewAuthority("stranger")
	forged, _ := stranger.Issue("orders", time.Hour)

	call("orders", ordersCert)
	call("reviews", reviewsCert)
	call("no certificate")
	call("another authority", forged)
}
```

```text
orders: 200 reserved
reviews: 403 reviews may not reserve goods
no certificate: certificate required
another authority: certificate required
```

1. Заказы показали сертификат, имя `orders` есть в правах — товар зарезервирован.
2. Отзывы доказали, кто они, но им нельзя: 403. Взломанные отзывы товара не получат.
3. Без сертификата соединение не состоялось: до нашего кода дело не дошло.
4. Чужой центр подписал сертификат с именем `orders` — не помогло. Клиент Go увидел, что сервер такого центра не знает, и не стал его показывать, поэтому ошибка та же.

Главная строка — `RequireAndVerifyClientCert`. Похожая `RequireAnyClientCert` проверяет лишь то, что сертификат **есть**, и примет подделку.

Клиент тоже проверяет сервер: `RootCAs` и имя. `InsecureSkipVerify: true` отменяет всё: кто угодно назовётся складом.

Для gRPC: `grpc.Creds(credentials.NewTLS(config))` на сервере и `grpc.WithTransportCredentials` на клиенте.

## Когда использовать

| Способ | Плюс | Минус |
|---|---|---|
| mTLS в коде | ничего лишнего | сертификаты раздаёте сами |
| [сетка сервисов](../../../microservices/modules/14-sidecar-and-service-mesh/overview.ru.md) | код не меняется | ещё одна система |
| токен сервиса (OAuth client credentials) | проходит через прокси | украденный токен работает до срока |
| общий пароль | просто | один на всех, не понять, кто вызвал |

**Не подходит:** mTLS для покупателей в браузере — им вход и токен.

## Попробуйте сами

<details>
<summary>Замените `RequireAndVerifyClientCert` на `RequireAnyClientCert`.</summary>


Проверка подписи исчезнет: имя в сертификате больше ничего не доказывает.


</details>

<details>
<summary>Выпустите сертификат на минус час: `Issue("orders", -time.Hour)`.</summary>


Сервер его не примет: срок вышел.


</details>

## Ошибки новичка

- ❌ «Сеть внутренняя, проверять незачем» → ✅ проверять каждый вызов.
- ❌ `InsecureSkipVerify` «на время» → ✅ свой центр в `RootCAs`.
- ❌ Имя сервиса в заголовке `X-Service` → ✅ только из сертификата.
- ❌ Ключи в репозитории → ✅ файлом или из хранилища секретов.

## Итоги

- mTLS доказывает имена обеих сторон.
- Имя без списка прав ничего не защищает.
- Центр сертификации в рабочей среде — готовый.

**Дальше:** как убедиться, что всё это не сломает следующая правка, — [модуль 10](../10-testing/overview.ru.md). Токены покупателей — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [gRPC](../02-grpc/overview.ru.md)
- [Тестирование](../10-testing/overview.ru.md)
- [Вход и права](../../../identity/overview.ru.md)
- [Безопасность микросервисов](../../../microservices/modules/10-security/overview.ru.md)

## Источники

- [crypto/tls](https://pkg.go.dev/crypto/tls)
- [SPIFFE: concepts](https://spiffe.io/docs/latest/spiffe-about/spiffe-concepts/)
- [gRPC-Go: authentication](https://grpc.io/docs/guides/auth/)
