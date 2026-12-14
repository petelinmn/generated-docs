---
title: "Межсайтовый скриптинг: экспертная теория"
lang: ru
track: application-security
kind: module
doc: expert
slug: 03-xss
part: 1
tags: [security, application-security, xss, content-security-policy, output-encoding, trusted-types]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Межсайтовый скриптинг: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Страница разбирается несколькими парсерами по очереди: HTML, затем внутри значений — URL, JavaScript, CSS. Значение в обработчике `onclick` сначала декодируется HTML-парсером, а потом выполняется как JavaScript, поэтому одного HTML-кодирования там мало. Браузерные приёмники, превращающие строку в разметку или код, называют sinks, а места, откуда приходят данные, — sources.

```mermaid
flowchart LR
    S[Source: URL, storage, message, server] --> J[Script] --> K[Sink: innerHTML, eval, href]
```

## Справочник

### Источники и приёмники

| Источники | Опасные приёмники | Безопасная замена |
|---|---|---|
| `location`, `document.referrer` | `innerHTML`, `outerHTML`, `insertAdjacentHTML` | `textContent`, `insertAdjacentText` |
| `postMessage` | `document.write` | создание элементов через DOM |
| `localStorage` | `eval`, `new Function`, строка в `setTimeout` | функции и `JSON.parse` |
| ответ API | `href`, `src` с чужой схемой | проверка схемы |

Для `postMessage` проверяй `event.origin`.

### Директивы CSP

| Директива | Что ограничивает |
|---|---|
| `default-src` | значение по умолчанию для директив загрузки |
| `script-src` | скрипты |
| `object-src` | плагины |
| `base-uri` | элемент `base` |
| `frame-ancestors` | кто может встроить страницу |
| `form-action` | куда отправляются формы |
| `require-trusted-types-for` | Trusted Types для опасных приёмников |

`base-uri`, `frame-ancestors` и `form-action` не наследуются от `default-src`.

### Trusted Types

С директивой `require-trusted-types-for 'script'` приёмник не принимает обычную строку:

```javascript
try { box.innerHTML = "<b>x</b>"; log("assigned"); } catch (e) { log(e.name); }
const policy = trustedTypes.createPolicy("escape", { createHTML: s => s.replaceAll("<", "&lt;") });
box.innerHTML = policy.createHTML("<b>x</b>");
log(box.textContent);
```

```text
TypeError
<b>x</b>
```

Теперь все преобразования строк в HTML проходят через объявленные политики, и ревью сводится к ним. По данным MDN, Trusted Types стали Baseline в 2026 году.

### Sanitizer API

`setHTML` вставляет разметку, удаляя опасное:

```javascript
box.setHTML("<b onclick=\"log(1)\">hi</b><script>log(2)<\/script><img src=x onerror=\"log(3)\">");
log(box.innerHTML);
```

```text
<b>hi</b>
```

В Edge 159 это работает, но по MDN API ещё не Baseline: нужна проверка поддержки и запасной вариант. `setHTMLUnsafe` опасное не удаляет.

## Подвохи

### Атрибут без кавычек

```csharp
Console.WriteLine(HtmlEncoder.Default.Encode("x onmouseover=alert(1)"));
```

```text
x onmouseover=alert(1)
```

Кодировать нечего, а без кавычек пробел начинает новый атрибут:

```javascript
box.innerHTML = "<div title=" + "x data-injected=yes" + ">";
log(box.firstChild.getAttribute("data-injected"));
```

```text
yes
```

### DOM clobbering

Разметка без единого скрипта может подменить переменную, потому что элементы с `id` доступны как свойства `window`:

```javascript
box.innerHTML = "<form id=config><input name=apiUrl value=//evil.example></form>";
log(typeof window.config + " " + window.config.apiUrl.value);
```

```text
object //evil.example
```

Код вида `window.config || defaults` получит чужие настройки. Объявляй переменные явно и запрещай `id` и `name` в санитайзере там, где они не нужны.

### html.escape без кавычек

```python
import html

print(html.escape("\" x='1'", quote=False))
```

```text
" x='1'
```

`quote=False` годится только для текста элемента, не для атрибута.

### Кириллица в исходнике

```csharp
Console.WriteLine(HtmlEncoder.Default.Encode("Привет"));
```

```text
&#x41F;&#x440;&#x438;&#x432;&#x435;&#x442;
```

Это не ошибка: по умолчанию кодировщик .NET оставляет как есть только базовую латиницу. Расширить набор можно через `TextEncoderSettings` или `UnicodeRanges`.

### Изменение после очистки

Браузер может разобрать уже очищенную разметку иначе, если вставить её в другой элемент или изменить строку (mutation XSS). Очищай в последнюю очередь и для того же контекста.

## Компромиссы и альтернативы

- Строгий CSP мешает встроенным скриптам и сторонним виджетам; внедрять его в старом проекте долго.
- Санитайзер удобнее Markdown, но даёт больше поверхности атаки; Markdown тоже может пропускать сырой HTML, это нужно отключать.
- Токен в куке `HttpOnly` нельзя украсть скриптом, зато нужна защита от [CSRF](../../../javascript/modules/20-security/overview.ru.md).
- Отдельный домен или `iframe` с `sandbox` изолирует чужой HTML надёжнее санитайзера.

## Вопросы с собеседований

**1. Какие бывают виды XSS?**

<details><summary>Ответ</summary>

Отражённый, хранимый и DOM.

</details>

**2. Почему кодировать нужно при выводе?**

<details><summary>Ответ</summary>

Только там известен контекст, а данные могут уйти в разные места.

</details>

**3. Выполнится ли `script`, вставленный через `innerHTML`?**

<details><summary>Ответ</summary>

Нет, но выполнятся обработчики событий, например `onerror`.

</details>

**4. Спасает ли `HttpOnly` от XSS?**

<details><summary>Ответ</summary>

Нет. Он не даёт прочитать куку, но запросы от имени пользователя остаются возможны.

</details>

**5. Что такое nonce в CSP?**

<details><summary>Ответ</summary>

Одноразовое случайное значение: выполняются только скрипты, у которых оно совпадает с заголовком.

</details>

**6. Зачем `'strict-dynamic'`?**

<details><summary>Ответ</summary>

Доверие передаётся скриптам, которые загрузил уже доверенный скрипт, а списки хостов игнорируются.

</details>

**7. Безопасен ли JSON, вставленный прямо в `script`?**

<details><summary>Ответ</summary>

Только если экранирован `<`: иначе `</script>` в значении закроет элемент.

</details>

**8. Может ли быть XSS в приложении на React, Angular или Blazor?**

<details><summary>Ответ</summary>

Да: через приёмники сырого HTML, ссылки с чужой схемой, прямую работу с DOM и JS interop.

</details>

**9. Что такое DOM clobbering?**

<details><summary>Ответ</summary>

Подмена переменных скрипта элементами с подходящими `id` или `name`.

</details>

**10. Что дают Trusted Types?**

<details><summary>Ответ</summary>

Браузер не принимает строки в опасные приёмники, поэтому все преобразования собраны в политиках.

</details>

**11. Чем XSS отличается от CSRF?**

<details><summary>Ответ</summary>

XSS выполняет код на странице жертвы, CSRF заставляет браузер отправить запрос с чужой страницы. XSS обычно позволяет обойти и защиту от CSRF.

</details>

## Шпаргалка

| Ситуация | Решение |
|---|---|
| показать текст | кодирование шаблона, `textContent` |
| ссылка пользователя | только `http` и `https` |
| данные для скрипта | `script type="application/json"` с экранированным `<` |
| разметка пользователя | санитайзер |
| второй слой | CSP с nonce, Trusted Types |

## Связанные материалы

- [Компьютерные сети: HTTP](../../../networks/modules/05-http/overview.ru.md)
- [Защита интерфейса на Blazor](../../../blazor/modules/18-security/overview.ru.md)

## Источники

- [MDN: Trusted Types API](https://developer.mozilla.org/en-US/docs/Web/API/Trusted_Types_API)
- [MDN: HTML Sanitizer API](https://developer.mozilla.org/en-US/docs/Web/API/HTML_Sanitizer_API)
- [OWASP: DOM based XSS Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/DOM_based_XSS_Prevention_Cheat_Sheet.html)
- [OWASP: DOM Clobbering Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/DOM_Clobbering_Prevention_Cheat_Sheet.html)
