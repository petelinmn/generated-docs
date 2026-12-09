---
title: "Glossary: Angular"
lang: en
track: angular
kind: track
doc: glossary
slug: angular
tags: [angular, glossary]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-09
---

# Glossary: Angular

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Component

<!-- match: =Component, ~component, ~components -->

A class with a template and styles that describes a piece of UI; declared with the `@Component` decorator. [More](modules/01-basics-and-cli/basics.en.md)

## Angular CLI

<!-- match: angular cli, `ng`, `ng serve`, `ng build`, `ng generate` -->

The command line tool for creating, building, serving and generating code. [More](modules/01-basics-and-cli/basics.en.md)

## Standalone component

<!-- match: standalone, standalone component, standalone components -->

A component that lists its own dependencies in `imports`, without an `NgModule`. [More](modules/01-basics-and-cli/basics.en.md)

## Template

<!-- match: ~template, ~templates -->

A component's HTML with data bindings, control-flow blocks (`@if`, `@for`) and directives. [More](modules/02-templates/basics.en.md)

## Data binding

<!-- match: data binding, property binding, event binding -->

A link between template and class: interpolation `{{ }}`, properties `[x]`, events `(x)`, two-way `[(x)]`. [More](modules/02-templates/basics.en.md)

## Control flow

<!-- match: control flow, `@if`, `@for`, `@switch`, `@defer` -->

Built-in template syntax for conditions, loops and deferred loading; it replaces `*ngIf` and `*ngFor`. [More](modules/02-templates/basics.en.md)

## Signal

<!-- match: signal, signals -->

A reactive value that notifies dependent consumers when it changes. [More](modules/03-signals/basics.en.md)

## Computed and effect

<!-- match: `computed`, `effect`, `linkedSignal` -->

`computed` derives a value from other signals and caches it; `effect` runs a side effect when they change. [More](modules/03-signals/basics.en.md)

## Input and output

<!-- match: `input`, `output`, `@Input`, `@Output`, `model` -->

The way to pass data into a component and receive events from it. [More](modules/04-component-interaction/basics.en.md)

## Dependency injection

<!-- match: dependency injection, `inject` -->

Angular creates dependency objects and hands them over through the constructor or the `inject()` function. [More](modules/05-dependency-injection/basics.en.md)

## Provider

<!-- match: provider, providers -->

A rule by which an injector creates a value for a token. [More](modules/05-dependency-injection/basics.en.md)

## Injector

<!-- match: injector, injectors -->

A dependency container; injectors form a hierarchy (element → module → root). [More](modules/05-dependency-injection/basics.en.md)

## InjectionToken

<!-- match: injectiontoken -->

A key for a dependency that has no class (configuration, interface). [More](modules/05-dependency-injection/basics.en.md)

## Directive

<!-- match: directive, directives -->

A class that adds behaviour to a template element: attribute and structural directives. [More](modules/06-directives-and-pipes/basics.en.md)

## Pipe

<!-- match: pipe, pipes -->

Transforms a value right in the template: `{{ date | date }}`. [More](modules/06-directives-and-pipes/basics.en.md)

## Router

<!-- match: router, routing -->

Maps URLs to components and handles navigation in a single-page application. [More](modules/07-routing/basics.en.md)

## Guard

<!-- match: guard, guards, `canactivate`, `canmatch` -->

A function that allows or blocks navigation to a route. [More](modules/07-routing/basics.en.md)

## Resolver

<!-- match: resolver, resolvers -->

Loads data before a route is activated. [More](modules/07-routing/basics.en.md)

## Lazy loading

<!-- match: lazy loading, `loadcomponent`, `loadchildren` -->

A route's code is loaded as a separate chunk only on first navigation. [More](modules/07-routing/basics.en.md)

## HttpClient

<!-- match: httpclient -->

A service for HTTP requests that returns an Observable. [More](modules/08-http/basics.en.md)

## Interceptor

<!-- match: interceptor, interceptors -->

A function that intercepts every HTTP request and response: tokens, errors, caching. [More](modules/08-http/basics.en.md)

## Reactive forms

<!-- match: reactive forms, reactive form, `formgroup`, `formcontrol` -->

Forms whose model is defined in code (`FormGroup`, `FormControl`) rather than in the template. [More](modules/09-forms/basics.en.md)

## Validator

<!-- match: validator, validators -->

A function that checks a control's value and returns errors or `null`. [More](modules/09-forms/basics.en.md)

## Observable

<!-- match: observable, observables -->

A stream of values over time; subscribing starts it, unsubscribing stops it. [More](modules/10-rxjs-in-angular/basics.en.md)

## async pipe

<!-- match: `async`, async pipe -->

Subscribes to an Observable in the template and unsubscribes when the component is destroyed. [More](modules/10-rxjs-in-angular/basics.en.md)

## Zone.js

<!-- match: zone.js, ngzone -->

A library that patches async APIs so Angular knows when to run change detection. [More](modules/12-change-detection/basics.en.md)

## Change detection

<!-- match: change detection -->

The mechanism that updates the DOM when data has changed. [More](modules/12-change-detection/basics.en.md)

## OnPush

<!-- match: onpush, `changedetectionstrategy` -->

A strategy where a component is checked only on input change, event or signal. [More](modules/12-change-detection/basics.en.md)

## Zoneless

<!-- match: zoneless -->

A mode without Zone.js: signals and events trigger change detection. [More](modules/12-change-detection/basics.en.md)

## NgRx

<!-- match: ngrx, signalstore -->

A state management library based on actions and reducers; a SignalStore flavour exists. [More](modules/11-state-management/basics.en.md)

## TestBed

<!-- match: testbed, `componentfixture` -->

A tool for configuring an Angular test module and creating components in tests. [More](modules/13-testing/basics.en.md)

## ViewEncapsulation

<!-- match: viewencapsulation, shadow dom, style encapsulation -->

Determines how a component's styles are isolated from the rest of the page. [More](modules/14-styling-and-animations/basics.en.md)

## SSR and hydration

<!-- match: =SSR, hydration, server-side rendering -->

The server returns ready HTML and the browser "brings it to life" without re-rendering the DOM. [More](modules/16-ssr-and-hydration/basics.en.md)

## Dynamic component

<!-- match: dynamic component, dynamic components, `ngcomponentoutlet`, `viewcontainerref` -->

A component created at run time rather than written into the template. [More](modules/17-dynamic-components-and-advanced-di/basics.en.md)

## XSS

<!-- match: =XSS, `domsanitizer` -->

Injecting a script into a page; Angular sanitizes template values by default. [More](modules/18-security/basics.en.md)

## AOT

<!-- match: =AOT, ivy -->

Compiling templates at build time rather than in the browser; Ivy is the current compiler and runtime. [More](modules/20-internals-and-migration/basics.en.md)
