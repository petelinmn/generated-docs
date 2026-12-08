---
title: "16 · SSR and hydration: expert"
lang: en
track: angular
kind: module
doc: expert
slug: 16-ssr-and-hydration
part: 3
tags: [angular, ssr, hydration, prerendering]
versions: "Angular 22.3; Angular SSR 22.3"
status: draft
updated: 2026-12-08
---

# 16 · SSR and hydration: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Incremental hydration, server protection and pitfalls.

## Incremental hydration

```ts
import { Component } from '@angular/core';
import { bootstrapApplication, BootstrapContext, provideClientHydration } from '@angular/platform-browser';
import { provideServerRendering, renderApplication } from '@angular/platform-server';

@Component({ selector: 'app-reviews', template: `<p>reviews</p>` })
class Reviews {}

@Component({
  selector: 'app-root',
  imports: [Reviews],
  template: `
    @defer (on idle) { <app-reviews /> } @placeholder { <span>plain defer</span> }
    @defer (on idle; hydrate on interaction) { <app-reviews /> } @placeholder { <span>hydrate trigger</span> }
  `,
})
class App {}

const bootstrap = (context: BootstrapContext) =>
  bootstrapApplication(App, { providers: [provideServerRendering(), provideClientHydration()] }, context);

const page = await renderApplication(bootstrap, { document: '<app-root></app-root>', url: '/' });
const body = page.match(/<app-root[^>]*>(.*)<\/app-root>/)![1];
console.log(body.replace(/<!--[^>]*-->/g, '').replace(/ (ngh|ngb|jsaction)="[^"]*"/g, ''));
```

```text
Angular is running in development mode.
<span>plain defer</span><app-reviews><p>reviews</p></app-reviews>
```

A plain `@defer` sends its placeholder from the server, a block with `hydrate` sends the content. Its code loads and attaches on the trigger.

| Trigger | When to hydrate |
|---|---|
| `hydrate on idle`, `immediate`, `timer(…)` | by time |
| `hydrate on viewport`, `hover`, `interaction` | on user action |
| `hydrate when condition` | on a condition |
| `hydrate never` | never: static HTML |

It is on by default with `provideClientHydration()` together with event replay; `withNoIncrementalHydration()` turns it off.

> ⚠️ Check: The client side of incremental hydration and event replay were not run here.

## Host header check

Without an allowed host name the server answers 400:

```text
ERROR: Bad Request ("http://localhost:4000/about").
Header "host" with value "localhost:4000" is not allowed.
```

This protects against request address forgery (SSRF). Names are set with `NG_ALLOWED_HOSTS` or in `angular.json` (`security.allowedHosts`, empty in a new project).

> ⚠️ Check: Configuration through `angular.json` was not run here.

## Reference

| Tool | Purpose |
|---|---|
| `RenderMode.Server`, `Prerender`, `Client` | the route's mode |
| `getPrerenderParams` | parameter values at build time |
| `fallback` | what to do with non-prerendered: server (default), client, none |
| `status`, `headers` in `ServerRoute` | status and headers |
| `REQUEST`, `RESPONSE_INIT`, `REQUEST_CONTEXT` | request and response; `null` in the browser and at build |
| `ngSkipHydration` | re-render a component instead of hydrating |
| `PendingTasks` | wait for async work before sending |
| `"outputMode": "static"` | static files only, no server |

> ⚠️ Check: `fallback`, `REQUEST_CONTEXT`, `ngSkipHydration` and `outputMode: static` are described from the documentation; they were not run here.

## Pitfalls

- Direct DOM operations (`appendChild`, `innerHTML`) break hydration.
- Invalid HTML (a `div` inside `p`, a table without `tbody`) is rebuilt by the browser and the trees diverge.
- Different output on server and client (a date, a random number, a platform check in a template) causes a jump or an error.
- A module-level variable on the server is shared by all requests.
- A timer that never ends keeps the application from becoming stable.
- The transfer cache puts data into the HTML: do not widen it to private responses without need.
- A prerendered page shows the data as of the build.

> ⚠️ Check: These points come from the documentation or are design considerations; there are no separate runs for them.

## Interview questions

<details><summary>1. What does the client need besides HTML?</summary>

Hydration markup and `ng-state`.

→ [basics](basics.en.md#what-the-server-returns)

</details>

<details><summary>2. Which mode for an account area?</summary>

`Client`.

→ [basics](basics.en.md#modes-per-route)

</details>

<details><summary>3. What about a parameter that was not prerendered?</summary>

By default it is rendered on the server.

→ [basics](basics.en.md#what-comes-out)

</details>

<details><summary>4. What does hydration do with the DOM?</summary>

Reuses it.

→ [advanced](advanced.en.md#hydration-keeps-the-dom)

</details>

<details><summary>5. Which error on a mismatch?</summary>

NG0500 and its relatives.

→ [advanced](advanced.en.md#a-mismatch)

</details>

<details><summary>6. Where to touch `window`?</summary>

In `afterNextRender`.

→ [advanced](advanced.en.md#browser-apis)

</details>

<details><summary>7. Is a request with `Authorization` cached?</summary>

Not by default.

→ [advanced](advanced.en.md#the-http-transfer-cache)

</details>

<details><summary>8. What does the server send for a `hydrate` block?</summary>

The content.

→ [expert](expert.en.md#incremental-hydration)

</details>

<details><summary>9. Why does the server answer 400?</summary>

The host is not allowed.

→ [expert](expert.en.md#host-header-check)

</details>

<details><summary>10. What is `REQUEST` in the browser?</summary>

`null`.

→ [expert](expert.en.md#reference)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [07 · Routing](../../modules/07-routing/overview.en.md)
- [08 · HTTP](../../modules/08-http/overview.en.md)
- [15 · Performance](../../modules/15-performance/overview.en.md)
- [Server rendering in React](../../../react/modules/14-server-rendering/overview.en.md)

## Sources

- [Server-side rendering](https://angular.dev/guide/ssr)
- [Hydration](https://angular.dev/guide/hydration)
- [Incremental hydration](https://angular.dev/guide/incremental-hydration)
- [Preventing SSRF](https://angular.dev/best-practices/security#preventing-server-side-request-forgery-ssrf)
