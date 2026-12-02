---
title: "Quiz: plugin architecture"
lang: en
track: software-design
kind: recipe
doc: quiz
slug: plugin-architecture
part: 3
tags: [plugin,extensibility,registry,reflection,discovery,versioning,dependency-inversion]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Quiz: plugin architecture

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does the core depend on in a plugin architecture?

- A) On the database
- B) On the contract (an interface), not on concrete plugins
- C) On each plugin individually
- D) On the order of loading files

<details><summary>Answer</summary>

**B.** Plugins depend on the core, not the other way round.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What to do with a second plugin of the same name?

- A) Silently ignore
- B) Delete the host
- C) Reject with an error
- D) Silently overwrite the first

<details><summary>Answer</summary>

**C.** A second `upper` in the example gave an error.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which principle does a plugin architecture implement?

- A) Single responsibility only
- B) The Law of Demeter
- C) YAGNI
- D) Open for extension, closed for modification; dependency inversion

<details><summary>Answer</summary>

**D.** A new plugin needs no host edit.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 When are plugins not needed?

- A) When variants are few and built in: Strategy is enough
- B) When third-party authors extend the product
- C) When the set of capabilities depends on the installation
- D) When a contract version is needed

<details><summary>Answer</summary>

**A.** Plugins mean maintaining a contract for years.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 How are plugins found in C# without manual registration?

- A) It is impossible
- B) By reflection over an attribute and an interface
- C) By enumerating files in the disk root
- D) Only if all plugins are in one file

<details><summary>Answer</summary>

**B.** `Activator` creates instances of the found types.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How are plugin modules found in a folder in Python?

- A) Only manually, there is no other way
- B) Python cannot enumerate modules
- C) `pkgutil.iter_modules` and import by a naming convention
- D) `eval` of the whole file text

<details><summary>Answer</summary>

**C.** `helper.py` does not match the convention and is ignored.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why does a plugin have a contract version?

- A) To speed up startup
- B) To hide the source code
- C) A version is not needed
- D) So the host rejects an incompatible plugin at load time

<details><summary>Answer</summary>

**D.** In the example `old` with version 1 was rejected by a version 2 host.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What should the host do if a plugin throws an exception?

- A) Catch it, write it to a log and continue
- B) Terminate the process
- C) Hide the failure without a record
- D) Restart the whole host

<details><summary>Answer</summary>

**A.** The result `hi!!` was built from working plugins, `broken` is in the log.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What is better for plugins from untrusted authors?

- A) Checking the file name
- B) A separate process or container
- C) Catching exceptions in the host
- D) Loading into the host's process

<details><summary>Answer</summary>

**B.** A plugin in the host's process runs with its rights.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 Why does discovery of Python modules already run the plugin's code?

- A) Because `pkgutil` calls `main`
- B) It is not true
- C) Importing a module executes its code
- D) Python compiles everything in advance and runs it

<details><summary>Answer</summary>

**C.** So imports must be free of side effects.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Why must the order of plugins be set explicitly?

- A) The order is always the same on any machine
- B) The order never affects the result
- C) The language requires it
- D) The discovery order depends on the environment and the result may depend on it

<details><summary>Answer</summary>

**D.** Set a priority or sorting.
→ [Expert theory](expert.en.md)

</details>
