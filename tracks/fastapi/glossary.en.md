---
title: "Glossary: FastAPI"
lang: en
track: fastapi
kind: track
doc: glossary
slug: fastapi
tags: [fastapi, glossary]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Glossary: FastAPI

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## ASGI

<!-- match: ASGI -->

The interface between an asynchronous web server and a Python application. [More](modules/01-first-api/basics.en.md)

## Uvicorn

<!-- match: Uvicorn, `uvicorn` -->

An ASGI server: it accepts connections and calls the application. [More](modules/01-first-api/basics.en.md)

## OpenAPI

<!-- match: OpenAPI -->

A standard description of an HTTP API in JSON or YAML, used to build documentation and clients. [More](modules/01-first-api/basics.en.md)

## Path parameter

<!-- match: path parameter, path parameters -->

A part of the address in braces passed as a function argument. [More](modules/01-first-api/basics.en.md)

## Query parameter

<!-- match: query string, query parameter, query parameters -->

A "name=value" pair after `?` in an address. [More](modules/02-parameters-and-bodies/basics.en.md)

## multipart/form-data

<!-- match: `multipart/form-data`, `multipart` -->

A request body format of several parts, used for file uploads. [More](modules/02-parameters-and-bodies/advanced.en.md)

## response_model

<!-- match: `response_model` -->

The model FastAPI validates and filters a response with. [More](modules/03-pydantic-models/basics.en.md)

## HTTPException

<!-- match: `HTTPException` -->

An exception that becomes an HTTP response with the given status. [More](modules/03-pydantic-models/basics.en.md)

## Dependency (FastAPI)

<!-- match: `Depends`, dependency, dependencies -->

A function whose result FastAPI computes and passes to a handler. [More](modules/04-dependencies/basics.en.md)

## CORS

<!-- match: CORS -->

A mechanism by which a server lets a browser give a response to scripts of another origin. [More](modules/05-errors-and-middleware/basics.en.md)

## Middleware (FastAPI)

<!-- match: middleware -->

A layer around the application that runs for every request. [More](modules/05-errors-and-middleware/basics.en.md)

## Event loop

<!-- match: event loop -->

A worker that advances asynchronous tasks in turn on one thread. [More](modules/06-async-and-concurrency/basics.en.md)

## Thread pool

<!-- match: thread pool -->

A set of ready threads that run blocking code. [More](modules/06-async-and-concurrency/basics.en.md)
