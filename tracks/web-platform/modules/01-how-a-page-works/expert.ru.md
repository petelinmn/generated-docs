---
title: "Как работает страница: экспертная теория"
lang: ru
track: web-platform
kind: module
doc: expert
slug: 01-how-a-page-works
part: 1
tags: [web-platform, html, dom, html-parsing, script-loading, devtools]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Как работает страница: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Разбор идёт в две стадии: токенизатор превращает символы в токены, построитель дерева вставляет узлы согласно текущему «режиму вставки» (в `head`, в `body`, в таблице). Именно поэтому внутри `<table>` посторонний элемент выносится перед таблицей, а `<tr>` получает `tbody`.

Пока основной разборщик ждёт скрипт, отдельный просмотрщик вперёд (preload scanner) читает дальше и заранее запрашивает найденные файлы. Ресурсы, которые добавляет скрипт, он увидеть не может — они загружаются позже.

## Цикл событий

Разбор, скрипты, обработка событий и отрисовка делят один главный поток.

```js
queueMicrotask(() => console.log('microtask'));
setTimeout(() => console.log('timeout'));
console.log('sync');
```

```text
sync
microtask
timeout
```

Сначала доходит до конца текущий код, затем все микрозадачи, и только потом следующая задача. Отрисовка происходит между задачами: пока функция выполняется, экран не обновляется. Подробнее — в [асинхронности JavaScript](../../../javascript/overview.ru.md).

## Принудительный пересчёт раскладки

```js
const box = document.createElement('div');
document.body.append(box);
box.style.width = '100px';
console.log(box.offsetWidth);
box.style.width = '200px';
console.log(box.offsetWidth);
```

```text
100
200
```

Чтение `offsetWidth` сразу после записи даёт новое значение: браузер вынужден пересчитать раскладку немедленно, не дожидаясь кадра. Чередование записи и чтения в цикле (layout thrashing) превращает один пересчёт в тысячи.

## Справочник

| API | Что даёт |
|---|---|
| `document.readyState` | `loading`, `interactive`, `complete` |
| `document.compatMode` | `CSS1Compat` или `BackCompat` |
| `document.characterSet` | выбранная кодировка |
| `document.currentScript` | выполняющийся классический скрипт; в модуле `null` |
| `querySelector(All)` | элемент или статичный список |
| `getElementsBy*` | живая коллекция |
| `textContent` / `innerHTML` | текст / разметка |
| `requestAnimationFrame` | код перед следующей отрисовкой |

## Подвохи

- Открытая из `file://` страница имеет особый источник:

```text
file: origin=file://
```

Из-за этого модули и `fetch` локальных файлов не работают так, как на сервере.

- `<div/>` не закрывает элемент: следующий текст окажется внутри. Самозакрывающихся `div` в HTML нет.
- `<a>` внутри `<a>` закрывает внешнюю ссылку.
- `id` делает элемент доступным как глобальную переменную (`box`); полагаться на это не стоит.

## Компромиссы и альтернативы

Строить страницу на сервере — быстрее первый показ и проще поисковикам; строить в браузере — дешевле переходы внутри приложения. Фреймворки совмещают оба подхода гидратацией, платя объёмом скриптов.

## Code review

Плохо:

```html
<head>
  <script src="app.js"></script>
</head>
<body>
  <div id="out"></div>
  <script>out.innerHTML = 'Hello, ' + new URLSearchParams(location.search).get('name')</script>
</body>
```

Замечания: нет doctype и кодировки; блокирующий скрипт в `head`; значение из адреса попадает в `innerHTML` — это XSS; обращение к элементу через глобальное имя.

Лучше:

```html
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <title>Greeting</title>
  <script src="app.js" defer></script>
</head>
<body><div id="out"></div></body>
</html>
```

```js
const name = new URLSearchParams(location.search).get('name') ?? 'guest';
document.querySelector('#out').textContent = `Hello, ${name}`;
```

## Чек-лист code review

- Есть ли doctype, `lang`, `charset`, `viewport`?
- Не блокируют ли скрипты разбор без причины?
- Нет ли данных пользователя в `innerHTML`?
- Не зависят ли `async`-скрипты друг от друга?
- Нет ли чтения раскладки в цикле с записью?

## Вопросы с собеседований

**1. Что происходит после ввода адреса?**

<details><summary>Ответ</summary>

DNS, соединение, запрос HTTP, разбор HTML, загрузка ресурсов, построение DOM и стилей, раскладка, отрисовка.

</details>

**2. Чем DOM отличается от HTML?**

<details><summary>Ответ</summary>

HTML — текст, DOM — объекты в памяти, которые могли измениться.

</details>

**3. `defer` против `async`?**

<details><summary>Ответ</summary>

`defer` — после разбора и по порядку; `async` — по готовности, без порядка.

</details>

**4. Почему скрипт ждёт стилей?**

<details><summary>Ответ</summary>

Он может прочитать вычисленный стиль.

</details>

**5. Что делает doctype?**

<details><summary>Ответ</summary>

Включает стандартный режим.

</details>

**6. `DOMContentLoaded` и `load`?**

<details><summary>Ответ</summary>

Готово дерево против загружены все ресурсы.

</details>

**7. Выполнится ли скрипт из `innerHTML`?**

<details><summary>Ответ</summary>

Нет, но это не защищает от XSS.

</details>

**8. Что такое preload scanner?**

<details><summary>Ответ</summary>

Просмотр HTML вперёд, чтобы раньше начать загрузки.

</details>

**9. Что выведется раньше: таймер с нулём или микрозадача?**

<details><summary>Ответ</summary>

Микрозадача.

</details>

**10. Почему чтение `offsetWidth` может быть дорогим?**

<details><summary>Ответ</summary>

Оно заставляет пересчитать раскладку.

</details>

**11. Живая и статичная коллекция?**

<details><summary>Ответ</summary>

`getElementsBy*` против `querySelectorAll`.

</details>

## Шпаргалка

- doctype + `lang` + `charset` + `viewport`.
- Скрипты: `defer` или модуль.
- Текст: `textContent`.

## Связанные материалы

- [Диагностика производительности](../15-performance-diagnostics/overview.ru.md)

## Источники

- [HTML: tree construction](https://html.spec.whatwg.org/multipage/parsing.html#tree-construction)
- [HTML: event loops](https://html.spec.whatwg.org/multipage/webappapis.html#event-loops)
