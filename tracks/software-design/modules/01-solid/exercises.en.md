---
title: "Exercises: SOLID"
lang: en
track: software-design
kind: module
doc: exercises
slug: 01-solid
part: 1
tags: [solid,srp,ocp,lsp,isp,dip,design-principles]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Exercises: SOLID

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own in C# or Python; hints and solutions are under spoilers. The solutions rely on the examples in the [basics](basics.en.md).

## 1. 🟢 Find the responsibilities

**Task:** in the `Invoice` class from the S example list the reasons to change and name who triggers them (which actor).

**Expected output:** four reasons: the calculation rule, the text format, the way of storing, the sending channel.

<details><summary>Hint</summary>

Ask: "Who will ask to change this method?"

</details>

<details><summary>Solution</summary>

Accounting (the calculation), marketing or lawyers (the format), administrators (the storage), customer service (the channel). See the [basics](basics.en.md#s--one-reason-to-change).

</details>

## 2. 🟢 A new rule without editing

**Task:** add a "black Friday" discount (−30 %) to the calculator under OCP without changing `PriceCalculator`.

**Expected output:** a new class or function; the existing code is unchanged.

<details><summary>Hint</summary>

Implement `IDiscount` (or a function `float -> float`).

</details>

<details><summary>Solution</summary>

C#: `public class BlackFriday : IDiscount { public decimal Apply(decimal a) => a * 0.7m; }`; Python: `rules["black_friday"] = lambda amount: amount * 0.7`. See the [basics](basics.en.md#o--open-for-extension-closed-for-modification).

</details>

## 3. 🟡 A contract violation

**Task:** add to a `Storage` subclass a check that violates LSP and write a test (or checking code) that detects it by running the same code for every subclass.

**Expected output:** the test on the base contract fails for `PdfStorage` and passes for `Storage`.

<details><summary>Hint</summary>

Parameterise the check with a list of implementations.

</details>

<details><summary>Solution</summary>

Make a list `[Storage(), PdfStorage()]` and call `Save("report.txt", "...")` for each: the second throws. See the [advanced theory](advanced.en.md#lsp-the-contract-matters-more-than-inheritance).

</details>

## 4. 🟡 Split the interface

**Task:** split the interface `IWorker { Work(); Eat(); }` into roles so that a robot is not obliged to "eat".

**Expected output:** `IWorkable` and `IFeedable`; `Robot` implements only the first.

<details><summary>Hint</summary>

Ask who needs each method.

</details>

<details><summary>Solution</summary>

`interface IWorkable { void Work(); } interface IFeedable { void Eat(); } class Human : IWorkable, IFeedable {...} class Robot : IWorkable {...}`. See the [basics](basics.en.md#i--narrow-interfaces).

</details>

## 5. 🔴 Invert the dependency

**Task:** a service creates a `SqlRepository` inside. Rewrite it so that the service depends on an interface owned by its module, and check it with a fake repository.

**Expected output:** the service receives `IOrderRepository` in the constructor; the test with the fake does not touch the database.

<details><summary>Hint</summary>

Declare the interface next to the service, and let `SqlRepository` implement it.

</details>

<details><summary>Solution</summary>

The scheme is that of `OrderService` and `IMessageSender` in the [basics](basics.en.md#d--depend-on-abstractions): the interface in the orders module, the concrete implementation is substituted when the application is assembled.

</details>
