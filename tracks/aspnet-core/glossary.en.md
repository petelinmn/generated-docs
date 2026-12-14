---
title: "Glossary: ASP.NET Core"
lang: en
track: aspnet-core
kind: track
doc: glossary
slug: aspnet-core
tags: [aspnet-core, glossary]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Glossary: ASP.NET Core

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are lightly highlighted in the text and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## Host

<!-- match: `IHost`, application host -->

The object that assembles configuration, logging, services and the server and manages their start and stop. [More](modules/01-hosting/basics.en.md)

## Kestrel

<!-- match: =Kestrel -->

The built-in cross-platform web server of ASP.NET Core. [More](modules/01-hosting/basics.en.md)

## Hosting environment

<!-- match: environment name -->

The Development, Staging or Production label that affects settings and behaviour. [More](modules/01-hosting/basics.en.md)

## Middleware

<!-- match: middleware -->

A pipeline link that processes the request and response and decides whether to call the next one. [More](modules/02-middleware/basics.en.md)

## Endpoint

<!-- match: endpoint, endpoints -->

A handler bound to an HTTP method and a path template. [More](modules/03-routing/basics.en.md)

## Route constraint

<!-- match: route constraint, route constraints -->

A condition in a template, such as `{id:int}`, without which the route does not match. [More](modules/03-routing/basics.en.md)

## Parameter binding

<!-- match: parameter binding, model binding -->

Filling handler arguments with values from the route, query string, body and dependency container. [More](modules/04-minimal-apis/basics.en.md)

## Endpoint filter

<!-- match: endpoint filter, endpoint filters, `AddEndpointFilter` -->

A wrapper around a Minimal API handler with access to its arguments and result. [More](modules/04-minimal-apis/basics.en.md)

## Controller

<!-- match: controller, controllers -->

An MVC class whose methods (actions) handle requests. [More](modules/05-controllers-and-mvc/basics.en.md)

## ProblemDetails

<!-- match: `ProblemDetails`, ~ProblemDetails -->

A standard JSON format for describing an HTTP API error (RFC 9457). [More](modules/06-binding-and-validation/basics.en.md)

## Request scope

<!-- match: request scope, scope per request -->

A dependency container area that lives for one request: scoped services are created and disposed in it. [More](modules/07-configuration-and-di/basics.en.md)

## Captive dependency

<!-- match: captive dependency -->

A mistake where a long-lived service holds a short-lived one forever. [More](modules/07-configuration-and-di/basics.en.md)

## IExceptionHandler

<!-- match: `IExceptionHandler` -->

An interface that turns exceptions into responses in one place; called by the exception handling middleware. [More](modules/08-error-handling/basics.en.md)

## Authentication scheme

<!-- match: authentication scheme, authentication schemes -->

A named pair of an authentication handler and its settings, for example a cookie or a bearer token. [More](modules/09-authentication/basics.en.md)

## Claim

<!-- match: claim, claims, `Claim` -->

A statement about a user: a "type, value" pair, for example a name or a role. [More](modules/09-authentication/basics.en.md)

## Authorization policy

<!-- match: authorization policy, authorization policies -->

A named set of requirements a user must satisfy. [More](modules/10-authorization/basics.en.md)

## OpenAPI

<!-- match: OpenAPI -->

A standard machine-readable description of an HTTP API: paths, parameters, responses and schemas. [More](modules/11-openapi-and-versioning/basics.en.md)

## Output caching

<!-- match: output caching, output cache -->

Caching whole responses on the ASP.NET Core server according to set rules. [More](modules/12-caching/basics.en.md)

## Cache stampede

<!-- match: cache stampede, stampede -->

A situation where many requests compute the same missing cache value at once. [More](modules/12-caching/basics.en.md)

## ETag

<!-- match: `ETag`, ~ETag -->

A header with a resource version mark used for conditional requests. [More](modules/12-caching/basics.en.md)

## IHttpClientFactory

<!-- match: `IHttpClientFactory`, ~IHttpClientFactory -->

A factory that hands out configured HttpClient instances and reuses their handlers with a connection pool. [More](modules/13-http-clients/basics.en.md)

## Circuit breaker

<!-- match: circuit breaker -->

A protection that stops calling a failing service for a while after a series of failures. [More](modules/13-http-clients/basics.en.md)

## Background service

<!-- match: background service, background services, `BackgroundService`, `IHostedService` -->

Code the host starts together with the application and stops when it shuts down. [More](modules/14-background-services/basics.en.md)

## WebApplicationFactory

<!-- match: `WebApplicationFactory`, `WebApplicationFactory<T>`, ~WebApplicationFactory -->

A class from Microsoft.AspNetCore.Mvc.Testing that brings the application up in memory for integration tests. [More](modules/15-integration-testing/basics.en.md)

## Reverse proxy

<!-- match: reverse proxy -->

A server in front of the application that accepts client requests and passes them on: terminates TLS, balances, caches. [More](modules/16-kestrel-and-protocols/basics.en.md)

## Native AOT

<!-- match: Native AOT -->

Compiling an application to native code ahead of time, without a JIT at run time. [More](modules/17-performance-and-aot/basics.en.md)

## Rate limiting

<!-- match: rate limiting, rate limiter -->

Limiting the number of requests per period of time or at once. [More](modules/17-performance-and-aot/basics.en.md)

## SignalR

<!-- match: SignalR -->

An ASP.NET Core library for two-way real-time communication: the server calls client methods and vice versa. [More](modules/18-realtime-and-grpc/basics.en.md)

## gRPC

<!-- match: gRPC -->

A remote procedure call protocol with a Protocol Buffers contract over HTTP/2. [More](modules/18-realtime-and-grpc/basics.en.md)

## Server-Sent Events

<!-- match: Server-Sent Events, SSE -->

A stream of events from the server to the client inside one HTTP response. [More](modules/18-realtime-and-grpc/basics.en.md)

## Health check

<!-- match: health check, health checks -->

A check or endpoint by which an orchestrator learns whether a service is alive and ready for requests. [More](modules/19-deployment-and-observability/basics.en.md)

## OpenTelemetry

<!-- match: OpenTelemetry -->

An open standard and set of libraries for collecting logs, metrics and traces. [More](modules/19-deployment-and-observability/basics.en.md)

## Razor Pages

<!-- match: Razor Pages -->

An ASP.NET Core model for server-side HTML pages: .cshtml markup and a class with request handlers. [More](modules/20-razor-pages/basics.en.md)
