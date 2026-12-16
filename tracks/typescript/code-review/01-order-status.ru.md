---
title: "01 · Переходы статуса заказа"
lang: ru
track: typescript
kind: code-review
doc: task
slug: 01-order-status
part: 1
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 01 · Переходы статуса заказа 🟢

🌐 **Русский** · [English](01-order-status.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Магазин показывает статус заказа. Требования:

- Статусы: `new`, `paid`, `shipped`, `cancelled`.
- `label(status)` возвращает подпись для каждого статуса. Когда добавят новый статус, **компилятор** должен указать это место.
- `canCancel` — отменить можно только `new` и `paid`.
- `parseStatus` принимает строку из запроса и отвергает неизвестные значения.

## Код

`order-status.ts`:

```typescript
export type Status = 'new' | 'paid' | 'shipped' | 'cancelled'

const LABELS: Record<string, string> = {
  new: 'New',
  paid: 'Paid',
  shipped: 'Shipped',
}

export function label(status: Status): string {
  return LABELS[status]
}

export function canCancel(status: Status): boolean {
  return status !== 'shipped'
}

export function parseStatus(text: string): Status {
  return text as Status
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 2 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 3 · блокер · `Record<string, string>` не проверяет полноту**

Ключом может быть любая строка, поэтому пропущенный `cancelled` не замечен, а `label` возвращает `undefined` под видом `string`. Пиши `Record<Status, string>`: тогда отсутствие ключа — ошибка компиляции, в том числе для новых статусов.

**Комментарий к PR:** «Блокер: `cancelled` без подписи. Ключом должен быть `Status`»

</details>

<details><summary>Проблема 2</summary>

**Строка 14 · важно · условие «всё, кроме» пропускает лишнее**

Отменённый заказ тоже «не shipped». Перечисли разрешённые статусы явно: тогда новый статус по умолчанию нельзя отменить.

**Комментарий к PR:** «Перечисли, что можно, а не что нельзя»

</details>

<details><summary>Проблема 3</summary>

**Строка 18 · блокер · `as` выдаёт любую строку за статус**

Утверждение типа ничего не проверяет во время выполнения. Неизвестное значение уходит в базу и дальше по коду. Проверь по списку и выведи тип из него: `as const`.

**Комментарий к PR:** «Блокер: нужна проверка во время выполнения»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 1.** Объединение строковых литералов — нормальная замена `enum`: оно исчезает при компиляции и не порождает кода. Само по себе объявление типа менять не нужно.

</details>

<details><summary>Замечания вне счёта</summary>

Подписи зашиты на одном языке. `parseStatus` может возвращать результат вместо исключения — зависит от принятого в проекте стиля.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/order-status.ts](code/fixed/order-status.ts), [code/tests/order-status.test.ts](code/tests/order-status.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run order-status
```

</details>

<details><summary>Связанные материалы</summary>

- [Объединения и сужение типов](../modules/05-unions-and-narrowing/overview.ru.md)
- [Служебные типы](../modules/09-utility-types/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Exhaustiveness checking](https://www.typescriptlang.org/docs/handbook/2/narrowing.html#exhaustiveness-checking)
- [Type assertions](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html#type-assertions)

</details>
