---
title: "Quiz: Kestrel and protocols"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 16-kestrel-and-protocols
part: 3
tags: [aspnet-core, kestrel, http2, http3, reverse-proxy]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Kestrel and protocols

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level of the question: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is Kestrel?

<details><summary>Answer</summary>

The built-in web server. → [Basics](basics.en.md)

</details>

## 2. 🟢 Which address do you listen on in a container?

- A) `localhost`
- B) all interfaces
- C) none

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 3. 🟢 How do you create a development certificate?

<details><summary>Answer</summary>

`dotnet dev-certs https`. → [Basics](basics.en.md)

</details>

## 4. 🟡 Which protocol is used without TLS with the default setup?

<details><summary>Answer</summary>

HTTP/1.1. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 What is returned for a body larger than the limit?

<details><summary>Answer</summary>

`413`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug

```csharp
app.UseHttpsRedirection();
app.UseForwardedHeaders();
```

<details><summary>Answer</summary>

The redirect runs before the scheme is restored: behind a proxy you get a loop. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does HTTP/3 work over?

<details><summary>Answer</summary>

QUIC (UDP). → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Whose `X-Forwarded-*` is trusted by default?

<details><summary>Answer</summary>

Loopback. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 What do empty `KnownProxies` and `KnownIPNetworks` mean?

<details><summary>Answer</summary>

Trust everyone. → [Expert](expert.en.md)

</details>

## 10. 🔴 The default limit of HTTP/2 streams per connection?

<details><summary>Answer</summary>

100. → [Expert](expert.en.md)

</details>

## 11. 🔴 Why `RequestHeadersTimeout`?

<details><summary>Answer</summary>

Not to hold a connection while a client sends headers forever. → [Expert](expert.en.md)

</details>
