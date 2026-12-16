---
title: "06 · Синхронизация пользователей"
lang: ru
track: javascript
kind: code-review
doc: task
slug: 06-user-sync
part: 2
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 06 · Синхронизация пользователей 🟡

🌐 **Русский** · [English](06-user-sync.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Задача переносит пользователей в другую систему. Требования:

- `save(user)` — асинхронная, может упасть.
- Функция возвращается только после того, как все сохранения закончились.
- Одна ошибка не прерывает остальных; результат — `{ saved, failed }`, где `failed` — список `id`.
- Одновременно не больше `limit` сохранений.

## Код

`user-sync.js`:

```javascript
export async function syncUsers(users, save, limit = 3) {
  let saved = 0
  const failed = []

  users.forEach(async (user) => {
    try {
      save(user).then(() => saved++)
    } catch (error) {
      failed.push(user.id)
    }
  })

  return { saved, failed }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 2 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 1 · важно · ограничение параллелизма не реализовано**

Параметр объявлен и не используется: уходят все запросы сразу. Запусти `limit` исполнителей, разбирающих общий итератор.

**Комментарий к PR:** «`limit` нигде не применяется»

</details>

<details><summary>Проблема 2</summary>

**Строка 5 · блокер · `forEach` не ждёт асинхронных функций**

`forEach` отбрасывает возвращённые промисы. Функция сразу возвращает `saved: 0`, а сохранения идут сами по себе. Используй `for...of` с `await` или `Promise.all`.

**Комментарий к PR:** «Блокер: возвращаемся раньше, чем что-то сохранилось»

</details>

<details><summary>Проблема 3</summary>

**Строка 7 · блокер · `try/catch` не ловит отклонённый промис**

Без `await` исключение приходит позже, когда блок `try` уже пройден. `failed` остаётся пустым, а необработанное отклонение по умолчанию завершает процесс Node.js.

**Комментарий к PR:** «Блокер: нужен `await`, иначе процесс упадёт»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 3.** `const` запрещает присвоить переменной другой массив, но не менять содержимое: `failed.push` законен.

</details>

<details><summary>Замечания вне счёта</summary>

Причина ошибки теряется — стоит логировать `error`. Нет повторов для временных сбоев.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/user-sync.js](code/fixed/user-sync.js), [code/tests/user-sync.test.js](code/tests/user-sync.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/user-sync.test.js
```

</details>

<details><summary>Связанные материалы</summary>

- [Промисы и async/await](../modules/12-promises-and-async-await/overview.ru.md)
- [Ошибки и отладка](../modules/14-errors-and-debugging/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Array.prototype.forEach](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array/forEach)
- [unhandled rejections](https://nodejs.org/api/cli.html#--unhandled-rejectionsmode)

</details>
