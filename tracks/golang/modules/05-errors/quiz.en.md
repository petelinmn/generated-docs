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
updated: 2026-12-08
---

# Quiz: 05 · Errors

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The usual place of an error in results:

- A) A pointer parameter
- B) The last value
- C) The first
- D) A global

<details><summary>Answer</summary>

**B.** A convention.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `fmt.Errorf("read: %w", err)`:

- A) Panics
- B) Logs the error
- C) Adds context and keeps the cause
- D) Replaces the cause

<details><summary>Answer</summary>

**C.** That is wrapping.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 To check that a file does not exist:

- A) `err == "not found"`
- B) `err.Error() == "no file"`
- C) `err == nil`
- D) `errors.Is(err, fs.ErrNotExist)`

<details><summary>Answer</summary>

**D.** Matching text is brittle.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 To get a `*ValidationError` out of a chain:

- A) `errors.AsType[*ValidationError](err)`
- B) `err.(*ValidationError)`
- C) `errors.Is(err, ValidationError)`
- D) `errors.Unwrap(err, ValidationError)`

<details><summary>Answer</summary>

**A.** A type assertion does not look past the wrapper.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `errors.Join(nil, nil)`:

- A) Two errors
- B) `nil`
- C) An empty non-nil error
- D) A panic

<details><summary>Answer</summary>

**B.** `nil` values are discarded.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Where does `recover` work?

- A) In `main` for all goroutines
- B) In `init`
- C) In a deferred function of the panicking goroutine
- D) Anywhere

<details><summary>Answer</summary>

**C.** A panic unwinds its own stack.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A panic in a goroutine without `recover`:

- A) Ends only that goroutine
- B) Becomes an error
- C) Is ignored
- D) Ends the whole process

<details><summary>Answer</summary>

**D.** It is fatal to the program.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 A user typed a wrong date. Correct:

- A) Return an error
- B) `panic`
- C) `os.Exit`
- D) Ignore

<details><summary>Answer</summary>

**A.** It is an expected situation.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `%v` instead of `%w` results in:

- A) Double wrapping
- B) `errors.Is` not finding the cause
- C) A panic
- D) A lost message

<details><summary>Answer</summary>

**B.** The cause becomes text only.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `log.Fatal` with pending `defer`s:

- A) Runs the last
- B) Panics
- C) Does not run them
- D) Runs all

<details><summary>Answer</summary>

**C.** It calls `os.Exit`.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 What does an `Is(target error) bool` method on an error type do?

- A) Replaces `Error()`
- B) Wraps the error
- C) Is needed by `recover`
- D) Customizes matching in `errors.Is`

<details><summary>Answer</summary>

**D.** That puts the type in a category.
→ [Expert theory](expert.en.md)

</details>
