---
title: "Security: expert theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: expert
slug: 08-security
part: 2
tags: [grpc, tls, mtls, authentication, authorization]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Security: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## ALPN and HTTP/2

With TLS the client and server agree on HTTP/2 through ALPN, so HTTP/1.1 and HTTP/2 can live on one port.

## Checking a certificate

The chain of trust, validity period, name (SAN) and purpose must be checked. A callback that always returns `true` switches off protection from interception. In the example trust is set explicitly with `CustomRootTrust`.

## Where TLS ends

If a proxy or a service mesh terminates TLS, the application sees open traffic and learns about the client only from proxy headers; they can be trusted only when direct access past the proxy is closed.

## Reference

| Setting | Purpose |
|---|---|
| `UseHttps` | TLS in Kestrel |
| `ClientCertificateMode` | require a client certificate |
| `SslOptions.ClientCertificates` | the client certificate |
| `ChannelCredentials.SecureSsl` | a protected channel |
| `CallCredentials` | a token per call |
| `grpc.ssl_server_credentials` / `ssl_channel_credentials` | TLS in Python |

## Gotchas

### Gotcha 1. `ServerCertificateCustomValidationCallback => true`

Any intermediary can pretend to be the server.

### Gotcha 2. Authentication without authorization

An identified user can still read someone else's order: check the owner.

### Gotcha 3. A token in a log or URL

It is enough to act on behalf of the user.

## Code review checklist

- [ ] TLS everywhere except local development
- [ ] Certificate checking is not switched off
- [ ] Rights are checked for each method and object
- [ ] Secrets and keys are outside the repository
- [ ] Certificates are rotated
- [ ] Tokens are not logged

## Code review example 1: An access check

Bad:

```csharp
var handler = new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = (_, _, _, _) => true   // "temporary"
};

public override Task<OrderReply> GetOrder(OrderRequest request, ServerCallContext context) =>
    repository.Find(request.OrderId);
```

Reviewer's notes: certificate checking is switched off; the method does not check who calls and whose order it is.

Better: trust your certificate authority explicitly (as in the example of this module), add `[Authorize]` and compare the owner:

```csharp
var user = context.GetHttpContext().User.FindFirst("sub")?.Value;
var order = await repository.FindAsync(request.OrderId);
if (order is null || order.OwnerId != user)
    throw new RpcException(new Status(StatusCode.NotFound, "order not found"));
```

The fragment was not run.

## Interview questions

**1. What does TLS give?**

<details><summary>Answer</summary>

Encryption, integrity and checking of the server.

</details>

**2. What does mTLS add?**

<details><summary>Answer</summary>

Checking the client by a certificate.

</details>

**3. Where is a token sent?**

<details><summary>Answer</summary>

In the `authorization` metadata.

</details>

**4. `Unauthenticated` against `PermissionDenied`?**

<details><summary>Answer</summary>

Not identified against no rights.

</details>

**5. Trick: is mTLS enough for user rights?**

<details><summary>Answer</summary>

No, it identifies a service.

</details>

**6. What is ALPN?**

<details><summary>Answer</summary>

Protocol negotiation during TLS.

</details>

**7. Why is `return true` dangerous?**

<details><summary>Answer</summary>

It switches off server checking.

</details>

**8. What is SAN?**

<details><summary>Answer</summary>

The names a certificate is issued for.

</details>

**9. Why rotate?**

<details><summary>Answer</summary>

To limit the effect of a leak and not let a certificate expire suddenly.

</details>

**10. Where to check the owner of an object?**

<details><summary>Answer</summary>

In the method, after authentication.

</details>

## Cheat sheet

```text
TLS always; mTLS between services; token per call for the user
never accept any certificate
authorize per method and per object
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [gRPC: Authentication](https://grpc.io/docs/guides/auth/)
- [Security considerations in gRPC for ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/security)
- [Authentication and authorization in gRPC for ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/authn-and-authz)
- [Certificate authentication in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/certauth)
