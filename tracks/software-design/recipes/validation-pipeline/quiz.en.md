---
title: "Quiz: validation pipeline"
lang: en
track: software-design
kind: recipe
doc: quiz
slug: validation-pipeline
part: 2
tags: [validation,chain-of-responsibility,pipeline,rules,fail-fast,severity]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Quiz: validation pipeline

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why do rules return a list of issues instead of throwing an exception?

- A) It is easier to write `main`
- B) The user needs all errors at once
- C) Exceptions are forbidden in validation
- D) A list is always faster than an exception

<details><summary>Answer</summary>

**B.** Invalid input gave three errors at once.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is a rule in a pipeline?

- A) A database query
- B) An application configuration
- C) A small independent check of one property
- D) All validation of an object in one method

<details><summary>Answer</summary>

**C.** Adding a rule means adding a function to the list.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which pattern underlies a pipeline with stopping?

- A) Singleton
- B) Flyweight
- C) Prototype
- D) Chain of Responsibility

<details><summary>Answer</summary>

**D.** A link checks its part and decides whether to pass on.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Can valid input give errors?

- A) No: an empty list of issues
- B) Yes, always one
- C) Yes, warnings block
- D) It depends on the order of rules

<details><summary>Answer</summary>

**A.** Valid input gave zero errors.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Why should a link stop the chain?

- A) A link must never stop the chain
- B) The next rules assume the current one succeeded
- C) To speed up the project build
- D) To hide errors

<details><summary>Answer</summary>

**B.** The order with no customer has no issues about the amount.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Does a warning block the operation?

- A) Only in Python
- B) Only when `valid=True`
- C) No: only errors block
- D) Yes, like an error

<details><summary>Answer</summary>

**C.** A registration with one warning got `valid=True`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How do you test an email uniqueness rule without a database?

- A) Run a real database in every test
- B) Skip the rule
- C) It is impossible
- D) Expose the check through an interface and substitute a fake

<details><summary>Answer</summary>

**D.** In the example the rule uses `IUserDirectory` and `FakeDirectory`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 In what order should rules of different cost be put?

- A) Cheap before expensive (database, network)
- B) Expensive before cheap
- C) The order never matters
- D) Alphabetically

<details><summary>Answer</summary>

**A.** An expensive check is not needed if a cheap one already rejected the input.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 When is a list of rules better than a chain of links?

- A) Never
- B) When the rules are independent
- C) When stopping on failure is needed
- D) When there are more than ten rules

<details><summary>Answer</summary>

**B.** For independent rules a chain is excessive.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Is a rule "the email is free" enough to guarantee uniqueness?

- A) Yes, if the rule is first
- B) Yes, in single-threaded code
- C) No: a race between the check and the insert is possible; a database constraint is needed
- D) Yes, the rule guarantees uniqueness

<details><summary>Answer</summary>

**C.** Another request may take the email between the steps.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Why must a rule not change data "along the way"?

- A) The compiler forbids it
- B) Changed data cannot be saved
- C) It speeds up the check
- D) The result starts to depend on the order and the number of runs

<details><summary>Answer</summary>

**D.** Normalization is done as a separate step.
→ [Expert theory](expert.en.md)

</details>
