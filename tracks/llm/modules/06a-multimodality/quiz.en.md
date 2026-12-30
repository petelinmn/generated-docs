---
title: "Quiz: Multimodality"
lang: en
track: llm
kind: module
doc: quiz
slug: 06a-multimodality
part: 1
tags: [llm, multimodal, vision, pdf, speech-to-text]
versions: "Claude API (December 2026), Python 3.12+"
status: draft
updated: 2026-12-29
---

# Quiz: Multimodality

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How is an image passed to the Messages API?

- A) as a string with a file path
- B) as an `image` block in the `content` list
- C) as an `image=` parameter
- D) in the system prompt

<details><summary>Answer</summary>

**B.** The source is base64, a URL or a `file_id`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How many visual tokens does a 280×28 image have?

<details><summary>Answer</summary>

10: ten patches in width and one in height.

</details>

## 3. 🟢 And 281×29?

<details><summary>Answer</summary>

22: 11 × 2, a partial patch counts as a whole one.

</details>

## 4. 🟢 What happens to an oversized image by default?

<details><summary>Answer</summary>

It is downscaled to the model's limit keeping the aspect ratio.

</details>

## 5. 🟡 Select all correct statements about PDF

- [ ] A) The model sees only the extracted text.
- [ ] B) Every page costs both text and visual tokens.
- [ ] C) Password-protected PDFs are supported.
- [ ] D) There is a page limit.

<details><summary>Answer</summary>

**B, D.**
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why label images "Image 1", "Image 2"?

<details><summary>Answer</summary>

So they can be referred to unambiguously in the question and the answer.

</details>

## 7. 🟡 How do you check an extracted receipt total?

<details><summary>Key points of a good answer</summary>

- compute the sum of lines in code;
- compare with the total;
- on a mismatch ask again or hand over to a human.

</details>

## 8. 🟡 What do you do if an API does not accept sound?

<details><summary>Answer</summary>

Recognize the speech with a separate model first, then send the text.

</details>

## 9. 🔴 Find the problem: a pipeline reads an incoming invoice and can transfer money by itself.

<details><summary>Answer</summary>

Text on the invoice may contain instructions. Separate extraction from actions and have a human confirm the transfer.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why does a dialogue with screenshots get more expensive every turn?

<details><summary>Answer</summary>

The API keeps no state: the whole history with pictures is sent again.

</details>
