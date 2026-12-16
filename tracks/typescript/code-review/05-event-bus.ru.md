---
title: "05 · Типизированная шина событий"
lang: ru
track: typescript
kind: code-review
doc: task
slug: 05-event-bus
part: 2
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 05 · Типизированная шина событий 🟡

🌐 **Русский** · [English](05-event-bus.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Модули приложения общаются через шину. Требования:

- Карта событий задаёт тип данных каждого события; несовпадение — ошибка компиляции.
- `on` возвращает функцию отписки.
- Подписчик, отписавшийся во время `emit`, не мешает остальным получить **это** событие.
- Ошибка одного подписчика не отменяет доставку другим.

## Код

`event-bus.ts`:

```typescript
export type Events = {
  login: { userId: string }
  logout: undefined
}

type Handler = (data: any) => void

export class Bus {
  private handlers: Record<string, Handler[]> = {}

  on(event: keyof Events, handler: Handler): () => void {
    const list = (this.handlers[event] ??= [])
    list.push(handler)
    return () => {
      list.splice(list.indexOf(handler), 1)
    }
  }

  emit(event: keyof Events, data?: any): void {
    this.handlers[event]?.forEach((handler) => handler(data))
  }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 2 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строки 6 и 19 · блокер · `any` отменяет карту событий**

Тип `Events` объявлен, но данные нигде с ним не связаны: можно отправить число в `login`, а подписчик упадёт на `data.userId`. Сделай `on` и `emit` обобщёнными по `K extends keyof Events` с данными типа `Events[K]`.

**Комментарий к PR:** «Блокер: типы событий ни на что не влияют»

</details>

<details><summary>Проблема 2</summary>

**Строка 15 · блокер · повторная отписка удаляет чужой обработчик**

Второй вызов получает `indexOf === -1`, и `splice(-1, 1)` удаляет последнего подписчика. Используй `Set` и `delete`.

**Комментарий к PR:** «Блокер: двойная отписка снимает чужой обработчик»

</details>

<details><summary>Проблема 3</summary>

**Строка 20 · важно · рассылка по живому списку без изоляции ошибок**

Отписка во время обхода сдвигает элементы, и следующий подписчик пропускает событие. Исключение одного прерывает цикл. Обходи копию и оборачивай вызов в `try/catch`.

**Комментарий к PR:** «Копия списка и `try` вокруг каждого вызова»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 12.** `??=` присваивает только если слева `null` или `undefined`, и возвращает получившееся значение — это законный способ завести список при первой подписке.

</details>

<details><summary>Замечания вне счёта</summary>

Асинхронные подписчики: отклонённый промис не попадёт в `try/catch`. Если они нужны, проверяй возвращаемое значение.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/event-bus.ts](code/fixed/event-bus.ts), [code/tests/event-bus.test.ts](code/tests/event-bus.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run event-bus
```

</details>

<details><summary>Связанные материалы</summary>

- [Дженерики](../modules/06-generics/overview.ru.md)
- [Отображаемые и шаблонные литеральные типы](../modules/11-mapped-and-template-literal-types/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Generics: keyof constraints](https://www.typescriptlang.org/docs/handbook/2/generics.html#using-type-parameters-in-generic-constraints)
- [Mapped types](https://www.typescriptlang.org/docs/handbook/2/mapped-types.html)

</details>
