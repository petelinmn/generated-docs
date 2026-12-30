---
title: "Как работает страница: продвинутая теория"
lang: ru
track: web-platform
kind: module
doc: advanced
slug: 01-how-a-page-works
part: 1
tags: [web-platform, html, dom, html-parsing, script-loading, devtools]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Как работает страница: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Порядок выполнения на деле

Страница подключает в `head` четыре скрипта (`async`, `defer`, модуль и обычный), в конце `body` — встроенный скрипт и картинку. Локальный сервер задерживает `async.js` на 300 мс и картинку на 600 мс. Каждый скрипт печатает своё имя и `document.readyState`:

```text
classic (head), body exists: false | readyState=loading
inline at the end of body | readyState=loading
defer | readyState=interactive
module | readyState=interactive
DOMContentLoaded | readyState=interactive
async | readyState=interactive
load | readyState=complete
```

Без задержки у `async.js` тот же документ даёт другое начало:

```text
async | readyState=loading
classic (head), body exists: false | readyState=loading
```

`async`-скрипт выполняется, когда загрузился: раньше обычного, позже `DOMContentLoaded` — как получится. Поэтому он не должен зависеть ни от других скриптов, ни от готовности дерева.

Обычный скрипт, кроме того, ждёт стилей, объявленных выше: он может спросить вычисленный стиль, и браузер обязан его знать. Медленная таблица стилей задерживает и такой скрипт, и разбор за ним.

## Скрипты, созданные скриптом

```js
const s = document.createElement('script');
s.textContent = "console.log('inserted by textContent: runs')";
document.body.append(s);

a.innerHTML = '<script>console.log("inserted by innerHTML")<\/script><b>ok</b>';
console.log('innerHTML: ' + a.innerHTML);
```

```text
inserted by textContent: runs
innerHTML: <script>console.log("inserted by innerHTML")</script><b>ok</b>
```

Элемент, созданный через `createElement`, выполняется. Тег из `innerHTML` появляется в дереве, но не запускается. Это не защита от [XSS](../../../application-security/overview.ru.md): обработчики вроде `onerror` у вставленных элементов работают.

## Кодировка

Одна и та же строка «Зелёный чай», сохранённая в UTF-8 и отданная сервером с `Content-Type: text/html` без указания кодировки:

```text
u.html UTF-8 | Зелёный чай
n.html windows-1251 | Р—РµР»С‘РЅС‹Р№ С‡Р°Р№
```

В первом файле есть `<meta charset="utf-8">`, во втором нет: браузер выбрал кодировку по своим настройкам локали. На другом компьютере догадка может быть другой. Объявление должно стоять в первых 1024 байтах файла; кодировка из заголовка HTTP имеет приоритет над `meta`.

## Режим совместимости

Без doctype браузер подражает старым браузерам (quirks mode):

```html
<div id="box" style="width: 100; padding: 10px">box</div>
```

```js
console.log(document.compatMode + " width=" + JSON.stringify(box.style.width));
```

```text
BackCompat width="100px"     // without doctype
CSS1Compat width=""          // with <!doctype html>
```

В режиме совместимости число без единиц принимается как пиксели; в стандартном режиме такое объявление отбрасывается. Отличаются и другие правила расчёта размеров, поэтому doctype пишут всегда.

## Коллекции: живые и статичные

```js
const list = document.getElementsByTagName('p'), snap = document.querySelectorAll('p');
document.body.append(document.createElement('p'));
console.log(`live=${list.length} static=${snap.length}`);
```

```text
live=1 static=0
```

`getElementsByTagName` возвращает живую коллекцию, отражающую текущий DOM; `querySelectorAll` — снимок на момент вызова. Цикл по живой коллекции, добавляющий такие же элементы, может не закончиться.

`childNodes` включает текстовые узлы и комментарии, `children` — только элементы.

## Лучшие практики

- Подключать скрипты модулями или с `defer` в `head`: загрузка начнётся раньше, а выполнение — после разбора.
- Всегда писать doctype, `lang`, `charset`, `viewport`.
- Вставлять текст через `textContent`, а не `innerHTML`.
- Проверять разметку валидатором: он покажет то, что разборщик молча исправил.

## Частые ошибки

- ❌ Ждать порядка от `async`-скриптов.
- ❌ Собирать HTML из строк с данными пользователя.
- ❌ Читать размеры и менять DOM вперемешку в цикле — см. экспертную часть.

## Сравнение с другими треками

[React](../../../react/modules/01-components-and-jsx/overview.ru.md) строит описание дерева в памяти и переносит в DOM только отличия. Серверный рендеринг отдаёт готовый HTML, и тогда всё, что сказано о разборе, относится и к нему.

## Связанные материалы

- [Модули JavaScript](../../../javascript/overview.ru.md)

## Источники

- [MDN: Document.readyState](https://developer.mozilla.org/en-US/docs/Web/API/Document/readyState)
- [HTML: determining the character encoding](https://html.spec.whatwg.org/multipage/parsing.html#determining-the-character-encoding)
- [MDN: Quirks mode](https://developer.mozilla.org/en-US/docs/Web/HTML/Guides/Quirks_mode_and_standards_mode)
