---
title: "Семантика HTML: экспертная теория"
lang: ru
track: web-platform
kind: module
doc: expert
slug: 02-html-semantics
part: 1
tags: [web-platform, html, semantic-html, landmarks, accessibility-tree]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Семантика HTML: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Модель содержимого

Стандарт задаёт, что может лежать внутри элемента: «потоковое», «фразовое», «интерактивное» содержимое. Нарушение разборщик исправляет перестройкой дерева.

```html
<p id="a">text<div>block</div></p>
<div id="b"/><span>after</span>
<table><tr><td>1</td></tr></table>
<ul><li>a<li>b</ul>
<a href="/x"><a href="/y">n</a></a>
```

Что получается в DOM:

- `<p id="a">text</p><div>block</div><p></p>` — `div` закрыл абзац;
- `<div id="b">` остался открытым: косая черта ничего не значит, следующий текст внутри;
- у таблицы появился `tbody`;
- каждый `li` закрыт следующим;
- вторая ссылка закрыла первую.

## Роли, зависящие от контекста

- `header` прямо в `body` — `banner`; внутри `article` — нет.
- `section` без имени не объявляется как `region`; `section aria-label="Reviews"` — объявляется.
- `img alt=""` исключается из дерева доступности, `alt="Tea tin"` даёт `img "Tea tin"`.
- `input type="checkbox"` получает имя из связанного `label`.
- `details` виден как группа с именем из `summary`.

## Справочник

| Группа | Элементы |
|---|---|
| каркас | `header nav main article section aside footer` |
| заголовки | `h1`–`h6`, `hgroup` |
| блоки текста | `p ul ol li dl dt dd blockquote pre figure hr div` |
| внутри строки | `a strong em code kbd time data abbr mark small span br` |
| интерактивные | `a[href] button input select textarea details dialog` |
| таблицы | `table caption thead tbody tfoot tr th td` |
| встроенное | `img picture video audio iframe svg canvas` |

Глобальные атрибуты: `id`, `class`, `lang`, `dir`, `title`, `hidden`, `tabindex`, `inert`, `data-*`. `tabindex="0"` добавляет элемент в порядок обхода, `-1` разрешает фокус только из скрипта, положительные значения ломают порядок. `inert` выключает поддерево для мыши, клавиатуры и программ чтения.

## Подвохи

- `title` не заменяет подпись: на сенсорном экране его не увидеть.
- `hidden` отменяется стилем `display`.
- `<button>` без `type` в форме отправляет её.
- Схема заголовков по вложенности `section` браузерами не реализована: уровень задаёт только номер `h`.

## Компромиссы и альтернативы

Библиотеки компонентов рисуют собственные диалоги и списки ради внешнего вида. Цена — повторить фокус, клавиатуру и роли. Встроенные элементы дают это бесплатно, но стилизуются ограниченнее; [веб-компоненты](../18-web-components/overview.ru.md) — способ упаковать свой элемент.

## Code review

Плохо:

```html
<div class="btn" onclick="buy()">Buy</div>
<div class="h">Reviews</div>
<img src="tea.jpg">
<a href="#" onclick="openFilters()">Filters</a>
```

Замечания: кнопка недоступна с клавиатуры; заголовок не заголовок; нет `alt`; ссылка используется для действия.

Лучше:

```html
<button type="button" id="buy">Buy</button>
<h2>Reviews</h2>
<img src="tea.jpg" alt="Tin of green tea">
<button type="button" popovertarget="filters">Filters</button>
```

## Чек-лист code review

- Действия — `button`, переходы — `a href`?
- Есть `main` и осмысленные ориентиры?
- Заголовки образуют оглавление?
- У картинок есть `alt`, у полей — `label`?
- Нет ли `role` там, где есть элемент?

## Вопросы с собеседований

**1. Зачем семантика, если есть CSS?**

<details><summary>Ответ</summary>

Поведение, доступность, поиск: всё это берётся из смысла элемента, а не из вида.

</details>

**2. `section` против `div`?**

<details><summary>Ответ</summary>

`section` — тематический раздел с заголовком; `div` смысла не несёт.

</details>

**3. `article` против `section`?**

<details><summary>Ответ</summary>

`article` понятен сам по себе, вне страницы.

</details>

**4. Что такое дерево доступности?**

<details><summary>Ответ</summary>

Роли, имена и состояния, построенные браузером из DOM.

</details>

**5. Чем `b` отличается от `strong`?**

<details><summary>Ответ</summary>

`strong` означает важность, `b` — только выделение.

</details>

**6. Когда `alt=""`?**

<details><summary>Ответ</summary>

Для декоративной картинки.

</details>

**7. Что делает `inert`?**

<details><summary>Ответ</summary>

Выключает поддерево для взаимодействия и дерева доступности.

</details>

**8. `show()` и `showModal()`?**

<details><summary>Ответ</summary>

Второй делает остальную страницу недоступной и поддерживает Esc.

</details>

**9. Почему `<div/>` — не пустой элемент?**

<details><summary>Ответ</summary>

В HTML самозакрывающий синтаксис для обычных элементов игнорируется.

</details>

**10. Первое правило ARIA?**

<details><summary>Ответ</summary>

Не использовать ARIA, если есть подходящий элемент HTML.

</details>

**11. Что такое положительный `tabindex` и чем он плох?**

<details><summary>Ответ</summary>

Ставит элемент вне порядка документа; порядок обхода становится непредсказуемым.

</details>

## Шпаргалка

- Переход — `a`, действие — `button`.
- Каркас — `header nav main footer`.
- `dialog` — вопрос, `popover` — подсказка, `details` — раскрытие.

## Связанные материалы

- [Доступность](../08-accessibility/overview.ru.md)

## Источники

- [HTML: content models](https://html.spec.whatwg.org/multipage/dom.html#content-models)
- [ARIA in HTML](https://www.w3.org/TR/html-aria/)
