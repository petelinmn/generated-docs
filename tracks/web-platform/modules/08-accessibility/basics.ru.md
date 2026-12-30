---
title: "Доступность: базовая теория"
lang: ru
track: web-platform
kind: module
doc: basics
slug: 08-accessibility
part: 2
tags: [web-platform, accessibility, wcag, aria, keyboard-navigation, focus-management]
versions: "WCAG 2.2, WAI-ARIA 1.2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Доступность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-html-semantics/overview.ru.md), [модуль 07](../07-forms/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Покупатель «Лавки чая» может не видеть экран, не держать мышь, различать цвета хуже других или просто стоять на ярком солнце с телефоном. Если кнопка «В корзину» доступна только щелчку и бледно-серая, часть людей не купит чай. [Модуль 02](../02-html-semantics/basics.ru.md) показал, что браузер строит дерево доступности из HTML. Здесь — то, что сверх выбора элементов.

К концу модуля читатель может пройти страницу одной клавиатурой, проверить имена элементов и контраст и исправить найденное.

## Модель: четыре вопроса

Международный стандарт WCAG (Web Content Accessibility Guidelines) группирует требования по четырём принципам.

```mermaid
flowchart LR
  P["Perceivable: can I perceive it?"] --> O["Operable: can I operate it?"]
  O --> U["Understandable: do I understand it?"]
  U --> R["Robust: do tools understand it?"]
```

| Принцип | Пример на странице чая |
|---|---|
| воспринимаемость | текст вместо картинки, достаточный контраст |
| управляемость | всё доступно с клавиатуры |
| понятность | ошибка формы написана словами |
| надёжность | правильные роли и имена |

У требований три уровня: A, AA и AAA. Обычно целью берут AA.

## Клавиатура

`Tab` переходит к следующему интерактивному элементу, `Shift+Tab` — к предыдущему, `Enter` и пробел нажимают. Порядок обхода совпадает с порядком в DOM.

```html
<button style="order:2">A</button>
<div style="display:flex"><button style="order:2">first in DOM</button><button style="order:1">second in DOM</button></div>
<button tabindex="3">tabindex 3</button>
<div tabindex="0">div0</div><div tabindex="-1">div-1</div>
<div inert><button>inert</button></div><button disabled>disabled</button>
```

Пять нажатий `Tab`:

```text
order 2: tabindex 3 -> A -> first in DOM -> second in DOM -> div0
```

- Положительный `tabindex` выдернул элемент в начало — поэтому его не используют.
- CSS `order` поменял кнопки на экране, но не в обходе.
- `tabindex="0"` сделал `div` фокусируемым, `-1` — нет (только из скрипта).
- `inert` и `disabled` исключены.

## Видимый фокус

Тот, кто работает клавиатурой, должен видеть, где находится. Браузер рисует рамку сам. Псевдокласс `:focus-visible` срабатывает, когда рамка действительно нужна:

```html
<button id="a">A</button><button id="c">B</button><input id="t">
```

```text
click a: focus-visible=false
Tab c: focus-visible=true
click t: focus-visible=true
```

Щелчок по кнопке рамку не вызывает, переход клавишей — вызывает, поле ввода получает её всегда. Поэтому вместо `outline: none` пишут свой стиль:

```css
:focus-visible { outline: 3px solid darkblue; outline-offset: 2px; }
```

## Имя элемента

Программа чтения объявляет роль и имя: «кнопка, Close». Откуда берётся имя:

```html
<button type="button"><svg width="16" height="16" aria-hidden="true"></svg></button>
<button type="button" aria-label="Close"><svg width="16" height="16" aria-hidden="true"></svg></button>
<button type="button"><img src="cart.png" alt="Cart"> <span>2</span></button>
<label for="q">Search</label><input id="q" placeholder="green tea">
<input placeholder="Email">
<a href="#x" aria-label="Green tea details">More</a>
<p id="hint">5 digits</p><label>Zip <input aria-describedby="hint" aria-invalid="true"></label>
<div role="button">fake</div>
<div style="display:none">none</div><div aria-hidden="true">decor</div><span style="position:absolute;clip-path:inset(50%);width:1px;height:1px;overflow:hidden">visually hidden text</span>
<div role="status" id="live"></div>
```

Дерево доступности этой страницы (сокращено, снимок Playwright):

```text
- button
- button "Close"
- button "Cart 2"
- text: Search
- textbox "Search"
- textbox "Email"
- link "Green tea details"
- paragraph: 5 digits
- text: Zip
- textbox "Zip" [invalid]
- button "fake"
- text: visually hidden text
- status
```

Разбор:

- Первая кнопка без имени: пользователь услышит только «кнопка».
- Имя складывается из содержимого (`Cart 2`), из `label`, из `aria-label`; последний заменяет видимый текст «More».
- `placeholder` дал имя «Email», но это запасной вариант: он исчезает при вводе.
- `display:none` и `aria-hidden` убрали содержимое; приём visually hidden оставил текст для программ чтения, спрятав с экрана.
- `div role="button"` выглядит кнопкой для программы чтения, но в обход клавишей `Tab` не попадает.

Переход по всей этой странице: `button -> button -> button -> input#q -> input -> a -> input` — «fake» в нём нет.

## Контраст

Контраст — отношение яркостей текста и фона от 1 : 1 до 21 : 1.

| Цвета | Отношение | AA для обычного текста (4,5) |
|---|---|---|
| чёрный на белом | 21,00 | да |
| `#767676` на белом | 4,54 | да |
| `#999999` на белом | 2,85 | нет |
| белый на `darkgreen` | 7,44 | да |
| белый на `lightgreen` | 1,42 | нет |

Для крупного текста (от 24px или 18,66px жирного) достаточно 3 : 1. DevTools показывает отношение в палитре цвета. Смысл не передают одним цветом: к красной рамке поля добавляют текст ошибки.

## Когда что использовать

| Задача | Подходит | Не подходит |
|---|---|---|
| кнопка с иконкой | `aria-label` или скрытый текст | только `title` |
| декоративная иконка | `aria-hidden="true"` | имя «icon» |
| сообщение «добавлено» | `role="status"` | `alert()` |
| свой виджет | готовый элемент HTML | `div` с `role` |

## Как проверять

1. Отложить мышь и пройти заказ клавиатурой.
2. Увеличить масштаб до 200%.
3. Посмотреть дерево доступности в DevTools.
4. Запустить Lighthouse или axe: они находят часть ошибок, но не все.
5. Пройти ключевой сценарий с программой чтения (Narrator, NVDA, VoiceOver).

## Попробуйте сами

<details>
<summary>Добавьте первой кнопке <code>title="Menu"</code>.</summary>

Имя появится, но всплывающая подсказка недоступна касанием и клавиатурой; надёжнее `aria-label` или текст.

</details>

<details>
<summary>Напишите <code>button:focus { outline: none }</code> и пройдите страницу клавиатурой.</summary>

Станет непонятно, где находится фокус.

</details>

<details>
<summary>Поставьте <code>aria-hidden="true"</code> на блок с кнопкой.</summary>

Кнопка останется в обходе `Tab`, но программа чтения о ней не расскажет — так делать нельзя.

</details>

## Ошибки новичка

- ❌ Убранная рамка фокуса.
- ❌ Иконка-кнопка без имени.
- ❌ Ошибка, показанная только цветом.
- ❌ Уверенность, что зелёный отчёт проверяющего инструмента означает доступность.

## Итоги

- Клавиатура, имя, видимый фокус и контраст — основа.
- Порядок обхода задаёт DOM.
- HTML даёт доступность бесплатно; ARIA дополняет.
- Инструменты находят не всё, ручная проверка обязательна.

**Дальше:** страница понятна людям; теперь о том, что браузер делает, чтобы её нарисовать, — [модуль 09](../09-browser-rendering/overview.ru.md). Фокус в одностраничных приложениях и объявления — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Адаптивная вёрстка](../06-responsive-design/overview.ru.md)

## Источники

- [WCAG 2.2](https://www.w3.org/TR/WCAG22/)
- [WCAG: Contrast (Minimum)](https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum.html)
- [MDN: Accessibility](https://developer.mozilla.org/en-US/docs/Web/Accessibility)
