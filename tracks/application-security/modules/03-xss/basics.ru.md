---
title: "Межсайтовый скриптинг: базовая теория"
lang: ru
track: application-security
kind: module
doc: basics
slug: 03-xss
part: 1
tags: [security, application-security, xss, content-security-policy, output-encoding, trusted-types]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Межсайтовый скриптинг: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** HTML, основы JavaScript, [инъекции](../02-injection/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Браузер доверяет всему, что прислал твой сайт. Браузер не даёт чужой странице читать твои данные (same-origin policy), но скрипт, внедрённый в саму твою страницу, уже «свой»: он читает содержимое, отправляет запросы от имени пользователя и подменяет формы.

## Три вида XSS

| Вид | Откуда берётся ввод | Пример |
|---|---|---|
| отражённый (reflected) | из текущего запроса сразу в ответ | поиск показывает запрос |
| хранимый (stored) | из базы, виден другим | комментарий |
| DOM | скрипт на странице сам вставляет данные | значение из адреса в `innerHTML` |

## Кодирование вывода

Кодирование превращает спецсимволы в безопасные представления: браузер показывает их как текст.

```csharp
var p = "<script>alert(1)</script>";
Console.WriteLine(HtmlEncoder.Default.Encode(p));
Console.WriteLine(HtmlEncoder.Default.Encode("\" onmouseover=\"alert(1)"));
```

```text
&lt;script&gt;alert(1)&lt;/script&gt;
&quot; onmouseover=&quot;alert(1)
```

Razor (`@value`) и Blazor кодируют сами. Проверим на Blazor:

```csharp
var p = "<img src=x onerror=alert(1)>";
b.OpenElement(0, "p"); b.AddContent(1, p); b.CloseElement();
b.OpenElement(2, "p"); b.AddContent(3, new MarkupString(p)); b.CloseElement();
```

```text
<p>&lt;img src=x onerror=alert(1)&gt;</p><p><img src=x onerror=alert(1)></p>
```

`MarkupString` отключает защиту; то же делает `Html.Raw`.

## DOM XSS

```javascript
const name = "<img src=x onerror=\"log('onerror ran')\"><script>log('script ran')<\/script>";

const a = document.createElement("div");
a.textContent = name;
log("textContent creates elements: " + a.children.length);

box.innerHTML = name;
log("innerHTML creates elements: " + box.children.length);
```

`log` выводит строку на страницу, `box` — пустой `div`. Результат в Edge:

```text
textContent creates elements: 0
innerHTML creates elements: 2
onerror ran
```

`<script>`, вставленный через `innerHTML`, не выполнился, а обработчик `onerror` выполнился. Фильтровать только тег `script` бесполезно.

## Ошибки новичка

- ❌ `element.innerHTML = userText` → ✅ `textContent`.
- ❌ Вырезать слово `script` → ✅ кодировать вывод.
- ❌ Кодировать при сохранении в базу → ✅ кодировать при выводе, где известен контекст.
- ❌ Атрибут без кавычек → ✅ всегда в кавычках.

## Связанные материалы

- [DOM и события](../../../javascript/modules/17-browser-dom-and-events/overview.ru.md)
- [Защита интерфейса на Blazor](../../../blazor/modules/18-security/overview.ru.md)

## Источники

- [OWASP: XSS Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cross_Site_Scripting_Prevention_Cheat_Sheet.html)
- [ASP.NET Core: Prevent Cross-Site Scripting](https://learn.microsoft.com/en-us/aspnet/core/security/cross-site-scripting)
- [MDN: innerHTML, security considerations](https://developer.mozilla.org/en-US/docs/Web/API/Element/innerHTML#security_considerations)
