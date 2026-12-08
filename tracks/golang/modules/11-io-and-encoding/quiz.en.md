---
title: "Quiz: 11 · I/O and encoding"
lang: en
track: golang
kind: module
doc: quiz
slug: 11-io-and-encoding
part: 2
tags: [golang, io, files, json, time]
versions: "Go 1.27; encoding/json, encoding/json/v2"
status: draft
updated: 2026-12-08
---

# Quiz: 11 · I/O and encoding

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `Read` returned `n=3, err=io.EOF`. Correct:

- A) Panic
- B) Process the 3 bytes, then stop
- C) Discard the data
- D) Retry the read

<details><summary>Answer</summary>

**B.** Data first.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A lower-case `name string` field in `json.Marshal`:

- A) Causes an error
- B) Appears as `Name`
- C) Is left out
- D) Appears as `name`

<details><summary>Answer</summary>

**C.** Only exported fields are visible.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `omitempty` on an empty string:

- A) `""` is written
- B) `null` is written
- C) An error
- D) The field is omitted

<details><summary>Answer</summary>

**D.** Empty values are dropped.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 The Go layout for `YYYY-MM-DD`:

- A) `2006-01-02`
- B) `yyyy-MM-dd`
- C) `%Y-%m-%d`
- D) `YYYY-MM-DD`

<details><summary>Answer</summary>

**A.** It is the reference date.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 An unknown JSON field by default in `encoding/json`:

- A) Is added to the struct
- B) Is ignored
- C) Is an error
- D) Panics

<details><summary>Answer</summary>

**B.** Strictness is `DisallowUnknownFields`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A `nil` slice in `encoding/json` and in `json/v2`:

- A) Both `[]`
- B) Both errors
- C) `null` and `[]`
- D) Both `null`

<details><summary>Answer</summary>

**C.** One of the differences.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 For `{"NAME":"x"}` and tag `json:"name"`, `json/v2`:

- A) Fills it
- B) Panics
- C) Renames the tag
- D) Leaves the field empty

<details><summary>Answer</summary>

**D.** Case matters.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 `t == u` for one instant in different zones:

- A) May be `false`
- B) Is always `true`
- C) Does not compile
- D) Panics

<details><summary>Answer</summary>

**A.** Use `Equal`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 To read a user-named file safely use:

- A) `os.ReadFile`
- B) `os.Root`
- C) `filepath.Join`
- D) `strings.ReplaceAll(name, "..", "")`

<details><summary>Answer</summary>

**B.** Manual sanitizing misses cases.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `io.ReadAll` on an internet request body without limits:

- A) Reads only 64 KiB
- B) Errors at once
- C) Allows memory exhaustion
- D) Is safe

<details><summary>Answer</summary>

**C.** Limit the size.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 A function accepting `fs.FS` gives you:

- A) Write access only
- B) Network access
- C) File locking
- D) Disk, embed and a test filesystem

<details><summary>Answer</summary>

**D.** It is a read abstraction.
→ [Expert theory](expert.en.md)

</details>
