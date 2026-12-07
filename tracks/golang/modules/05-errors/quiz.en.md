---
title: "Quiz: 05 · Errors"
lang: en
track: golang
kind: module
doc: quiz
slug: 05-errors
part: 1
tags: [golang, error-handling, wrapping, panic, recover]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Quiz: 05 · Errors

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `fmt.Errorf("read: %w", err)`:

- A) Logs the error
- B) Adds context and keeps the cause
- C) Replaces the cause
- D) Panics

<details><summary>Answer</summary>

**B.** That is wrapping.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 To check that a file does not exist:

- A) `err.Error() == "no file"`
- B) `err == nil`
- C) `errors.Is(err, fs.ErrNotExist)`
- D) `err == "not found"`

<details><summary>Answer</summary>

**C.** Matching text is brittle.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 To get a `*ValidationError` out of a chain:

- A) `err.(*ValidationError)`
- B) `errors.Is(err, ValidationError)`
- C) `errors.Unwrap(err, ValidationError)`
- D) `errors.AsType[*ValidationError](err)`

<details><summary>Answer</summary>

**D.** A type assertion does not look past the wrapper.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `errors.Join(nil, nil)`:

- A) `nil`
- B) An empty non-nil error
- C) A panic
- D) Two errors

<details><summary>Answer</summary>

**A.** `nil` values are discarded.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Where does `recover` work?

- A) In `init`
- B) In a deferred function of the panicking goroutine
- C) Anywhere
- D) In `main` for all goroutines

<details><summary>Answer</summary>

**B.** A panic unwinds its own stack.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A panic in a goroutine without `recover`:

- A) Becomes an error
- B) Is ignored
- C) Ends the whole process
- D) Ends only that goroutine

<details><summary>Answer</summary>

**C.** It is fatal to the program.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A user typed a wrong date. Correct:

- A) `panic`
- B) `os.Exit`
- C) Ignore
- D) Return an error

<details><summary>Answer</summary>

**D.** It is an expected situation.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `%v` instead of `%w` results in:

- A) `errors.Is` not finding the cause
- B) A panic
- C) A lost message
- D) Double wrapping

<details><summary>Answer</summary>

**A.** The cause becomes text only.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `log.Fatal` with pending `defer`s:

- A) Panics
- B) Does not run them
- C) Runs all
- D) Runs the last

<details><summary>Answer</summary>

**B.** It calls `os.Exit`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does an `Is(target error) bool` method on an error type do?

- A) Wraps the error
- B) Is needed by `recover`
- C) Customizes matching in `errors.Is`
- D) Replaces `Error()`

<details><summary>Answer</summary>

**C.** That puts the type in a category.
→ [Expert theory](expert.en.md)

</details>
