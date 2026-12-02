---
title: "Exercises: core principles"
lang: en
track: software-design
kind: module
doc: exercises
slug: 02-core-principles
part: 1
tags: [dry,kiss,yagni,law-of-demeter,tell-dont-ask,composition-over-inheritance,coupling,cohesion,grasp]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Exercises: core principles

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own in C# or Python; hints and solutions are under spoilers. Rely on the examples in the [basics](basics.en.md).

## 1. 🟢 Find the knowledge

**Task:** the number `0.2` (VAT) appears in three functions. Move it into one place and explain which "knowledge" you extracted.

**Expected output:** a constant or a function `Vat(amount)`; one edit changes the rate everywhere.

<details><summary>Hint</summary>

Ask: "What changes if the rate changes?"

</details>

<details><summary>Solution</summary>

`const decimal VatRate = 0.2m; decimal Vat(decimal a) => a * VatRate;`. The extracted knowledge is "the tax rate". See the [basics](basics.en.md#dry--do-not-repeat-knowledge).

</details>

## 2. 🟢 Remove the chain

**Task:** replace `order.Customer.Address.City.Name` with a method so the caller does not know the structure.

**Expected output:** `order.ShippingCity`; the structure is hidden.

<details><summary>Hint</summary>

Each object gives its neighbour exactly what is needed.

</details>

<details><summary>Solution</summary>

See `demeter_good` in the [basics](basics.en.md#the-law-of-demeter--talk-to-your-neighbours).

</details>

## 3. 🟡 Return the rule to the object

**Task:** `Account` has a public `Balance` field and the "no overdraft" check is multiplied across callers. Rewrite it by Tell, Don't Ask.

**Expected output:** closed state and a `TryWithdraw` method.

<details><summary>Hint</summary>

Close the setter, add a domain operation.

</details>

<details><summary>Solution</summary>

See `tell_good` in the [basics](basics.en.md#tell-dont-ask--command-do-not-query).

</details>

## 4. 🟡 Replace inheritance with composition

**Task:** the hierarchy `Logger` → `FileLogger`, `TimestampFileLogger`, `JsonTimestampFileLogger` grows with every combination. Rewrite it with composition.

**Expected output:** one `Logger` that accepts a formatter and a sink; a new combination without a new class.

<details><summary>Hint</summary>

Extract "how to format" and "where to write" into separate parts.

</details>

<details><summary>Solution</summary>

`new Logger(format: json, sink: file)`: the formatter and the sink are functions or interfaces, like the behaviour strategies in the duck example. See the [basics](basics.en.md#composition-over-inheritance).

</details>

## 5. 🔴 DRY against independence

**Task:** two validation functions (for registration and for the API) are identical, but different departments will change them. Decide whether to merge and justify it.

**Expected output:** a justified decision that accounts for the stability of the shared knowledge.

<details><summary>Hint</summary>

Ask whether the rules change together and what this knowledge is for.

</details>

<details><summary>Solution</summary>

If the rules are one piece of domain knowledge, merge; if different departments have independent requirements, keep two places and return at the third case. See the [advanced theory](advanced.en.md#the-rule-of-three-and-the-wrong-abstraction).

</details>
