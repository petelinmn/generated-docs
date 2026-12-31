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

## JWT

<!-- match: =JWT -->

A signed token with data about a user and a time limit. Anyone can read it, nobody can change it unnoticed. [More](modules/08-security/basics.en.md)

## Password hash

<!-- match: password hash, password hashing -->

An irreversible slow fingerprint of a password with a salt. [More](modules/08-security/basics.en.md)

## Token scope

<!-- match: scope, scopes -->

The list of actions allowed to a token. [More](modules/08-security/advanced.en.md)

## Refresh token

<!-- match: refresh token, refresh tokens -->

A long-lived revocable token used to issue a new short access token. [More](modules/08-security/advanced.en.md)

## Database session

<!-- match: `Session`, `AsyncSession`, `sessionmaker` -->

A work area of one request: gathers changes and commits them in one transaction. [More](modules/07-database/basics.en.md)

## SQLAlchemy engine

<!-- match: `create_engine`, `create_async_engine` -->

An object for the whole application: knows the database address and keeps a connection pool. [More](modules/07-database/basics.en.md)

## Connection pool

<!-- match: connection pool, `pool_size` -->

A set of open database connections that are reused. [More](modules/07-database/expert.en.md)

## APIRouter

<!-- match: `APIRouter`, `include_router` -->

A group of routes with its own prefix, tags and dependencies, connected to an application. [More](modules/10-project-structure/basics.en.md)

## Lifespan

<!-- match: `lifespan` -->

A function opening shared resources when an application starts and closing them when it stops. [More](modules/10-project-structure/basics.en.md)

## Application settings

<!-- match: `BaseSettings`, `SecretStr` -->

A class reading environment variables and checking their types at the start. [More](modules/10-project-structure/basics.en.md)

## TestClient

<!-- match: `TestClient` -->

A client for tests: calls the application in memory, without a server and a network. [More](modules/09-testing/basics.en.md)

## Dependency override

<!-- match: `dependency_overrides` -->

A dictionary of replacements: during a test another function is called instead of the real dependency. [More](modules/09-testing/basics.en.md)

## SSE

<!-- match: =SSE, `EventSourceResponse`, `EventSource` -->

A stream of events from a server to a browser over ordinary HTTP with automatic reconnecting. [More](modules/11-websockets-and-streaming/basics.en.md)

## WebSocket

<!-- match: =WebSocket -->

A permanent two-way channel between a client and a server. [More](modules/11-websockets-and-streaming/basics.en.md)

## JSON Lines

<!-- match: =JSON Lines -->

A stream format: one JSON object per line. [More](modules/11-websockets-and-streaming/expert.en.md)

## ASGI scope

<!-- match: `scope["type"]`, `receive`, `send` -->

A description of a connection (method, path, headers) and two functions for exchanging messages. [More](modules/12-asgi-internals/basics.en.md)

## Starlette

<!-- match: =Starlette -->

A light ASGI framework on which FastAPI is built: routes, requests, responses, middleware. [More](modules/12-asgi-internals/basics.en.md)

## Graceful shutdown

<!-- match: graceful stop, graceful shutdown -->

A stop in which a server takes no new requests but finishes the started ones. [More](modules/13-production/basics.en.md)

## Readiness

<!-- match: `/health/ready`, readiness -->

The check "may requests be sent"; on failure the platform removes the process from balancing. [More](modules/13-production/basics.en.md)

## Liveness

<!-- match: `/health/live`, liveness -->

The check "the process has not hung"; on failure the platform restarts it. [More](modules/13-production/basics.en.md)
