---
title: "Веб-компоненты: базовая теория"
lang: ru
track: web-platform
kind: module
doc: basics
slug: 18-web-components
part: 3
tags: [web-platform, web-components, custom-elements, shadow-dom, slots, templates]
versions: "HTML, DOM; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Веб-компоненты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 07](../07-forms/overview.ru.md), [модуль 13](../13-css-architecture/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Карточка чая нужна в трёх приложениях: витрина на React, админка на Angular и статичный блог. Трижды писать одно и то же не хочется, а чужие стили блога ломают вёрстку.

К концу модуля читатель может объявить свой элемент, изолировать его разметку, принять содержимое через слоты и дать пользователю настраивать вид.

## Модель: бытовой прибор

Снаружи — кнопки и разъёмы (атрибуты, слоты, `::part`), внутри — схема в корпусе (shadow DOM). Хозяин дома не лезет в провода.

```mermaid
flowchart TB
  H["tea-card (host)"] --> SR["shadow root: h3 + slot"]
  H --> L["light DOM: user's content"]
  L -.projected into.-> SR
```

## Основные понятия

**Custom element** — тег с именем через дефис, за которым стоит класс JavaScript, наследник `HTMLElement`. Для разметки это обычный тег: его можно писать в HTML, создавать из скрипта, стилизовать и слушать.

**Жизненный цикл** — методы класса, которые браузер вызывает сам: при создании (`constructor`), при вставке в документ (`connectedCallback`), при удалении (`disconnectedCallback`) и при изменении перечисленных атрибутов (`attributeChangedCallback`).

**Shadow DOM** — отдельное дерево внутри элемента. Селекторы страницы до него не достают, а его стили не выходят наружу. Сам элемент на странице называют **хостом** (host), всё, что пользователь написал между его тегами, — **light DOM**.

**`template`** — разметка, которую браузер разбирает, но не показывает и не выполняет. Из неё делают копии для каждого экземпляра.

**Слот** (`slot`) — место в shadow DOM, где отображается содержимое пользователя. Узлы при этом никуда не переезжают: они остаются детьми хоста, а в слоте только рисуются. Без слота содержимое хоста не видно вовсе.

**Retargeting** — подмена цели события для внешних обработчиков: чтобы не раскрывать внутреннее устройство, браузер сообщает им, что событие произошло на хосте.

## Полный пример

```html
<!doctype html><meta charset="utf-8">
<style>
  p { color: rgb(178, 34, 34); }
  tea-card { color: rgb(0, 0, 139); --accent: rgb(0, 100, 0); }
  tea-card::part(price) { font-weight: 700; }
</style>
<template id="t">
  <style>p { margin: 0; } h3 { color: var(--accent, black); margin: 0; } :host { display: block; }</style>
  <h3><slot name="title">Tea</slot></h3>
  <p part="price"><slot></slot></p>
</template>
<tea-card price="7.50"><span slot="title">Green tea</span><span>7.50 EUR</span></tea-card>
<script>
const card = document.querySelector('tea-card');
console.log('before define: ' + card.constructor.name);
class TeaCard extends HTMLElement {
  static observedAttributes = ['price'];
  constructor() {
    super();
    console.log('constructor, price=' + this.getAttribute('price'));
    this.attachShadow({ mode: 'open' }).append(document.querySelector('#t').content.cloneNode(true));
  }
  connectedCallback() { console.log('connected'); }
  disconnectedCallback() { console.log('disconnected'); }
  attributeChangedCallback(name, old, value) { console.log(`attribute ${name}: ${old} -> ${value}`); }
}
customElements.define('tea-card', TeaCard);
card.setAttribute('price', '6.90');
const h3 = card.shadowRoot.querySelector('h3');
console.log(`p in shadow: ${getComputedStyle(card.shadowRoot.querySelector('p')).color}, h3: ${getComputedStyle(h3).color}`);
console.log('price weight: ' + getComputedStyle(card.shadowRoot.querySelector('p')).fontWeight);
console.log('document.querySelector("h3"): ' + document.querySelector('h3'));
console.log('assigned to default slot: ' + card.shadowRoot.querySelector('slot:not([name])').assignedNodes().map(n => n.textContent).join(''));
card.shadowRoot.addEventListener('click', e => console.log('inside target: ' + e.target.localName));
document.addEventListener('click', e => console.log(`outside target: ${e.target.localName}, path starts ${e.composedPath().slice(0, 3).map(n => n.nodeName).join(' > ')}`));
h3.click();
card.remove();
document.body.append(card);
</script>
```

```text
before define: HTMLElement
constructor, price=7.50
attribute price: null -> 7.50
connected
attribute price: 7.50 -> 6.90
p in shadow: rgb(0, 0, 139), h3: rgb(0, 100, 0)
price weight: 700
document.querySelector("h3"): null
assigned to default slot: 7.50 EUR
inside target: h3
outside target: tea-card, path starts H3 > #document-fragment > TEA-CARD
disconnected
connected
```

Разбор по порядку:

- До `define` тег — обычный `HTMLElement`; после регистрации браузер «оживляет» его.
- Порядок: конструктор, начальные атрибуты, `connected`.
- Внешнее правило `p { color: red }` внутрь не проникло: абзац синий, потому что **наследуемые** свойства идут от хозяина.
- Переменная `--accent` прошла внутрь и окрасила заголовок.
- `::part(price)` позволил снаружи сделать цену жирной.
- `querySelector` документа не видит внутренний `h3`.
- Слот показывает содержимое пользователя, которое остаётся в обычном DOM.
- Снаружи событие выглядит пришедшим от `tea-card` (retargeting).
- Удаление и возврат вызывают `disconnected` и снова `connected`.

В дереве доступности видны заголовок «Green tea» третьего уровня и абзац «7.50 EUR».

## Что снаружи может менять

| Способ | Что меняет |
|---|---|
| атрибуты и свойства | данные и режимы |
| переменные CSS | цвета, отступы |
| `::part()` | конкретные части |
| слоты | содержимое |

## Когда что использовать

Общая библиотека для разных стеков, встраиваемый виджет — веб-компоненты. Одно приложение на React или Angular — их собственные компоненты проще. Обёртки вроде Lit убирают рутину.

## Попробуйте сами

<details>
<summary>Уберите <code>observedAttributes</code>.</summary>

`attributeChangedCallback` не будет вызываться.

</details>

<details>
<summary>Уберите содержимое с <code>slot="title"</code>.</summary>

Появится запасной текст «Tea».

</details>

<details>
<summary>Замените <code>mode: 'open'</code> на <code>'closed'</code>.</summary>

`card.shadowRoot` станет `null`, и код после определения упадёт; нужна ссылка из `attachShadow`.

</details>

## Ошибки новичка

- ❌ Имя без дефиса.
- ❌ Читать дочерние элементы в конструкторе.
- ❌ Подписываться на `window` и не отписываться в `disconnectedCallback`.
- ❌ Делать кнопку из `div` внутри компонента.

## Итоги

- Свой тег — класс и `customElements.define`.
- Shadow DOM изолирует, но наследование и переменные проходят.
- Слоты и `::part` — точки настройки.
- `connected` может вызываться не один раз.

Это последний модуль трека: от разметки до собственных элементов. Формы, серверный рендеринг и фреймворки — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [React](../../../react/overview.ru.md)
- [Доступность](../08-accessibility/overview.ru.md)

## Источники

- [MDN: Using custom elements](https://developer.mozilla.org/en-US/docs/Web/API/Web_components/Using_custom_elements)
- [MDN: Using shadow DOM](https://developer.mozilla.org/en-US/docs/Web/API/Web_components/Using_shadow_DOM)
