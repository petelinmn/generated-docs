---
title: "01 · Сумма корзины"
lang: ru
track: javascript
kind: code-review
doc: task
slug: 01-cart-total
part: 1
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 01 · Сумма корзины 🟢

🌐 **Русский** · [English](01-cart-total.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Интернет-магазин считает сумму заказа. Требования:

- Цены приходят **строками** в копейках (`"1990"`), количество — числом или строкой из формы.
- Сумма равна сумме «цена × количество».
- Скидка `discount` — процент от 0 до 100; по умолчанию 10. Значение `0` означает «без скидки».
- Переданный массив позиций не меняется.
- Позиции в чеке идут по убыванию стоимости.

## Код

`cart-total.js`:

```javascript
export function cartTotal(items, discount) {
  const percent = discount || 10

  let total = 0
  for (const i in items) {
    const item = items[i]
    total = total + item.price * item.quantity
  }

  const lines = items.sort((a, b) => a.price * a.quantity < b.price * b.quantity)

  return { total: total - (total * percent) / 100, lines }
}

export function addShipping(price, shipping) {
  return price + shipping
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 2 блокера и 3 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 2 · важно · скидка 0% превращается в 10%**

`||` берёт правое значение для любого ложного левого, включая `0`. Нужен `??`: он срабатывает только на `null` и `undefined`.

**Комментарий к PR:** «`??` вместо `||`: ноль — законное значение»

</details>

<details><summary>Проблема 2</summary>

**Строка 10 · блокер · меняется массив вызывающего кода**

`sort` сортирует на месте и возвращает тот же массив. Корзина на странице внезапно переставляется. Нужен `toSorted` или копия `[...items].sort(...)`.

**Комментарий к PR:** «`sort` мутирует входной массив — `toSorted`»

</details>

<details><summary>Проблема 3</summary>

**Строка 10 · важно · компаратор возвращает boolean**

Компаратор должен вернуть отрицательное число, ноль или положительное. `true`/`false` превращаются в `1`/`0`, «меньше» не бывает никогда, и порядок в этом примере не меняется. Пиши `cost(b) - cost(a)`.

**Комментарий к PR:** «Компаратор должен возвращать число»

</details>

<details><summary>Проблема 4</summary>

**Строка 12 · важно · доли копейки не округляются**

Скидка 15% от 999 копеек даёт `849.15` копейки. Округли результат и договорись о правиле.

**Комментарий к PR:** «Сумма в копейках должна быть целой»

</details>

<details><summary>Проблема 5</summary>

**Строка 16 · блокер · строки склеиваются**

Значения приходят строками: `"100" + "50"` даёт `"10050"`. `*` приводит строки к числам, а `+` — нет. Преобразуй явно: `Number(...)`.

**Комментарий к PR:** «Блокер: `+` склеивает строки, нужен `Number`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 7.** Здесь строки безопасны: `*` приводит оба операнда к числам, и `total` остаётся числом. Но лучше всё равно преобразовать явно — рядом стоит функция, где это не работает.

</details>

<details><summary>Замечания вне счёта</summary>

`for...in` по массиву перебирает ключи-строки, включая добавленные свойства: пиши `for...of` или `reduce`. Нет проверки входных данных (`Number("abc")` — `NaN`).

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/cart-total.js](code/fixed/cart-total.js), [code/tests/cart-total.test.js](code/tests/cart-total.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/cart-total.test.js
```

</details>

<details><summary>Связанные материалы</summary>

- [Типы и значения](../modules/02-types-and-values/overview.ru.md)
- [Массивы и коллекции](../modules/07-arrays-and-collections/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Array.prototype.sort](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array/sort)
- [Nullish coalescing](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/Nullish_coalescing)

</details>
