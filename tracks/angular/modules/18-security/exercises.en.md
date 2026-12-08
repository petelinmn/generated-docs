---
title: "Exercises: 18 · Security"
lang: en
track: angular
kind: module
doc: exercises
slug: 18-security
part: 3
tags: [angular, security, xss, csrf]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Exercises: 18 · Security

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were compiled with `ngc` and run in jsdom.

## 1. A safe comment

**Task:** render a user string so tags do not become markup.

**Expected result:** `&lt;b&gt;x&lt;/b&gt;`.

<details><summary>Hint</summary>

Interpolation.

</details>

<details><summary>Solution</summary>

```ts
import { Component } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-comment', template: `<p>{{ text }}</p>` })
class Comment {
  protected readonly text = '<b>x</b>';
}

console.log(html(await render(Comment)));
```

```text
<p>&lt;b&gt;x&lt;/b&gt;</p>
```

</details>

## 2. Checking a redirect address

**Task:** a function accepts only internal paths for `returnUrl`.

**Expected result:** `/orders`, `/`, `/`, `/evil.test/x`.

<details><summary>Hint</summary>

Parse with `URL` and compare `origin`.

</details>

<details><summary>Solution</summary>

```ts
function safeReturnUrl(value: string, origin = 'https://app.test'): string {
  const url = new URL(value, origin);
  if (url.origin !== origin) return '/';
  // A path such as `//evil.test` would be read as another host later.
  return url.pathname.replace(/^\/+/, '/') + url.search;
}

console.log(safeReturnUrl('/orders'));
console.log(safeReturnUrl('https://evil.test/x'));
console.log(safeReturnUrl('//evil.test/x'));
console.log(safeReturnUrl('https://app.test//evil.test/x'));
```

```text
/orders
/
/
/evil.test/x
```

</details>

## 3. A custom CSRF token name

**Task:** configure cookie `APP-XSRF` and header `X-APP-XSRF`.

**Expected result:** `t1`.

<details><summary>Hint</summary>

`withXsrfConfiguration`.

</details>

<details><summary>Solution</summary>

```ts
import { HttpClient, provideHttpClient, withXsrfConfiguration } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

document.cookie = 'APP-XSRF=t1';
TestBed.configureTestingModule({
  providers: [
    provideHttpClient(withXsrfConfiguration({ cookieName: 'APP-XSRF', headerName: 'X-APP-XSRF' })),
    provideHttpClientTesting(),
  ],
});
TestBed.inject(HttpClient).post('/api/x', {}).subscribe();
console.log(TestBed.inject(HttpTestingController).expectOne('/api/x').request.headers.get('X-APP-XSRF'));
```

```text
t1
```

</details>
