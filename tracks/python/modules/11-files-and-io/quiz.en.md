---
title: "Quiz: Files and I/O"
lang: en
track: python
kind: module
doc: quiz
slug: 11-files-and-io
part: 2
tags: [files,io,pathlib,json,csv,encoding,serialization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Quiz: Files and I/O

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `open("log.txt", "w")` do to an existing file?

- A) Opens it read-only
- B) Truncates it
- C) Appends to the end
- D) Raises `FileExistsError`

<details><summary>Answer</summary>

**B.** For appending — `"a"`, for "create only" — `"x"`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is the best way to read a large text file?

- A) `f.readlines()`
- B) `list(f)`
- C) `for line in f`
- D) `f.read()`

<details><summary>Answer</summary>

**C.** The other options load everything into memory.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does `Path("a.tar.gz").suffix` give?

- A) `.tar.gz`
- B) `tar.gz`
- C) `a`
- D) `.gz`

<details><summary>Answer</summary>

**D.** All suffixes — `.suffixes`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `json.dumps({"a": (1, 2)})` give?

- A) `{"a": [1, 2]}`
- B) `{"a": (1, 2)}`
- C) `TypeError`
- D) `{a: [1, 2]}`

<details><summary>Answer</summary>

**A.** A tuple becomes an array.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Why `newline=""` when opening a file for `csv`?

- A) It is never needed
- B) `csv` handles line endings itself
- C) So that the file is UTF-8
- D) For speed

<details><summary>Answer</summary>

**B.** Otherwise blank lines appear on Windows.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What does `f.read(4)` return for a file opened with `"rb"`?

- A) A list
- B) An `int`
- C) `bytes` of length up to 4
- D) A `str` of 4 characters

<details><summary>Answer</summary>

**C.** Binary mode does not decode.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why is the temporary file for an atomic write created in the same directory?

- A) It is faster to write
- B) Otherwise there are not enough permissions
- C) It is a `tempfile` requirement
- D) `os.replace` is atomic only within one file system

<details><summary>Answer</summary>

**D.** Across file systems a rename is a copy.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 In which mode does `tomllib.load` expect the file?

- A) Binary (`"rb"`)
- B) Text
- C) Any
- D) `"r+"`

<details><summary>Answer</summary>

**A.** TOML is always UTF-8, the module decodes it itself.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does `b = io.StringIO(); print("x", file=b); print(repr(b.getvalue()))` print?

- A) `None`
- B) `'x\n'`
- C) `'x'`
- D) `''`

<details><summary>Answer</summary>

**B.** `print` adds a newline.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How do you serialize a `date` with `json.dumps`?

- A) `ensure_ascii=False`
- B) `indent=2`
- C) The `default=` parameter returning a string
- D) There is no way

<details><summary>Answer</summary>

**C.** Otherwise `TypeError`.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 What does `Path("/etc") / "/tmp"` give on Linux?

- A) `/etc/tmp`
- B) `/etc//tmp`
- C) `ValueError`
- D) `/tmp`

<details><summary>Answer</summary>

**D.** An absolute part resets the path.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why must `pickle.loads` not be used on data from the network?

- A) Arbitrary code may run
- B) It is slow
- C) Number precision is lost
- D) It does not work with Unicode

<details><summary>Answer</summary>

**A.** Through `__reduce__`.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 What guarantees that data is written to the storage device?

- A) Leaving `with`
- B) `os.fsync`
- C) `f.write`
- D) `f.flush`

<details><summary>Answer</summary>

**B.** `flush` and `close` hand data to the OS, not to the device.
→ [Expert theory](expert.en.md)

</details>
