---
title: "Quiz: 09 · Security"
lang: en
track: go-microservices
kind: module
doc: quiz
slug: 09-security
part: 3
tags: [go, microservices, security, mtls, jwt, authorization, zero-trust]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Quiz: 09 · Security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does mTLS add to TLS?

- A) speed
- B) a client certificate
- C) encryption
- D) a customer's token

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Reviews showed a valid certificate but got a 403. Why?

- A) the certificate has expired
- B) the name is proved, but there is no right to the method
- C) another authority
- D) no token

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Which mode verifies the signature of a client certificate?

- A) `RequireAnyClientCert`
- B) `RequestClientCert`
- C) `RequireAndVerifyClientCert`
- D) `NoClientCert`

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 4. 🟢 A service named itself in the header `X-Service: orders`. Should it be trusted?

<details>
<summary>Answer</summary>


No: anyone can write a header. The name is taken from a verified certificate. → [Basics](basics.en.md)


</details>

## 5. 🟢 What does `InsecureSkipVerify: true` do?

- A) speeds up
- B) turns off the check of the server
- C) turns off encryption
- D) allows old TLS

<details>
<summary>Answer</summary>


**B.** There is encryption, but it is unknown with whom. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why `WithValidMethods`?

<details>
<summary>Answer</summary>


So that the server chooses the algorithm and not the token: otherwise `alg: none` passes. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A token was issued for the reviews service. What stops it in orders?

- A) the signature
- B) the check of `aud`
- C) the expiry
- D) mTLS

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A method was added and is not in the list of rights. What happens?

- A) it is open to all
- B) it is closed to all
- C) a panic
- D) it is open to orders

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 When to renew a certificate for 24 hours?

<details>
<summary>Answer</summary>


In about 12 hours: there is a reserve for a failure of the authority. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 The customer's token is forged, the service certificate is valid. What to answer?

<details>
<summary>Answer</summary>


Refuse altogether and not treat it as a call on behalf of the service. → [Expert](expert.en.md)


</details>

## 11. 🔴 `GET /orders/1002` with a valid token of customer 7 returned the order of customer 8. What is it?

- A) SSRF
- B) BOLA
- C) CSRF
- D) normal

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 Why is a token not put into a queue message?

<details>
<summary>Answer</summary>


It expires before handling and lies in the broker. The customer number is written, the right is checked before writing. → [Expert](expert.en.md)


</details>
