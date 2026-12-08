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
updated: 2026-12-08
---

# Quiz: 12 · HTTP services

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Pattern `"GET /users/{id}"`, request `DELETE /users/1`:

- A) 500
- B) 405
- C) 404
- D) 200

<details><summary>Answer</summary>

**B.** The path exists, the method does not.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 To read the `{id}` parameter:

- A) `r.Param["id"]`
- B) `mux.Vars(r)`
- C) `r.PathValue("id")`
- D) `r.Query("id")`

<details><summary>Answer</summary>

**C.** A standard method.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `w.WriteHeader(201)` after `w.Write(...)`:

- A) Changes it to 201
- B) Panics
- C) Sends a second response
- D) Does not change the status

<details><summary>Answer</summary>

**D.** Status 200 was already sent.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 `http.DefaultClient` and timeouts:

- A) None is set
- B) 30 seconds
- C) 1 minute
- D) Depends on the OS and is always short

<details><summary>Answer</summary>

**A.** Set your own.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 With `chain(mux, A, B)` a request passes:

- A) Only A
- B) A, then B, then mux
- C) B, A, mux
- D) mux, A, B

<details><summary>Answer</summary>

**B.** The first is outermost.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 During `Shutdown` an active request:

- A) Gets 503
- B) Is restarted
- C) Is allowed to finish
- D) Is cut off

<details><summary>Answer</summary>

**C.** The wait is bounded by the context.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 After `Shutdown`, `Serve` returns:

- A) `nil`
- B) `io.EOF`
- C) `context.Canceled`
- D) `http.ErrServerClosed`

<details><summary>Answer</summary>

**D.** This "error" is expected.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 The client disconnected. The handler:

- A) Learns via `r.Context().Done()`
- B) Is killed
- C) Gets a panic
- D) Cannot know

<details><summary>Answer</summary>

**A.** Cancellation is cooperative.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 To limit the request body size:

- A) `io.ReadAll`
- B) `http.MaxBytesReader`
- C) `Server.WriteTimeout`
- D) `r.ContentLength = 100`

<details><summary>Answer</summary>

**B.** The length header cannot be trusted.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Two handlers access a shared `map`:

- A) Safe for `GET` and `POST`
- B) `ServeMux` protects it
- C) Synchronization is needed
- D) The server serializes requests

<details><summary>Answer</summary>

**C.** Requests run in parallel.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Importing `net/http/pprof` with `DefaultServeMux` on a public server:

- A) Does nothing
- B) Speeds the server up
- C) Does not compile
- D) Exposes debug endpoints

<details><summary>Answer</summary>

**D.** The package registers routes itself.
→ [Expert theory](expert.en.md)

</details>
