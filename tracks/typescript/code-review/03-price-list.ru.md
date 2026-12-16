---
title: "03 · Прайс-лист и скидки"
lang: ru
track: typescript
kind: code-review
doc: task
slug: 03-price-list
part: 1
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 03 · Прайс-лист и скидки 🟢

🌐 **Русский** · [English](03-price-list.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Модуль считает цену позиции. Требования:

- Цены в копейках берутся из переданного прайса; неизвестный артикул — ошибка.
- `discount` — процент; не передан — 5, передан `0` — без скидки.
- Уровни клиента: `Basic`, `Silver`, `Gold`; у каждого **есть** уровень, `Basic` — тоже уровень.
- `describe` пишет название уровня, а если уровень не передан — `"guest"`.

## Код

`price-list.ts`:

```typescript
export enum Level {
  Basic,
  Silver,
  Gold,
}

export function price(list: Record<string, number>, sku: string, discount?: number): number {
  const base = list[sku]
  const percent = discount || 5
  return base - (base * percent) / 100
}

export function describe(level?: Level): string {
  if (!level) {
    return 'guest'
  }
  return Level[level]
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 8 · блокер · отсутствующий ключ типизирован как `number`**

Без `noUncheckedIndexedAccess` тип `list[sku]` — `number`, хотя там может быть `undefined`. Неизвестный артикул даёт `NaN`, который доходит до счёта. Проверь наличие (`Object.hasOwn`) и включи `noUncheckedIndexedAccess`.

**Комментарий к PR:** «Блокер: неизвестный артикул даёт `NaN`»

</details>

<details><summary>Проблема 2</summary>

**Строка 9 · важно · `0` заменяется на 5**

`||` реагирует на любое ложное значение. Для необязательных параметров нужен `??`.

**Комментарий к PR:** «`??`, а не `||`»

</details>

<details><summary>Проблема 3</summary>

**Строка 10 · важно · копейки получаются дробными**

`999 − 5%` — это `949.05` копейки. Округляй по принятому правилу.

**Комментарий к PR:** «Сумма в копейках должна быть целой»

</details>

<details><summary>Проблема 4</summary>

**Строка 14 · блокер · первый член `enum` равен нулю**

`Level.Basic === 0`, а `!0` истинно: обычный клиент показывается гостем. Сравнивай с `undefined` или задай `enum` значения с 1.

**Комментарий к PR:** «Блокер: `Basic` превращается в гостя»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 17.** Обратное отображение `Level[0] === 'Basic'` существует у числовых `enum`, так что строка с названием получается правильно. У строковых `enum` такого отображения нет.

</details>

<details><summary>Замечания вне счёта</summary>

`enum` порождает код и не проходит с `erasableSyntaxOnly`; объект `as const` — распространённая замена. Диапазон `discount` не проверяется.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/price-list.ts](code/fixed/price-list.ts), [code/tests/price-list.test.ts](code/tests/price-list.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run price-list
```

</details>

<details><summary>Связанные материалы</summary>

- [Базовые типы](../modules/02-basic-types/overview.ru.md)
- [Модули и tsconfig](../modules/08-modules-and-tsconfig/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Enums: reverse mappings](https://www.typescriptlang.org/docs/handbook/enums.html#reverse-mappings)
- [noUncheckedIndexedAccess](https://www.typescriptlang.org/tsconfig/#noUncheckedIndexedAccess)

</details>
