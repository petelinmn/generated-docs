---
title: "Веб-компоненты: экспертная теория"
lang: ru
track: web-platform
kind: module
doc: expert
slug: 18-web-components
part: 3
tags: [web-platform, web-components, custom-elements, shadow-dom, slots, templates]
versions: "HTML, DOM; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Веб-компоненты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Обновление элементов

`customElements.whenDefined('tea-card')` ждёт регистрации. Пока элемент не определён, действует `:not(:defined)` — так прячут «мигание». Свойство, заданное до обновления, перекрывает сеттер класса — его нужно «перенести» в конструкторе или `connectedCallback`.

## Ограничения конструктора

При создании через `createElement` конструктор не должен добавлять атрибуты и дочерние элементы в сам хост; shadow root — можно.

## Селекторы

| Селектор | Где | Что |
|---|---|---|
| `:host`, `:host([x])` | внутри | хозяин |
| `::slotted(span)` | внутри | прямое содержимое слота |
| `::part(name)` | снаружи | помеченные части |
| `:defined` | везде | зарегистрированные |

## Подвохи

- `::slotted` не достаёт вложенных потомков.
- Правила снаружи на `:host` сильнее внутренних.
- Имя регистрируется один раз на реестр; повтор — ошибка.
- `closed` не является защитой.
- Встроенные расширения (`is="…"`) поддерживаются не везде.

## Компромиссы и альтернативы

Изоляция мешает глобальной теме и некоторым инструментам доступности и тестирования. Без shadow DOM (light DOM) проще стилизовать, но нет защиты. Lit, Stencil упрощают код.

## Code review

Плохо:

```js
class TeaButton extends HTMLElement {
  connectedCallback() {
    this.innerHTML = `<div class="btn">${this.getAttribute('label')}</div>`;
    window.addEventListener('keydown', e => this.onKey(e));
  }
}
```

Замечания: не кнопка; атрибут в `innerHTML` — XSS; обработчик не снимается и добавляется при каждом подключении.

Лучше:

```js
class TeaButton extends HTMLElement {
  #button = document.createElement('button');
  constructor() { super(); this.attachShadow({ mode: 'open', delegatesFocus: true }).append(this.#button); }
  connectedCallback() { this.#button.textContent = this.getAttribute('label'); }
}
```

## Чек-лист code review

- Есть ли нативный интерактивный элемент внутри?
- Симметричны ли `connected` и `disconnected`?
- Безопасно ли выводятся атрибуты?
- События с `composed`?
- Что можно настроить снаружи?

## Вопросы с собеседований

**1. Из чего состоят веб-компоненты?**

<details><summary>Ответ</summary>

Custom elements, shadow DOM, template и slot.

</details>

**2. Зачем дефис в имени?**

<details><summary>Ответ</summary>

Чтобы не пересечься со стандартными тегами.

</details>

**3. Методы жизненного цикла?**

<details><summary>Ответ</summary>

`constructor`, `connected`, `disconnected`, `attributeChanged`, `adopted`.

</details>

**4. Проходят ли внешние стили внутрь?**

<details><summary>Ответ</summary>

Селекторы нет, наследование и переменные — да.

</details>

**5. Что такое retargeting?**

<details><summary>Ответ</summary>

Снаружи целью события выглядит хост.

</details>

**6. `open` против `closed`?**

<details><summary>Ответ</summary>

Доступен ли `shadowRoot` снаружи.

</details>

**7. Что делает `slot`?**

<details><summary>Ответ</summary>

Показывает содержимое light DOM в нужном месте.

</details>

**8. Зачем `template`?**

<details><summary>Ответ</summary>

Инертная заготовка для клонирования.

</details>

**9. Как участвовать в форме?**

<details><summary>Ответ</summary>

`formAssociated` и `ElementInternals`.

</details>

**10. Что такое декларативный shadow DOM?**

<details><summary>Ответ</summary>

Shadow root из HTML без сценария.

</details>

**11. Когда не нужны веб-компоненты?**

<details><summary>Ответ</summary>

В одном приложении со своей моделью компонентов.

</details>

## Шпаргалка

- `define('tea-x', Class)` · `attachShadow` · `slot` · `::part` · `composed: true`.

## Связанные материалы

- [Архитектура CSS](../13-css-architecture/overview.ru.md)

## Источники

- [HTML Standard: Custom elements](https://html.spec.whatwg.org/multipage/custom-elements.html)
- [DOM Standard: Shadow trees](https://dom.spec.whatwg.org/#shadow-trees)
