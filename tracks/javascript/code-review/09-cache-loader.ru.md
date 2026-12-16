---
title: "09 · Кэш с загрузкой"
lang: ru
track: javascript
kind: code-review
doc: task
slug: 09-cache-loader
part: 3
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 09 · Кэш с загрузкой 🔴

🌐 **Русский** · [English](09-cache-loader.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Кэш перед медленной базой. Требования:

- `get(key)` возвращает значение, загружая его не чаще, чем раз в `ttl` мс.
- Одновременные обращения к одному ключу делают **один** запрос.
- Ошибка загрузки не кэшируется.
- Значения `0`, `""`, `false` — законные и кэшируются.
- Кэш не держит больше `max` ключей.

## Код

`cache-loader.js`:

```javascript
export function createCache(load, { ttl = 1000, max = 100, now = Date.now } = {}) {
  const entries = {}

  return async function get(key) {
    const entry = entries[key]
    if (entry && entry.value && now() - entry.time < ttl) {
      return entry.value
    }

    const value = await load(key)
    entries[key] = { value, time: now() }

    if (Object.keys(entries).length > max) {
      delete entries[0]
    }
    return value
  }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера, 1 важная и 1 мелочь. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 2 · мелочь · объект вместо `Map`**

Ключи приводятся к строкам, есть унаследованные свойства, размер считается перебором, а порядок вставки для числовых ключей не сохраняется. `Map` решает всё это.

**Комментарий к PR:** «Возьми `Map`»

</details>

<details><summary>Проблема 2</summary>

**Строка 6 · важно · ложные значения не кэшируются**

`0`, `""`, `false` не проходят проверку `entry.value`, и каждый вызов идёт в базу. Проверяй наличие записи, а не значения.

**Комментарий к PR:** «`0` грузится заново каждый раз»

</details>

<details><summary>Проблема 3</summary>

**Строка 10 · блокер · одновременные вызовы грузят по разу каждый**

Запись появляется только после `await`. Сто одновременных запросов по истёкшему ключу дадут сто запросов в базу. Кэшируй **промис** сразу, а при ошибке удаляй запись.

**Комментарий к PR:** «Блокер: cache stampede, кэшируй промис»

</details>

<details><summary>Проблема 4</summary>

**Строка 14 · блокер · лимит размера не работает**

Удаляется ключ `"0"`, а не самая старая запись. Память растёт без границ. У `Map` первый ключ — самый ранний: `entries.delete(entries.keys().next().value)`.

**Комментарий к PR:** «Блокер: ничего не вытесняется, утечка»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 1.** `Date.now` передан как значение по умолчанию без вызова и без `bind`: этот метод не использует `this`, так что потери контекста нет. Зато тесты могут подменить часы.

</details>

<details><summary>Замечания вне счёта</summary>

`Date.now` прыгает при переводе часов; для интервалов есть `performance.now`. Вытеснение — по порядку вставки, а не LRU: спроси, что нужно.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/cache-loader.js](code/fixed/cache-loader.js), [code/tests/cache-loader.test.js](code/tests/cache-loader.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/cache-loader.test.js
```

</details>

<details><summary>Связанные материалы</summary>

- [Промисы и async/await](../modules/12-promises-and-async-await/overview.ru.md)
- [Производительность и память](../modules/19-performance-and-memory/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Map](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Map)
- [Promise](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Promise)

</details>
