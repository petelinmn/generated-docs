---
title: "Упражнения: 18 · Безопасность"
lang: ru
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

# Упражнения: 18 · Безопасность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены компиляцией `ngc` и запуском в jsdom.

## 1. Безопасный комментарий

**Задача:** выведите пользовательскую строку так, чтобы теги не стали разметкой.

**Ожидаемый результат:** `&lt;b&gt;x&lt;/b&gt;`.

<details><summary>Подсказка</summary>

Интерполяция.

</details>

<details><summary>Решение</summary>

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

## 2. Проверка адреса перехода

**Задача:** функция принимает только внутренние пути для `returnUrl`.

**Ожидаемый результат:** `/orders`, `/`, `/`, `/evil.test/x`.

<details><summary>Подсказка</summary>

Разберите адрес через `URL` и сравните `origin`.

</details>

<details><summary>Решение</summary>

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

## 3. Своё имя CSRF-токена

**Задача:** настройте cookie `APP-XSRF` и заголовок `X-APP-XSRF`.

**Ожидаемый результат:** `t1`.

<details><summary>Подсказка</summary>

`withXsrfConfiguration`.

</details>

<details><summary>Решение</summary>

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
