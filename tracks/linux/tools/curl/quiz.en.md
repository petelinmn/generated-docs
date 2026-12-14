---
title: "Quiz: curl"
lang: en
track: linux
kind: library
doc: quiz
slug: curl
part: 1
tags: [curl, http, api, debugging, tls]
versions: "curl 8.18.0 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# Quiz: curl

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where does the response body go by default?

- A) Into a file named after the URL
- B) To stdout
- C) To stderr
- D) Nowhere

<details><summary>Answer</summary>

**B.** Into a file with `-o` or `-O`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `-d` do?

- A) Turns debugging on
- B) Sends a body and makes it a POST
- C) Deletes a resource
- D) Sets a delay

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How do you see the headers that were sent?

<details><summary>Answer</summary>

`-v`: lines with `>` are sent, with `<` received.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Why is a URL with `&` quoted?

<details><summary>Answer</summary>

Otherwise the shell reads `&`: the command goes to the background and part of the parameters is lost.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does this print?

`curl -s $B/missing; echo "exit $?"`

<details><summary>Answer</summary>

The error body and `exit 0`: without `-f` a 404 status does not affect the exit code.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Which option limits the whole operation time?

- A) `--connect-timeout`
- B) `-m`
- C) `--retry-delay`
- D) `-w`

<details><summary>Answer</summary>

**B.** A limits only the connection.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Select the correct statements about redirects

- [ ] A) Without `-L` curl does not follow them
- [ ] B) After 302 a POST becomes a GET
- [ ] C) After 307 method and body are kept
- [ ] D) `-X POST` helps to keep the body

<details><summary>Answer</summary>

**A, B, C.** D is wrong: only the method name changes.
→ [Advanced](advanced.en.md)

</details>

## 8. 🔴 Find the bug

`curl -d @users.csv https://api.example.com/import`

<details><summary>Answer</summary>

`-d` removes newlines and the CSV rows are glued together. Use `--data-binary @users.csv`.
→ [Expert](expert.en.md)

</details>

## 9. 🔴 `curl "http://api/items?ids[0]=1"` fails with a parse error. Why?

<details><summary>Answer</summary>

curl treats `[...]` as a range. Use `-g`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How do you check one particular server behind a load balancer over HTTPS?

<details><summary>Key points of a good answer</summary>

- `--resolve name:443:address`;
- the name and SNI stay real, the certificate is verified;
- replacing only the `Host` header is not enough for HTTPS.

</details>
