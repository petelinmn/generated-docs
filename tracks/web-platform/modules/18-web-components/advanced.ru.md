---
title: "Веб-компоненты: продвинутая теория"
lang: ru
track: web-platform
kind: module
doc: advanced
slug: 18-web-components
part: 3
tags: [web-platform, web-components, custom-elements, shadow-dom, slots, templates]
versions: "HTML, DOM; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Веб-компоненты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Свойства и атрибуты

```js
get price() { return Number(this.getAttribute('price')); }
set price(value) { this.setAttribute('price', value); }
```

Простые значения отражают в атрибуты, объекты передают только свойствами.

## События

```js
this.dispatchEvent(new CustomEvent('add-to-cart', { detail: { id: this.id }, bubbles: true, composed: true }));
```

Без `composed: true` событие не выйдет из shadow DOM.

## Участие в формах

```js
class TeaQuantity extends HTMLElement {
  static formAssociated = true;
  #internals = this.attachInternals();
  set value(v) { this.#internals.setFormValue(v); }
}
```

`ElementInternals` даёт значение формы, проверку и роль по умолчанию (`this.#internals.role`).

## Декларативный shadow DOM

```html
<tea-card>
  <template shadowrootmode="open"><h3><slot name="title"></slot></h3></template>
  <span slot="title">Green tea</span>
</tea-card>
```

Разметка с сервера сразу имеет shadow root, без сценария.

## Общие стили

```js
const sheet = new CSSStyleSheet();
sheet.replaceSync(':host { display: block }');
this.shadowRoot.adoptedStyleSheets = [sheet];
```

## Фреймворки

Проверяйте, передаёт ли фреймворк объекты свойствами и слушает ли собственные события. React 19 поддерживает это для custom elements.

## Лучшие практики

- Нативные элементы внутри (`button`, `input`).
- `delegatesFocus: true` для составных полей.

## Частые ошибки

- ❌ ARIA-ссылки (`aria-labelledby`) через границу shadow root не работают.
- ❌ Повторный `attachShadow` в `connectedCallback`.

## Связанные материалы

- [Angular](../../../angular/overview.ru.md)

## Источники

- [web.dev: More capable form controls](https://web.dev/articles/more-capable-form-controls)
- [MDN: ElementInternals](https://developer.mozilla.org/en-US/docs/Web/API/ElementInternals)
