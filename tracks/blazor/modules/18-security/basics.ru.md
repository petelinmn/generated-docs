---
title: "Blazor: безопасность — базовая теория"
lang: ru
track: blazor
kind: module
doc: basics
slug: 18-security
part: 3
tags: [blazor, security, xss, csrf, content-security-policy, authorization]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: безопасность — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

> Пререквизиты: [компоненты](../02-components-and-razor/basics.ru.md), [аутентификация](../12-authentication/basics.ru.md).

## Зачем это нужно

Злоумышленник не обязан пользоваться вашим интерфейсом: он меняет URL, отправляет свои запросы и вызывает методы из консоли. Защита должна работать независимо от того, что нарисовано на экране.

## Модель доверия

| Откуда данные | Доверять? |
|---|---|
| поля форм, параметры URL, cookie клиента | нет |
| вызовы JavaScript в .NET | нет |
| код и состояние в WebAssembly | нет |
| код и память на сервере | да |

## XSS и кодирование

Межсайтовый скриптинг (cross-site scripting, XSS) — выполнение чужого скрипта на вашей странице. Razor по умолчанию выводит строку как текст:

**Код:** [`Ex01_Encoding.razor`](code/Examples/Ex01_Encoding.razor)

```razor
<p id="encoded">@Comment</p>
<p id="raw">@((MarkupString)Comment)</p>

@code {
    [Parameter] public string Comment { get; set; } = "";
}
```

Для комментария `<img src=x onerror=alert(1)>` первый абзац показывает эти символы, а второй создаёт настоящий элемент `img`, обработчик которого выполнится в браузере.

`MarkupString` применяют только к разметке, которую составило само приложение, или после очистки проверенной библиотекой.

## Секреты

- В коде WebAssembly и в `wwwroot` секретов нет и быть не может.
- На сервере храните их в переменных окружения, user secrets (для разработки) или хранилище секретов.
- Не выводите подробности исключений пользователю.

## Ошибки новичка

- `MarkupString` для пользовательского текста.
- Проверка прав только в разметке.
- Ключ API в клиентских настройках.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Хранение паролей](../../../cryptography/modules/04-password-storage/overview.ru.md)

## Источники

- [Threat mitigation for interactive server-side rendering](https://learn.microsoft.com/aspnet/core/blazor/security/interactive-server-side-rendering?view=aspnetcore-11.0)
- [Cross-site scripting in ASP.NET Core](https://learn.microsoft.com/aspnet/core/security/cross-site-scripting?view=aspnetcore-11.0)
