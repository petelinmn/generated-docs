---
title: "Blazor: безопасность"
lang: ru
track: blazor
kind: module
doc: overview
slug: 18-security
part: 3
levels: [1, 2, 3, 4, 5]
tags: [blazor, security, xss, csrf, content-security-policy, authorization]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: безопасность

🌐 **Русский** · [English](overview.en.md)

## Коротко

Всё, что приходит из браузера, — недоверенные данные: значения форм, параметры URL, вызовы из JavaScript. Blazor кодирует выводимый текст и защищает формы от CSRF, но права, проверка данных и безопасные ссылки остаются за приложением.

## Ключевые идеи

- `@value` выводит текст и экранирует HTML; `MarkupString` — нет.
- Адрес из пользовательских данных проверяют по списку разрешённых схем.
- Права проверяют там, где выполняется действие.
- Из формы копируют только разрешённые поля.
- Заголовки (CSP и другие) ограничивают вред, если ошибка всё же есть.

## Минимальный пример

```razor
<p>@comment</p>                        @* safe: encoded *@
<p>@((MarkupString)comment)</p>        @* XSS if comment comes from a user *@
```

`comment` здесь — строка от пользователя.

## Когда применять, а когда нет

- ✅ Проверки из этого модуля нужны в любом приложении с пользователями.
- ✅ CSP — начиная с режима «только отчёт».
- ❌ `MarkupString` для того, что ввёл пользователь.
- ❌ Считать скрытую кнопку запретом.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | XSS и модель доверия |
| [2. Продвинутая теория](advanced.ru.md) | ссылки, права, overposting, CSRF |
| [3. Экспертная теория](expert.ru.md) | CSP, заголовки, угрозы Interactive Server |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor 18 level 6` |

## Связанные материалы

- Пререквизиты: [07 · Формы](../07-forms-and-validation/overview.ru.md), [12 · Аутентификация](../12-authentication/overview.ru.md)
- Дальше: [19 · Развёртывание](../19-deployment/overview.ru.md)
- [Хранение паролей](../../../cryptography/modules/04-password-storage/overview.ru.md)
- [Рецепт: вход с ASP.NET Core Identity](../../recipes/identity-auth/overview.ru.md)
- Безопасность приложений: [Межсайтовый скриптинг](../../../application-security/modules/03-xss/overview.ru.md), [Межсайтовые запросы](../../../application-security/modules/04-cross-site-requests/overview.ru.md)
