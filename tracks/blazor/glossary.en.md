---
title: "Glossary: Blazor"
lang: en
track: blazor
kind: track
doc: glossary
slug: blazor
tags: [blazor, glossary]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Glossary: Blazor

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the terms. On the site these words are slightly highlighted in the text, a click opens the explanation. The highlighting can be switched off with the term hints toggle in the site header.

## Component

<!-- match: ~component, ~components, =Component -->

A piece of UI with its own markup and behaviour: a `.razor` file that the compiler turns into a class. [Read more](modules/02-components-and-razor/basics.en.md)

## Razor

<!-- match: =Razor -->

A syntax that puts C# into HTML through the `@` character. [Read more](modules/02-components-and-razor/basics.en.md)

## Render mode

<!-- match: render mode, render modes, `@rendermode` -->

Where and how a component runs: statically on the server, interactively on the server, in WebAssembly, or Auto. [Read more](modules/01-first-app/advanced.en.md)

## Prerendering

<!-- match: prerendering, prerender, prerendered -->

The first rendering of a component to HTML on the server before it becomes interactive. [Read more](modules/01-first-app/advanced.en.md)

## Circuit

<!-- match: circuit, circuits -->

The state of one user in Interactive Server: components in server memory and a connection to the browser. [Read more](modules/01-first-app/advanced.en.md)

## WebAssembly

<!-- match: webassembly, wasm -->

A bytecode format executed by the browser; client-side .NET runs on it. [Read more](modules/01-first-app/basics.en.md)

## SignalR

<!-- match: =SignalR -->

An ASP.NET Core library for two-way real-time communication; Interactive Server runs over it. [Read more](modules/01-first-app/advanced.en.md)

## RenderFragment

<!-- match: =RenderFragment, `ChildContent` -->

A delegate holding a piece of markup; this is how a parent passes nested content to a component. [Read more](modules/02-components-and-razor/basics.en.md)

## Attribute splatting

<!-- match: splatting, `CaptureUnmatchedValues`, `@attributes` -->

Collecting undeclared attributes into a dictionary and applying them to an HTML element. [Read more](modules/02-components-and-razor/advanced.en.md)

## CSS isolation

<!-- match: css isolation, `::deep` -->

Styles in `Name.razor.css` that apply only to their own component. [Read more](modules/02-components-and-razor/advanced.en.md)

## Data binding

<!-- match: data binding, two-way binding, `@bind` -->

A two-way connection between a component field and an input element. [Read more](modules/03-data-binding-and-events/basics.en.md)

## EventCallback

<!-- match: =EventCallback -->

An event parameter type that re-renders the receiver after it is invoked. [Read more](modules/03-data-binding-and-events/advanced.en.md)

## Renderer dispatcher

<!-- match: dispatcher, `InvokeAsync` -->

The synchronization context of Blazor: all component code runs in it, one piece at a time. [Read more](modules/03-data-binding-and-events/expert.en.md)

## Cascading value

<!-- match: cascading value, cascading values, `CascadingValue`, `CascadingParameter` -->

A value an ancestor passes to a whole subtree without a parameter on every level. [Read more](modules/04-component-composition/basics.en.md)

## Generic component

<!-- match: generic component, generic components, `@typeparam` -->

A component with a type parameter, such as a table for any records. [Read more](modules/04-component-composition/basics.en.md)

## Component lifecycle

<!-- match: lifecycle, `OnInitialized`, `OnInitializedAsync`, `OnParametersSet`, `OnAfterRender` -->

The sequence of methods from receiving parameters to disposing of a component. [Read more](modules/05-lifecycle/basics.en.md)

## Routing

<!-- match: routing, router, `Router`, `@page` -->

Choosing a page by the address and filling its parameters. [Read more](modules/06-routing-and-navigation/basics.en.md)

## Layout

<!-- match: layout, layouts, `LayoutComponentBase`, `@layout` -->

A component with the common part of pages; a page is rendered where `@Body` stands. [Read more](modules/06-routing-and-navigation/basics.en.md)

## Enhanced navigation

<!-- match: enhanced navigation -->

A transition without a full reload: new HTML is fetched and applied onto the current DOM. [Read more](modules/06-routing-and-navigation/expert.en.md)

## EditContext

<!-- match: =EditContext -->

The object of a form: the model, modified fields and validation messages. [Read more](modules/07-forms-and-validation/advanced.en.md)

## CSRF

<!-- match: =CSRF, `UseAntiforgery` -->

An attack where another site sends a request on behalf of a signed-in user. [Read more](modules/07-forms-and-validation/expert.en.md)

## State container

<!-- match: state container -->

A service with data and a change event that components subscribe to. [Read more](modules/09-dependency-injection-and-state/basics.en.md)

## Streaming rendering

<!-- match: streaming rendering, `StreamRendering` -->

A static response in parts: a placeholder first, the finished markup later. [Read more](modules/10-data-and-http/advanced.en.md)

## JavaScript interop

<!-- match: js interop, javascript interop, `IJSRuntime`, `JSInvokable` -->

Calls from C# to JavaScript and back. [Read more](modules/11-js-interop/basics.en.md)

## ClaimsPrincipal

<!-- match: =ClaimsPrincipal, `ClaimsIdentity` -->

A user in .NET: a set of claims about them. [Read more](modules/12-authentication/expert.en.md)

## Error boundary

<!-- match: ErrorBoundary, error boundary, error boundaries -->

A component that shows fallback markup instead of a descendant that threw. [Read more](modules/13-error-handling-and-logging/basics.en.md)

## bUnit

<!-- match: bUnit -->

A library that renders Blazor components in tests without a browser. [Read more](modules/14-testing-bunit/basics.en.md)

## List virtualization

<!-- match: `Virtualize`, virtualization -->

Rendering only the visible part of a long list. [Read more](modules/15-rendering-performance/advanced.en.md)

## Trimming

<!-- match: trimming, Trimming -->

Removing unused code on publishing to make the application smaller. [Read more](modules/16-webassembly-in-depth/expert.en.md)

## AOT compilation

<!-- match: AOT -->

Compiling code to native form (WebAssembly in a browser) before running rather than at run time. [Read more](modules/16-webassembly-in-depth/expert.en.md)

## Sticky sessions

<!-- match: sticky sessions, Sticky sessions, session affinity -->

A load balancer sends requests of one client to the same server. [Read more](modules/17-interactive-server-in-depth/advanced.en.md)

## XSS (cross-site scripting)

<!-- match: XSS -->

Someone else's script running on your page because untrusted data was printed as markup. [Read more](modules/18-security/basics.en.md)

## Content Security Policy

<!-- match: CSP, Content Security Policy -->

A header listing where a page is allowed to load and run resources from. [Read more](modules/18-security/expert.en.md)

## Data Protection

<!-- match: Data Protection -->

The ASP.NET Core subsystem that encrypts cookies, antiforgery tokens and other state; copies of an application need shared keys. [Read more](modules/19-deployment/advanced.en.md)

## View model

<!-- match: view model, view models -->

A class that keeps the state and logic of a screen apart from markup. [Read more](modules/20-architecture/advanced.en.md)

## QuickGrid

<!-- match: QuickGrid -->

A data table component for Blazor from the ASP.NET Core team. [Read more](libraries/quickgrid/basics.en.md)

## MudBlazor

<!-- match: MudBlazor -->

A third-party Blazor component library in the Material Design style. [Read more](libraries/mudblazor/basics.en.md)

## Debounce

<!-- match: debounce -->

Delaying an action until the input pauses: a new event cancels the previous wait. [Read more](recipes/data-grid-virtualization/advanced.en.md)

## Seek pagination

<!-- match: Seek pagination, keyset -->

Selecting the next portion after the last seen key instead of skipping `OFFSET` rows. [Read more](recipes/data-grid-virtualization/expert.en.md)

## SignInManager

<!-- match: SignInManager -->

The ASP.NET Core Identity service that signs users in and out: it checks the password and issues the cookie. [Read more](recipes/identity-auth/basics.en.md)

## Security stamp

<!-- match: security stamp, SecurityStamp -->

A value of the user whose copy lies in the cookie; after it changes, old sign-ins stop working at the next check. [Read more](recipes/identity-auth/advanced.en.md)

## BackgroundService

<!-- match: BackgroundService -->

The base class for a background task that lives as long as the application. [Read more](recipes/realtime-dashboard/basics.en.md)

## `Channel<T>`

<!-- match: =Channel -->

A queue that passes values between a producer and a consumer; it can be bounded in size. [Read more](recipes/realtime-dashboard/advanced.en.md)
