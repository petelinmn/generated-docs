---
title: "Межсайтовый скриптинг: продвинутая теория"
lang: ru
track: application-security
kind: module
doc: advanced
slug: 03-xss
part: 1
tags: [security, application-security, xss, content-security-policy, output-encoding, trusted-types]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Межсайтовый скриптинг: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Контексты

| Куда вставляем | Что делать |
|---|---|
| текст элемента | HTML-кодирование |
| значение атрибута в кавычках | кодирование для атрибута |
| строка JavaScript | JavaScript-кодирование |
| параметр URL | URL-кодирование |
| значение CSS | CSS-кодирование, только значения свойств |

Есть места, где кодирование не спасает, и данные туда вставлять нельзя: прямо внутрь `<script>` или `<style>`, в HTML-комментарий, в имя тега или атрибута.

```csharp
Console.WriteLine(JavaScriptEncoder.Default.Encode("';alert(1)//"));
Console.WriteLine(UrlEncoder.Default.Encode("a&admin=1 #x"));
```

```text
';alert(1)//
a%26admin%3D1%20%23x
```

## Ссылки

HTML-кодирование не меняет `javascript:alert(1)`:

```csharp
Console.WriteLine(HtmlEncoder.Default.Encode("javascript:alert(1)"));
```

```text
javascript:alert(1)
```

Браузер выполняет такой адрес по клику:

```javascript
const link = document.createElement("a");
link.textContent = "my site";
link.href = "javascript:log('link ran')";
document.body.append(link);
link.click();
```

```text
link ran
```

Blazor тоже не проверяет схему: атрибут со значением `javascript:alert(1)` выводится как есть. Разрешай только нужные схемы:

```csharp
foreach (var s in new[] { "https://example.com/a", "/local", "javascript:alert(1)", "JaVaScRiPt:alert(1)", "data:text/html,x", "//evil.example" })
    Console.WriteLine($"{s} -> {IsSafeLink(s)}");
static bool IsSafeLink(string s) => Uri.TryCreate(s, UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps);
```

```text
https://example.com/a -> True
/local -> False
javascript:alert(1) -> False
JaVaScRiPt:alert(1) -> False
data:text/html,x -> False
//evil.example -> False
```

Относительные ссылки эта функция отклоняет; если они нужны, проверяй их отдельно и учитывай, что `//evil.example` ведёт на чужой сайт.

## JSON внутри script

Браузер ищет конец элемента `script` раньше, чем разбирает JavaScript:

```python
import json

print(json.dumps("</script><script>alert(1)</script>"))
print(json.dumps("</script>").replace("<", "\\u003c"))
```

```text
"</script><script>alert(1)</script>"
"</script>"
```

`System.Text.Json` по умолчанию экранирует `<` и `>`, а `UnsafeRelaxedJsonEscaping` — нет:

```csharp
Console.WriteLine(JsonSerializer.Serialize("</script><script>alert(1)</script>"));
Console.WriteLine(JsonSerializer.Serialize("</script>", new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
```

```text
"</script><script>alert(1)</script>"
"</script>"
```

## Санитизация

Когда разметка нужна, не пиши очистку регулярными выражениями. В браузере есть DOMPurify, для Python — `nh3`:

```python
import nh3

dirty = '<b onclick=alert(1)>hi</b><script>alert(2)</script><a href="javascript:alert(3)">x</a><a href="https://example.com">ok</a><img src=x onerror=alert(4)>'
print(nh3.clean(dirty))
```

```text
<b>hi</b><a rel="noopener noreferrer">x</a><a href="https://example.com" rel="noopener noreferrer">ok</a><img src="x">
```

Очищай перед выводом и не меняй строку после очистки. Обновляй санитайзер: в них находят обходы.

## Content Security Policy

Строгая политика разрешает только скрипты с одноразовым nonce:

```text
Content-Security-Policy: script-src 'nonce-{RANDOM}' 'strict-dynamic'; object-src 'none'; base-uri 'none';
```

Проверка на странице с политикой `script-src 'nonce-r4nd0m'; object-src 'none'; base-uri 'none'`: скрипт с nonce выполняется, внедрённые `script` и `onerror` блокируются.

```text
nonce script ran
blocked: script-src-elem
blocked: script-src-attr
```

Nonce должен быть новым и непредсказуемым в каждом ответе. `'unsafe-inline'` без nonce и хешей лишает политику смысла.

## Лучшие практики

- Полагайся на кодирование фреймворка и ищи в ревью все способы его отключить.
- Куки сессии помечай `HttpOnly`, `Secure`, `SameSite`: скрипт не прочитает куки с `HttpOnly`.
- Начинай CSP в режиме `Content-Security-Policy-Report-Only`.
- Пользовательские файлы отдавай с отдельного домена.

## Частые ошибки

- ❌ Считать `HttpOnly` защитой от XSS → ✅ скрипт всё равно действует от имени пользователя.
- ❌ Один «универсальный» кодировщик → ✅ кодировщик под контекст.
- ❌ CSP со списком доменов как основная защита → ✅ nonce или хеши.

## Связанные материалы

- [Защита в Angular](../../../angular/modules/18-security/overview.ru.md)
- [Безопасность JavaScript](../../../javascript/modules/20-security/overview.ru.md)

## Источники

- [OWASP: Content Security Policy Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Content_Security_Policy_Cheat_Sheet.html)
- [MDN: Content Security Policy](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CSP)
- [nh3](https://nh3.readthedocs.io/en/latest/)
- [DOMPurify](https://github.com/cure53/DOMPurify)
