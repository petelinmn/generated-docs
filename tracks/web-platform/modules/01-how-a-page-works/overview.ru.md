---
title: "Как работает страница"
lang: ru
track: web-platform
kind: module
doc: overview
slug: 01-how-a-page-works
part: 1
levels: [1, 2, 3, 4]
tags: [web-platform, html, dom, html-parsing, script-loading, devtools]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Как работает страница

🌐 **Русский** · [English](overview.en.md)

## Коротко

Браузер получает по сети текст, строит из него дерево объектов и по этому дереву рисует страницу. Скрипты меняют дерево, и экран меняется следом. Модуль объясняет этот путь: без него не понять ни стили, ни производительность, ни фреймворки.

## Ключевые идеи

- HTML — это текст; DOM (Document Object Model) — дерево объектов, построенное из него.
- Разборщик не отвергает ошибки, а исправляет их по правилам стандарта.
- Обычный `<script>` останавливает разбор; `defer`, `async` и `type="module"` — нет.
- `DOMContentLoaded` — дерево готово; `load` — загружены и ресурсы.
- Без `<!doctype html>` включается режим совместимости.
- DevTools показывает дерево и сеть такими, какими их видит браузер.

## Минимальный пример

```html
<!doctype html>
<html lang="en">
<head><meta charset="utf-8"><title>Tea Shop</title></head>
<body><h1>Tea Shop</h1></body>
</html>
```

## Когда это нужно

- ✅ Страница «мигает», скрипт не находит элемент, вёрстка выглядит не так, как в исходнике.
- ✅ Перед изучением CSS, производительности и любого фреймворка.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | запрос, разбор, DOM, скрипты, DevTools |
| [2. Продвинутая теория](advanced.ru.md) | порядок выполнения скриптов, кодировка, режим совместимости, живые коллекции |
| [3. Экспертная теория](expert.ru.md) | алгоритм разбора, цикл событий, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn web-platform 01-how-a-page-works level 5` |
| 6. Тесты | ещё не создан — `/learn web-platform 01-how-a-page-works level 6` |

## Связанные материалы

- Дальше: [02 · Семантика HTML](../02-html-semantics/overview.ru.md)
- Язык скриптов: [JavaScript](../../../javascript/overview.ru.md)
- Что происходит в сети: [сети](../../../networks/overview.ru.md)
