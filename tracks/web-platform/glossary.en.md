---
title: "Glossary: web platform"
lang: en
track: web-platform
kind: track
doc: glossary
slug: web-platform
tags: [web-platform, glossary]
versions: "HTML Living Standard; Microsoft Edge 159 (Chromium)"
status: draft
updated: 2026-12-30
---

# Glossary: web platform

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of concepts. On the site these words are lightly highlighted, a click opens the explanation. The highlighting can be switched off with the "Hints" toggle in the site header.

## DOM

<!-- match: =DOM, DOM tree -->

The tree of objects the browser builds from HTML and scripts change. [More](modules/01-how-a-page-works/basics.en.md)

## DevTools

<!-- match: =DevTools -->

The developer tools of a browser (F12): elements, console, network. [More](modules/01-how-a-page-works/basics.en.md)

## Quirks mode

<!-- match: quirks mode -->

The mode in which a browser without a doctype imitates old browsers. [More](modules/01-how-a-page-works/basics.en.md)

## Accessibility tree

<!-- match: accessibility tree -->

The tree of roles, names and states the browser builds for screen readers. [More](modules/02-html-semantics/basics.en.md)

## Landmarks

<!-- match: landmark, landmarks -->

Large areas of a page (header, navigation, main content) that screen readers jump between. [More](modules/02-html-semantics/basics.en.md)

## Cascade

<!-- match: =cascade, =Cascade -->

The order by which the browser picks one CSS declaration out of several. [More](modules/03-css-cascade-and-selectors/basics.en.md)

## Specificity

<!-- match: specificity -->

The weight of a selector: counts of IDs, classes and element names. [More](modules/03-css-cascade-and-selectors/basics.en.md)

## Selector

<!-- match: selector, selectors -->

The part of a CSS rule that says which elements it applies to. [More](modules/03-css-cascade-and-selectors/basics.en.md)

## Box model

<!-- match: box model -->

The parts of an element box: content, padding, border, margin. [More](modules/04-box-model-and-flow/basics.en.md)

## Normal flow

<!-- match: normal flow -->

The default layout: blocks one under another, inline elements in a line. [More](modules/04-box-model-and-flow/basics.en.md)

## Stacking context

<!-- match: stacking context, stacking contexts -->

A group of elements within which `z-index` is compared separately from the rest of the page. [More](modules/04-box-model-and-flow/basics.en.md)

## Flexbox

<!-- match: =Flexbox -->

A layout of items along one axis with distribution of free space. [More](modules/05-flexbox-and-grid/basics.en.md)

## CSS Grid

<!-- match: =Grid -->

A layout by rows and columns at once. [More](modules/05-flexbox-and-grid/basics.en.md)

## Viewport

<!-- match: ~viewport, =Viewport -->

The window area in which a page is drawn. [More](modules/06-responsive-design/basics.en.md)

## Media query

<!-- match: media query, media queries, `@media` -->

A CSS condition that switches rules on by window and device properties. [More](modules/06-responsive-design/basics.en.md)

## Container query

<!-- match: container query, container queries, `@container` -->

A CSS condition on the size of a container ancestor. [More](modules/06-responsive-design/basics.en.md)

## FormData

<!-- match: `FormData` -->

An object with the name–value pairs a form would send. [More](modules/07-forms/basics.en.md)

## Accessibility

<!-- match: accessibility, a11y -->

The property of a site that lets people with any abilities use it: with a keyboard, a screen reader, zoom. [More](modules/08-accessibility/basics.en.md)

## Accessibility tree

<!-- match: accessibility tree -->

The view of a page for assistive technologies: roles, names and states of elements. [More](modules/08-accessibility/basics.en.md)

## ARIA

<!-- match: =ARIA -->

Attributes that refine an element's role and state for assistive technologies; they add no behaviour. [More](modules/08-accessibility/basics.en.md)

## Screen reader

<!-- match: screen reader, screen readers -->

A program that reads the screen content aloud. [More](modules/08-accessibility/basics.en.md)

## Layout

<!-- match: layout, reflow -->

The stage where the browser computes sizes and positions of elements. [More](modules/09-browser-rendering/basics.en.md)

## Compositor

<!-- match: compositor -->

The part of the browser that assembles a frame from layers; it can work apart from the main thread. [More](modules/09-browser-rendering/basics.en.md)

## Long task

<!-- match: long task, long tasks -->

A main-thread task longer than 50 ms: the page does not respond all that time. [More](modules/09-browser-rendering/basics.en.md)

## Render-blocking resource

<!-- match: render-blocking -->

A file without which the browser does not start painting or parsing further. [More](modules/10-resource-loading/basics.en.md)

## Preload

<!-- match: `preload`, `preconnect` -->

Hints to the browser to fetch a resource or open a connection in advance. [More](modules/10-resource-loading/basics.en.md)

## Responsive images

<!-- match: `srcset`, `sizes` -->

A set of image variants from which the browser picks one suited to the screen width and density. [More](modules/11-images-fonts-media/basics.en.md)

## Lazy loading

<!-- match: lazy loading -->

Postponing the loading of what is not yet visible. [More](modules/11-images-fonts-media/basics.en.md)

## CSS transition

<!-- match: `transition` -->

A smooth change of a property from the old value to the new one. [More](modules/12-animations/basics.en.md)

## Design token

<!-- match: design token, design tokens -->

A named design value: a colour, spacing, a font. [More](modules/13-css-architecture/basics.en.md)

## BEM

<!-- match: =BEM -->

A class naming convention: block, element, modifier. [More](modules/13-css-architecture/basics.en.md)

## LCP

<!-- match: =LCP -->

The time at which the largest element in the window is painted. [More](modules/14-web-vitals/basics.en.md)

## INP

<!-- match: =INP -->

The delay from a user action to the next frame. [More](modules/14-web-vitals/basics.en.md)

## CLS

<!-- match: =CLS -->

A measure of unexpected content shifts. [More](modules/14-web-vitals/basics.en.md)

## Memory leak

<!-- match: memory leak, memory leaks -->

Unneeded objects stay reachable and the garbage collector does not free them. [More](modules/15-performance-diagnostics/basics.en.md)

## Service worker

<!-- match: service worker, service workers, Service worker -->

A script between the page and the network: it intercepts requests and enables offline work. [More](modules/16-caching-and-service-workers/basics.en.md)

## Revalidation

<!-- match: revalidation -->

Asking the server whether a stored response has changed; if not, 304 comes back. [More](modules/16-caching-and-service-workers/basics.en.md)

## Origin

<!-- match: =origin, same-origin -->

Scheme, host and port; the isolation boundary in a browser. [More](modules/17-browser-security/basics.en.md)

## CORS

<!-- match: =CORS -->

Rules by which a server allows a page of another origin to read a response. [More](modules/17-browser-security/basics.en.md)

## XSS

<!-- match: =XSS -->

Injection of a foreign script into a page. [More](modules/17-browser-security/basics.en.md)

## CSP

<!-- match: =CSP, Content-Security-Policy -->

A header policy limiting what may load and execute on a page. [More](modules/17-browser-security/basics.en.md)

## Shadow DOM

<!-- match: shadow DOM, Shadow DOM, shadow root -->

An isolated subtree of an element with its own styles. [More](modules/18-web-components/basics.en.md)

## Custom element

<!-- match: custom element, custom elements -->

Your own HTML tag backed by a JavaScript class. [More](modules/18-web-components/basics.en.md)
