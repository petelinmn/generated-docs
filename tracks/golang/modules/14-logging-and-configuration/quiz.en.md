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
updated: 2026-12-08
---

# Quiz: 14 · Logging and configuration

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The default `slog` level:

- A) Error
- B) Info
- C) Debug
- D) Warn

<details><summary>Answer</summary>

**B.** Debug is not printed.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `logger.Info("x", "id")` prints:

- A) A compile error
- B) A panic
- C) A `!BADKEY=id` attribute
- D) `id=""`

<details><summary>Answer</summary>

**C.** The value is missing.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 In `app file.txt -v` the `-v` flag:

- A) Is parsed
- B) Causes an error
- C) Replaces `file.txt`
- D) Is not parsed

<details><summary>Answer</summary>

**D.** Parsing already stopped.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 `os.Getenv` for a missing variable:

- A) An empty string
- B) An error
- C) A panic
- D) `nil`

<details><summary>Answer</summary>

**A.** `LookupEnv` distinguishes.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 To change the log level without a restart:

- A) `flag.Parse` again
- B) `slog.LevelVar`
- C) `slog.LevelInfo = 1`
- D) A new `os.Stdout`

<details><summary>Answer</summary>

**B.** The handler reads it per record.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A handler wrapper without `WithAttrs`, after `With`:

- A) Works as before
- B) Does not compile
- C) Loses its behaviour
- D) Panics

<details><summary>Answer</summary>

**C.** The inner handler is returned.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `-X main.version=1.2` sets:

- A) A constant
- B) An environment variable
- C) The module version
- D) A string variable at link time

<details><summary>Answer</summary>

**D.** Constants cannot be set this way.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why pass `getenv` as a parameter?

- A) To test without touching the environment
- B) It is faster
- C) `os.Getenv` is not goroutine-safe
- D) `flag` requires it

<details><summary>Answer</summary>

**A.** The environment is global state.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Where should a containerized service log?

- A) To `/tmp` with its own rotation
- B) To stdout
- C) To a file in the image
- D) To an environment variable

<details><summary>Answer</summary>

**B.** The platform collects them.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `CGO_ENABLED=0` is used to:

- A) Speed up goroutines
- B) Enable `-race`
- C) Get a static file without C
- D) Disable the GC

<details><summary>Answer</summary>

**C.** The race detector does need cgo.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 A secret in configuration should:

- A) Live in the code
- B) Be baked in with `-ldflags`
- C) Be stored in the image
- D) Come from outside and never be logged

<details><summary>Answer</summary>

**D.** Anything baked in can be extracted.
→ [Expert theory](expert.en.md)

</details>
