---
title: "Glossary: REST API"
lang: en
track: rest
kind: track
doc: glossary
slug: rest
tags: [rest, glossary]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Glossary: REST API

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of concepts. On the site these words are tinted in the text, and a click opens the explanation.

## Safe method

<!-- match: safe method, safe methods -->

A method that only reads by its meaning and does not ask to change state. [More](modules/01-http-basics/advanced.en.md)

## Idempotency

<!-- match: idempotent, idempotency -->

A property of an operation: repeating it has the same effect on the server as one call. [More](modules/01-http-basics/advanced.en.md)

## Status code

<!-- match: status code, status codes -->

A three-digit number in an HTTP response that reports the result of a request. [More](modules/01-http-basics/basics.en.md)

## Resource

<!-- match: =Resource -->

Anything an API names with an address: a product, an order, a collection, a cancellation. [More](modules/03-resource-modeling/basics.en.md)

## Statelessness

<!-- match: statelessness, stateless -->

The server keeps no session state: a request carries everything needed to process it. [More](modules/02-rest-constraints/basics.en.md)

## ETag

<!-- match: `ETag`, ETag -->

A version mark of a representation, used to revalidate a cache and to prevent lost updates. [More](modules/02-rest-constraints/basics.en.md)

## Conditional request

<!-- match: conditional request, conditional requests -->

A request with a condition (`If-None-Match`, `If-Match`) performed only when it holds. [More](modules/02-rest-constraints/expert.en.md)

## HATEOAS

<!-- match: HATEOAS -->

The client learns the available actions from links in server responses. [More](modules/02-rest-constraints/basics.en.md)

## JSON Merge Patch

<!-- match: Merge Patch, JSON Merge Patch -->

A `PATCH` format in which the sent fields replace the old ones and `null` removes a field. [More](modules/04-methods-and-status-codes/basics.en.md)

## Content negotiation

<!-- match: content negotiation -->

Choosing a representation of a resource by the `Accept-*` headers. [More](modules/05-representations/basics.en.md)

## Problem Details

<!-- match: Problem Details, `application/problem+json` -->

The standard error body format of an HTTP API (RFC 9457). [More](modules/06-errors/basics.en.md)

## Cursor pagination

<!-- match: cursor pagination, keyset pagination -->

Returning a collection in parts, where the next part starts after the key of the last item. [More](modules/07-collections/basics.en.md)

## Lost update

<!-- match: lost update, lost updates -->

A write based on an old version erases someone else's changes. [More](modules/08-caching-and-concurrency/basics.en.md)

## Idempotency key

<!-- match: idempotency key, idempotency keys -->

A client-made value by which the server recognises a retry of the same request. [More](modules/09-reliability/basics.en.md)

## Rate limiting

<!-- match: rate limiting, rate limit, rate limits -->

Rejecting with `429` when a client sends requests more often than allowed. [More](modules/09-reliability/basics.en.md)

## BOLA

<!-- match: BOLA, IDOR -->

Access to someone else's object by substituting an identifier when the server does not check the owner. [More](modules/10-security/basics.en.md)

## CORS

<!-- match: CORS -->

A browser rule: responses of another origin are available to a page only with the server's permission. [More](modules/10-security/basics.en.md)

## Bearer token

<!-- match: bearer token, bearer tokens -->

A string that grants access to anyone who presents it. [More](modules/10-security/basics.en.md)

## OpenAPI

<!-- match: OpenAPI -->

A standard machine-readable format for describing an HTTP API. [More](modules/11-openapi-and-contracts/basics.en.md)

## Breaking change

<!-- match: breaking change, breaking changes -->

A change after which a previously correct client stops working. [More](modules/12-versioning-and-evolution/basics.en.md)

## Webhook

<!-- match: webhook, webhooks -->

A request the server itself sends to a client's address when an event happens. [More](modules/13-events-and-webhooks/basics.en.md)

## Server-Sent Events

<!-- match: SSE, Server-Sent Events -->

A stream of events from the server in an HTTP response that does not end. [More](modules/13-events-and-webhooks/basics.en.md)

## HMAC

<!-- match: HMAC -->

A hash computed with a shared secret: it confirms the sender and the message integrity. [More](modules/13-events-and-webhooks/basics.en.md)
