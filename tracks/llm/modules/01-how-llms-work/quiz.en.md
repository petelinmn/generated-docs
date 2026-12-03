---
title: "Quiz: how LLMs work"
lang: en
track: llm
kind: module
doc: quiz
slug: 01-how-llms-work
part: 1
tags: [llm,token,tokenization,bpe,next-token-prediction,temperature,sampling,context-window,hallucination]
versions: "Python 3.12+ (checked on 3.15); no model or provider specifics"
status: draft
updated: 2026-12-03
---

# Quiz: how LLMs work

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does a language model predict at each step?

- A) The truth of a statement
- B) A probability distribution for the next token
- C) The whole answer at once
- D) The next word without regard to context

<details><summary>Answer</summary>

**B.** A token is chosen from the distribution and appended to the text.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What is a token?

- A) Always one character
- B) One sentence
- C) A piece of text: a word, a part of a word, a sign or a space
- D) Always one word

<details><summary>Answer</summary>

**C.** Limits and price are counted in tokens.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What does a low temperature do?

- A) Speeds up generation
- B) Increases the context window
- C) Turns on fact checking
- D) Makes the distribution sharper: answers are more predictable

<details><summary>Answer</summary>

**D.** At `T=0.5` `Paris` had a probability of 0.93.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is included in the context window?

- A) Instructions, history, documents and the model's answer
- B) Only the user's last message
- C) Only the model's answer
- D) Everything the model saw during training

<details><summary>Answer</summary>

**A.** What did not fit is unavailable to the model.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Why can a model confidently invent a fact?

- A) It lacks temperature
- B) It continues text plausibly and does not verify truth
- C) It deliberately deceives
- D) It is a bug only of old models

<details><summary>Answer</summary>

**B.** A source, a tool or a check is needed.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 How does top-p differ from top-k?

- A) They are the same
- B) top-p works only for code
- C) top-p takes the smallest set with probability sum p, top-k a fixed number
- D) top-p is a number of tokens, top-k a probability

<details><summary>Answer</summary>

**C.** In the example `top-p=0.9` kept three tokens, `top-k=2` two.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does preference training (RLHF) do?

- A) Extends the context window
- B) Adds a database to the model
- C) Replaces the tokenizer
- D) Adapts answers to ratings by people or another model

<details><summary>Answer</summary>

**D.** Answers become more useful and safer.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why does a long dialogue get more expensive faster than the number of messages?

- A) Every request sends the whole history again
- B) The token price grows with time
- C) The model "gets tired"
- D) Providers charge per message

<details><summary>Answer</summary>

**A.** Input tokens accumulate.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does the "Lost in the Middle" study show?

- A) The window does not affect quality
- B) Information in the middle of a long context is used worse than at the beginning and end
- C) Models ignore the beginning of the context
- D) A long context is always better than a short one

<details><summary>Answer</summary>

**B.** Important things go to the beginning or the end.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How do you lower the risk of hallucinations in answers from documents?

- A) Increase `max_tokens`
- B) Remove the instructions
- C) Provide a source, require quotations and allow "I do not know"
- D) Raise the temperature

<details><summary>Answer</summary>

**C.** Additionally check the result programmatically.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Does `temperature=0` guarantee the same answer to the same request?

- A) Yes, always
- B) Yes, if `max_tokens` is set
- C) Yes, only for short answers
- D) No: differences are possible because of floating-point computation and batch processing

<details><summary>Answer</summary>

**D.** Test the properties of the answer, not the string.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What is the KV cache for?

- A) Not to recompute attention keys and values for already processed tokens
- B) To store users' answers between sessions
- C) To compress the token vocabulary
- D) To replace softmax

<details><summary>Answer</summary>

**A.** The memory and latency of long contexts depend on it.
→ [Expert theory](expert.en.md)

</details>
