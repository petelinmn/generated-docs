---
title: "07 · Проверка прав"
lang: ru
track: typescript
kind: code-review
doc: task
slug: 07-access-check
part: 2
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 07 · Проверка прав 🟡

🌐 **Русский** · [English](07-access-check.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Сервер проверяет права на действие. Требования:

- Пользователь — `Admin` (`role: 'admin'`) или `Member` (`role: 'member'`, список `projects`).
- Данные приходят из токена, доверять им нельзя: `isUser` проверяет структуру.
- Администратору можно всё, участнику — только свои проекты.
- Доступ открывается, только если все проверки прошли.

## Код

`access-check.ts`:

```typescript
export interface Admin {
  role: 'admin'
}

export interface Member {
  role: 'member'
  projects: string[]
}

export type User = Admin | Member

export function isUser(value: unknown): value is User {
  return typeof value === 'object' && value !== null && 'role' in value
}

async function inProject(user: Member, project: string): Promise<boolean> {
  return user.projects.includes(project)
}

export async function canEdit(value: unknown, project: string): Promise<boolean> {
  if (!isUser(value)) {
    return false
  }
  if (value.role === 'member') {
    if (!inProject(value, project)) {
      return false
    }
  }
  return true
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 2 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 13 · блокер · type guard врёт**

Проверяется только наличие `role`, а компилятору обещано `User`. Роль `guest` или участник без `projects` проходят, `projects: "abc"` даёт доступ по подстроке. Проверь значение роли и все поля.

**Комментарий к PR:** «Блокер: guard пропускает что угодно с `role`»

</details>

<details><summary>Проблема 2</summary>

**Строка 25 · блокер · нет `await`: проверка всегда проходит**

`inProject` возвращает промис, а он истинен. `!promise` — всегда `false`, любой участник редактирует любой проект. Добавь `await` (или убери `async`: асинхронной работы там нет) и включи правило `no-misused-promises`.

**Комментарий к PR:** «Блокер: участник получает доступ к чужим проектам»

</details>

<details><summary>Проблема 3</summary>

**Строка 29 · важно · разрешено всё, что не запрещено**

Функция доходит до `return true` для любой роли, кроме `member`. Разрешай явно по каждой роли: `switch` без `default`, чтобы новая роль стала ошибкой компиляции.

**Комментарий к PR:** «Доступ должен быть закрыт по умолчанию»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 10.** Дискриминированное объединение по полю `role` выбрано правильно: после `value.role === 'member'` компилятор сам знает о `projects`.

</details>

<details><summary>Замечания вне счёта</summary>

Подпись токена здесь не проверяется — убедись, что это делается раньше. Ошибки отказа не логируются.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/access-check.ts](code/fixed/access-check.ts), [code/tests/access-check.test.ts](code/tests/access-check.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run access-check
```

</details>

<details><summary>Связанные материалы</summary>

- [Объединения и сужение типов](../modules/05-unions-and-narrowing/overview.ru.md)
- [Типы для асинхронного кода](../modules/12-async-types/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Type predicates](https://www.typescriptlang.org/docs/handbook/2/narrowing.html#using-type-predicates)
- [Discriminated unions](https://www.typescriptlang.org/docs/handbook/2/narrowing.html#discriminated-unions)

</details>
