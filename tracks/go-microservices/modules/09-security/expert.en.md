---
title: "09 · Security: expert"
lang: en
track: go-microservices
kind: module
doc: expert
slug: 09-security
part: 3
tags: [go, microservices, security, mtls, jwt, authorization, zero-trust]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 09 · Security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## Who acts and on whose behalf

The warehouse knows that orders called. But for which customer? Two proofs go together: the certificate is about the service, the token is about the customer.

```go
package main

import (
	"context"
	"fmt"

	"google.golang.org/grpc/metadata"
)

type Actor struct{ Service, Customer string }

// OnBehalf: the service proves itself by its certificate and passes the customer's token further.
func OnBehalf(ctx context.Context, token string) context.Context {
	return metadata.AppendToOutgoingContext(ctx, "authorization", "Bearer "+token)
}

func actorOf(ctx context.Context, peer string, verify func(token string) (customer string, ok bool)) (Actor, error) {
	actor := Actor{Service: peer}
	md, _ := metadata.FromIncomingContext(ctx)
	values := md.Get("authorization")
	if len(values) == 0 {
		return actor, nil // the service acts for itself
	}
	const prefix = "Bearer "
	if len(values[0]) < len(prefix) || values[0][:len(prefix)] != prefix {
		return Actor{}, fmt.Errorf("unknown scheme")
	}
	customer, ok := verify(values[0][len(prefix):])
	if !ok {
		return Actor{}, fmt.Errorf("the token is not valid")
	}
	actor.Customer = customer
	return actor, nil
}

func main() {
	verify := func(token string) (string, bool) { return "customer-7", token == "good" }
	receive := func(out context.Context) context.Context { // the network between the services
		md, _ := metadata.FromOutgoingContext(out)
		return metadata.NewIncomingContext(context.Background(), md)
	}
	for _, token := range []string{"good", "forged"} {
		actor, err := actorOf(receive(OnBehalf(context.Background(), token)), "orders", verify)
		fmt.Printf("%+v %v\n", actor, err)
	}
	actor, err := actorOf(receive(context.Background()), "reports", verify)
	fmt.Printf("%+v %v\n", actor, err)
}
```

```text
{Service:orders Customer:customer-7} <nil>
{Service: Customer:} the token is not valid
{Service:reports Customer:} <nil>
```

If the token is forged, the whole request is refused and not lowered to "the service for itself": otherwise a bad token gives **more** rights than a good one.

Simply passing a customer number in a field of the request means giving orders the right to act on behalf of anyone. Whoever breaks into them gets everybody.

| Way | What the warehouse sees | Danger |
|---|---|---|
| a number in a field | the word of orders | full trust |
| the original token further | a proof | the token fits other services too |
| a token exchange (RFC 8693) | a token for the warehouse itself | an extra call |
| a signed internal token from the gateway | a proof, a short lifetime | the gateway's key |

In a queue a token does not fit: it expires by the time of handling. The customer number is written into the message, and the right is checked **before** writing; forging a message is prevented by access to the broker with certificates.

## Someone else's order

The most frequent hole in an API is not the signature but a forgotten question "is it yours?" (**BOLA**):

```go
package main

import (
	"errors"
	"fmt"
)

type Order struct {
	Number   int
	Customer string
}

var ErrNotFound = errors.New("order not found")

// FindOrder checks the owner: a valid token is not yet a right to any order.
func FindOrder(orders map[int]Order, number int, customer string) (Order, error) {
	order, ok := orders[number]
	if !ok || order.Customer != customer {
		return Order{}, ErrNotFound // the same answer: do not reveal that the order exists
	}
	return order, nil
}

func main() {
	orders := map[int]Order{1001: {1001, "customer-7"}, 1002: {1002, "customer-8"}}
	fmt.Println(FindOrder(orders, 1001, "customer-7"))
	fmt.Println(FindOrder(orders, 1002, "customer-7"))
	fmt.Println(FindOrder(orders, 1003, "customer-7"))
}
```

```text
{1001 customer-7} <nil>
{0 } order not found
{0 } order not found
```

The check is in one place, next to reading, and better right in the query: `WHERE id = $1 AND customer = $2`.

## What else to close

| Threat | Answer |
|---|---|
| a request to an address from a user (SSRF) | a list of allowed addresses; check the IP when connecting (`net.Dialer.Control`) |
| a huge body | `http.MaxBytesReader` |
| a vulnerable library | `govulncheck ./...` in CI |
| a replaced image | a signature (cosign), a digest instead of a tag |
| extra rights in the database | a role of its own for every service |
| going outside | network policies: only the needed addresses |

## An audit log

Separate from the ordinary one: who (a service and a customer), what, with what, when, whether it was allowed. Refusals are written too: a burst of `PermissionDenied` from one service is a sign of a break-in.

## Gotchas

- **A proxy terminates TLS:** the service sees the proxy's certificate. The name is passed in a header that is trusted only from the proxy, and one sent from outside is removed.
- **`r.TLS.PeerCertificates` is not verified** if `ClientAuth` is weaker than `RequireAndVerify…`; what is verified is in `VerifiedChains`.
- **A long gRPC connection** outlives the certificate: the check was at opening. Limit `MaxConnectionAge`.
- **Clocks:** a difference of a minute breaks fresh tokens. `jwt.WithLeeway(30*time.Second)`.
- **A JWT cannot be revoked** before it expires: a short life or a list of revoked ones.

## Interview questions

<details>
<summary>How does mTLS differ from TLS?</summary>


The client shows a certificate too.


</details>

<details>
<summary>There is mTLS. Is authorization needed?</summary>


Yes: it answers "who" and not "what is allowed".


</details>

<details>
<summary>How does 401 differ from 403?</summary>


We do not know who it is; we know, but it is not allowed.


</details>

<details>
<summary>Why check `aud`?</summary>


So that a token for one service does not open another.


</details>

<details>
<summary>What is the `alg: none` attack?</summary>


A token without a signature accepted by a server that trusts the field `alg`.


</details>

<details>
<summary>How to revoke a JWT?</summary>


A short lifetime, a list of revoked ones or a change of the key.


</details>

<details>
<summary>How to change a certificate without downtime?</summary>


`GetCertificate` and renewing in advance.


</details>

<details>
<summary>What is BOLA?</summary>


Access to someone else's object by its number because the owner is not checked.


</details>

<details>
<summary>Why is the answer for someone else's order 404?</summary>


Not to tell that it exists.


</details>

<details>
<summary>May the header `X-User-Id` be trusted?</summary>


Only if a trusted proxy sets it and the connection with it is verified.


</details>

## Code review checklist

- The client certificate is verified and not only required.
- There is no `InsecureSkipVerify`.
- A new method is added to the list of rights.
- The algorithm, issuer, audience and expiry of a token are checked.
- The owner of every object is checked.
- Secrets and tokens do not get into the log and the repository.

## Related materials

- [gRPC](../02-grpc/overview.en.md)
- [Testing](../10-testing/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)
- [Security of microservices](../../../microservices/modules/10-security/overview.en.md)

## Sources

- [OWASP API Security: BOLA](https://owasp.org/API-Security/editions/2023/en/0xa1-broken-object-level-authorization/)
- [RFC 8693: Token Exchange](https://www.rfc-editor.org/rfc/rfc8693)
- [govulncheck](https://go.dev/doc/security/vuln/)
