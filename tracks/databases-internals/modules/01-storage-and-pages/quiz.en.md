---
title: "Quiz: storage and pages"
lang: en
track: databases-internals
kind: module
doc: quiz
slug: 01-storage-and-pages
part: 1
tags: [storage-engine, page, slotted-page, heap-file, buffer-pool, tuple, fillfactor, toast, clock-sweep]
status: draft
updated: 2026-12-28
---

# Quiz: storage and pages

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Why does a database read data in pages and not bytes?

- A) it is easier to write code
- B) a disk reads in blocks, one byte costs a block
- C) bytes cannot be addressed
- D) SQL requires it

<details><summary>Answer</summary>

**B.** A page is the unit of I/O.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a page slot store?

- A) the row itself
- B) a transaction id
- C) the row's offset and length
- D) the next page number

<details><summary>Answer</summary>

**C.** Rows lie from the end of the page.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What happens to the table file after `DELETE` of two rows?

- A) its size stays
- B) the file shrinks
- C) the page is rebuilt
- D) rows vanish from the slots

<details><summary>Answer</summary>

**A.** The slots stayed, rows have `t_xmax`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How many pages did a thousand 100-byte rows take?

- A) 1
- B) 8
- C) 100
- D) 18

<details><summary>Answer</summary>

**D.** About 60 rows per page.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `fillfactor = 50` do?

- A) compresses data
- B) leaves a reserve: the table is twice as large
- C) enables TOAST
- D) removes dead rows

<details><summary>Answer</summary>

**B.** 345 pages against 173.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Where does PostgreSQL move long values?

- A) into WAL
- B) into memory
- C) into an index
- D) into a TOAST table

<details><summary>Answer</summary>

**D.** A pointer stays in the main table.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is clock-sweep better than LRU on a scan?

- A) a faster disk
- B) it uses no memory
- C) the counter protects hot pages
- D) it sorts pages

<details><summary>Answer</summary>

**C.** Scan pages get counter 1.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How many buffers of a large table stayed in the cache after a seq scan?

- A) only a few dozen (the ring)
- B) the whole table
- C) half
- D) none

<details><summary>Answer</summary>

**A.** A large scan goes through a ring.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What is SQLite's default page size?

- A) 8192
- B) 4096
- C) 16384
- D) 1024

<details><summary>Answer</summary>

**B.** The default value; checked with `PRAGMA page_size`.
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 Why is a PostgreSQL page limited to 32 KB?

- A) the OS decided
- B) because of TOAST
- C) the offset in a slot is 15 bits
- D) because of checksums

<details><summary>Answer</summary>

**C.** Offset and length take 15 bits each.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What does the page header store that the WAL rule needs?

- A) the LSN of the last record
- B) a row count
- C) the table name
- D) the file size

<details><summary>Answer</summary>

**A.** A page must not be flushed before its WAL record.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What is `full_page_writes` for?

- A) speeds up writes
- B) shrinks WAL
- C) enables compression
- D) protects from a torn page write

<details><summary>Answer</summary>

**D.** The first change after a checkpoint writes a page image.
→ [Expert](expert.en.md)

</details>
