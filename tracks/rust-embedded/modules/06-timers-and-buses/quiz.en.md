---
title: "Quiz: 06 · Timers and buses: UART, I2C, SPI"
lang: en
track: rust-embedded
kind: module
doc: quiz
slug: 06-timers-and-buses
part: 2
tags: [rust, embedded, uart, i2c, spi, timers, embedded-hal]
versions: "Rust 1.101, embedded-hal 1.0, embedded-hal-bus 0.3, nrf51-hal 0.19, heapless 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Quiz: 06 · Timers and buses: UART, I2C, SPI

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Five sensors nearby, a measurement a minute, few pins. What to take?

- A) UART
- B) I2C
- C) SPI
- D) five ADCs

<details>
<summary>Answer</summary>


**B.** Two wires for all, the speed does not matter. → [Basics](basics.en.md)


</details>

## 2. 🟢 How is a device chosen on SPI?

- A) by an address
- B) by a separate CS wire
- C) by speed
- D) by the order of connection

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What does a driver need a checksum for?

<details>
<summary>Answer</summary>


To tell an answer damaged on the way from a real measurement. → [Basics](basics.en.md)


</details>

## 4. 🟢 The documentation gives the address "0x88 for writing, 0x89 for reading". What to pass to `embedded-hal`?

- A) `0x88`
- B) `0x44`
- C) `0x89`
- D) both

<details>
<summary>Answer</summary>


**B.** The lowest bit is the direction, the bus adds it. → [Basics](basics.en.md)


</details>

## 5. 🟢 What does reading `WHO_AM_I` prove?

- A) the precision of measurements
- B) that the wires, the address and the speed are right
- C) that the sensor is new
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 Why does the UART handler read bytes in a loop?

<details>
<summary>Answer</summary>


While it was waiting for its turn, several bytes may have come; one call takes them all. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A command line is longer than the buffer. What is right?

- A) run the beginning
- B) throw the whole line away
- C) a panic
- D) enlarge the buffer on the go

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Two drivers on one I2C in one loop. What to take?

- A) `static mut`
- B) `RefCellDevice`
- C) a second bus
- D) `MutexDevice`

<details>
<summary>Answer</summary>


**B.** `MutexDevice` is needed with threads of an operating system. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 CS was raised between a command and reading the answer. What happens?

- A) it is faster
- B) the chip ends the exchange and forgets the command
- C) nothing
- D) a build error

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 The counter has 16 bits, `start = 65000`, `now = 1000`. How much has passed?

- A) an error
- B) 1536
- C) 64000
- D) 66000

<details>
<summary>Answer</summary>


**B.** 1000 − 65000 modulo 65536. → [Expert](expert.en.md)


</details>

## 11. 🔴 After a reset of the controller an I2C sensor holds SDA down. How to free the line?

<details>
<summary>Answer</summary>


Give up to nine pulses of SCL, then a stop: the sensor finishes its byte and lets the line go. → [Expert](expert.en.md)


</details>

## 12. 🔴 An SPI chip returned `FF FF FF` instead of its number. What is the probable cause?

- A) a wrong CRC
- B) the chip does not answer: no power, wire or CS
- C) an overflow
- D) the I2C bus is busy

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
