---
title: "Quiz: 08 · Serverless"
lang: en
track: cloud
kind: module
doc: quiz
slug: 08-serverless
part: 2
tags: [serverless, azure-functions, durable-functions, triggers, idempotency]
versions: "Azure Functions 4.x, isolated worker 2.52.0; .NET 10 for functions; .NET 11 for models"
status: draft
updated: 2026-12-07
---

# Quiz: 08 · Serverless

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A binding is for:

- A) Choosing a plan
- B) Connecting an input or output declaratively
- C) Always running on a timer
- D) Encrypting code

<details><summary>Answer</summary>

**B.** Less client code.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A new .NET Functions app uses:

- A) WebForms
- B) Either, no difference
- C) Isolated worker
- D) In-process

<details><summary>Answer</summary>

**C.** In-process is out of support.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Long work started by an HTTP request:

- A) Hold the connection for an hour
- B) Raise the client timeout
- C) Skip the response
- D) Accept, queue, return `202`

<details><summary>Answer</summary>

**D.** HTTP responses are time-limited.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A queue message always fails. The outcome:

- A) Five tries, then the poison queue
- B) Endless retries
- C) Deleted after one
- D) Stops the app

<details><summary>Answer</summary>

**A.** The queue is not blocked.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 The main way to cut cold start under strict requirements:

- A) Less memory
- B) Pre-warmed instances
- C) More functions
- D) A longer timeout

<details><summary>Answer</summary>

**B.** The instance is already running.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Functions scaled out and took the database down. What to do?

- A) Increase retries
- B) Disable logs
- C) Limit concurrency and instance count
- D) Remove the trigger

<details><summary>Answer</summary>

**C.** Scaling must respect dependencies.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Where is the `HttpClient` declared?

- A) A new one per call
- B) In the queue
- C) In `host.json`
- D) One per application

<details><summary>Answer</summary>

**D.** Connections are reused.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `DateTime.UtcNow` in an orchestrator:

- A) Breaks determinism
- B) Is always fine
- C) Speeds up replay
- D) Does not compile

<details><summary>Answer</summary>

**A.** Use the context's time.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 On replay, what does the orchestrator do with a finished activity?

- A) Asks the user
- B) Takes the result from history
- C) Runs it again
- D) Skips it with no result

<details><summary>Answer</summary>

**B.** So the code must take the same path.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Steps were reordered and deployed while instances were running:

- A) Instances restart cleanly
- B) History is rewritten
- C) Replay may not match history
- D) Everything continues

<details><summary>Answer</summary>

**C.** Version orchestrations.
→ [Expert theory](expert.en.md)

</details>
