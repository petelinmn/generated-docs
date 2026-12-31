---
title: "Quiz: 13 · Deployment"
lang: en
track: django
kind: module
doc: quiz
slug: 13-deployment
part: 3
tags: [django, deployment, wsgi, asgi, static-files, docker, zero-downtime]
versions: "Django 6.1, Gunicorn 27, WhiteNoise 6.12; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 13 · Deployment

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `collectstatic` do?

- A) compresses the database
- B) collects static files of applications into one folder
- C) uploads customers' files
- D) starts nginx

<details>
<summary>Answer</summary>


**B.** With the WhiteNoise storage it also adds a hash and compression. → [Basics](basics.en.md)


</details>

## 2. 🟢 Why is `SECRET_KEY` read without a default value?

<details>
<summary>Answer</summary>


So that a project without a secret does not start at all. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why the address `/health/`?

<details>
<summary>Answer</summary>


The platform learns whether requests can be sent here. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why may a browser keep static files for years?

<details>
<summary>Answer</summary>


When the content changes, the file name changes. → [Basics](basics.en.md)


</details>

## 5. 🟢 What does the WSGI agreement give?

<details>
<summary>Answer</summary>


The application server can be replaced without changing the project. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does Gunicorn do with a started request at `SIGTERM`?

<details>
<summary>Answer</summary>


Waits for it within `--graceful-timeout`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What is dangerous about a new column with `default` during a release?

<details>
<summary>Answer</summary>


There is no default value in the database, and old code cannot insert a row. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why are migrations not run at the start of every container?

<details>
<summary>Answer</summary>


Several containers run them at once, and a failure stops the whole start. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 The database was unavailable for a minute, and all processes restarted. What is the error?

<details>
<summary>Answer</summary>


Liveness checks the database; this check belongs to readiness. → [Expert](expert.en.md)


</details>

## 10. 🔴 Eight processes with four threads each. How many database connections are possible?

<details>
<summary>Answer</summary>


Up to 32 from one instance. → [Expert](expert.en.md)


</details>
