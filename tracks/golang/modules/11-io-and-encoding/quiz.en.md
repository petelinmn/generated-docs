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
updated: 2026-12-07
---

# Quiz: 11 · I/O and encoding

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A lower-case `name string` field in `json.Marshal`:

- A) Appears as `Name`
- B) Is left out
- C) Appears as `name`
- D) Causes an error

<details><summary>Answer</summary>

**B.** Only exported fields are visible.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `omitempty` on an empty string:

- A) `null` is written
- B) An error
- C) The field is omitted
- D) `""` is written

<details><summary>Answer</summary>

**C.** Empty values are dropped.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The Go layout for `YYYY-MM-DD`:

- A) `yyyy-MM-dd`
- B) `%Y-%m-%d`
- C) `YYYY-MM-DD`
- D) `2006-01-02`

<details><summary>Answer</summary>

**D.** It is the reference date.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 An unknown JSON field by default in `encoding/json`:

- A) Is ignored
- B) Is an error
- C) Panics
- D) Is added to the struct

<details><summary>Answer</summary>

**A.** Strictness is `DisallowUnknownFields`.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A `nil` slice in `encoding/json` and in `json/v2`:

- A) Both errors
- B) `null` and `[]`
- C) Both `null`
- D) Both `[]`

<details><summary>Answer</summary>

**B.** One of the differences.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 For `{"NAME":"x"}` and tag `json:"name"`, `json/v2`:

- A) Panics
- B) Renames the tag
- C) Leaves the field empty
- D) Fills it

<details><summary>Answer</summary>

**C.** Case matters.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `t == u` for one instant in different zones:

- A) Is always `true`
- B) Does not compile
- C) Panics
- D) May be `false`

<details><summary>Answer</summary>

**D.** Use `Equal`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 To read a user-named file safely use:

- A) `os.Root`
- B) `filepath.Join`
- C) `strings.ReplaceAll(name, "..", "")`
- D) `os.ReadFile`

<details><summary>Answer</summary>

**A.** Manual sanitizing misses cases.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `io.ReadAll` on an internet request body without limits:

- A) Errors at once
- B) Allows memory exhaustion
- C) Is safe
- D) Reads only 64 KiB

<details><summary>Answer</summary>

**B.** Limit the size.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A function accepting `fs.FS` gives you:

- A) Network access
- B) File locking
- C) Disk, embed and a test filesystem
- D) Write access only

<details><summary>Answer</summary>

**C.** It is a read abstraction.
→ [Expert theory](expert.en.md)

</details>
