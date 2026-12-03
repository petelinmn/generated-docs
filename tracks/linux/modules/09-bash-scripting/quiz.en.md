---
title: "Quiz: Bash scripting"
lang: en
track: linux
kind: module
doc: quiz
slug: 09-bash-scripting
part: 2
tags: [linux,bash,shell-scripting,set-e,pipefail,trap,shellcheck,getopts,quoting]
versions: "Ubuntu 26.04 LTS, GNU bash 5.3.9, ShellCheck 0.11.0"
status: draft
updated: 2026-12-03
---

# Quiz: Bash scripting

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `echo 'v=$x'` print?

- A) An empty line
- B) `v=$x`
- C) The value of `x`
- D) An error

<details><summary>Answer</summary>

**B.** Single quotes do not expand variables.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to pass all arguments on without losing spaces?

- A) `$@` unquoted
- B) `$#`
- C) `"$@"`
- D) `$*`

<details><summary>Answer</summary>

**C.** `"$*"` joins everything into one string.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to return a string from a function?

- A) `return "string"`
- B) `exit "string"`
- C) Impossible
- D) Print with `echo` and capture with `$(f)`

<details><summary>Answer</summary>

**D.** `return` sets a code 0–255.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `${missing:-fallback}` give?

- A) `fallback` if the variable is unset or empty
- B) An error
- C) An empty string
- D) `missing`

<details><summary>Answer</summary>

**A.** The `:=` form also assigns.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What does `set -u` do?

- A) Printing commands
- B) An error on an unset variable
- C) Exit on a command error
- D) Pipeline checking

<details><summary>Answer</summary>

**B.** `-e` is exit on error, `pipefail` is pipelines.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why does `false` in a function inside `if check` not stop the script under `set -e`?

- A) Functions always ignore `set -e`
- B) It is a Bash bug
- C) `set -e` is off in a checked context
- D) `false` returns no error

<details><summary>Answer</summary>

**C.** We saw `still running in function`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why did `printf … | while read …` not change `total`?

- A) `read` does not read stdin
- B) `total` was `readonly`
- C) `printf` did not finish
- D) The loop ran in a subshell

<details><summary>Answer</summary>

**D.** `< <(cmd)` helps.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is `trap … EXIT` for?

- A) To clean up on any exit
- B) To catch only `Ctrl+C`
- C) To forbid exit
- D) To run the script in the background

<details><summary>Answer</summary>

**A.** Works on error and normal completion.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does `n:` mean in `getopts "vn:"`?

- A) A line number
- B) The `-n` flag takes an argument (`$OPTARG`)
- C) The `-n` flag is optional
- D) The `-n` flag is disabled

<details><summary>Answer</summary>

**B.** Without the colon the flag takes no argument.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 What does `[ -n $x ]` give if `x` is empty?

- A) A syntax error
- B) A hang
- C) True (a test of the string `-n`)
- D) False

<details><summary>Answer</summary>

**C.** Quotes or `[[ ]]` are needed.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 echo failed; echo $?`?

- A) `failed` and `1`
- B) Only `1`
- C) Only `failed`
- D) `failed` and `0`

<details><summary>Answer</summary>

**D.** `$?` refers to the last command — `echo`.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What does `[ 10 \< 9 ]` with code 0 show?

- A) A string comparison: `10` is less than `9`
- B) A numeric comparison
- C) A redirection
- D) An error

<details><summary>Answer</summary>

**A.** Numbers are compared with `-lt`.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 What does `bash -n script.sh` do?

- A) Runs in a new session
- B) Checks syntax without running
- C) Runs without output
- D) Numbers the lines

<details><summary>Answer</summary>

**B.** For static analysis there is `shellcheck`.
→ [Expert theory](expert.en.md)

</details>
