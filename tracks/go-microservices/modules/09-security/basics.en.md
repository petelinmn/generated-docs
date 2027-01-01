---
title: "09 · Security: basics"
lang: en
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

# 09 · Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [certificates](../../../cryptography/modules/08-pki-and-certificates/overview.en.md), [login and rights in Go](../../../go-web/modules/06-authentication/overview.en.md) · **Time:** ~50 min

## What this module is about

The reviews service was broken into through an old library. It stands in the same network as the warehouse and the bank, and they answer anyone who got through. Now a stranger reserves goods and returns money. By the end of the module the reader can:

- turn on a mutual check of certificates;
- learn the name of the calling service;
- refuse the one who may not.

## Model: a pass with a photo

In an ordinary building a guard stands at the entrance: once in, walk where you like. In a building with **zero trust** the pass is checked at every door. One bureau issues passes, they cannot be forged and are valid for a short time.

| In the building | In a program |
|---|---|
| the pass bureau | a certificate authority (CA) |
| a pass | a certificate with the name of a service |
| a check at a door | TLS from both sides, **mTLS** |
| the list "who may enter the archive" | rights of methods |

Ordinary TLS checks only the server. In mTLS both show a pass.

```mermaid
sequenceDiagram
  participant O as orders
  participant S as warehouse
  O->>S: a connection
  S->>O: my certificate
  O->>S: my certificate
  Note over O,S: each checked the signature of the common authority
  O->>S: reserve sencha
```

## Preparation

Certificates for the lesson are issued by a small authority. Save the file next to `main.go`:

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

The name of a service is written as an address `spiffe://shop/orders`: this is the custom of the SPIFFE standard. In production this file is not needed, issuing is done by cert-manager, SPIRE or a service mesh.

## A mutual check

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

1. Orders showed a certificate, the name `orders` is in the rights, and the goods are reserved.
2. Reviews proved who they are, but they may not: 403. Broken-into reviews do not get the goods.
3. Without a certificate the connection did not happen: it never came to our code.
4. Another authority signed a certificate with the name `orders`, and it did not help. The Go client saw that the server does not know such an authority and did not show it, so the error is the same.

The main line is `RequireAndVerifyClientCert`. The similar `RequireAnyClientCert` checks only that there **is** a certificate and accepts a forgery.

The client checks the server too: `RootCAs` and the name. `InsecureSkipVerify: true` cancels everything: anyone can call themselves the warehouse.

For gRPC: `grpc.Creds(credentials.NewTLS(config))` on the server and `grpc.WithTransportCredentials` on the client.

## When to use

| Way | Plus | Minus |
|---|---|---|
| mTLS in the code | nothing extra | you distribute certificates yourself |
| a [service mesh](../../../microservices/modules/14-sidecar-and-service-mesh/overview.en.md) | the code does not change | one more system |
| a service token (OAuth client credentials) | passes through a proxy | a stolen token works until it expires |
| a common password | simple | one for all, unclear who called |

**Does not fit:** mTLS for customers in a browser: they get a login and a token.

## Try it yourself

<details>
<summary>Replace `RequireAndVerifyClientCert` with `RequireAnyClientCert`.</summary>


The check of the signature disappears: the name in the certificate proves nothing any more.


</details>

<details>
<summary>Issue a certificate for minus an hour: `Issue("orders", -time.Hour)`.</summary>


The server does not accept it: it has expired.


</details>

## Beginner mistakes

- ❌ "The network is internal, there is nothing to check" → ✅ check every call.
- ❌ `InsecureSkipVerify` "for a while" → ✅ your own authority in `RootCAs`.
- ❌ The name of a service in the header `X-Service` → ✅ only from the certificate.
- ❌ Keys in the repository → ✅ as a file or from a secret store.

## Summary

- mTLS proves the names of both sides.
- A name without a list of rights protects nothing.
- The certificate authority in production is a ready one.

**Next:** how to make sure that the next change does not break all this is in [module 10](../10-testing/overview.en.md). Customers' tokens are in the [advanced theory](advanced.en.md).

## Related materials

- [gRPC](../02-grpc/overview.en.md)
- [Testing](../10-testing/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)
- [Security of microservices](../../../microservices/modules/10-security/overview.en.md)

## Sources

- [crypto/tls](https://pkg.go.dev/crypto/tls)
- [SPIFFE: concepts](https://spiffe.io/docs/latest/spiffe-about/spiffe-concepts/)
- [gRPC-Go: authentication](https://grpc.io/docs/guides/auth/)
