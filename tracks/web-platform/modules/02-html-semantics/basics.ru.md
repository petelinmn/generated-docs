---
title: "Семантика HTML: базовая теория"
lang: ru
track: web-platform
kind: module
doc: basics
slug: 02-html-semantics
part: 1
tags: [web-platform, html, semantic-html, landmarks, accessibility-tree]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Семантика HTML: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-how-a-page-works/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Разборщик строит из HTML [дерево DOM](../01-how-a-page-works/basics.ru.md). Для экрана почти всё равно, из каких элементов оно состоит: стилями любой блок превращается в «кнопку». Но покупатель «Лавки чая», который пользуется клавиатурой или программой чтения с экрана, такой кнопки не найдёт. Семантика (semantics) — это смысл, который несёт выбранный элемент.

К концу модуля читатель может разметить страницу товара так, что у неё есть структура, рабочие ссылки и кнопки, и проверить это.

## Кто читает разметку

Разметку читает не только тот, кто смотрит на экран. Программа чтения с экрана (screen reader) проговаривает страницу незрячему человеку и даёт прыгать по заголовкам и ссылкам. Человек, которому трудно пользоваться мышью, переходит между элементами клавишей Tab: элемент, на котором он сейчас находится, имеет фокус (focus) и обычно обведён рамкой. Поисковый робот по заголовкам и ссылкам понимает, о чём страница. Всем им нужны не цвета и размеры, а ответ на вопрос «что это такое».

Элементы `div` (блок) и `span` (кусок строки) на этот вопрос не отвечают: это пустые контейнеры для стилей.

## Страница из одних div

```html
<!doctype html>
<html lang="en">
<head><meta charset="utf-8"><title>Tea Shop: div soup</title></head>
<body>
  <div class="header">
    <div class="logo">Tea Shop</div>
    <div class="menu"><div onclick="location.hash='catalog'">Catalog</div></div>
  </div>
  <div class="content">
    <div class="title">Green tea</div>
    <div>Price: 7.50 EUR</div>
    <div class="button" onclick="alert('added')">Add to cart</div>
  </div>
</body>
</html>
```

Мышью всё «работает». Проверка из консоли показывает остальное:

```js
const headings = document.querySelectorAll('h1, h2, h3, h4, h5, h6');
console.log('headings: ' + headings.length);
headings.forEach(h => console.log(h.localName + ' ' + h.textContent));
const focusable = [...document.querySelectorAll('*')].filter(el => el.tabIndex >= 0);
console.log('focusable: ' + focusable.map(el => el.localName + ' "' + el.textContent.trim() + '"').join(', '));
```

```text
headings: 0
focusable:
```

Заголовков нет, и ни один элемент не получает фокус: клавишей Tab нельзя дойти ни до каталога, ни до корзины. Для программы чтения вся страница — один кусок текста.

## Та же страница по смыслу

```html
<!doctype html>
<html lang="en">
<head><meta charset="utf-8"><title>Tea Shop: green tea</title></head>
<body>
  <header>
    <a href="/">Tea Shop</a>
    <nav aria-label="Main">
      <ul>
        <li><a href="#catalog">Catalog</a></li>
        <li><a href="#delivery">Delivery</a></li>
      </ul>
    </nav>
  </header>
  <main>
    <article>
      <h1>Green tea</h1>
      <p>Price: <data value="7.50">7.50 EUR</data></p>
      <button type="button">Add to cart</button>
      <h2>Brewing</h2>
      <table>
        <caption>Brewing parameters</caption>
        <tr><th scope="col">Water</th><th scope="col">Time</th></tr>
        <tr><td>80 °C</td><td>2 min</td></tr>
      </table>
    </article>
  </main>
  <footer><small>Tea Shop, 2026</small></footer>
</body>
</html>
```

Тот же скрипт:

```text
headings: 2
h1 Green tea
h2 Brewing
focusable: a "Tea Shop", a "Catalog", a "Delivery", button "Add to cart"
```

Четыре элемента доступны с клавиатуры без единой строки скрипта.

## Модель: два дерева

Из DOM браузер строит второе дерево — дерево доступности (accessibility tree). В нём остаются роли («ссылка», «заголовок», «таблица»), имена («Catalog») и состояния. Им пользуются программы чтения с экрана и автотесты.

```mermaid
flowchart LR
  HTML["HTML elements"] --> DOM["DOM tree"]
  DOM --> AX["accessibility tree: role, name, state"]
  DOM --> VIS["pixels"]
  AX --> SR["screen reader, tests"]
```

В DevTools оно видно на вкладке Elements в панели Accessibility. Фрагмент для страницы выше (снимок снят инструментом Playwright):

```text
- banner:
  - link "Tea Shop"
  - navigation "Main":
    - list:
      - listitem:
        - link "Catalog"
      - listitem:
        - link "Delivery"
- main:
  - article:
    - heading "Green tea" [level=1]
    - paragraph: "Price: 7.50 EUR"
    - button "Add to cart"
    - heading "Brewing" [level=2]
    - table "Brewing parameters"
- contentinfo: Tea Shop, 2026
```

`header` стал `banner`, `footer` — `contentinfo`, подпись таблицы `caption` — её именем. Страница с `div` давала одну строку текста.

## Каркас страницы

| Элемент | Смысл |
|---|---|
| `header` | шапка страницы или раздела |
| `nav` | блок навигации |
| `main` | основное содержимое, один видимый на странице |
| `article` | самостоятельный материал: товар, статья, отзыв |
| `section` | тематический раздел с заголовком |
| `aside` | побочное содержимое |
| `footer` | подвал страницы или раздела |

`header`, `nav`, `main`, `footer` дают ориентиры: пользователь программы чтения прыгает между ними. Если на странице два `nav`, их различают атрибутом `aria-label`.

## Заголовки

Уровни образуют оглавление: `h1` — тема страницы, `h2` — её разделы, `h3` — подразделы. Уровни не пропускают ради вида: размер шрифта меняют в CSS. По списку заголовков незрячие пользователи чаще всего и перемещаются.

## Ссылка или кнопка

| | `<a href>` | `<button>` |
|---|---|---|
| Что делает | открывает адрес | выполняет действие |
| Клавиатура | Enter | Enter и пробел |
| Средняя кнопка мыши | открывает в новой вкладке | ничего |
| Пример | «Каталог» | «В корзину» |

`<a>` без `href` не получает фокус и ссылкой не является. Кнопка внутри формы по умолчанию отправляет её (`type="submit"`), поэтому для обычных действий пишут `type="button"`.

## Текст, списки, картинки, таблицы

- `ul` — порядок не важен, `ol` — важен, `dl` — пары «термин — значение».
- `strong` — важность, `em` — смысловое ударение; `b` и `i` выделяют без этого смысла.
- `img` всегда с `alt`: описание для значимой картинки, пустая строка для декоративной.
- `table` — для табличных данных, с `caption` и `th`; для расположения блоков есть [Flexbox и Grid](../05-flexbox-and-grid/overview.ru.md).

## Картинка и подпись к полю

```html
<img src="tea.jpg" alt="Tin of green tea" width="200" height="200">
<label for="qty">Quantity</label>
<input id="qty" type="number" min="1" value="1">
```

`alt` читается вместо картинки и показывается, если файл не загрузился. `width` и `height` резервируют место до загрузки, и текст ниже не прыгает. `label` с `for`, равным `id` поля, даёт полю имя: программа чтения скажет «Quantity», а щелчок по подписи переведёт фокус в поле. Подсказка внутри поля (`placeholder`) подписи не заменяет: она исчезает, как только начинают печатать.

## Когда что использовать

| Нужно | Подходит | Не подходит, лучше |
|---|---|---|
| действие на клик | `button` | `div onclick` → `button` |
| переход | `a href` | `button` + `location` → ссылка |
| раскрывающийся блок | `details` | самодельный скрипт |
| группировка только для стилей | `div`, `span` | `section` без заголовка |

Альтернатива правильному элементу — атрибуты ARIA (`role="button"`), но они меняют только объявляемую роль: фокус и клавиатуру придётся писать самому. Подробнее — в [модуле о доступности](../08-accessibility/overview.ru.md).

## Попробуйте сами

<details>
<summary>В странице из div добавьте блоку «Add to cart» атрибут <code>tabindex="0"</code>. Что изменится?</summary>

Блок появится в списке фокусируемых, но Enter и пробел не вызовут `onclick`, а роль «кнопка» не объявится.

</details>

<details>
<summary>Уберите <code>aria-label</code> у <code>nav</code>.</summary>

Ориентир `navigation` останется, но без имени «Main».

</details>

<details>
<summary>Замените <code>button type="button"</code> внутри формы на <code>button</code> без типа.</summary>

Нажатие отправит форму: тип по умолчанию — `submit`.

</details>

## Ошибки новичка

- ❌ `div` с `onclick` вместо кнопки.
- ❌ Заголовок ради крупного шрифта.
- ❌ Картинка без `alt` — программа прочитает имя файла.
- ❌ Таблица для расположения блоков.
- ❌ Ссылка `href="#"` для действия.

## Итоги

- Элемент сообщает смысл и даёт готовое поведение.
- Из DOM строится дерево доступности с ролями и именами.
- Ориентиры и заголовки — навигация по странице.
- Ссылка — переход, кнопка — действие.

**Дальше:** структура есть, а выглядит страница по умолчанию. Какое из нескольких правил CSS победит — [модуль 03](../03-css-cascade-and-selectors/overview.ru.md). Диалоги и всплывающие подсказки — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Accessibility в React](../../../react/overview.ru.md)

## Источники

- [HTML: sections](https://html.spec.whatwg.org/multipage/sections.html)
- [MDN: HTML elements reference](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Elements)
- [MDN: The button element](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Elements/button)
