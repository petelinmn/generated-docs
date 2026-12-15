---
title: "Exercises: sessions and cookies"
lang: en
track: identity
kind: module
doc: exercises
slug: 03-sessions-and-cookies
part: 1
tags: [sessions, cookies, session-fixation, samesite, httponly, secure-cookie, logout, timeouts]
status: draft
updated: 2026-12-15
---

# Exercises: sessions and cookies

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Fixation on the model

Run the session model with `rotate=False` and with `rotate=True`. In which case does a stolen anonymous identifier give access to Ada's session?

<details><summary>Hint</summary>

Compare the identifier before and after sign-in.

</details>

<details><summary>Solution</summary>

With `rotate=False` the identifier is the same (`True ada`) and the attacker holds the session. With `rotate=True` the old identifier is dead (`get` returned `None`), Ada has a new one.

</details>

## 2. The right cookie

Write the `Set-Cookie` header for an 8-hour session: the `__Host-` prefix, all protective attributes, an explicit `SameSite=Lax`.

<details><summary>Hint</summary>

`Secure`, `Path=/` and no `Domain` are needed.

</details>

<details><summary>Solution</summary>

```text
Set-Cookie: __Host-sid=<id>; HttpOnly; Max-Age=28800; Path=/; SameSite=Lax; Secure
```

In ASP.NET Core: `HttpOnly = true, Secure = true, SameSite = Lax, Path = "/", MaxAge = 8 h`.

</details>

## 3. Timeouts

A session is created at moment 0 with idleness 900 and absolute 28800. Is it alive at moments 800, 1701 (after a request at 800) and 29000 (with requests every 600 s)?

<details><summary>Hint</summary>

Check both idleness and age.

</details>

<details><summary>Solution</summary>

800: alive. 1701: 901 s since the request at 800 — deleted. 29000: age 29000 > 28800 — expired despite activity.

</details>

## 4. Code review

In the code `Response.Cookies.Append("sid", id)` and `localStorage.setItem("sid", id)` name all the problems.

<details><summary>Hint</summary>

Attributes, prefix, storage place.

</details>

<details><summary>Solution</summary>

No `Secure`, `HttpOnly`, `SameSite` or `__Host-` prefix; the identifier is duplicated in `localStorage`, where any script reads it. Keep one cookie with `HttpOnly`.

</details>
