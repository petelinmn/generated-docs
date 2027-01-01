---
title: "Quiz: 08 · Embedding into an application"
lang: en
track: rust-wasm
kind: module
doc: quiz
slug: 08-embedding
part: 2
tags: [rust, webassembly, wasmtime, plugins, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# Quiz: 08 · Embedding into an application

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is created once per program?

- A) a `Store`
- B) an `Engine` and a `Module`
- C) an `Instance`
- D) everything for every request

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 A plugin asks for a function that the host did not give. What happens?

- A) it returns zero
- B) an error when creating an instance
- C) an error at the call
- D) a panic of the host

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 How did the plugin learn how much is left in stock?

<details>
<summary>Answer</summary>


It called the function of the host `stock`, it does not see the data of the stock. → [Basics](basics.en.md)


</details>

## 4. 🟢 There is a division by zero in a plugin. What about the server?

- A) it falls
- B) the call returns `Err`, the server works
- C) it hangs
- D) it restarts

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 A plugin returned a discount of 500. Who is to blame if the price became negative?

<details>
<summary>Answer</summary>


The host: an answer of foreign code has to be checked. → [Basics](basics.en.md)


</details>

## 6. 🟡 What stops an endless loop most cheaply?

- A) an epoch
- B) fuel
- C) `panic!`
- D) a memory limit

<details>
<summary>Answer</summary>


**A.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 An equal result on all machines is needed. What to take?

- A) an epoch
- B) fuel
- C) a timer
- D) a thread

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 `Ok(Err(Empty))` from `call_total`. What does it mean?

- A) the plugin is broken
- B) the plugin worked and refused
- C) no memory
- D) no function

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A function of the host waits for the network. Does an epoch interrupt it?

<details>
<summary>Answer</summary>


No, it works only on the code of the guest. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Why not `deserialize` a file sent by a client?

- A) it is slow
- B) it is machine code without a check
- C) another format
- D) it is allowed

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 After a trap a plugin is called again in the same `Store`. What is the risk?

<details>
<summary>Answer</summary>


Its memory could have stayed in the middle of a change. → [Expert](expert.en.md)


</details>

## 12. 🔴 What to check in a pair `ptr, len` from a guest?

- A) nothing
- B) overflow of the sum and the bounds of memory
- C) only `ptr`
- D) alignment

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
