---
title: "Glossary: Rust: web services"
lang: en
track: rust-web
kind: track
doc: glossary
slug: rust-web
tags: [rust-web, glossary]
versions: "Rust 1.101, axum 0.8, Tower 0.5"
status: draft
updated: 2026-12-31
---

# Glossary: Rust: web services

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## hyper

<!-- match: hyper -->

A Rust library implementing the HTTP protocol. [More](modules/01-axum-hyper-tower/basics.en.md)

## Tower service

<!-- match: Tower service, `Service` -->

A trait "take a request and asynchronously return a response". [More](modules/01-axum-hyper-tower/basics.en.md)

## Handler

<!-- match: handler, handlers -->

An async function answering a route's request. [More](modules/01-axum-hyper-tower/basics.en.md)

## Extractor

<!-- match: extractor, extractors -->

A handler argument type that gets a value from the request. [More](modules/02-extractors-and-responses/basics.en.md)

## Rejection

<!-- match: rejection, rejections, `Rejection` -->

The response a client gets when an extractor cannot parse the request. [More](modules/02-extractors-and-responses/basics.en.md)

## Deserialization

<!-- match: deserialization -->

Turning text or bytes into a value of a type. [More](modules/02-extractors-and-responses/basics.en.md)

## Middleware

<!-- match: middleware -->

Code around a handler that sees the request and the response. [More](modules/03-middleware/basics.en.md)

## Request extensions

<!-- match: request extensions, extensions -->

A store of values travelling with a request inside the server. [More](modules/03-middleware/basics.en.md)
