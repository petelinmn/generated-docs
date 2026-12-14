---
title: "Quiz: deploying Blazor"
lang: en
track: blazor
kind: module
doc: quiz
slug: 19-deployment
part: 3
tags: [blazor, deployment, docker, reverse-proxy, websocket, data-protection, health-checks]
versions: ".NET 11, Docker 29, nginx 1.29"
status: draft
updated: 2026-12-14
---

# Quiz: deploying Blazor

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 What do you get after publishing standalone WebAssembly?

<details><summary>Answer</summary>

Static files. → [Basics](basics.en.md)

</details>

## 2. 🟢 Which port does the `aspnet:11.0` image listen on?

<details><summary>Answer</summary>

8080. → [Basics](basics.en.md)

</details>

## 3. 🟢 Which environment does the application run in by default?

<details><summary>Answer</summary>

`Production`. → [Basics](basics.en.md)

</details>

## 4. 🟢 Where do you put a Blazor Web App with a server mode? A. A CDN B. Where an ASP.NET Core process runs C. Only in the browser

<details><summary>Answer</summary>

B. → [Basics](basics.en.md)

</details>

## 5. 🟡 A page in a container is not interactive, `blazor.web.js` answers 404. A possible cause?

<details><summary>Answer</summary>

Restore ran without `.razor` files; `RequiresAspNetWebAssets` is needed. → [Basics](basics.en.md)

</details>

## 6. 🟡 Why can `Host $host` in nginx break an application on a non-standard port?

<details><summary>Answer</summary>

The port is lost in addresses. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What do two instances need? (several) A. Sticky sessions B. Shared keys C. Different application names

<details><summary>Answer</summary>

A and B. The application name for the keys must match. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 How does readiness differ from liveness?

<details><summary>Answer</summary>

Readiness controls traffic, liveness controls restarts. → [Expert](expert.en.md)

</details>

## 9. 🔴 Why does a client keep reconnecting behind a proxy?

<details><summary>Answer</summary>

The proxy timeout is shorter than the keep-alive interval. → [Expert](expert.en.md)

</details>

## 10. 🔴 What must a static server do on `/orders/5`?

<details><summary>Answer</summary>

Return `index.html`. → [Expert](expert.en.md)

</details>
