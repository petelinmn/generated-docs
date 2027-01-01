---
title: "Безопасность React-приложения"
lang: ru
track: react
kind: module
doc: overview
slug: 15-security
part: 3
levels: [1, 2, 3, 4]
tags: [react, security, xss, sanitization, server-functions]
versions: "React 19.3, DOMPurify 3.5"
status: draft
updated: 2026-12-29
---

# Безопасность React-приложения

🌐 **Русский** · [English](overview.en.md)

## Коротко

React по умолчанию экранирует текст, поэтому самый частый вид XSS в приложении на React возникает только там, где защиту обходят: сырой HTML, URL из данных, объект пользователя, развёрнутый в props, и сериализация состояния на сервере. И всё, что проверяет только браузер, не является защитой.

## Ключевые идеи

- Строка в JSX — всегда текст.
- `dangerouslySetInnerHTML` отключает защиту: нужен проверенный очиститель.
- URL проверяют по разрешённой схеме.
- Не разворачивать непроверенные объекты в атрибуты.
- JSON внутри `<script>` требует экранирования `<`.
- Права проверяет сервер, в том числе в Server Functions.

## Минимальный пример

```tsx
const review = '<img src=x onerror="alert(1)">';
renderToStaticMarkup(<p>{review}</p>);
// <p>&lt;img src=x onerror=&quot;alert(1)&quot;&gt;</p>
```

## Когда применять, а когда нет

- ✅ При любом выводе данных, пришедших извне.
- ✅ Очистка HTML — только если HTML действительно нужен.
- ❌ Свои регулярные выражения для очистки HTML.
- ❌ Скрытие кнопки вместо проверки прав на сервере.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | экранирование JSX, URL и HTML |
| [2. Продвинутая теория](advanced.ru.md) | очистка, SSR, токены, зависимости |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn react 15-security level 5` |
| 6. Тесты | ещё не создан — `/learn react 15-security level 6` |

## Связанные материалы

- Пререквизиты: [01 · Компоненты и JSX](../01-components-and-jsx/overview.ru.md), [14 · Серверный рендеринг](../14-server-rendering/overview.ru.md)
- В других треках: [XSS](../../../application-security/modules/03-xss/overview.ru.md), [межсайтовые запросы](../../../application-security/modules/04-cross-site-requests/overview.ru.md), [Blazor: безопасность](../../../blazor/modules/18-security/overview.ru.md)
- [15 · Архитектура и безопасность (Vue)](../../../vue/modules/15-architecture-and-security/overview.ru.md)
