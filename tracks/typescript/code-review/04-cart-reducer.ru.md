---
title: "04 · Редьюсер корзины"
lang: ru
track: typescript
kind: code-review
doc: task
slug: 04-cart-reducer
part: 1
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 04 · Редьюсер корзины 🟢

🌐 **Русский** · [English](04-cart-reducer.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Состояние корзины меняется редьюсером (интерфейс перерисовывается по смене ссылки). Требования:

- `reduce` не изменяет переданное состояние и его объекты.
- `add` добавляет товар или увеличивает количество.
- `remove` удаляет товар; отсутствующий — состояние возвращается как есть.
- Новое действие, забытое в редьюсере, должно быть ошибкой компиляции.

## Код

`cart-reducer.ts`:

```typescript
export interface Item {
  id: string
  quantity: number
}

export interface State {
  readonly items: Item[]
}

export type Action = { type: 'add'; id: string } | { type: 'remove'; id: string } | { type: 'clear' }

export function reduce(state: State, action: Action): State {
  switch (action.type) {
    case 'add': {
      const found = state.items.find((i) => i.id === action.id)
      if (found) {
        found.quantity++
        return state
      }
      state.items.push({ id: action.id, quantity: 1 })
      return { ...state }
    }
    case 'remove': {
      state.items.splice(state.items.findIndex((i) => i.id === action.id), 1)
      return { ...state }
    }
    default:
      return state
  }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 2 блокера и 3 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 7 · важно · `readonly` защищает только ссылку**

Нельзя присвоить `state.items`, но `push`, `splice` и изменение полей разрешены, поэтому компилятор молчит. Нужно `readonly Item[]` и `readonly` на полях `Item` — тогда ошибки ниже станут ошибками компиляции.

**Комментарий к PR:** «Нужно `readonly Item[]` и `readonly` поля»

</details>

<details><summary>Проблема 2</summary>

**Строка 17 · блокер · мутация и та же ссылка**

Объект меняется на месте, а возвращается прежнее состояние: интерфейс не перерисуется, история и отмена сломаны. Создавай новый массив и новый объект позиции.

**Комментарий к PR:** «Блокер: количество меняется, а экран нет»

</details>

<details><summary>Проблема 3</summary>

**Строка 20 · важно · изменяется прежний массив**

`{ ...state }` копирует только верхний объект, массив остаётся общим. Пиши `[...state.items, item]`.

**Комментарий к PR:** «`push` меняет старое состояние»

</details>

<details><summary>Проблема 4</summary>

**Строка 24 · блокер · удаление отсутствующего товара удаляет последний**

`findIndex` возвращает `-1`, а `splice(-1, 1)` удаляет последний элемент. Используй `filter`.

**Комментарий к PR:** «Блокер: пропадает чужой товар»

</details>

<details><summary>Проблема 5</summary>

**Строка 27 · важно · действие `clear` забыто**

`default` возвращает состояние и тем самым выключает проверку полноты. Обработай `clear`, а в `default` присвой `action` переменной типа `never`.

**Комментарий к PR:** «`clear` не работает; добавь проверку через `never`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 15.** Поиск через `find` внутри редьюсера безопасен: он ничего не меняет. Проблема начинается, когда найденный объект изменяют.

</details>

<details><summary>Замечания вне счёта</summary>

Поиск по массиву при каждом действии — O(n); для корзины это не важно.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/cart-reducer.ts](code/fixed/cart-reducer.ts), [code/tests/cart-reducer.test.ts](code/tests/cart-reducer.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run cart-reducer
```

</details>

<details><summary>Связанные материалы</summary>

- [Объединения и сужение типов](../modules/05-unions-and-narrowing/overview.ru.md)
- [Объекты и интерфейсы](../modules/03-objects-and-interfaces/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [readonly properties](https://www.typescriptlang.org/docs/handbook/2/objects.html#readonly-properties)
- [The never type](https://www.typescriptlang.org/docs/handbook/2/narrowing.html#the-never-type)

</details>
