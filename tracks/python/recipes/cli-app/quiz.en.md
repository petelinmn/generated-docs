---
title: "Quiz: A CLI application"
lang: en
track: python
kind: recipe
doc: quiz
slug: cli-app
part: 2
tags: [cli,typer,rich,entry-points,packaging]
versions: "Python 3.15, Typer 0.29, Rich 15.0"
status: draft
updated: 2026-12-04
---

# Quiz: A CLI application

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where should a command's result go and where the errors?

- A) To a file
- B) The result to stdout, errors to stderr
- C) Everything to stdout
- D) Everything to stderr

<details><summary>Answer</summary>

**B.** Otherwise `| jq` will get the errors too.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does exit code 0 mean?

- A) Wrong usage
- B) Interrupted
- C) Success
- D) An error

<details><summary>Answer</summary>

**C.** Any non-zero is a failure.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why name the command function `list_` rather than `list`?

- A) A Typer requirement
- B) For speed
- C) No difference
- D) So as not to shadow the built-in `list`

<details><summary>Answer</summary>

**D.** The command name is set by `@app.command("list")`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `no_args_is_help=True` give?

- A) The help when run without arguments
- B) Disables help
- C) Forbids arguments
- D) Turns on color

<details><summary>Answer</summary>

**A.** Otherwise the user would see an error.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `[project.scripts] notes = "notes_cli.main:app"` create?

- A) An environment variable
- B) A `notes` command when the package is installed
- C) An import `notes`
- D) A test

<details><summary>Answer</summary>

**B.** The entry point is `module:object`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How do you replace the data path in a test?

- A) Delete the file by hand
- B) Run only on CI
- C) `monkeypatch.setenv("NOTES_FILE", ...)`
- D) Edit the source

<details><summary>Answer</summary>

**C.** The path is taken from the environment.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is the `--json` mode for?

- A) For looks
- B) For speed
- C) For color
- D) For scripts: a stable machine format

<details><summary>Answer</summary>

**D.** A table for humans, JSON for programs.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What exit code do wrong parameters give in Typer?

- A) 2
- B) 1
- C) 0
- D) 255

<details><summary>Answer</summary>

**A.** A usage error.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 How do you speed up `--help` for a CLI with heavy dependencies?

- A) Nothing can be done
- B) Import the heavy things inside the commands
- C) Disable Rich
- D) Use `-O`

<details><summary>Answer</summary>

**B.** Measure with `-X importtime`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What happens with two simultaneous `notes add`?

- A) The OS locks it
- B) Nothing
- C) One can overwrite the other — a lock or a database is needed
- D) Typer queues them

<details><summary>Answer</summary>

**C.** Read-modify-write is not atomic.
→ [Expert theory](expert.en.md)

</details>
