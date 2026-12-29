---
title: "Blazor"
lang: en
track: blazor
kind: track
doc: overview
slug: blazor
tags: [blazor, razor-components, aspnet-core, webassembly, csharp]
versions: ".NET 11"
default_level: 6
status: draft
updated: 2026-12-28
---

# Blazor

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Blazor is the part of ASP.NET Core for web UI in C#. The UI is built from Razor components; the same component can be rendered statically on the server, work interactively over a SignalR connection, or run in the browser on WebAssembly. The track builds on the [C# track](../csharp/overview.en.md): the language, async/await and ASP.NET Core are not repeated here.

## Environment

| What | Tool |
|---|---|
| SDK | .NET 11 SDK |
| Editor | Visual Studio, Rider or VS Code with C# Dev Kit |
| New project | `dotnet new blazor` |
| Module code | `code/Code.slnx`: `Examples/` and `Solutions/` (Razor class libraries), `Tests/` (xUnit v3 and bUnit) |
| Run all module tests | `dotnet test` in `code/` |
| Run one example | `dotnet test --filter-method "*Name*"` in `code/` |

The terms of the track are collected in the [glossary](glossary.en.md).

## Roadmap

Modules are generated at level 6 by default: theory, quiz, exercises, code and tests.

### Part 1. Fundamentals

- [01 · The first app](modules/01-first-app/overview.en.md) — project template, structure, render modes in brief
- [02 · Components and Razor](modules/02-components-and-razor/overview.en.md) — Razor syntax, parameters, `ChildContent`, CSS isolation
- [03 · Data binding and events](modules/03-data-binding-and-events/overview.en.md) — `@bind`, `EventCallback`, async handlers
- [04 · Component composition](modules/04-component-composition/overview.en.md) — templates, cascading values, `@ref`, generic components
- [05 · Lifecycle](modules/05-lifecycle/overview.en.md) — `OnInitialized`, `OnParametersSet`, `OnAfterRender`, disposal
- [06 · Routing and navigation](modules/06-routing-and-navigation/overview.en.md) — `@page`, route and query parameters, `NavigationManager`, layouts
- [07 · Forms and validation](modules/07-forms-and-validation/overview.en.md) — `EditForm`, inputs, `DataAnnotations`, forms in static rendering

### Part 2. Advanced topics

- [08 · Render modes](modules/08-render-modes/overview.en.md) — static SSR, Interactive Server, WebAssembly, Auto, prerendering, boundaries
- [09 · DI and state](modules/09-dependency-injection-and-state/overview.en.md) — service lifetimes, shared state, persistence across prerendering
- [10 · Data and HTTP](modules/10-data-and-http/overview.en.md) — `HttpClient`, streaming rendering, EF Core, cancellation
- [11 · JavaScript interop](modules/11-js-interop/overview.en.md) — calls in both directions, modules, element references
- [12 · Authentication and authorization](modules/12-authentication/overview.en.md) — `AuthorizeView`, `[Authorize]`, Identity
- [13 · Errors and logging](modules/13-error-handling-and-logging/overview.en.md) — `ErrorBoundary`, circuit diagnostics, metrics
- [14 · Testing with bUnit](modules/14-testing-bunit/overview.en.md) — rendering, queries, events, test doubles, end-to-end with Playwright

### Part 3. Expert topics

- [15 · Rendering performance](modules/15-rendering-performance/overview.en.md) — `ShouldRender`, `@key`, virtualization, the render tree
- [16 · WebAssembly in depth](modules/16-webassembly-in-depth/overview.en.md) — loading, trimming, AOT, lazy assemblies, PWA
- [17 · Interactive Server in depth](modules/17-interactive-server-in-depth/overview.en.md) — circuits, reconnection, memory, scaling SignalR
- [18 · Security](modules/18-security/overview.en.md) — XSS, CSRF, trusting the client, CSP
- [19 · Deployment](modules/19-deployment/overview.en.md) — publishing, containers, static hosting, sticky sessions
- [20 · Application architecture](modules/20-architecture/overview.en.md) — solution structure, Razor class libraries, MAUI Blazor Hybrid

## Code review

[Code review tasks](code-review/overview.en.md): changes from PRs with planted problems, topics mixed.

## Libraries

- [QuickGrid](libraries/quickgrid/overview.en.md) — the data grid from the ASP.NET Core team
- [MudBlazor](libraries/mudblazor/overview.en.md) — a Material Design component set
- [bUnit](libraries/bunit/overview.en.md) — testing components without a browser

## Recipes

- [A virtualized data grid](recipes/data-grid-virtualization/overview.en.md) — paged loading and sorting of a large set
- [Sign-in with ASP.NET Core Identity](recipes/identity-auth/overview.en.md) — registration, roles, protected pages
- [A real-time dashboard](recipes/realtime-dashboard/overview.en.md) — live updates from a background service

## Projects

- [A task board](projects/task-board/overview.en.md) — CRUD, authorization, two render modes and tests

## Related tracks

- [C#](../csharp/overview.en.md) — the language, ASP.NET Core, EF Core and testing
- [WPF](../wpf/overview.en.md) — a desktop interface in C# and XAML
- [React](../react/overview.en.md), [Angular](../angular/overview.en.md) — the same component ideas in TypeScript
- [Testing](../testing/overview.en.md)

## Sources

- [ASP.NET Core Blazor overview](https://learn.microsoft.com/aspnet/core/blazor/?view=aspnetcore-11.0)
- [Render modes](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
