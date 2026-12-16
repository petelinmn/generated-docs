---
title: "08 · Активные пользователи по страницам"
lang: ru
track: typescript
kind: code-review
doc: task
slug: 08-active-users
part: 2
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 08 · Активные пользователи по страницам 🟡

🌐 **Русский** · [English](08-active-users.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Функция собирает активных пользователей из постраничного API. Требования:

- `getPage(cursor)` возвращает `{ items, next }`; `next` равен `null` на последней странице.
- `isActive(id)` — асинхронная проверка.
- Результат — активные пользователи в порядке получения, без повторов по `id`.
- Одна и та же страница не запрашивается дважды: если API вернул уже виденный курсор, это ошибка.

## Код

`active-users.ts`:

```typescript
export interface User {
  id: number
  name: string
}

export interface Page {
  items: User[]
  next: string | null
}

export async function activeUsers(
  getPage: (cursor: string) => Promise<Page>,
  isActive: (id: number) => Promise<boolean>,
): Promise<User[]> {
  const all: User[] = []
  let cursor = ''

  do {
    const page = await getPage(cursor)
    all.concat(page.items)
    all.push(...page.items)
    cursor = page.next!
  } while (cursor)

  return [...new Set(all)].filter(async (user) => await isActive(user.id))
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 1 блокер, 2 важные и 1 мелочь. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 20 · мелочь · результат `concat` отброшен**

`concat` не меняет массив, а возвращает новый. Строка ничего не делает и путает читателя. Удали её.

**Комментарий к PR:** «Мёртвая строка: `concat` не мутирует»

</details>

<details><summary>Проблема 2</summary>

**Строки 22 и 23 · важно · нет защиты от зацикливания**

`!` скрывает, что `next` бывает `null` (цикл это переживает, но тип врёт), а повторяющийся курсор даёт бесконечный цикл. Объяви `string | null`, проверяй `!== null` и запоминай пройденные курсоры.

**Комментарий к PR:** «Нужна защита от повторного курсора»

</details>

<details><summary>Проблема 3</summary>

**Строка 25 · важно · `Set` не убирает одинаковых пользователей**

`Set` сравнивает объекты по ссылке, а на разных страницах это разные объекты с одним `id`. Ключуй по `id` через `Map`.

**Комментарий к PR:** «Дедупликация по `id`, а не по ссылке»

</details>

<details><summary>Проблема 4</summary>

**Строка 25 · блокер · асинхронный `filter` оставляет всех**

Колбэк возвращает промис, он всегда истинен, и неактивные остаются в списке. Компилятор это пропускает: `filter` принимает `unknown`. Сначала `await Promise.all`, потом фильтруй по результатам.

**Комментарий к PR:** «Блокер: фильтр не фильтрует»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 21.** Развёртывание страницы в `push` нормально для страниц обычного размера. Проблемой это станет только при сотнях тысяч элементов за раз — столько аргументов функция не примет.

</details>

<details><summary>Замечания вне счёта</summary>

`Promise.all` запускает все проверки сразу; для тысяч пользователей нужен предел параллелизма. Нет отмены (`AbortSignal`).

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/active-users.ts](code/fixed/active-users.ts), [code/tests/active-users.test.ts](code/tests/active-users.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run active-users
```

</details>

<details><summary>Связанные материалы</summary>

- [Типы для асинхронного кода](../modules/12-async-types/overview.ru.md)
- [Базовые типы](../modules/02-basic-types/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Array.prototype.filter](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array/filter)
- [Set: value equality](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Set#value_equality)

</details>
