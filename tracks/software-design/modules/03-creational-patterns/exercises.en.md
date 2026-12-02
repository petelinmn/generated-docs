---
title: "Exercises: creational patterns"
lang: en
track: software-design
kind: module
doc: exercises
slug: 03-creational-patterns
part: 1
tags: [gof,creational-patterns,singleton,factory-method,abstract-factory,builder,prototype]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Exercises: creational patterns

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own in C# or Python; hints and solutions are under spoilers. Rely on the examples in the [basics](basics.en.md).

## 1. 🟢 A simple factory

**Task:** implement a function `create_logger(kind)` that returns a console or a file logger by a string. For an unknown string throw a clear exception.

**Expected output:** a dictionary of creators; an error naming the key.

<details><summary>Hint</summary>

See `simple_factory` in the [basics](basics.en.md#a-simple-factory-not-gof).

</details>

<details><summary>Solution</summary>

`creators = {"console": ConsoleLogger, "file": FileLogger}`; on `KeyError` throw `ValueError(f"unknown logger '{kind}'")`.

</details>

## 2. 🟢 One instance without a static

**Task:** replace the classic Singleton `Settings.Instance` with one instance passed to the consumers' constructors.

**Expected output:** consumers receive `Settings` in the constructor; in a test another instance is substituted.

<details><summary>Hint</summary>

Create the object once at application start and pass it on.

</details>

<details><summary>Solution</summary>

`var settings = new Settings(); var service = new OrderService(settings);`: the "one" is ensured by the place of creation (or a container), not by a static. See the [advanced theory](advanced.en.md#singleton-against-dependency-injection).

</details>

## 3. 🟡 Abstract Factory

**Task:** add a third "contrast" family to the theme example and make sure the client code did not change.

**Expected output:** a new factory and two new products; `RenderForm` does not change.

<details><summary>Hint</summary>

Implement `IThemeFactory`.

</details>

<details><summary>Solution</summary>

Classes `ContrastButton`, `ContrastCheckbox` and `ContrastTheme : IThemeFactory`; the call `RenderForm(new ContrastTheme())`. See the [basics](basics.en.md#abstract-factory--a-family-of-matching-products).

</details>

## 4. 🟡 A Builder with validation

**Task:** add to `HttpRequestBuilder` the rule "`Timeout` from 1 to 120 seconds" and check it in `Build()`.

**Expected output:** an invalid value leads to an exception at build time, not at use.

<details><summary>Hint</summary>

The check goes in `Build()`.

</details>

<details><summary>Solution</summary>

`if (_timeout is < 1 or > 120) throw new InvalidOperationException("timeout must be 1..120");` before creating the object. See the [basics](basics.en.md#builder--step-by-step-assembly).

</details>

## 5. 🔴 A deep copy

**Task:** the class `Order` has a list of strings and a nested `Address`. Implement `DeepCopy` and prove with a test that editing the copy does not change the original.

**Expected output:** after editing the copy the original is unchanged.

<details><summary>Hint</summary>

Copy the list and create a new `Address`; in Python `copy.deepcopy`.

</details>

<details><summary>Solution</summary>

See `DeepCopy` in the [basics](basics.en.md#prototype--copying-a-specimen): the list is copied by its constructor, the address is created anew.

</details>
