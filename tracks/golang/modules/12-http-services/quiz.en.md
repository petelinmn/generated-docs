---
title: "Quiz: 12 · HTTP services"
lang: en
track: golang
kind: module
doc: quiz
slug: 12-http-services
part: 2
tags: [golang, http, rest-api, middleware, graceful-shutdown]
versions: "Go 1.27; net/http"
status: draft
updated: 2026-12-07
---

# Quiz: 12 · HTTP services

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 To read the `{id}` parameter:

- A) `mux.Vars(r)`
- B) `r.PathValue("id")`
- C) `r.Query("id")`
- D) `r.Param["id"]`

<details><summary>Answer</summary>

**B.** A standard method.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `w.WriteHeader(201)` after `w.Write(...)`:

- A) Panics
- B) Sends a second response
- C) Does not change the status
- D) Changes it to 201

<details><summary>Answer</summary>

**C.** Status 200 was already sent.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `http.DefaultClient` and timeouts:

- A) 30 seconds
- B) 1 minute
- C) Depends on the OS and is always short
- D) None is set

<details><summary>Answer</summary>

**D.** Set your own.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 With `chain(mux, A, B)` a request passes:

- A) A, then B, then mux
- B) B, A, mux
- C) mux, A, B
- D) Only A

<details><summary>Answer</summary>

**A.** The first is outermost.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 During `Shutdown` an active request:

- A) Is restarted
- B) Is allowed to finish
- C) Is cut off
- D) Gets 503

<details><summary>Answer</summary>

**B.** The wait is bounded by the context.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 After `Shutdown`, `Serve` returns:

- A) `io.EOF`
- B) `context.Canceled`
- C) `http.ErrServerClosed`
- D) `nil`

<details><summary>Answer</summary>

**C.** This "error" is expected.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The client disconnected. The handler:

- A) Is killed
- B) Gets a panic
- C) Cannot know
- D) Learns via `r.Context().Done()`

<details><summary>Answer</summary>

**D.** Cancellation is cooperative.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 To limit the request body size:

- A) `http.MaxBytesReader`
- B) `Server.WriteTimeout`
- C) `r.ContentLength = 100`
- D) `io.ReadAll`

<details><summary>Answer</summary>

**A.** The length header cannot be trusted.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Two handlers access a shared `map`:

- A) `ServeMux` protects it
- B) Synchronization is needed
- C) The server serializes requests
- D) Safe for `GET` and `POST`

<details><summary>Answer</summary>

**B.** Requests run in parallel.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Importing `net/http/pprof` with `DefaultServeMux` on a public server:

- A) Speeds the server up
- B) Does not compile
- C) Exposes debug endpoints
- D) Does nothing

<details><summary>Answer</summary>

**C.** The package registers routes itself.
→ [Expert theory](expert.en.md)

</details>
