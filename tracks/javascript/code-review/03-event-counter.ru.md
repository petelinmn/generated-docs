---
title: "03 · Счётчик событий"
lang: ru
track: javascript
kind: code-review
doc: task
slug: 03-event-counter
part: 1
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 03 · Счётчик событий 🟢

🌐 **Русский** · [English](03-event-counter.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Модуль аналитики подписывается на события. Требования:

- `tracker.listen(emitter)` считает события `click` по полю `id`.
- `listen` возвращает функцию отписки; после неё события не считаются.
- `top(n)` возвращает `n` самых частых `id` по убыванию.
- Идентификаторы — любые строки, в том числе `"constructor"`.

## Код

`event-counter.js`:

```javascript
export class Tracker {
  counts = {}

  handle(event) {
    this.counts[event.id] = (this.counts[event.id] || 0) + 1
  }

  listen(emitter) {
    emitter.on('click', this.handle)
    return () => emitter.off('click', this.handle.bind(this))
  }

  top(n) {
    return Object.keys(this.counts)
      .sort((a, b) => this.counts[a] - this.counts[b])
      .slice(0, n)
  }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 1 блокер и 3 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 5 · важно · объект как словарь с чужими ключами**

У `{}` есть унаследованные свойства. Для `id = "constructor"` значение — функция, и `+ 1` склеивает её с числом. Используй `Map`.

**Комментарий к PR:** «Для произвольных ключей нужен `Map`»

</details>

<details><summary>Проблема 2</summary>

**Строка 9 · блокер · метод теряет `this`**

Передаётся сама функция без объекта. `EventEmitter` вызовет её с `this`, равным эмиттеру, у него нет `counts` — `TypeError` на первом же событии. Объяви обработчик стрелочным полем класса.

**Комментарий к PR:** «Блокер: `this` потерян, падает на первом клике»

</details>

<details><summary>Проблема 3</summary>

**Строка 10 · важно · отписка не срабатывает**

`bind` каждый раз создаёт новую функцию, а `off` ищет ту же самую, что подписывали. Обработчик остаётся, объект не освобождается. Подписывай и отписывай одну и ту же ссылку.

**Комментарий к PR:** «`off` получает другую функцию — утечка»

</details>

<details><summary>Проблема 4</summary>

**Строка 15 · важно · сортировка по возрастанию**

`a - b` даёт порядок от меньшего к большему, поэтому `top` возвращает самые редкие.

**Комментарий к PR:** «`top` возвращает самые редкие»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 16.** `slice` не бросает исключение, если `n` больше длины массива: вернётся всё, что есть. Проверка длины не нужна.

</details>

<details><summary>Замечания вне счёта</summary>

`counts` растёт без ограничений: спроси, сколько разных `id` возможно. Поле лучше сделать приватным (`#counts`).

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/event-counter.js](code/fixed/event-counter.js), [code/tests/event-counter.test.js](code/tests/event-counter.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/event-counter.test.js
```

</details>

<details><summary>Связанные материалы</summary>

- [Функции](../modules/04-functions/overview.ru.md)
- [Классы](../modules/06-classes/overview.ru.md)
- [Браузер: DOM и события](../modules/17-browser-dom-and-events/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [this](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/this)
- [Function.prototype.bind](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Function/bind)
- [Map](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Map)

</details>
