---
title: "18 · Безопасность: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 18-security
part: 3
tags: [angular, security, xss, csrf]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 18 · Безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Content Security Policy

```ts
import { Component, CSP_NONCE } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({ selector: 'app-box', styles: `p { color: red }`, template: `<p>x</p>` })
class Box {}

// In an application the value comes from the server and differs per response.
TestBed.configureTestingModule({ providers: [{ provide: CSP_NONCE, useValue: 'r4nd0m' }] });
await TestBed.createComponent(Box).whenStable();
console.log(document.querySelector('style')!.getAttribute('nonce'));
```

```text
r4nd0m
```

Минимальная политика нового приложения:

```text
default-src 'self'; style-src 'self' 'nonce-<nonce>'; script-src 'self' 'nonce-<nonce>';
```

| Способ передать nonce | Когда |
|---|---|
| атрибут `ngCspNonce` на корневом элементе | сервер формирует `index.html` |
| токен `CSP_NONCE` | `index.html` кешируется |
| `security.autoCsp` в `angular.json` | CLI добавляет хеши скриптов в `meta`; не для SSR |

Nonce должен быть новым и непредсказуемым в каждом ответе.

> ⚠️ Проверить: 

## Trusted Types

```text
Content-Security-Policy: trusted-types angular; require-trusted-types-for 'script';
```

| Политика | Нужна |
|---|---|
| `angular` | всегда |
| `angular#bundler` | ленивые чанки |
| `angular#unsafe-bypass` | если используется `bypassSecurityTrust…` |
| `angular#unsafe-jit` | JIT-компилятор |
| `angular#unsafe-upgrade` | гибрид с AngularJS |

> ⚠️ Проверить: 

## Справочник и сервер

| Контекст | Пример | Что делает Angular |
|---|---|---|
| HTML | `[innerHTML]` | очищает |
| Style | стили | проверяет значение |
| URL | `[href]` | очищает |
| Resource URL | `iframe [src]` | требует доверенное значение |

| Серверная сторона SSR | Что настроить |
|---|---|
| разрешённые хосты | `NG_ALLOWED_HOSTS` или `security.allowedHosts` |
| заголовки прокси | не доверяются, пока не задан `trustProxyHeaders` |
| кеш передачи HTTP | не расширять на личные данные без необходимости |

> ⚠️ Проверить: 

## Подвохи

- `bypassSecurityTrustHtml` для пользовательской строки — готовая XSS.
- Доверять значение нужно там, где оно формируется, а не в общем pipe «safe».
- `nativeElement.innerHTML` и `Renderer2.setProperty` — не одно и то же, что привязка в шаблоне.
- Шаблон, собранный из пользовательской строки на сервере, исполняется как код Angular.
- Любое значение в коде клиента, включая «секретный» ключ, видно пользователю.
- Токен в `localStorage` доступен любому скрипту страницы.
- Защита от CSRF не работает, если сервер не проверяет заголовок.
- Уязвимости зависимостей закрывают обновления.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что делает `{{ }}` с тегами?</summary>

Показывает текстом.

→ [основы](basics.ru.md#экранирование-и-очистка)

</details>

<details><summary>2. Что станет с `javascript:` в `[href]`?</summary>

Получит префикс `unsafe:`.

→ [основы](basics.ru.md#ссылки)

</details>

<details><summary>3. Почему строка не годится для `iframe [src]`?</summary>

Это адрес ресурса.

→ [основы](basics.ru.md#адреса-ресурсов)

</details>

<details><summary>4. Защищает ли guard данные?</summary>

Нет.

→ [основы](basics.ru.md#права-не-проверяются-в-браузере)

</details>

<details><summary>5. Когда допустим `bypassSecurityTrust…`?</summary>

После проверки значения.

→ [продвинутая](advanced.ru.md#доверенные-значения)

</details>

<details><summary>6. Очищает ли Angular прямую запись в `innerHTML`?</summary>

Нет.

→ [продвинутая](advanced.ru.md#прямая-работа-с-dom)

</details>

<details><summary>7. Какой заголовок отправляет защита CSRF?</summary>

`X-XSRF-TOKEN`.

→ [продвинутая](advanced.ru.md#csrf)

</details>

<details><summary>8. Зачем префикс `)]}',`?</summary>

Против XSSI.

→ [продвинутая](advanced.ru.md#xssi)

</details>

<details><summary>9. Каким должен быть nonce?</summary>

Новым и непредсказуемым в каждом ответе.

→ [эксперт](expert.ru.md#content-security-policy)

</details>

<details><summary>10. Какая политика Trusted Types нужна всегда?</summary>

`angular`.

→ [эксперт](expert.ru.md#trusted-types)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [02 · Шаблоны](../../modules/02-templates/overview.ru.md)
- [08 · HTTP](../../modules/08-http/overview.ru.md)
- [16 · SSR и гидратация](../../modules/16-ssr-and-hydration/overview.ru.md)
- [Безопасность в JavaScript](../../../javascript/modules/20-security/overview.ru.md)

## Источники

- [Security](https://angular.dev/best-practices/security)
- [DomSanitizer](https://angular.dev/api/platform-browser/DomSanitizer)
- [CSP_NONCE](https://angular.dev/api/core/CSP_NONCE)
- [Content Security Policy](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CSP)
- [Cross-site scripting](https://developer.mozilla.org/en-US/docs/Web/Security/Attacks/XSS)
