---
title: "Web Platform"
lang: en
track: web-platform
kind: track
doc: overview
slug: web-platform
tags: [web-platform, html, css, browser, accessibility, web-vitals]
versions: "HTML Living Standard; Microsoft Edge 159 (Chromium)"
default_level: 4
status: draft
updated: 2026-12-30
---

# Web Platform

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The web platform is what a browser can do on its own, without frameworks: HTML markup, CSS styles, programming interfaces and the rules by which a page is loaded and painted. React, Angular and Blazor end up creating the same elements and the same styles. The track explains how a page is built, how to make it understandable to people and programs, and why it can be slow. The JavaScript language is covered in [its own track](../javascript/overview.en.md).

## Environment

| What | Tool |
|---|---|
| Browser | Edge or Chrome with developer tools (DevTools, F12); Firefox works too |
| Editor | any; VS Code supports HTML and CSS without extensions |
| Local server | `python -m http.server 8000` (`py -m http.server 8000` on Windows) |
| Tests | Playwright Test (from level 6) |
| Module code | levels 1–4 have no `code/`; examples are inside the documents |
| Run an example | save the files into one folder and open `index.html` in a browser |

## How to read the track

The modules go in order: each `basics` builds on the previous ones. The running example is **Tea Shop**, a small online store: a product page, a catalog, a cart and checkout.

Programming experience is not required to start. Basic [JavaScript](../javascript/modules/02-types-and-values/overview.en.md) helps with the short checks in the DevTools console: variables, functions, method calls. The outputs in the modules come from Microsoft Edge 159; other browsers may differ slightly in output format and default styles.

The track concepts are collected in the [glossary](glossary.en.md).

## Roadmap

Modules are generated at detail level **4** by default (theory and self-check, no `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · How a page works](modules/01-how-a-page-works/overview.en.md) — request, HTML parsing, DOM, scripts, DevTools
- [02 · HTML semantics](modules/02-html-semantics/overview.en.md) — meaningful elements, headings, links and buttons, the accessibility tree
- [03 · CSS cascade and selectors](modules/03-css-cascade-and-selectors/overview.en.md) — selectors, specificity, layers, inheritance, custom properties
- [04 · Box model and flow](modules/04-box-model-and-flow/overview.en.md) — box sizes, margins, positioning, stacking contexts
- [05 · Flexbox and Grid](modules/05-flexbox-and-grid/overview.en.md) — layout in one and two dimensions
- [06 · Responsive design](modules/06-responsive-design/overview.en.md) — viewport, media queries, container queries, fluid sizes
- [07 · Forms](modules/07-forms/overview.en.md) — controls, submission, built-in validation

### Part 2. Advanced topics

- [08 · Accessibility](modules/08-accessibility/overview.en.md) — WCAG, keyboard, focus, ARIA, screen readers
- [09 · Browser rendering](modules/09-browser-rendering/overview.en.md) — style, layout, paint, compositing, the frame loop
- [10 · Resource loading](modules/10-resource-loading/overview.en.md) — priorities, `preload`, `preconnect`, lazy loading
- [11 · Images, fonts and media](modules/11-images-fonts-media/overview.en.md) — formats, `srcset`, web fonts, video
- [12 · Animations and transitions](modules/12-animations/overview.en.md) — `transition`, `@keyframes`, view transitions
- [13 · CSS architecture](modules/13-css-architecture/overview.en.md) — design tokens, BEM, CSS Modules, utility classes, themes

### Part 3. Expert topics

- [14 · Core Web Vitals](modules/14-web-vitals/overview.en.md) — LCP, INP, CLS, field and lab measurements
- [15 · Performance diagnostics](modules/15-performance-diagnostics/overview.en.md) — Performance and Memory panels, long tasks
- [16 · HTTP cache and service workers](modules/16-caching-and-service-workers/overview.en.md) — cache headers, offline mode, PWA
- [17 · Security in the browser](modules/17-browser-security/overview.en.md) — Same-Origin Policy, CSP, cookies, isolation
- [18 · Web Components](modules/18-web-components/overview.en.md) — custom elements, Shadow DOM, slots

## Related tracks

- [JavaScript](../javascript/overview.en.md) — the language that drives the page
- [React](../react/overview.en.md), [Angular](../angular/overview.en.md), [Blazor](../blazor/overview.en.md) — frameworks on top of the web platform
- [Networks](../networks/overview.en.md) — HTTP, TLS, DNS
- [Application security](../application-security/overview.en.md) — XSS, CSRF and the defences
- [Rust and WebAssembly](../rust-wasm/overview.en.md)

## Sources

- [HTML Living Standard](https://html.spec.whatwg.org/multipage/)
- [MDN: Learn web development](https://developer.mozilla.org/en-US/docs/Learn_web_development)
- [CSS Snapshot (W3C)](https://www.w3.org/TR/css/)
