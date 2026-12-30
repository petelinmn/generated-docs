---
title: "Упражнения: Формы"
lang: ru
track: web-platform
kind: module
doc: exercises
slug: 07-forms
part: 1
tags: [web-platform, html, forms, constraint-validation, form-data]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Упражнения: Формы

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Форма поиска

**Задача:** поиск, результат которого можно переслать ссылкой.

**Ожидаемый результат:** адрес вида `/search?q=tea`.

<details><summary>Подсказка</summary>

Метод по умолчанию.

</details>

<details><summary>Решение</summary>

```html
<form action="/search" role="search">
  <label>Search <input type="search" name="q" required></label>
  <button>Find</button>
</form>
```

</details>

## 2. 🟡 Пароли совпадают

**Задача:** показать встроенное сообщение, если поля `password` и `repeat` различаются.

**Ожидаемый результат:** `checkValidity()` возвращает `false`, пока пароли разные.

<details><summary>Подсказка</summary>

`setCustomValidity` на событие `input`.

</details>

<details><summary>Решение</summary>

```js
const { password, repeat } = form.elements;
const check = () => repeat.setCustomValidity(password.value === repeat.value ? '' : 'Passwords differ');
password.addEventListener('input', check);
repeat.addEventListener('input', check);
```

</details>

## 3. 🔴 Защита от двойной отправки

**Задача:** отправить `fetch`, не допуская второго запроса, пока идёт первый.

**Ожидаемый результат:** два быстрых нажатия дают один запрос.

<details><summary>Подсказка</summary>

Флаг в обработчике `submit`.

</details>

<details><summary>Решение</summary>

```js
let sending = false;
form.addEventListener('submit', async e => {
  e.preventDefault();
  if (sending) return;
  sending = true;
  try {
    await fetch(form.action, { method: 'POST', body: new URLSearchParams(new FormData(form, e.submitter)) });
  } finally {
    sending = false;
  }
});
```

Это удобство для пользователя; от повторов на уровне данных защищает сервер.

</details>
