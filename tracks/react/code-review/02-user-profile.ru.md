---
title: "02 · Профиль пользователя"
lang: ru
track: react
kind: code-review
doc: task
slug: 02-user-profile
part: 2
tags: [code-review]
versions: "React 19.3, TypeScript 7.0, Vitest 5"
status: draft
updated: 2026-12-16
---


# 02 · Профиль пользователя 🟡

🌐 **Русский** · [English](02-user-profile.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Компонент показывает имя пользователя по `id`; `load` — функция запроса, которую даёт родитель. Требования:

- Пока данные грузятся — «Loading…», при ошибке — «Failed to load».
- При смене `id` показывается «Loading…», а не имя предыдущего пользователя.
- Ответ на более ранний запрос не должен перекрыть ответ на более поздний.
- Устаревший запрос отменяется (`AbortSignal` передаётся в `load`).

## Код

`user-profile.tsx`:

```typescript
import { useEffect, useState } from 'react';

export type User = { name: string };

export function Profile({ id, load }: { id: string; load: (id: string, signal: AbortSignal) => Promise<User> }) {
  const [user, setUser] = useState<User>();

  useEffect(() => {
    load(id, new AbortController().signal).then(setUser);
  }, [id]);

  return <h1>{user ? user.name : 'Loading…'}</h1>;
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 1 блокер, 2 важные и 1 мелочь. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 6 · важно · при смене `id` остаётся старое имя**

Пока грузится новый пользователь, показывается прежний: это ввод в заблуждение. Состояние должно описывать фазу (`loading`, `ready`, `error`), и при смене `id` возвращаться в `loading`.

**Комментарий к PR:** «Состояние-фаза вместо одного `user`»

</details>

<details><summary>Проблема 2</summary>

**Строка 9 · блокер · гонка запросов и нет отмены**

Эффект запускается на каждый `id`, но ничего не отменяет. Если ответ на `id=1` придёт после ответа на `id=2`, на экране будет имя пользователя 1 при выбранном 2. Контроллер создаётся и сразу теряется, поэтому отменить нечего. Возвращай из эффекта функцию очистки, которая вызывает `controller.abort()`, и игнорируй результат отменённого запроса.

**Комментарий к PR:** «Блокер: гонка, нужна очистка эффекта»

</details>

<details><summary>Проблема 3</summary>

**Строка 9 · важно · ошибки не обрабатываются**

Отклонённый промис остаётся необработанным, а на экране вечное «Loading…». Нужно состояние ошибки и обработчик второго аргумента `then`.

**Комментарий к PR:** «Нет состояния ошибки»

</details>

<details><summary>Проблема 4</summary>

**Строка 10 · мелочь · `load` не указан в зависимостях**

Эффект использует `load`, но не перечисляет его. Если родитель передаст другую функцию (другой API, другой токен), запрос не повторится. Правило `react-hooks/exhaustive-deps` это ловит. Родитель должен давать стабильную функцию (`useCallback`).

**Комментарий к PR:** «nit: добавь `load` в зависимости»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 6.** Состояние без начального значения (`undefined`) само по себе допустимо: тип `User | undefined` честно говорит «ещё нет данных». Недостаток в том, что оно не различает загрузку и ошибку.

</details>

<details><summary>Замечания вне счёта</summary>

В коде нет `useEffect` для вычисления данных, а загрузка в эффекте — стандартный способ, пока нет библиотеки запросов. Для настоящего приложения возьмите TanStack Query или загрузку на сервере.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/user-profile.tsx](code/fixed/user-profile.tsx), [code/tests/user-profile.test.tsx](code/tests/user-profile.test.tsx).

```bash
cd tracks/react/code-review/code
npx vitest run user-profile
```

</details>

<details><summary>Связанные материалы</summary>

- [Эффекты](../modules/06-effects/overview.ru.md)
- [Загрузка данных](../recipes/data-fetching/overview.ru.md)
- [Тестирование](../modules/10-testing/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Synchronizing with Effects: fetching data](https://react.dev/learn/synchronizing-with-effects#fetching-data)
- [You Might Not Need an Effect](https://react.dev/learn/you-might-not-need-an-effect)

</details>
