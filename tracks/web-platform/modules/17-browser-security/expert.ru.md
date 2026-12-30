---
title: "Безопасность в браузере: экспертная теория"
lang: ru
track: web-platform
kind: module
doc: expert
slug: 17-browser-security
part: 3
tags: [web-platform, security, same-origin-policy, cors, csp, xss, cookies]
versions: "Fetch, CSP Level 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Безопасность в браузере: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Виды XSS

| Вид | Откуда код |
|---|---|
| отражённый | из запроса в ответ сервера |
| хранимый | из базы |
| DOM | только в браузере: источник → приёмник |

Приёмники: `innerHTML`, `outerHTML`, `insertAdjacentHTML`, `document.write`, `eval`, `setTimeout` со строкой, `location`, `javascript:`-ссылки.

## Простой запрос и preflight

Без preflight идут `GET`, `HEAD`, `POST` с «безопасными» заголовками и типами (`text/plain`, форма). Поэтому CORS не заменяет защиту от CSRF.

## Изоляция источника

`Cross-Origin-Opener-Policy` и `Cross-Origin-Embedder-Policy` дают `crossOriginIsolated` — нужно для `SharedArrayBuffer`.

## Строгая CSP

```http
Content-Security-Policy: script-src 'nonce-R4nd0m' 'strict-dynamic'; object-src 'none'; base-uri 'none'
```

Списки доменов обходят чаще, чем `nonce` с `strict-dynamic`.

## Подвохи

- «Same-site» шире «same-origin»: поддомены одного сайта.
- `Path` у cookie не является границей безопасности.
- `meta`-CSP не поддерживает `frame-ancestors`.
- `SameSite=Lax` отправляет cookie при переходе по ссылке верхнего уровня.
- Префикс `__Host-` требует `Secure`, `Path=/` и запрещает `Domain`.

## Компромиссы и альтернативы

Cookie `HttpOnly` защищают токен от чтения, но требуют защиты от CSRF; токен в памяти сценария не уходит сам, но доступен внедрённому коду. Вариант BFF держит токены на сервере.

## Code review

Плохо:

```js
res.setHeader('Access-Control-Allow-Origin', req.headers.origin);
res.setHeader('Access-Control-Allow-Credentials', 'true');
list.innerHTML += `<li>${review.text}</li>`;
```

Замечания: любой сайт читает личные ответы; отзыв выполняется как разметка.

Лучше:

```js
if (ALLOWED.has(req.headers.origin)) {
  res.setHeader('Access-Control-Allow-Origin', req.headers.origin);
  res.setHeader('Access-Control-Allow-Credentials', 'true');
  res.setHeader('Vary', 'Origin');
}
const li = document.createElement('li');
li.textContent = review.text;
list.append(li);
```

## Чек-лист code review

- Попадают ли чужие данные в опасные приёмники?
- Откуда берутся разрешённые источники?
- Есть ли `HttpOnly`, `Secure`, `SameSite`?
- Проверяется ли `origin` сообщений?
- Проверяет ли права сервер?

## Вопросы с собеседований

**1. Что такое источник?**

<details><summary>Ответ</summary>

Схема, хост, порт.

</details>

**2. Дойдёт ли запрос, заблокированный CORS?**

<details><summary>Ответ</summary>

Простой — да; не будет доступен ответ.

</details>

**3. Что такое preflight?**

<details><summary>Ответ</summary>

Предварительный `OPTIONS`.

</details>

**4. Виды XSS?**

<details><summary>Ответ</summary>

Отражённый, хранимый, DOM.

</details>

**5. Как защититься?**

<details><summary>Ответ</summary>

Экранирование, безопасные API, CSP.

</details>

**6. Что такое CSRF?**

<details><summary>Ответ</summary>

Запрос от имени пользователя с чужого сайта.

</details>

**7. Что даёт `HttpOnly`?**

<details><summary>Ответ</summary>

Cookie не читается сценарием.

</details>

**8. Зачем `nonce`?**

<details><summary>Ответ</summary>

Разрешить конкретные встроенные сценарии.

</details>

**9. Что такое clickjacking?**

<details><summary>Ответ</summary>

Нажатия по невидимому чужому кадру; защита — `frame-ancestors`.

</details>

**10. Что такое SRI?**

<details><summary>Ответ</summary>

Проверка хеша файла.

</details>

**11. Можно ли доверять проверкам на странице?**

<details><summary>Ответ</summary>

Нет.

</details>

## Шпаргалка

- `textContent` · CSP с nonce · `HttpOnly; Secure; SameSite` · список источников.

## Связанные материалы

- [Веб-компоненты](../18-web-components/overview.ru.md)

## Источники

- [OWASP: XSS Prevention](https://cheatsheetseries.owasp.org/cheatsheets/Cross_Site_Scripting_Prevention_Cheat_Sheet.html)
- [web.dev: Strict CSP](https://web.dev/articles/strict-csp)
