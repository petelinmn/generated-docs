---
title: "Glossary: Go web services"
lang: en
track: go-web
kind: track
doc: glossary
slug: go-web
tags: [go-web, glossary]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# Glossary: Go web services

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## http.Handler

<!-- match: `http.Handler`, `Handler`, `HandlerFunc` -->

An interface with the `ServeHTTP` method: the basis of all HTTP in Go. [More](modules/01-net-http/basics.en.md)

## ServeMux

<!-- match: `ServeMux` -->

The standard Go router: chooses a handler by method, host and path. [More](modules/01-net-http/basics.en.md)

## Graceful shutdown

<!-- match: graceful shutdown, `Shutdown` -->

Stopping a server while letting current requests finish. [More](modules/01-net-http/advanced.en.md)

## multipart

<!-- match: multipart, `multipart/form-data` -->

A request body format of several parts: form fields and files. [More](modules/02-requests-and-responses/basics.en.md)

## Problem Details

<!-- match: Problem Details, `application/problem+json` -->

A standard HTTP API error format (RFC 9457). [More](modules/02-requests-and-responses/advanced.en.md)

## Middleware

<!-- match: middleware -->

A function wrapping a handler and doing shared work before and after it. [More](modules/03-middleware/basics.en.md)

## CSRF

<!-- match: CSRF -->

Request forgery: another site sends a request on the user's behalf with their cookies. [More](modules/03-middleware/advanced.en.md)

## CORS

<!-- match: CORS -->

Browser rules allowing a page to read responses from another origin. [More](modules/03-middleware/advanced.en.md)

## Router

<!-- match: router, routers -->

A handler that picks another handler by method and path. [More](modules/04-routers-and-frameworks/basics.en.md)

## JWT

<!-- match: JWT, JWTs -->

A signed token with claims about a user in JSON form. [More](modules/06-authentication/basics.en.md)

## bcrypt

<!-- match: bcrypt -->

A deliberately slow salted password hashing function. [More](modules/06-authentication/basics.en.md)
