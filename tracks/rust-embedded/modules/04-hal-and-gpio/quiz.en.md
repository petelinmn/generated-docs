---
title: "Quiz: 04 · HAL and GPIO pins"
lang: en
track: rust-embedded
kind: module
doc: quiz
slug: 04-hal-and-gpio
part: 1
tags: [rust, embedded, hal, gpio, embedded-hal, typestate]
versions: "Rust 1.101, embedded-hal 1.0, nrf51-hal 0.19, embedded-hal-mock 0.11"
status: draft
updated: 2027-01-01
---

# Quiz: 04 · HAL and GPIO pins

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does a HAL do?

- A) replaces the processor
- B) turns registers into values with clear methods
- C) starts the program
- D) keeps settings

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Why does `button.set_high()` not compile for an input?

<details>
<summary>Answer</summary>


The `OutputPin` trait is implemented only for the type of a pin in the output mode. → [Basics](basics.en.md)


</details>

## 3. 🟢 A button connects a pin with the ground, there is a pull-up. A press is…

- A) a high level
- B) a low level
- C) a random level
- D) an interrupt

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What becomes of `up` after `up.into_pulldown_input()`?

- A) nothing
- B) the value is moved, it cannot be used
- C) it becomes a copy
- D) it is reset

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 What is a pull on an input for?

- A) makes reading faster
- B) decides the level when the wire is free
- C) protects from lightning
- D) saves energy

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 A sensor driver must work on any chip. What does it take?

- A) `nrf51_hal::gpio::Pin`
- B) a generic type with a trait from `embedded-hal`
- C) the number of a pin
- D) the address of a register

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why does a thermostat need two limits?

<details>
<summary>Answer</summary>


Between them the state does not change, and the fan does not click because of noise of the sensor. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What does `done()` of a fake check?

- A) the time of work
- B) that all expected calls happened
- C) memory
- D) the version of the HAL

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What is bad about `delay_ms(20)` inside polling a button?

- A) it does not compile
- B) the rest of the program stands still
- C) it damages the timer
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 How many bytes does `Pin<13, Output>` from the expert part take?

- A) 4
- B) 1
- C) 0
- D) 8

<details>
<summary>Answer</summary>


**C.** The number and the mode live in the type. → [Expert](expert.en.md)


</details>

## 11. 🔴 What is the price of `.degrade()`?

<details>
<summary>Answer</summary>


The number of the pin moves from the type into the value: a byte of memory appears, and the mask is computed at work. → [Expert](expert.en.md)


</details>

## 12. 🔴 A pin drives a heater. What happens to it during a reset?

- A) it stays on
- B) it becomes an input, the external circuit decides the state
- C) it is always off
- D) it repeats the last value

<details>
<summary>Answer</summary>


**B.** That is why the board needs a resistor that keeps the heater off. → [Expert](expert.en.md)


</details>
