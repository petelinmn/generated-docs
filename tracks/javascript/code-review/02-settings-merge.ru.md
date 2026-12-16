---
title: "02 · Настройки с переопределениями"
lang: ru
track: javascript
kind: code-review
doc: task
slug: 02-settings-merge
part: 1
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 02 · Настройки с переопределениями 🟢

🌐 **Русский** · [English](02-settings-merge.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Сервис объединяет настройки по умолчанию с пользовательскими из JSON-запроса. Требования:

- Возвращается новый объект; `DEFAULTS` никогда не меняются.
- Вложенные объекты объединяются по ключам, массивы и примитивы заменяются.
- Данные из запроса не должны влиять на другие объекты программы.
- `isEnabled(settings, name)` возвращает `true`, только если флаг явно включён.

## Код

`settings-merge.js`:

```javascript
export const DEFAULTS = {
  theme: { color: 'blue', size: 12 },
  flags: { beta: false },
}

function merge(target, source) {
  for (const key in source) {
    if (typeof source[key] === 'object') {
      target[key] = merge(target[key] || {}, source[key])
    } else {
      target[key] = source[key]
    }
  }
  return target
}

export function buildSettings(overrides) {
  return merge({ ...DEFAULTS }, overrides)
}

export function isEnabled(settings, name) {
  return name in settings.flags
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 8 · важно · `null` и массивы считаются объектами**

`typeof null` и `typeof []` дают `'object'`. Массив превращается в объект с ключами `0`, `1`, а `null` не заменяет значение. Нужна явная проверка: не `null`, не массив.

**Комментарий к PR:** «`null` и массивы надо заменять, а не сливать»

</details>

<details><summary>Проблема 2</summary>

**Строка 9 · блокер · загрязнение прототипа**

Для ключа `__proto__` из `JSON.parse` выражение `target[key]` — это `Object.prototype`, и слияние пишет прямо в него. Свойство появляется у **всех** объектов программы, например `isAdmin`. Пропускай ключи `__proto__`, `constructor`, `prototype`.

**Комментарий к PR:** «Блокер: prototype pollution через `__proto__`»

</details>

<details><summary>Проблема 3</summary>

**Строка 18 · блокер · поверхностная копия меняет `DEFAULTS`**

Spread копирует только верхний уровень: `theme` и `flags` остаются теми же объектами. Настройки одного пользователя становятся настройками по умолчанию для всех. Нужен `structuredClone(DEFAULTS)`.

**Комментарий к PR:** «Блокер: настройки утекают в `DEFAULTS`»

</details>

<details><summary>Проблема 4</summary>

**Строка 22 · важно · проверяется наличие ключа, а не значение**

`in` истинно и для `beta: false`, и для унаследованных свойств вроде `toString`. Проверяй `Object.hasOwn(...)` и `=== true`.

**Комментарий к PR:** «Выключенный флаг считается включённым»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 11.** Присваивание примитива или функции по ссылке здесь нормально: данные пришли из JSON, функций в них не бывает, а примитивы копируются по значению.

</details>

<details><summary>Замечания вне счёта</summary>

Нет проверки типов: `size: "large"` из запроса пройдёт. Входные настройки стоит проверять схемой, например [Zod](../libraries/zod/overview.ru.md).

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/settings-merge.js](code/fixed/settings-merge.js), [code/tests/settings-merge.test.js](code/tests/settings-merge.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/settings-merge.test.js
```

</details>

<details><summary>Связанные материалы</summary>

- [Объекты и прототипы](../modules/05-objects-and-prototypes/overview.ru.md)
- [Безопасность](../modules/20-security/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Spread syntax](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/Spread_syntax)
- [structuredClone](https://developer.mozilla.org/en-US/docs/Web/API/Window/structuredClone)

</details>
