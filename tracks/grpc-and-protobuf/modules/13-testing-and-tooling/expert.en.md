---
title: "Testing and tooling: expert theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: expert
slug: 13-testing-and-tooling
part: 3
tags: [grpc, testing, grpcurl, reflection, buf, lint]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35, grpcurl 1.9.3, buf 1.76"
status: draft
updated: 2026-12-16
---

# Testing and tooling: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## What to test where

| Level | What | How |
|---|---|---|
| unit | logic without gRPC | calling ordinary functions |
| service | statuses, metadata, deadlines | an in-process server |
| contract | schema compatibility | `buf breaking` |
| end to end | the deployed system | `grpcurl`, load tools |

## Tests in .NET

`WebApplicationFactory` starts the application in a test server; the channel is created with its handler: `new GrpcChannelOptions { HttpHandler = factory.Server.CreateHandler() }`. Service methods can also be called directly with your own `ServerCallContext`. These variants were not run here.

## Debugging

`GRPC_VERBOSITY=debug` in grpcio; `Grpc` logs in .NET; Wireshark can parse gRPC on an unencrypted channel.

## Reference

| Command | Action |
|---|---|
| `grpcurl -plaintext host list` | services |
| `grpcurl ... describe Name` | a description |
| `grpcurl -d '{...}' ... pkg.Svc/Method` | a call |
| `buf lint` | style |
| `buf breaking --against ...` | compatibility |
| `buf generate` | generation by `buf.gen.yaml` |

## Gotchas

### Gotcha 1. A test calls the method directly and all is "green"

Interceptors, limits and serialization are not checked.

### Gotcha 2. Tests without a timeout

A hanging call hangs the whole run.

### Gotcha 3. A fixed port in tests

Conflicts in parallel runs and in ranges excluded by the OS.

## Code review checklist

- [ ] There are tests through a real channel
- [ ] Error codes are checked
- [ ] Ports are free ones
- [ ] Calls have timeouts
- [ ] `buf lint` and `breaking` in CI
- [ ] Reflection is off where not needed

## Interview questions

**1. How to test a gRPC service?**

<details><summary>Answer</summary>

Start it in process and call with a client.

</details>

**2. What is reflection?**

<details><summary>Answer</summary>

A service giving out API descriptions.

</details>

**3. What is `grpcurl` for?**

<details><summary>Answer</summary>

Manual calls from the command line.

</details>

**4. What does `buf lint` do?**

<details><summary>Answer</summary>

Checks the schema style.

</details>

**5. And `buf breaking`?**

<details><summary>Answer</summary>

Finds incompatible changes.

</details>

**6. Trick: are unit tests of methods enough?**

<details><summary>Answer</summary>

No: transport behavior is not checked.

</details>

**7. How to check a deadline?**

<details><summary>Answer</summary>

A handler with a delay and a short timeout.

</details>

**8. Does an application's client need reflection?**

<details><summary>Answer</summary>

No, it is generated from `.proto`.

</details>

**9. What to do with the exit code of `buf`?**

<details><summary>Answer</summary>

Fail the build.

</details>

**10. How to test streaming?**

<details><summary>Answer</summary>

Read the whole stream and check order and completion.

</details>

## Cheat sheet

```text
test through a real channel on a free loopback port, with timeouts
grpcurl + reflection for manual calls
buf lint; buf breaking --against <previous>
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [grpcurl](https://github.com/fullstorydev/grpcurl)
- [gRPC: Reflection](https://grpc.io/docs/guides/reflection/)
- [Buf: lint](https://buf.build/docs/lint/overview/)
- [Buf: breaking change detection](https://buf.build/docs/breaking/overview/)
- [Test gRPC services in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/test-services)
