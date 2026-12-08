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
updated: 2026-12-08
---

# Quiz: 08 · Serverless

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What starts a function?

- A) DNS
- B) A trigger
- C) An output binding
- D) A developer, always manually

<details><summary>Answer</summary>

**B.** There is exactly one trigger.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A binding is for:

- A) Encrypting code
- B) Choosing a plan
- C) Connecting an input or output declaratively
- D) Always running on a timer

<details><summary>Answer</summary>

**C.** Less client code.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A new .NET Functions app uses:

- A) In-process
- B) WebForms
- C) Either, no difference
- D) Isolated worker

<details><summary>Answer</summary>

**D.** In-process is out of support.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Long work started by an HTTP request:

- A) Accept, queue, return `202`
- B) Hold the connection for an hour
- C) Raise the client timeout
- D) Skip the response

<details><summary>Answer</summary>

**A.** HTTP responses are time-limited.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A queue message always fails. The outcome:

- A) Stops the app
- B) Five tries, then the poison queue
- C) Endless retries
- D) Deleted after one

<details><summary>Answer</summary>

**B.** The queue is not blocked.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 The main way to cut cold start under strict requirements:

- A) A longer timeout
- B) Less memory
- C) Pre-warmed instances
- D) More functions

<details><summary>Answer</summary>

**C.** The instance is already running.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Functions scaled out and took the database down. What to do?

- A) Remove the trigger
- B) Increase retries
- C) Disable logs
- D) Limit concurrency and instance count

<details><summary>Answer</summary>

**D.** Scaling must respect dependencies.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Where is the `HttpClient` declared?

- A) One per application
- B) A new one per call
- C) In the queue
- D) In `host.json`

<details><summary>Answer</summary>

**A.** Connections are reused.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `DateTime.UtcNow` in an orchestrator:

- A) Does not compile
- B) Breaks determinism
- C) Is always fine
- D) Speeds up replay

<details><summary>Answer</summary>

**B.** Use the context's time.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 On replay, what does the orchestrator do with a finished activity?

- A) Skips it with no result
- B) Asks the user
- C) Takes the result from history
- D) Runs it again

<details><summary>Answer</summary>

**C.** So the code must take the same path.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Steps were reordered and deployed while instances were running:

- A) Everything continues
- B) Instances restart cleanly
- C) History is rewritten
- D) Replay may not match history

<details><summary>Answer</summary>

**D.** Version orchestrations.
→ [Expert theory](expert.en.md)

</details>
