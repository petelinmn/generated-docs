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
