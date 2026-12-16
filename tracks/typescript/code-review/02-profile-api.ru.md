---
title: "02 · Профиль из внешнего API"
lang: ru
track: typescript
kind: code-review
doc: task
slug: 02-profile-api
part: 1
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 02 · Профиль из внешнего API 🟢

🌐 **Русский** · [English](02-profile-api.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Клиент читает профиль пользователя из чужого API. Требования:

- Ответ — JSON `{ "name": string, "email"?: string, "address"?: { "city": string } }`.
- Неверный ответ — ошибка с понятным текстом, а не падение где-то дальше.
- `city` возвращает город или `"unknown"`.
- `domain` возвращает домен почты или `null`, если почты нет.

## Код

`profile-api.ts`:

```typescript
export interface Profile {
  name: string
  email?: string
  address?: { city: string }
}

export function parseProfile(json: string): Profile {
  const data: Profile = JSON.parse(json)
  return data
}

export function city(profile: Profile): string {
  return profile.address!.city
}

export function domain(profile: Profile): string | null {
  return profile.email?.split('@')[1] as string
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 2 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 8 · блокер · тип приписан данным без проверки**

`JSON.parse` возвращает `any`, и аннотация принимается без проверки. Компилятор дальше верит, что `name` — строка. Объяви `unknown` и проверь поля (или используй схему, например Zod).

**Комментарий к PR:** «Блокер: внешние данные не проверяются»

</details>

<details><summary>Проблема 2</summary>

**Строка 13 · блокер · `!` прячет отсутствие поля**

Поле объявлено необязательным, а `!` велит компилятору забыть об этом. Для профиля без адреса — `TypeError`. Нужно `profile.address?.city ?? 'unknown'`.

**Комментарий к PR:** «Блокер: падаем на профиле без адреса»

</details>

<details><summary>Проблема 3</summary>

**Строка 17 · важно · `as string` скрывает `undefined`**

Без почты или без `@` результат — `undefined`, а объявлено `string | null`. Проверка `=== null` у вызывающего не сработает. Убери `as` и добавь `?? null`.

**Комментарий к PR:** «Возвращается `undefined`, а обещан `null`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 4.** Вложенный тип, объявленный прямо в интерфейсе, допустим: отдельный интерфейс нужен, только если тип используется где-то ещё.

</details>

<details><summary>Замечания вне счёта</summary>

Ошибка синтаксиса из `JSON.parse` не оборачивается — вызывающий получит `SyntaxError`, а не «invalid profile». В проекте с несколькими такими ответами ручные проверки заменяют на [Zod](../libraries/zod/overview.ru.md).

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/profile-api.ts](code/fixed/profile-api.ts), [code/tests/profile-api.test.ts](code/tests/profile-api.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run profile-api
```

</details>

<details><summary>Связанные материалы</summary>

- [Ошибки и валидация данных](../modules/13-errors-and-validation/overview.ru.md)
- [Zod](../libraries/zod/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Non-null assertion operator](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html#non-null-assertion-operator-postfix-)
- [unknown](https://www.typescriptlang.org/docs/handbook/2/functions.html#unknown)

</details>
