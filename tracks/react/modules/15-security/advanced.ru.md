---
title: "Безопасность React-приложения: продвинутая теория"
lang: ru
track: react
kind: module
doc: advanced
slug: 15-security
part: 3
tags: [react, security, xss, sanitization, server-functions]
versions: "React 19.3, DOMPurify 3.5"
status: draft
updated: 2026-12-29
---

# Безопасность React-приложения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Развёртывание чужих объектов

```tsx
const fromServer = JSON.parse('{"dangerouslySetInnerHTML":{"__html":"<img src=x onerror=alert(2)>"},"className":"note"}');
console.log(renderToStaticMarkup(<div {...fromServer} />));
```

```text
<div class="note"><img src=x onerror=alert(2)></div>
```

Данные сами включили сырой HTML. Выбирайте поля явно: `<div className={fromServer.className} />`.

А подделать элемент React объектом из JSON не выйдет:

```tsx
const fake = JSON.parse('{"type":"div","props":{"children":"x"}}');
renderToStaticMarkup(<p>{fake}</p>); // throws "Objects are not valid as a React child ..."
```

## Состояние в HTML при SSR

```tsx
const state = { name: '</script><script>alert(1)</script>' };
console.log(`<script>window.state = ${JSON.stringify(state)}</script>`);
console.log(`<script>window.state = ${JSON.stringify(state).replace(/</g, '\\u003c')}</script>`);
```

```text
<script>window.state = {"name":"</script><script>alert(1)</script>"}</script>
<script>window.state = {"name":"\u003c/script>\u003cscript>alert(1)\u003c/script>"}</script>
```

В первой строке данные закрывают тег и начинают свой скрипт: `JSON.stringify` не знает про HTML. Замена `<` на `\u003c` не меняет значение объекта.

## Токены и cookie

Токен в `localStorage` читает любой скрипт страницы. Cookie с `HttpOnly`, `Secure`, `SameSite` скрипту недоступна, но отправляется браузером сама, поэтому нужна защита от [CSRF](../../../application-security/modules/04-cross-site-requests/overview.ru.md). `HttpOnly` не отменяет XSS: внедрённый скрипт всё равно отправляет запросы от имени пользователя.

## Server Functions

Функция с `'use server'` — публичная точка входа. Аргументы приходят от кого угодно:

```ts
'use server';
export async function deleteReview(id: unknown) {
  const user = await requireUser();           // authentication
  if (typeof id !== 'string') throw new Error('Bad request');
  const review = await reviews.find(id);
  if (review?.authorId !== user.id) throw new Error('Forbidden'); // authorization
  await reviews.delete(id);
}
```

Фрагмент показывает порядок проверок; `requireUser` и `reviews` даёт приложение. Значение, попавшее в props клиентского компонента, уходит в браузер целиком: не передавайте туда запись из базы со служебными полями.

## Лучшие практики

- Content Security Policy без `unsafe-inline` как второй рубеж.
- Один компонент `SafeHtml` на проект и правило линтера `react/no-danger`.
- `npm audit`, фиксация версий lock-файлом, обновление `react-server-dom-*` при выходе исправлений.

## Частые ошибки

- ❌ Проверять роль только в интерфейсе → ✅ на сервере.
- ❌ Класть секрет в `VITE_*` → ✅ эти переменные попадают в бандл.
- ❌ Очищать HTML при сохранении и доверять вечно → ✅ очищать при выводе.

## Сравнение с другими треками

Razor в [Blazor](../../../blazor/modules/18-security/overview.ru.md) тоже кодирует вывод по умолчанию; аналог сырого HTML там — `MarkupString`.

## Связанные материалы

- [Серверный рендеринг](../14-server-rendering/advanced.ru.md)

## Источники

- [react.dev: 'use server', security](https://react.dev/reference/rsc/use-server#security)
- [Vite: env and modes](https://vite.dev/guide/env-and-mode)
- [MDN: Content Security Policy](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CSP)
