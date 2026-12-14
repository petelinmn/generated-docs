---
title: "Квиз: межсайтовый скриптинг"
lang: ru
track: application-security
kind: module
doc: quiz
slug: 03-xss
part: 1
tags: [security, application-security, xss, content-security-policy, output-encoding, trusted-types]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Квиз: межсайтовый скриптинг

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Комментарий со скриптом сохранён в базе и виден всем. Это

- A) отражённый XSS
- B) хранимый XSS
- C) CSRF
- D) SQL-инъекция

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет код?

```javascript
box.innerHTML = "<img src=x onerror=\"log('onerror ran')\"><script>log('script ran')<\/script>";
```

<details><summary>Ответ</summary>

```text
onerror ran
```

`script`, вставленный через `innerHTML`, не выполняется; обработчик события выполняется. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Выбери безопасные способы показать текст пользователя

- [ ] A) `element.textContent = text`
- [ ] B) `element.innerHTML = text`
- [ ] C) `@text` в Razor
- [ ] D) `new MarkupString(text)`

<details><summary>Ответ</summary>

**A, C.** B и D разбирают строку как HTML. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Найди ошибку

```html
<a href="@Model.Website">site</a>
```

<details><summary>Ответ</summary>

Razor кодирует HTML, но не проверяет схему: `javascript:` выполнится по клику. Разрешай только `http` и `https`. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что выведет код?

```python
print(json.dumps("</script>"))
```

<details><summary>Ответ</summary>

```text
"</script>"
```

`json.dumps` не экранирует `<`; внутри `script` такое значение закроет элемент. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какая политика лучше всего ограничивает XSS?

- A) `script-src *`
- B) `script-src 'self' 'unsafe-inline'`
- C) `script-src 'nonce-{RANDOM}' 'strict-dynamic'; object-src 'none'; base-uri 'none'`
- D) `img-src 'self'`

<details><summary>Ответ</summary>

**C.** A и B разрешают внедрённый код, D не касается скриптов. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что даёт `HttpOnly`?

- A) запрещает XSS
- B) не даёт скрипту читать куку
- C) запрещает передачу по HTTP
- D) защищает от CSRF

<details><summary>Ответ</summary>

**B.** C — это `Secure`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что выведет код?

```javascript
box.innerHTML = "<form id=config><input name=apiUrl value=//evil.example></form>";
log(typeof window.config + " " + window.config.apiUrl.value);
```

<details><summary>Ответ</summary>

```text
object //evil.example
```

DOM clobbering: элемент с `id` доступен как свойство `window`. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Почему строка с `x onmouseover=alert(1)` опасна после HTML-кодирования?

<details><summary>Ключевые пункты ответа</summary>

- в ней нет символов, которые кодируются;
- в атрибуте без кавычек пробел начинает новый атрибут;
- атрибуты всегда берутся в кавычки.

→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🟡 Открытый вопрос: пользователи пишут статьи с оформлением. Как защититься?

<details><summary>Ключевые пункты ответа</summary>

- санитайзер с разрешающим списком элементов и атрибутов;
- очистка перед выводом, без изменений после неё;
- CSP и по возможности Trusted Types;
- обновление санитайзера, отдельный домен для файлов.

→ [Продвинутая теория](advanced.ru.md)

</details>
