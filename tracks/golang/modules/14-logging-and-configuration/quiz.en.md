---
title: "Quiz: 14 · Logging and configuration"
lang: en
track: golang
kind: module
doc: quiz
slug: 14-logging-and-configuration
part: 2
tags: [golang, logging, configuration, structured-logging, build]
versions: "Go 1.27; log/slog; flag"
status: draft
updated: 2026-12-07
---

# Quiz: 14 · Logging and configuration

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `logger.Info("x", "id")` prints:

- A) A panic
- B) A `!BADKEY=id` attribute
- C) `id=""`
- D) A compile error

<details><summary>Answer</summary>

**B.** The value is missing.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 In `app file.txt -v` the `-v` flag:

- A) Causes an error
- B) Replaces `file.txt`
- C) Is not parsed
- D) Is parsed

<details><summary>Answer</summary>

**C.** Parsing already stopped.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `os.Getenv` for a missing variable:

- A) An error
- B) A panic
- C) `nil`
- D) An empty string

<details><summary>Answer</summary>

**D.** `LookupEnv` distinguishes.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 To change the log level without a restart:

- A) `slog.LevelVar`
- B) `slog.LevelInfo = 1`
- C) A new `os.Stdout`
- D) `flag.Parse` again

<details><summary>Answer</summary>

**A.** The handler reads it per record.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A handler wrapper without `WithAttrs`, after `With`:

- A) Does not compile
- B) Loses its behaviour
- C) Panics
- D) Works as before

<details><summary>Answer</summary>

**B.** The inner handler is returned.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `-X main.version=1.2` sets:

- A) An environment variable
- B) The module version
- C) A string variable at link time
- D) A constant

<details><summary>Answer</summary>

**C.** Constants cannot be set this way.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why pass `getenv` as a parameter?

- A) It is faster
- B) `os.Getenv` is not goroutine-safe
- C) `flag` requires it
- D) To test without touching the environment

<details><summary>Answer</summary>

**D.** The environment is global state.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Where should a containerized service log?

- A) To stdout
- B) To a file in the image
- C) To an environment variable
- D) To `/tmp` with its own rotation

<details><summary>Answer</summary>

**A.** The platform collects them.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `CGO_ENABLED=0` is used to:

- A) Enable `-race`
- B) Get a static file without C
- C) Disable the GC
- D) Speed up goroutines

<details><summary>Answer</summary>

**B.** The race detector does need cgo.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A secret in configuration should:

- A) Be baked in with `-ldflags`
- B) Be stored in the image
- C) Come from outside and never be logged
- D) Live in the code

<details><summary>Answer</summary>

**C.** Anything baked in can be extracted.
→ [Expert theory](expert.en.md)

</details>
