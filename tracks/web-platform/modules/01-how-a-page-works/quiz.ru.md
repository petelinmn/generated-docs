---
title: "Квиз: Как работает страница"
lang: ru
track: web-platform
kind: module
doc: quiz
slug: 01-how-a-page-works
part: 1
tags: [web-platform, html, dom, html-parsing, script-loading, devtools]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Квиз: Как работает страница

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое DOM?

- A) текст файла HTML
- B) дерево объектов в памяти браузера
- C) набор стилей
- D) протокол передачи страниц

<details><summary>Ответ</summary>

**B.** DOM строится из HTML и может меняться скриптами.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Скрипт изменил цену через `textContent`. Что будет после перезагрузки?

<details><summary>Ответ</summary>

Прежняя цена: файл не менялся.

</details>

## 3. 🟢 Какое подключение сохраняет порядок и не блокирует разбор?

<details><summary>Ответ</summary>

`defer` (и модули).

</details>

## 4. 🟢 Выберите верное

- [ ] A) Ошибка в HTML останавливает отображение.
- [ ] B) Браузер может добавить `tbody`.
- [ ] C) «Просмотр кода» показывает текущий DOM.
- [ ] D) Пробелы между тегами образуют текстовые узлы.

<details><summary>Ответ</summary>

**B, D.**

</details>

## 5. 🟡 В каком порядке выполнятся `defer`-скрипт и обработчик `DOMContentLoaded`?

<details><summary>Ответ</summary>

Сначала скрипт.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что напечатает консоль?

```js
const list = document.getElementsByTagName('p'), snap = document.querySelectorAll('p');
document.body.append(document.createElement('p'));
console.log(`${list.length} ${snap.length}`);
```

(абзацев на странице не было)

<details><summary>Ответ</summary>

`1 0`: первая коллекция живая, вторая — снимок.

</details>

## 7. 🟡 Русский текст превратился в «Р—РµР»С‘…». Причина?

<details><summary>Ответ</summary>

Файл в UTF-8 прочитан как windows-1251: кодировка не объявлена.

</details>

## 8. 🟡 Без doctype объявление `width: 100` в атрибуте `style`…

<details><summary>Ответ</summary>

принимается как `100px`; в стандартном режиме отбрасывается.

</details>

## 9. 🔴 Что выведется?

```js
setTimeout(() => console.log('a'));
queueMicrotask(() => console.log('b'));
console.log('c');
```

<details><summary>Ответ</summary>

`c`, `b`, `a`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему открытая с диска страница не может загрузить модуль?

<details><summary>Ключевые пункты ответа</summary>

- источник `file://` особый;
- модули загружаются по правилам CORS;
- нужен HTTP-сервер.

</details>
