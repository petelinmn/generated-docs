---
title: "Безопасность React-приложения: базовая теория"
lang: ru
track: react
kind: module
doc: basics
slug: 15-security
part: 3
tags: [react, security, xss, sanitization, server-functions]
versions: "React 19.3, DOMPurify 3.5"
status: draft
updated: 2026-12-29
---

# Безопасность React-приложения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [JSX](../01-components-and-jsx/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Отзывы, названия товаров, ссылки из профиля — всё это присылают чужие люди. XSS (cross-site scripting) — выполнение чужого скрипта на вашей странице: он действует от имени посетителя. К концу модуля читатель знает, где React защищает сам и где защита заканчивается.

## Подготовка

`npm i react react-dom dompurify` и `npm i -D tsx jsdom`. Примеры выводят разметку функцией `renderToStaticMarkup` из `react-dom/server`; файл запускается командой `npx tsx app.tsx`, в `tsconfig.json` — `"jsx": "react-jsx"`.

## Модель: цитата и команда

Текст отзыва должен остаться цитатой. Атака удаётся, когда браузер принимает цитату за команду — разметку или код.

```mermaid
flowchart LR
  U["user data"] --> T["JSX text and attributes: escaped"]
  U --> H["raw HTML, URL, spread, script JSON: check yourself"]
```

## Что React экранирует

```tsx
const review = '<img src=x onerror="alert(1)">';
console.log(renderToStaticMarkup(<p>{review}</p>));
console.log(renderToStaticMarkup(<p title={'" onmouseover="alert(1)'}>t</p>));
```

```text
<p>&lt;img src=x onerror=&quot;alert(1)&quot;&gt;</p>
<p title="&quot; onmouseover=&quot;alert(1)">t</p>
```

Знаки `<` и кавычки стали сущностями: ни новый тег, ни новый атрибут не появились.

## Сырой HTML

```tsx
console.log(renderToStaticMarkup(<div dangerouslySetInnerHTML={{ __html: review }} />));
```

```text
<div><img src=x onerror="alert(1)"></div>
```

Имя атрибута — предупреждение. Если HTML нужен (описание товара из редактора), его пропускают через очиститель (sanitizer):

```tsx
import { JSDOM } from 'jsdom';
import createDOMPurify from 'dompurify';
const DOMPurify = createDOMPurify(new JSDOM('').window); // in a browser: import DOMPurify from 'dompurify'

console.log(DOMPurify.sanitize('<b>ok</b><img src=x onerror=alert(1)><script>1</script><a href="javascript:1">l</a><a href="https://e.com" target="_blank">t</a>'));
```

```text
<b>ok</b><img src="x"><a>l</a><a href="https://e.com">t</a>
```

Удалены обработчик, `<script>` и опасный `href`. Заодно пропал `target`: очиститель оставляет только разрешённое.

## Ссылки из данных

```tsx
console.log(renderToStaticMarkup(<a href="javascript:alert(1)">x</a>));
console.log(renderToStaticMarkup(<a href="data:text/html,<b>1</b>">x</a>));
```

```text
<a href="javascript:throw new Error(&#x27;React has blocked a javascript: URL as a security precaution.&#x27;)">x</a>
<a href="data:text/html,&lt;b&gt;1&lt;/b&gt;">x</a>
```

React 19 подменяет `javascript:`, но другие схемы пропускает. Надёжнее разрешить нужные:

```tsx
function safeUrl(value: string): string | undefined {
  try {
    const url = new URL(value, 'https://teashop.example');
    return ['http:', 'https:'].includes(url.protocol) ? url.href : undefined;
  } catch {
    return undefined;
  }
}
for (const u of ['https://a.example/x', '/tea', 'javascript:alert(1)', ' JaVaScRiPt:alert(1)', '//evil.example']) {
  console.log(JSON.stringify(u), '->', safeUrl(u));
}
```

```text
"https://a.example/x" -> https://a.example/x
"/tea" -> https://teashop.example/tea
"javascript:alert(1)" -> undefined
" JaVaScRiPt:alert(1)" -> undefined
"//evil.example" -> https://evil.example/
```

Разбор: `new URL` сам убирает пробелы и приводит схему к нижнему регистру, поэтому проверка строки `startsWith` не нужна и не надёжна. Последняя строка показывает, что «относительный» адрес `//host` ведёт на чужой сайт: для перенаправлений проверяйте ещё и `origin`.

## Когда использовать

| Нужно вывести | Способ |
|---|---|
| Текст | `{value}` |
| Форматированный текст пользователя | Markdown-библиотека без сырого HTML |
| Готовый HTML из CMS | очиститель + `dangerouslySetInnerHTML` |
| Ссылку из данных | проверка схемы |

## Попробуйте сами

<details>
<summary>Добавьте в проверку адрес <code>java\nscript:alert(1)</code>.</summary>

`safeUrl` вернёт `undefined`: разбор URL удаляет перевод строки, и схема становится `javascript:`.

</details>

<details>
<summary>Выведите очищенную строку и затем допишите к ней данные пользователя.</summary>

Дописанное не очищено. Очищают итоговый HTML непосредственно перед вставкой.

</details>

## Ошибки новичка

- ❌ Чистить HTML заменой `<script>` → ✅ библиотека.
- ❌ `href={user.site}` без проверки → ✅ `safeUrl`.
- ❌ Секретный ключ в коде клиента → ✅ всё в бандле публично.

## Итоги

- Текст в JSX безопасен.
- Обходные пути проверяются явно.
- Код в браузере не хранит секретов и не решает о правах.

**Дальше:** SSR, развёртывание объектов и токены — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [XSS](../../../application-security/modules/03-xss/overview.ru.md)

## Источники

- [react.dev: dangerouslySetInnerHTML](https://react.dev/reference/react-dom/components/common#dangerously-setting-the-inner-html)
- [DOMPurify](https://github.com/cure53/DOMPurify)
- [OWASP: XSS Prevention](https://cheatsheetseries.owasp.org/cheatsheets/Cross_Site_Scripting_Prevention_Cheat_Sheet.html)
