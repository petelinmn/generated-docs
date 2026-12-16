---
title: "Quiz: e2E and UI tests"
lang: en
track: testing
kind: module
doc: quiz
slug: 12-e2e-and-ui-tests
part: 3
tags: [e2e-testing, playwright, ui-testing, selectors, page-object]
status: draft
updated: 2026-12-16
---

# Quiz: e2E and UI tests

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which locator is more stable?

- A) `//form/button[1]`
- B) `get_by_role("button", name="Sign in")`
- C) `.btn-7f3a`
- D) `div > div:nth-child(2)`

<details><summary>Answer</summary>

**B.** It does not depend on classes and structure.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a new context per test give?

- A) A new database
- B) A fast CPU
- C) Clean cookies and storage
- D) A new server

<details><summary>Answer</summary>

**C.** Isolation.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `fill` do?

- A) Fills the database
- B) Waits for the network
- C) Clicks
- D) Types a value into a field

<details><summary>Answer</summary>

**D.** After checking it is enabled.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How many E2E are needed?

- A) Only key scenarios
- B) One per method
- C) More than unit
- D) None ever

<details><summary>Answer</summary>

**A.** They are expensive.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why did `test_reads_too_early` fail?

- A) No email
- B) It read the text before the answer
- C) There is no button
- D) A wrong browser

<details><summary>Answer</summary>

**B.** `inner_text` does not wait.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What retries?

- A) `print`
- B) `goto`
- C) `expect`
- D) `assert`

<details><summary>Answer</summary>

**C.** Until the timeout.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why `page.route`?

- A) To change the app URL
- B) To open tabs
- C) To save a trace
- D) To replace network responses

<details><summary>Answer</summary>

**D.** Controllable dependencies.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is in `channel="msedge"`?

- A) Use the installed Edge
- B) Download Firefox
- C) A mobile mode
- D) A proxy

<details><summary>Answer</summary>

**A.** No browser download is needed.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does Playwright check before `click`?

- A) Nothing
- B) Visible, stable, enabled, receives events
- C) Only presence in the DOM
- D) Only the text

<details><summary>Answer</summary>

**B.** That is actionability.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What is the strict mode of a locator?

- A) A JS mode
- B) Type checking
- C) An action fails if there are several elements
- D) CSS is forbidden

<details><summary>Answer</summary>

**C.** It protects from an accidental click.
→ [Expert](expert.en.md)

</details>
