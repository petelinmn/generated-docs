---
title: "Quiz: Authentication in FastAPI"
lang: en
track: python
kind: recipe
doc: quiz
slug: fastapi-auth
part: 2
tags: [authentication,authorization,jwt,oauth2,fastapi,password-hashing,refresh-token]
versions: "Python 3.15, FastAPI 0.165, PyJWT 2.15.1, pwdlib 0.4.2"
status: draft
updated: 2026-12-04
---

# Quiz: Authentication in FastAPI

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How does 401 differ from 403?

- A) 403 — no such page
- B) 401 — not authenticated, 403 — no permission
- C) They are the same
- D) 401 is a server error

<details><summary>Answer</summary>

**B.** 401 comes with `WWW-Authenticate`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How should a password be stored?

- A) In clear text
- B) With AES encryption
- C) An argon2/bcrypt hash with a salt
- D) SHA-256 without a salt

<details><summary>Answer</summary>

**C.** A deliberately slow algorithm is needed.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What is true of a JWT's payload?

- A) It is encrypted
- B) Only the server can read it
- C) It cannot be changed
- D) Anyone can read it — no secrets in it

<details><summary>Answer</summary>

**D.** The signature protects from forgery, not from reading.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `OAuth2PasswordBearer(tokenUrl="token")` do?

- A) Takes the token from the header and adds the scheme to OpenAPI
- B) Checks the password
- C) Creates a user
- D) Encrypts the token

<details><summary>Answer</summary>

**A.** You write the signature check.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Why is `algorithms=[...]` in `jwt.decode` mandatory?

- A) It is not mandatory
- B) Protection against algorithm substitution (`none`, `HS256` with the public key)
- C) For speed
- D) For logs

<details><summary>Answer</summary>

**B.** Do not trust `alg` from the token.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `audience=` check on decoding?

- A) The token size
- B) The client IP
- C) That the token was issued for this service (`aud`)
- D) The lifetime

<details><summary>Answer</summary>

**C.** Without it a token with `aud` fails.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why make a refresh token single-use?

- A) For speed
- B) Because of size
- C) FastAPI requires it
- D) Reuse means theft and is rejected

<details><summary>Answer</summary>

**D.** Rotation: the old one becomes invalid.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How should a login of a non-existent user be answered?

- A) The same as for a wrong password
- B) "User not found"
- C) 500
- D) 200

<details><summary>Answer</summary>

**A.** Otherwise logins can be enumerated.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Why is RS256 more convenient than HS256 with several services?

- A) No difference
- B) Checking works with a public key without the ability to issue tokens
- C) It is faster
- D) The token is shorter

<details><summary>Answer</summary>

**B.** Keys are published through JWKS.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 How do you revoke a JWT before `exp`?

- A) Delete it on the client
- B) Change the payload
- C) A list of revoked `jti`, a token version, a short lifetime + refresh
- D) No way and not needed

<details><summary>Answer</summary>

**C.** Any way brings state back.
→ [Expert theory](expert.en.md)

</details>
