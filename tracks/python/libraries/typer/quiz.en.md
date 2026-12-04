---
title: "Quiz: Typer"
lang: en
track: python
kind: library
doc: quiz
slug: typer
part: 2
tags: [typer,cli,command-line]
versions: "Typer 0.29, Python 3.15"
status: draft
updated: 2026-12-04
---

# Quiz: Typer

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does a parameter `name: str` without a default become?

- A) An environment variable
- B) A required positional argument
- C) An option `--name`
- D) A flag

<details><summary>Answer</summary>

**B.** With a default — an option.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `shout: bool = False` turn into?

- A) An argument
- B) An error
- C) Flags `--shout/--no-shout`
- D) `--shout true`

<details><summary>Answer</summary>

**C.** Boolean options are flags.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What exit code for a wrong option type?

- A) 1
- B) 0
- C) 127
- D) 2

<details><summary>Answer</summary>

**D.** A usage error.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How do you end a command with code 3?

- A) `raise typer.Exit(code=3)`
- B) `return 3`
- C) `typer.echo(3)`
- D) `raise typer.Abort(3)`

<details><summary>Answer</summary>

**A.** `return` does not change the code.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Where do you handle `--verbose` for all subcommands?

- A) You cannot
- B) In `@app.callback()`
- C) In every command
- D) In `__main__`

<details><summary>Answer</summary>

**B.** The callback runs before the subcommand.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How do you test a command without starting a process?

- A) `app.test()`
- B) Only by hand
- C) `CliRunner().invoke(app, [...])`
- D) `subprocess.run`, necessarily

<details><summary>Answer</summary>

**C.** `exit_code` and `output` are checked.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How do you restrict the format choice to `text`/`json`?

- A) `str` and `if`
- B) `min`/`max`
- C) `Path`
- D) An `Enum` type

<details><summary>Answer</summary>

**D.** Enum → choices in the help.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 What is true for Typer 0.26+?

- A) Includes its own copy of Click's code and does not depend on the `click` package
- B) Requires the `click` 8.x package
- C) Is built on argparse
- D) Is built on docopt

<details><summary>Answer</summary>

**A.** Click plug-ins do not work with it; the classes come from `typer._click`.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Why `is_eager=True` on `--version`?

- A) Take it from the environment
- B) Process it before the other parameters
- C) Make it required
- D) Hide it from the help

<details><summary>Answer</summary>

**B.** Works even without required parameters.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What code does `typer.Abort()` give?

- A) 0
- B) 130
- C) 1
- D) 2

<details><summary>Answer</summary>

**C.** Cancelling is 1.
→ [Expert theory](expert.en.md)

</details>
