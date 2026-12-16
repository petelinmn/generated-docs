---
title: "Errors and deadlines: expert theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: expert
slug: 05-errors-and-deadlines
part: 1
tags: [grpc, status-codes, deadline, cancellation, error-handling]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Errors and deadlines: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## How a status travels

The code and message go in the `grpc-status` and `grpc-message` trailers, details in the binary `grpc-status-details-bin` trailer. A deadline is sent in the `grpc-timeout` header: a duration rather than an absolute time, so clock differences do not matter.

## Cancellation does not roll back

A cancellation only says that the result is no longer needed. A database write already done stays, and a client with `DeadlineExceeded` does not know whether the operation ran.

## Reference

| Code | When |
|---|---|
| `InvalidArgument` | a bad request regardless of state |
| `FailedPrecondition` | the state does not allow it; repeating unchanged is useless |
| `NotFound` / `AlreadyExists` | no object / already there |
| `Unauthenticated` / `PermissionDenied` | who are you / you may not |
| `ResourceExhausted` | quota, limit, message size |
| `Unavailable` | temporarily unavailable, may be retried |
| `DeadlineExceeded` | the time ran out |
| `Cancelled` | cancelled by the caller |
| `Aborted` | a conflict, repeat the whole operation |
| `Internal`, `Unknown` | a defect or an unknown error |
| `Unimplemented` | no such method |

## Gotchas

### Gotcha 1. No deadline by default

Without it a call can wait forever.

### Gotcha 2. `DeadlineExceeded` is not "not done"

The operation may have completed; a retry must be idempotent.

### Gotcha 3. `EnableDetailedErrors` in production

The exception text goes to the client.

## Code review checklist

- [ ] Every call has a deadline
- [ ] Codes are chosen by meaning
- [ ] Internal details do not go to the client
- [ ] The server passes the cancellation token on
- [ ] Repeatable operations are idempotent
- [ ] The client handles `RpcException` by codes

## Interview questions

**1. What is a deadline?**

<details><summary>Answer</summary>

The moment after which the result is not needed.

</details>

**2. How does it differ from a timeout?**

<details><summary>Answer</summary>

A deadline is an absolute limit for the whole chain; the remainder travels over the network.

</details>

**3. What does an unhandled exception become?**

<details><summary>Answer</summary>

`Unknown`.

</details>

**4. `InvalidArgument` against `FailedPrecondition`?**

<details><summary>Answer</summary>

A bad request against an unsuitable state.

</details>

**5. When to retry?**

<details><summary>Answer</summary>

Usually `Unavailable`, if the operation is idempotent.

</details>

**6. How does the server learn about a cancellation?**

<details><summary>Answer</summary>

`context.CancellationToken`.

</details>

**7. Trick: does a cancellation roll changes back?**

<details><summary>Answer</summary>

No.

</details>

**8. Where are error details?**

<details><summary>Answer</summary>

`grpc-status-details-bin`.

</details>

**9. How does `Unauthenticated` differ from `PermissionDenied`?**

<details><summary>Answer</summary>

Not identified against no rights.

</details>

**10. What to return when a request limit is exceeded?**

<details><summary>Answer</summary>

`ResourceExhausted`.

</details>

## Cheat sheet

```text
throw new RpcException(new Status(StatusCode.X, "..."))
deadline on every call; pass CancellationToken down
DeadlineExceeded != not executed
rich errors: google.rpc.Status (Grpc.StatusProto)
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [gRPC: Status codes](https://grpc.io/docs/guides/status-codes/)
- [gRPC: Error handling](https://grpc.io/docs/guides/error/)
- [gRPC: Deadlines](https://grpc.io/docs/guides/deadlines/)
- [Error handling with gRPC on .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/error-handling)
- [Deadlines and cancellation in .NET](https://learn.microsoft.com/en-us/aspnet/core/grpc/deadlines-cancellation)
