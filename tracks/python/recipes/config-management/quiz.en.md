---
title: "Quiz: Configuration management"
lang: en
track: python
kind: recipe
doc: quiz
slug: config-management
part: 2
tags: [configuration,pydantic-settings,environment-variables,twelve-factor,secrets]
versions: "Python 3.15, pydantic-settings 2.16.4"
status: draft
updated: 2026-12-04
---

# Quiz: Configuration management

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where to keep the database address and keys under 12-factor?

- A) In the `README`
- B) In environment variables
- C) In code
- D) In the repository

<details><summary>Answer</summary>

**B.** One artifact — different environments.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How is the field `workers` with `env_prefix="APP_"` read from the environment?

- A) `workers`
- B) `APP.workers`
- C) `APP_WORKERS`
- D) `WORKERS_APP`

<details><summary>Answer</summary>

**C.** Prefix + field name.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What happens when a required setting is missing?

- A) `None`
- B) An empty string
- C) Nothing
- D) A `ValidationError` when `Settings()` is created

<details><summary>Answer</summary>

**D.** A fast failure at startup.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Should a `.env` with secrets be committed?

- A) No, into `.gitignore`
- B) Yes
- C) Only to a private repository
- D) Only on Wednesdays

<details><summary>Answer</summary>

**A.** Keep a `.env.example` without secrets.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Which has priority: an environment variable or `.env`?

- A) Depends on the OS
- B) The environment variable
- C) `.env`
- D) Equal

<details><summary>Answer</summary>

**B.** Constructor arguments are above both.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How do you pass `db.port` through the environment?

- A) You cannot
- B) `APP_DB_PORT` always
- C) `env_nested_delimiter="__"` and `APP_DB__PORT`
- D) `APP_DB.PORT`

<details><summary>Answer</summary>

**C.** The delimiter is set explicitly.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `SecretStr` give?

- A) Encrypts the value
- B) Stores in a file
- C) Speeds up
- D) Hides the value in `repr`/logs

<details><summary>Answer</summary>

**D.** Read through `get_secret_value()`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Why does `Settings()` fail with `extra_forbidden` on foreign keys in `.env`?

- A) `extra="forbid"` by default
- B) A bug
- C) No prefix
- D) An old Python

<details><summary>Answer</summary>

**A.** Fixed with `extra="ignore"`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 How do you avoid the previous test's values with `lru_cache` on `get_settings`?

- A) Restart Python
- B) `get_settings.cache_clear()` in a fixture
- C) Do not use tests
- D) `del settings`

<details><summary>Answer</summary>

**B.** The cache lives in the process.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does `APP_TOKEN=""` do without `env_ignore_empty`?

- A) An error
- B) Removes the field
- C) Sets an empty string instead of the default
- D) Takes the default

<details><summary>Answer</summary>

**C.** An empty string is also a value.
→ [Expert theory](expert.en.md)

</details>
