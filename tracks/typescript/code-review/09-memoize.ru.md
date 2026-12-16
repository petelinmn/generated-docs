---
title: "09 · Мемоизация асинхронных вызовов"
lang: ru
track: typescript
kind: code-review
doc: task
slug: 09-memoize
part: 3
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 09 · Мемоизация асинхронных вызовов 🔴

🌐 **Русский** · [English](09-memoize.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Общая обёртка кэширует результаты асинхронной функции. Требования:

- Типы аргументов и результата сохраняются.
- Разные аргументы не должны попадать в одну запись.
- Одновременные вызовы с одинаковыми аргументами выполняют функцию один раз.
- Ошибка не кэшируется.
- Обёртку можно применить к методу объекта: `this` сохраняется.

## Код

`memoize.ts`:

```typescript
const cache = new Map<string, unknown>()

export function memoize<T extends Function>(fn: T): T {
  return (async (...args: any[]) => {
    const key = args.join(',')
    if (cache.has(key)) {
      return cache.get(key)
    }
    const result = await fn(...args)
    cache.set(key, result)
    return result
  }) as any
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 2 блокера и 3 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 1 · блокер · один кэш на все функции**

Кэш объявлен на уровне модуля: `getUser(7)` и `getOrder(7)` получают один ключ, и вторая функция возвращает чужой объект. Тип при этом обещает правильный. Создавай `Map` внутри `memoize`.

**Комментарий к PR:** «Блокер: функции видят чужие результаты»

</details>

<details><summary>Проблема 2</summary>

**Строки 3 и 12 · важно · типы потеряны**

`Function` принимает что угодно и внутри вызывается без проверки, `as any` отключает проверку результата. Для синхронной функции тип `T` соврёт: она начнёт возвращать промис. Опиши сигнатуру через параметры `Args` и `Result`.

**Комментарий к PR:** «`Function` и `any` прячут ошибки типов»

</details>

<details><summary>Проблема 3</summary>

**Строка 4 · важно · стрелка теряет `this`**

У стрелочной функции нет своего `this`, и `fn(...args)` вызывается без объекта. Метод, обёрнутый так, падает. Верни `function` и вызывай `fn.apply(this, args)`.

**Комментарий к PR:** «Для методов нужен `this`»

</details>

<details><summary>Проблема 4</summary>

**Строка 5 · блокер · ключи сталкиваются**

`('x,y', 'z')` и `('x', 'y,z')` дают одну строку; все объекты превращаются в `[object Object]`. Используй `JSON.stringify` и ограничь `Args` примитивами.

**Комментарий к PR:** «Блокер: разные аргументы — один ключ»

</details>

<details><summary>Проблема 5</summary>

**Строка 9 · важно · одновременные вызовы выполняются все**

Запись появляется после `await`. Клади в кэш сам промис до ожидания и удаляй его, если он отклонён.

**Комментарий к PR:** «Кэшируй промис, а не результат»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 6.** Проверка через `has`, а не по значению, верна: так кэшируются и `0`, и `undefined`.

</details>

<details><summary>Замечания вне счёта</summary>

Кэш не ограничен ни по размеру, ни по времени. `JSON.stringify` не различает `NaN` и `null`.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/memoize.ts](code/fixed/memoize.ts), [code/tests/memoize.test.ts](code/tests/memoize.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run memoize
```

</details>

<details><summary>Связанные материалы</summary>

- [Дженерики](../modules/06-generics/overview.ru.md)
- [Функции](../modules/04-functions/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [this in functions](https://www.typescriptlang.org/docs/handbook/2/functions.html#declaring-this-in-a-function)
- [Array.prototype.join](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array/join)

</details>
