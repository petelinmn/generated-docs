---
title: "Exercises: security"
lang: en
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 08-security
part: 2
tags: [grpc, tls, mtls, authentication, authorization]
status: draft
updated: 2026-12-16
---

# Exercises: security

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Rights

Return `PermissionDenied` if the caller is not `orders-service`.

<details><summary>Hint</summary>

Check `Subject`.

</details>

<details><summary>Solution</summary>

```csharp
if (context.GetHttpContext().Connection.ClientCertificate!.Subject != "CN=orders-service")
    throw new RpcException(new Status(StatusCode.PermissionDenied, "not allowed"));
```

</details>

## 2. A second client

What happens with a certificate issued by another authority?

<details><summary>Hint</summary>

Who checks it?

</details>

<details><summary>Solution</summary>

The `IssuedBy` check on the server returns `false`, the TLS connection fails: the client gets `Unavailable`.

</details>

## 3. Secrets

Where to keep the server key in Kubernetes?

<details><summary>Hint</summary>

Not in the image.

</details>

<details><summary>Solution</summary>

In a Secret (or an external store) with limited access and rotation.

</details>
