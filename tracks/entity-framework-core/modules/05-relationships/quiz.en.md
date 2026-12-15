---
title: "Quiz: relationships"
lang: en
track: entity-framework-core
kind: module
doc: quiz
slug: 05-relationships
part: 1
tags: [ef-core, relationships, cascade-delete]
status: draft
updated: 2026-12-15
---

# Quiz: relationships

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where is the foreign key in the `Customer` — `Order` relationship?

- A) in `Customer`
- B) in `Order`
- C) in a separate table
- D) in both

<details><summary>Answer</summary>

**B.** The foreign key is on the dependent side: `Order.CustomerId`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How does a required relationship differ from an optional one?

- A) a `[Required]` attribute on the navigation
- B) the key type: `int` vs `int?`
- C) the presence of an inverse navigation
- D) not at all

<details><summary>Answer</summary>

**B.** `int CustomerId` — required, `int? ManagerId` — optional. An inverse navigation does not affect optionality.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What `AuthorId` does a book get after `SaveChanges` with all three ways of connecting (navigation, key, collection)?

- A) a different one
- B) `0` for all
- C) the same one
- D) only with the navigation way

<details><summary>Answer</summary>

**C.** All three ways lead to the same row (checked).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Will `customer.Orders` fill itself?

- A) yes, on first access
- B) yes, on `SaveChanges`
- C) no, you need `Include`, `Load` or lazy loading
- D) only for required relationships

<details><summary>Answer</summary>

**C.** Without loading the collection is empty (checked: `0` vs `2` with `Include`).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is the default delete behavior of a required relationship?

- A) `Restrict`
- B) `SetNull`
- C) `Cascade`
- D) `NoAction`

<details><summary>Answer</summary>

**C.** Cascade. For an optional one — `ClientSetNull`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What happens when you delete an author with books if the relationship is `Restrict`?

- A) the books are deleted
- B) the books' `AuthorId` becomes `NULL`
- C) `DbUpdateException`, nothing changes in the database
- D) the delete succeeds and the books keep a dangling reference

<details><summary>Answer</summary>

**C.** Checked: the exception and still 2 authors.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is the table of the implicit many-to-many between `Book` and `Tag` called?

- A) `BooksTags`
- B) `BookTag`
- C) `Book_Tag`
- D) `TagBook`

<details><summary>Answer</summary>

**B.** `BookTag` with columns `BooksId` and `TagsId` (checked).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is true about the self-reference `Employee.Manager`? (several answers)

- A) `ManagerId` must be `int?` so the root has no boss
- B) a query by `e.Manager.Name` loses the root
- C) the expression `e.Manager == null ? "-" : e.Manager.Name` keeps the root
- D) a separate table is needed for the hierarchy

<details><summary>Answer</summary>

**A, C.** An optional navigation gives a `LEFT JOIN`; the result `Boss:-` is in the list. B is wrong, D is not needed.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What happens when you add a second profile to an author in the same context where the first is loaded?

- A) `DbUpdateException` because of the unique index
- B) the old profile is deleted, the new one inserted
- C) both are saved
- D) an exception on `Add`

<details><summary>Answer</summary>

**B.** Fix-up replaces the relationship: `(2, 1, "replacement")`. An index error comes only from another context.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why did a customer's orders disappear although the code did not load them?

- A) EF Core loaded them itself before deleting
- B) the cascade in the database removed them (`ON DELETE CASCADE`)
- C) the orders were soft-deleted
- D) it is a bug in the test

<details><summary>Answer</summary>

**B.** The database performs the cascade; the tracker only marks loaded dependents (checked: `0` orders of Linus).
→ [Expert](expert.en.md)

</details>
