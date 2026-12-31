---
title: "Межсайтовый скриптинг (XSS)"
lang: ru
track: application-security
kind: module
doc: overview
slug: 03-xss
part: 1
levels: [1, 2, 3, 4]
tags: [security, application-security, xss, content-security-policy, output-encoding, trusted-types]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Межсайтовый скриптинг (XSS)

🌐 **Русский** · [English](overview.en.md)

## Коротко

XSS — это инъекция в браузер: чужие данные становятся разметкой или кодом на твоей странице, и скрипт выполняется с правами пользователя. Главная защита — кодировать вывод под конкретный контекст и не превращать строки в HTML без очистки. CSP и Trusted Types добавляют второй слой.

## Ключевые идеи

- Скрипт на странице может делать всё, что может сама страница от имени пользователя.
- Бывает отражённый, хранимый и DOM XSS.
- У HTML, атрибута, JavaScript, CSS и URL свои правила кодирования.
- Шаблонизаторы кодируют автоматически, пока это не отключить.
- Кодирование не делает безопасной ссылку `javascript:`: нужна проверка схемы.
- Если пользователю нужна разметка, используй санитайзер.
- CSP с nonce ограничивает ущерб от пропущенной ошибки.

## Минимальный пример

```python
import html

p = "<script>alert(1)</script>"
print(html.escape(p))
```

```text
&lt;script&gt;alert(1)&lt;/script&gt;
```

## Когда применять, а когда нет

- ✅ `textContent` и автоматическое кодирование шаблонов по умолчанию.
- ✅ Санитайзер там, где разрешена разметка.
- ❌ `innerHTML`, `Html.Raw`, `MarkupString` с пользовательскими данными.
- ❌ CSP вместо исправления ошибки.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | виды XSS, кодирование, DOM |
| [2. Продвинутая теория](advanced.ru.md) | контексты, ссылки, JSON в скрипте, санитизация, CSP |
| [3. Экспертная теория](expert.ru.md) | Trusted Types, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn application-security 03-xss level 5` |
| 6. Тесты | ещё не создан — `/learn application-security 03-xss level 6` |

## Связанные материалы

- Пререквизиты: [02 · Инъекции](../02-injection/overview.ru.md)
- В браузере: [безопасность JavaScript](../../../javascript/modules/20-security/overview.ru.md), [Angular](../../../angular/modules/18-security/overview.ru.md), [Blazor](../../../blazor/modules/18-security/overview.ru.md)
- ASP.NET Core: [Razor Pages](../../../aspnet-core/modules/20-razor-pages/overview.ru.md)
- C#: [строки и текст в .NET](../../../csharp/modules/02a-strings-and-text/overview.ru.md)
- [10 · Безопасность (Django)](../../../django/modules/10-security/overview.ru.md)
