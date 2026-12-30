---
title: "Архитектура CSS: базовая теория"
lang: ru
track: web-platform
kind: module
doc: basics
slug: 13-css-architecture
part: 2
tags: [web-platform, css, css-architecture, design-tokens, bem, css-modules, theming]
versions: "CSS Cascading and Inheritance 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Архитектура CSS: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-css-cascade-and-selectors/overview.ru.md), [модуль 05](../05-flexbox-and-grid/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Через полгода у «Лавки чая» три тысячи строк стилей. Правка кнопки на странице заказа ломает кнопку в каталоге, удалять правила страшно, зелёных оттенков семь. Это не ошибка синтаксиса, а отсутствие правил, кто что может менять.

К концу модуля читатель может разложить стили по слоям, назвать классы так, чтобы они не пересекались, вынести значения в токены и сделать тему.

## Модель: этажи здания

Нижние этажи задают основу, верхние уточняют. Правило с верхнего этажа всегда сильнее, и спорить специфичностью не нужно.

```mermaid
flowchart BT
  R["reset"] --> T["tokens"]
  T --> B["base: elements"]
  B --> C["components"]
  C --> U["utilities"]
```

| Слой | Что внутри |
|---|---|
| reset | выравнивание стилей браузера |
| tokens | переменные: цвета, отступы, шрифты |
| base | вид обычных элементов |
| components | карточка, кнопка, форма |
| utilities | точечные поправки |

## Основные понятия

**Глобальная область** означает, что у CSS нет «своих» правил у файла: селектор из любого файла действует на всю страницу. Поэтому два разработчика, независимо назвавшие класс `.title`, влияют друг на друга.

**Специфичность** ([модуль 03](../03-css-cascade-and-selectors/overview.ru.md)) — вес селектора: ID тяжелее класса, класс тяжелее тега. Когда правила спорят весом, каждое следующее приходится писать тяжелее предыдущего, и эта гонка заканчивается `!important`.

**Слой каскада** (`@layer`) — именованная группа правил. Браузер сначала сравнивает слои и только внутри одного слоя — специфичность. Первая строка со списком слоёв фиксирует их порядок, и где потом объявлено само правило, уже не важно.

**Компонент** — самостоятельная часть интерфейса, которую используют повторно: карточка, кнопка, поле поиска. У компонента есть свои стили и ожидание, что они не зависят от страницы, на которую он попал.

**Переменная CSS** (custom property) начинается с двух дефисов и читается функцией `var()`. В отличие от переменных препроцессора она живёт в браузере: наследуется по дереву, меняется атрибутом или медиазапросом и видна скрипту. Именно это позволяет переключать тему без пересборки.

## Имена: BEM

BEM (Block, Element, Modifier) — соглашение об именах:

| Часть | Пример | Значение |
|---|---|---|
| блок | `card` | самостоятельный компонент |
| элемент | `card__title` | часть блока |
| модификатор | `card--featured` | вариант |

Каждое правило — один класс: специфичность ровная, а по имени видно, где искать.

## Токены и темы

Дизайн-токен (design token) — именованное значение. Токены бывают базовые («зелёный 700») и смысловые («цвет акцента»). Компоненты используют смысловые.

```html
<!doctype html>
<meta charset="utf-8">
<style>
  @layer reset, tokens, base, components, utilities;
  @layer tokens {
    :root { --color-green-700: rgb(0, 100, 0); --color-green-300: rgb(144, 238, 144);
            --color-accent: var(--color-green-700); --space-2: 8px; }
    [data-theme="dark"] { --color-accent: var(--color-green-300); }
  }
  @layer components {
    .card { padding: var(--space-2); }
    .card__title { color: var(--color-accent); margin: 0; }
    .card--featured { border: 2px solid var(--color-accent); }
    @scope (.promo) to (.card) { p { color: rgb(178, 34, 34); } }
  }
  @layer utilities { .u-mt-0 { margin-top: 0; } }
</style>
<article class="card card--featured"><h2 class="card__title">Green tea</h2></article>
<div data-theme="dark"><article class="card"><h2 class="card__title">Black tea</h2></article></div>
<section class="promo"><p id="in">promo text</p><article class="card"><p id="out">card text</p></article></section>
<script>
const c = (s, p) => getComputedStyle(document.querySelector(s))[p];
console.log('light title: ' + c('.card__title', 'color'));
console.log('dark title: ' + c('[data-theme] .card__title', 'color'));
console.log('featured border: ' + c('.card--featured', 'borderTopColor'));
console.log('scope: promo p ' + c('#in', 'color') + ', card p ' + c('#out', 'color'));
document.documentElement.dataset.theme = 'dark';
console.log('after switching root theme: ' + c('.card__title', 'color'));
</script>
```

```text
light title: rgb(0, 100, 0)
dark title: rgb(144, 238, 144)
featured border: rgb(0, 100, 0)
scope: promo p rgb(178, 34, 34), card p rgb(0, 0, 0)
after switching root theme: rgb(144, 238, 144)
```

Разбор:

- Заголовок берёт цвет из токена, а не из числа.
- Атрибут `data-theme` переопределяет один токен для поддерева: тот же компонент в тёмной теме без новых правил.
- Переключение атрибута на корне меняет тему всей страницы.
- `@scope (.promo) to (.card)` действует внутри `.promo`, но не внутри вложенных карточек.

## Где должны лежать правила

Компонент отвечает за свой вид, а не за положение: внешние отступы задаёт родитель (например, `gap`). Тогда карточка одинаково работает в каталоге и в корзине.

## Подходы

| Подход | Как ограничивает | Цена |
|---|---|---|
| BEM + слои | договорённость | дисциплина |
| CSS Modules | сборщик делает имена уникальными | нужна сборка |
| utility-классы (Tailwind) | стили не пишутся заново | длинные списки классов |
| CSS-in-JS | стили рядом с компонентом | зависимость, иногда цена в рантайме |
| Shadow DOM | настоящая изоляция | сложнее темизация |

## Когда что использовать

Статичный сайт — слои и BEM. Приложение на фреймворке — CSS Modules или то, что принято в проекте. Виджет для чужих сайтов — [Shadow DOM](../18-web-components/overview.ru.md). Смешивать три подхода в одном проекте — худший вариант.

## Попробуйте сами

<details>
<summary>Добавьте <code>.card__title { color: black }</code> в слой <code>base</code>.</summary>

Ничего не изменится: слой <code>components</code> сильнее.

</details>

<details>
<summary>Перенесите то же правило в место вне слоёв.</summary>

Заголовки станут чёрными: стили вне слоёв сильнее любых слоёв.

</details>

<details>
<summary>Задайте токен <code>--color-accent</code> прямо на одной карточке.</summary>

Только она изменит цвет: переменные наследуются по поддереву.

</details>

## Ошибки новичка

- ❌ Селекторы по структуре `.page div > div h2`.
- ❌ Цвета и отступы числами в каждом компоненте.
- ❌ `!important` для победы над своими же стилями.
- ❌ Компонент, задающий себе внешние отступы.

## Итоги

- Слои решают приоритет, имена — область, токены — значения.
- Тема меняет токены, а не компоненты.
- Один подход на проект.

**Дальше:** часть 2 закончена. Как понять, быстро ли всё это для пользователя, — [модуль 14](../14-web-vitals/overview.ru.md). Инструменты сборки стилей — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Адаптивная вёрстка](../06-responsive-design/overview.ru.md)

## Источники

- [MDN: Organizing your CSS](https://developer.mozilla.org/en-US/docs/Learn_web_development/Core/Styling_basics/Organizing)
- [BEM: Naming convention](https://getbem.com/naming/)
- [MDN: @scope](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/At-rules/@scope)
