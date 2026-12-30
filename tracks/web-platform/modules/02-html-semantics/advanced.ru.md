---
title: "Семантика HTML: продвинутая теория"
lang: ru
track: web-platform
kind: module
doc: advanced
slug: 02-html-semantics
part: 1
tags: [web-platform, html, semantic-html, landmarks, accessibility-tree]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Семантика HTML: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Диалог

`dialog`, открытый методом `showModal()`, блокирует остальную страницу, переносит фокус внутрь и закрывается клавишей Esc.

```html
<!doctype html>
<html lang="en">
<head><meta charset="utf-8"><title>Cart</title></head>
<body>
  <button type="button" id="open">Remove item</button>
  <dialog id="confirm" aria-labelledby="t">
    <h2 id="t">Remove green tea?</h2>
    <form method="dialog">
      <button value="cancel" autofocus>Cancel</button>
      <button value="remove">Remove</button>
    </form>
  </dialog>
  <button popovertarget="help">Delivery help</button>
  <div id="help" popover>Delivery takes 2–3 days.</div>
  <script>
    const dialog = document.querySelector('#confirm');
    document.querySelector('#open').addEventListener('click', () => dialog.showModal());
    dialog.addEventListener('close', () => console.log('closed with: ' + JSON.stringify(dialog.returnValue)));
  </script>
</body>
</html>
```

Сеанс: открыть, нажать Esc, открыть снова и нажать Remove. Фокус и события:

```text
focus: Cancel
open=true modal=true
closed with: ""
focus after Esc: Remove item
closed with: "remove"
```

Форма с `method="dialog"` закрывает окно без отправки и кладёт `value` нажатой кнопки в `returnValue`. После закрытия фокус вернулся на кнопку, открывшую диалог. `autofocus` стоит на безопасном действии.

## Popover

Атрибут `popover` и `popovertarget` у кнопки из того же примера дают всплывающий блок без скрипта:

```text
popover open: true
popover open: false
```

Второе значение получено после Esc. В отличие от модального диалога, popover не блокирует страницу и закрывается по клику вне себя. Выбор: требуется ответ — `dialog`, подсказка или меню — `popover`.

## Раскрывающийся блок

```html
<details>
  <summary>More</summary>
  Long description of the tea.
</details>
```

`summary` получает фокус и раскрывает содержимое без скрипта. Атрибут `open` задаёт начальное состояние.

## Элементы для данных

| Элемент | Для чего |
|---|---|
| `time datetime="2026-12-30"` | дата в машинном формате |
| `data value="7.50"` | значение за видимым текстом |
| `figure` + `figcaption` | иллюстрация с подписью |
| `address` | контакты автора материала |
| `code`, `kbd`, `samp` | код, клавиши, вывод программы |

## Лучшие практики

- Сначала HTML по смыслу, потом стили; отключите CSS — страница должна читаться.
- Один `main`; заголовки без пропусков уровней.
- Названия ссылок понятны вне контекста: не «здесь», а «условия доставки».
- Проверять дерево доступности, а не только вид.

## Частые ошибки

- ❌ `dialog.show()` там, где нужна блокировка, — это немодальное окно.
- ❌ Интерактивный элемент внутри интерактивного (кнопка в ссылке).
- ❌ `role` поверх подходящего элемента (`<button role="button">`).

## Связанные материалы

- [Формы](../07-forms/overview.ru.md)

## Источники

- [HTML: the dialog element](https://html.spec.whatwg.org/multipage/interactive-elements.html#the-dialog-element)
- [MDN: Popover API](https://developer.mozilla.org/en-US/docs/Web/API/Popover_API)
