---
title: "05 · Проверка регистрации"
lang: ru
track: javascript
kind: code-review
doc: task
slug: 05-signup-validation
part: 2
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 05 · Проверка регистрации 🟡

🌐 **Русский** · [English](05-signup-validation.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Сервер проверяет форму регистрации. Требования:

- Имя пользователя: 3–16 символов, только латинские буквы, цифры и `_`.
- `findBanned(name)` — `true`, если имя содержит запрещённое слово; список слов — обычные строки.
- Страница приветствия показывает имя как текст.
- Функции вызываются многократно.

## Код

`signup-validation.js`:

```javascript
const NAME = /[a-zA-Z0-9_]{3,16}/g
const BANNED = ['root', 'admin', 'sys.op']

export function isValidName(name) {
  return NAME.test(name)
}

export function findBanned(name) {
  return BANNED.some((word) => new RegExp(word).test(name))
}

export function welcome(name) {
  return `<h1>Welcome, ${name.replace('<', '&lt;')}!</h1>`
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 1 · блокер · нет якорей**

Без `^` и `$` регулярное выражение ищет подходящий **фрагмент**. Проходит `<script>abc` и строка любой длины. Нужно `^[a-zA-Z0-9_]{3,16}$`.

**Комментарий к PR:** «Блокер: без `^…$` проверка ничего не проверяет»

</details>

<details><summary>Проблема 2</summary>

**Строка 5 · важно · флаг `g` делает `test` зависимым от прошлых вызовов**

Глобальное выражение хранит `lastIndex` и со следующего вызова ищет с этого места: одно и то же имя то проходит, то нет. Убери `g`. Заодно проверь тип: `test(undefined)` ищет в строке `"undefined"`.

**Комментарий к PR:** «`g` + `test` = случайные отказы»

</details>

<details><summary>Проблема 3</summary>

**Строка 9 · важно · слово становится шаблоном, регистр учитывается**

Точка в `sys.op` значит «любой символ», а `Admin` не находится. Для поиска подстроки достаточно `toLowerCase().includes(word)`.

**Комментарий к PR:** «`includes` вместо `RegExp`, и приведи регистр»

</details>

<details><summary>Проблема 4</summary>

**Строка 13 · блокер · экранируется только первый символ**

`replace` со строкой заменяет одно вхождение, и кроме `<` есть другие опасные символы. Это XSS. Экранируй все (`&`, `<`, `>`, кавычки) или используй шаблонизатор и `textContent`.

**Комментарий к PR:** «Блокер: XSS, экранирование дырявое»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 9.** `some` останавливается на первом совпадении и для пустого списка возвращает `false` — отдельная проверка не нужна.

</details>

<details><summary>Замечания вне счёта</summary>

Список запрещённых слов зашит в код. Сообщение об ошибке для пользователя не предусмотрено: функция возвращает только `boolean`.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/signup-validation.js](code/fixed/signup-validation.js), [code/tests/signup-validation.test.js](code/tests/signup-validation.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/signup-validation.test.js
```

</details>

<details><summary>Связанные материалы</summary>

- [Строки, числа, даты, регулярные выражения](../modules/08-strings-numbers-dates-regex/overview.ru.md)
- [Безопасность](../modules/20-security/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [RegExp.prototype.test](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/RegExp/test)
- [String.prototype.replace](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/String/replace)

</details>
