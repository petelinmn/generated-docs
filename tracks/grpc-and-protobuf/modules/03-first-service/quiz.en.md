---
title: "Quiz: the first service"
lang: en
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 03-first-service
part: 1
tags: [grpc, unary, csharp, python, code-generation]
status: draft
updated: 2026-12-16
---

# Quiz: the first service

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What switches generation on in a .NET project?

- A) Running `dotnet new` by hand
- B) The `appsettings.json` file
- C) The `Protobuf` item
- D) An attribute on a class

<details><summary>Answer</summary>

**C.** Generation runs at build time.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which class does a service inherit?

- A) `Greeter.GreeterClient`
- B) `ControllerBase`
- C) `HelloRequest`
- D) `Greeter.GreeterBase`

<details><summary>Answer</summary>

**D.** The base class is generated.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What did the Python client print?

- A) `python client: Hello, Python`
- B) `C# client: Hello, C#`
- C) A language error
- D) Nothing

<details><summary>Answer</summary>

**A.** The contract is common.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How to connect a service to the pipeline?

- A) `AddMvc()`
- B) `MapGrpcService<T>()`
- C) `MapControllers()`
- D) `UseStaticFiles()`

<details><summary>Answer</summary>

**B.** The route is by the service name.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What to do with a channel?

- A) Close it after each message
- B) Send it over the network
- C) Reuse it
- D) Create one per call

<details><summary>Answer</summary>

**C.** A connection is expensive.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does a method that is not overridden answer?

- A) `OK` with an empty body
- B) `NotFound`
- C) The process crashes
- D) `Unimplemented`

<details><summary>Answer</summary>

**D.** The base class does so.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which files does protoc create for Python?

- A) `greet_pb2.py` and `greet_pb2_grpc.py`
- B) `greet.py`
- C) `greet.cs`
- D) `greet.json`

<details><summary>Answer</summary>

**A.** Messages and service separately.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 When is HTTP/2 without TLS acceptable?

- A) Only for streams
- B) Locally or behind a trusted proxy
- C) Always on the internet
- D) It never works

<details><summary>Answer</summary>

**B.** The data is not protected.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is a blocking `SayHello` bad in a web application?

- A) It sends no deadline
- B) It switches TLS off
- C) It occupies a pool thread
- D) It does not support strings

<details><summary>Answer</summary>

**C.** Use `Async`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What limits a synchronous Python server?

- A) The number of fields
- B) The length of the service name
- C) The JSON version
- D) The thread pool size

<details><summary>Answer</summary>

**D.** A handler occupies a thread.
→ [Expert](expert.en.md)

</details>
