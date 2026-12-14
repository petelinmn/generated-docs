---
title: "18 · Безопасность"
lang: ru
track: angular
kind: module
doc: overview
slug: 18-security
part: 3
levels: [1, 2, 3, 4]
tags: [angular, security, xss, csrf]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 18 · Безопасность

🌐 **Русский** · [English](overview.en.md)

> Главная угроза в браузере — выполнение чужого кода (XSS). Angular по умолчанию экранирует и очищает значения в шаблонах; опасность начинается там, где эту защиту обходят.

## Коротко

Примеры защитные и выполнены на Angular 22.3.2 в jsdom: он не выполняет внедрённые скрипты, поэтому проверяется то, что остаётся в DOM.

## Ключевые идеи

- `{{ }}` показывает текст, а не разметку.
- `[innerHTML]` и `[href]` очищаются.
- `bypassSecurityTrust…` отключает защиту: только для проверенных значений.
- Прямая работа с DOM не защищена.
- Права проверяет сервер, а не клиент.

## Минимальный пример

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-comment', template: `<p>{{ text() }}</p><div [innerHTML]="text()"></div>` })
class Comment {
  readonly text = signal('<b>hi</b><img src="x" onerror="alert(1)"><script>alert(2)</script>');
}

console.log(html(await render(Comment)));
```

```text
<p>&lt;b&gt;hi&lt;/b&gt;&lt;img src="x" onerror="alert(1)"&gt;&lt;script&gt;alert(2)&lt;/script&gt;</p><div><b>hi</b><img src="x"></div>
WARNING: sanitizing HTML stripped some content, see https://angular.dev/best-practices/security#preventing-cross-site-scripting-xss
```

## Когда использовать и когда нет

| Задача | Безопасный путь |
|---|---|
| показать пользовательский текст | `{{ }}` |
| показать пользовательский HTML | `[innerHTML]`, санитизация сохраняется |
| встроить видео или фрейм | проверенный идентификатор, фиксированный адрес |
| вставить стороннюю библиотеку, работающую с DOM | не передавать ей непроверенные строки |
| защитить действие | проверка на сервере |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | XSS и санитизация |
| [2. Продвинутая теория](advanced.ru.md) | доверенные значения, CSRF, CSP |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn angular 18-security level 5` |
| 6. Тесты | пока не создан — `/learn angular 18-security level 6` |

## Связанные материалы

- [02 · Шаблоны](../../modules/02-templates/overview.ru.md)
- [08 · HTTP](../../modules/08-http/overview.ru.md)
- [16 · SSR и гидратация](../../modules/16-ssr-and-hydration/overview.ru.md)
- [Безопасность в JavaScript](../../../javascript/modules/20-security/overview.ru.md)
- Безопасность приложений: [Межсайтовый скриптинг](../../../application-security/modules/03-xss/overview.ru.md), [Межсайтовые запросы](../../../application-security/modules/04-cross-site-requests/overview.ru.md)
