---
title: "10 · Перевод денег между счетами"
lang: ru
track: typescript
kind: code-review
doc: task
slug: 10-money-transfer
part: 3
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 10 · Перевод денег между счетами 🔴

🌐 **Русский** · [English](10-money-transfer.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Сервис переводит деньги. Требования:

- `store.get` и `store.set` асинхронные; суммы — целые копейки.
- Сумма перевода — положительное целое.
- Баланс не бывает отрицательным, деньги не появляются и не исчезают, в том числе при одновременных переводах.
- Перевод самому себе не меняет баланс.
- Если зачисление не удалось, списание отменяется.

## Код

`money-transfer.ts`:

```typescript
export interface Store {
  get(id: string): Promise<number | undefined>
  set(id: string, balance: number): Promise<void>
}

export async function transfer(store: Store, from: string, to: string, amount: number): Promise<boolean> {
  const source = (await store.get(from))!
  const target = (await store.get(to)) || 0

  if (source < amount) {
    return false
  }

  await store.set(from, source - amount)
  await store.set(to, target + amount)
  return true
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 3 блокера. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 7 · блокер · несуществующий отправитель проходит**

`!` прячет `undefined`. `undefined < amount` — `false`, перевод «успешен», отправителю пишется `NaN`, а получатель получает деньги из ниоткуда. Проверь оба счёта явно.

**Комментарий к PR:** «Блокер: перевод с несуществующего счёта проходит»

</details>

<details><summary>Проблема 2</summary>

**Строка 10 · блокер · сумма не проверяется, а чтение и запись не атомарны**

Отрицательная сумма переводит деньги в обратную сторону. Два одновременных перевода читают один баланс, оба проходят проверку — деньги удваиваются. Проверь `amount` и выполняй переводы по очереди (в базе — транзакцией с блокировкой строк).

**Комментарий к PR:** «Блокер: гонка и отрицательные суммы»

</details>

<details><summary>Проблема 3</summary>

**Строка 15 · блокер · деньги теряются при сбое и удваиваются при переводе себе**

Если зачисление бросит, списание уже выполнено. А при `from === to` вторая запись берёт старый баланс и добавляет сумму. Нужны откат (или транзакция) и отдельная ветка для одного счёта.

**Комментарий к PR:** «Блокер: нет отката и случай «сам себе»»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 8.** Здесь `||` вместо `??` результата не меняет: ложное значение среди чисел баланса — только `0` (и `NaN`), а замена всё равно `0`. Настоящая проблема в другом: неизвестный получатель молча создаётся с нулевым балансом — это видно в исправлении вместе с проверкой отправителя.

</details>

<details><summary>Замечания вне счёта</summary>

Очередь в памяти работает только в одном процессе. Возврат `boolean` не объясняет причину отказа. Нужен журнал операций и ключ идемпотентности.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/money-transfer.ts](code/fixed/money-transfer.ts), [code/tests/money-transfer.test.ts](code/tests/money-transfer.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run money-transfer
```

</details>

<details><summary>Связанные материалы</summary>

- [Типы для асинхронного кода](../modules/12-async-types/overview.ru.md)
- [Ошибки и валидация данных](../modules/13-errors-and-validation/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Number.isSafeInteger](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Number/isSafeInteger)
- [Promise.prototype.then](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Promise/then)

</details>
