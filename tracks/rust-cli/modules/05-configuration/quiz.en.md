---
title: "Quiz: 05 · Configuration"
lang: en
track: rust-cli
kind: module
doc: quiz
slug: 05-configuration
part: 2
tags: [rust, cli, configuration, toml, environment-variables, xdg]
versions: "Rust 1.101, serde 1, toml 1"
status: draft
updated: 2027-01-01
---

# Quiz: 05 · Configuration

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 `limit = 50` in the file, 70 in the environment, `--limit 5` in the command. The result:

- A) 50
- B) 70
- C) 5
- D) 20

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 2. 🟢 There is no settings file. The right behavior:

- A) an error
- B) work with the defaults
- C) create an empty file
- D) ask the user

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 The file exists but has a syntax error:

- A) take the defaults
- B) report the place of the error and stop
- C) delete the file
- D) read up to the error

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Why is the field of an option made `Option<u32>`?

- A) to save memory
- B) to tell "not given" from "given"
- C) clap requires it
- D) for `Debug`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 What does `#[serde(default)]` on a struct do?

<details>
<summary>Answer</summary>


It takes missing fields from `Default::default()` of this struct. → [Basics](basics.en.md)


</details>

## 6. 🟡 Where to put downloaded pictures on Linux that can be downloaded again?

- A) `~/.config`
- B) `~/.cache`
- C) `/etc`
- D) next to the program

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 The typo `row-limt` went unnoticed. What to add?

- A) `#[serde(default)]`
- B) `#[serde(deny_unknown_fields)]`
- C) `unwrap`
- D) `rename_all`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 `catalog = "data/c.json"` in a project file. What is the path counted from?

- A) the current folder
- B) the folder of the settings file
- C) the home folder
- D) the executable

<details>
<summary>Answer</summary>


**B.** Otherwise the result depends on where it is run. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What is the risk of a settings file from somebody else's repository?

<details>
<summary>Answer</summary>


It acts without the user's knowledge; if a setting runs commands, this is execution of somebody else's code. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 `config set` erased the comments. What to replace `toml::to_string` with?

- A) `serde_json`
- B) `toml_edit`
- C) `figment`
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 `currency = "EUR"` was appended to the end of the file, but the program does not see it. Why?

<details>
<summary>Answer</summary>


The line got into the last section, for example `[report]`. → [Expert](expert.en.md)


</details>

## 12. 🔴 Why is it better not to call `env::set_var` in tests?

<details>
<summary>Answer</summary>


The environment is shared by the process, and tests run in several threads; in edition 2024 the function is `unsafe`. → [Expert](expert.en.md)


</details>
