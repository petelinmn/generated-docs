---
title: "Формы: экспертная теория"
lang: ru
track: web-platform
kind: module
doc: expert
slug: 07-forms
part: 1
tags: [web-platform, html, forms, constraint-validation, form-data]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Формы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Алгоритм отправки

1. Проверка, не запрещает ли форму `novalidate` или `formnovalidate`.
2. Проверка ограничений; первое неверное поле получает фокус и сообщение.
3. Событие `submit`; `preventDefault()` отменяет дальнейшее.
4. Построение списка пар; событие `formdata`.
5. Кодирование по `enctype` и навигация по `action`.

## Кодировки

| `enctype` | Для чего |
|---|---|
| `application/x-www-form-urlencoded` | по умолчанию |
| `multipart/form-data` | файлы |
| `text/plain` | отладка |

## Неявная отправка

Enter в текстовом поле отправляет форму через первую кнопку отправки в порядке документа — поэтому порядок кнопок важен.

## Атрибуты кнопки

`formaction`, `formmethod`, `formenctype`, `formnovalidate`, `formtarget` меняют поведение для одной кнопки. Атрибут `form="id"` связывает с формой поле вне неё.

## Подвохи

- `disabled` не отправляется, `readonly` — отправляется.
- Поля внутри `fieldset disabled` отключены все.
- `maxlength` ограничивает ввод пользователя, но не присваивание из скрипта.
- `name="submit"` перекрывает метод `form.submit`.
- Пустой файл в `multipart` всё равно создаёт часть.
- Двойное нажатие отправляет два запроса: сервер должен быть идемпотентен.

## Безопасность

Любую проверку на клиенте можно обойти запросом напрямую. Изменяющие запросы защищают от CSRF — см. [безопасность приложений](../../../application-security/overview.ru.md).

## Компромиссы и альтернативы

Управляемые поля фреймворка держат состояние в коде и дают гибкость ценой кода и перерисовок; нативная форма с `FormData` проще и работает без скрипта.

## Code review

Плохо:

```html
<div>
  <input placeholder="Email" id="e">
  <input placeholder="Zip" type="number">
  <div class="btn" onclick="send()">Order</div>
</div>
```

Замечания: нет `form`, Enter не работает; нет `name` и `label`; индекс как число теряет ведущий ноль; кнопка не кнопка.

Лучше:

```html
<form action="/order" method="post">
  <label>Email <input name="email" type="email" autocomplete="email" required></label>
  <label>Zip <input name="zip" inputmode="numeric" pattern="\d{5}" autocomplete="postal-code"></label>
  <button>Order</button>
</form>
```

## Чек-лист code review

- Есть ли `form` и кнопка отправки?
- У всех полей `name` и `label`?
- Верны ли метод и `enctype`?
- Повторена ли проверка на сервере?
- Защищён ли изменяющий запрос от CSRF и повторов?

## Вопросы с собеседований

**1. GET против POST в форме?**

<details><summary>Ответ</summary>

Данные в адресе против тела; GET не меняет состояние.

</details>

**2. Что не отправляется?**

<details><summary>Ответ</summary>

Без `name`, `disabled`, неотмеченные флажки, не нажатые кнопки.

</details>

**3. `submit()` против `requestSubmit()`?**

<details><summary>Ответ</summary>

Первый обходит проверку и событие.

</details>

**4. Как отправить файл?**

<details><summary>Ответ</summary>

`method="post"` и `multipart/form-data`.

</details>

**5. `readonly` против `disabled`?**

<details><summary>Ответ</summary>

Первое отправляется и получает фокус.

</details>

**6. Что делает `setCustomValidity('')`?**

<details><summary>Ответ</summary>

Снимает пользовательскую ошибку.

</details>

**7. Почему не `number` для индекса?**

<details><summary>Ответ</summary>

Это строка цифр, а не число.

</details>

**8. `:invalid` и `:user-invalid`?**

<details><summary>Ответ</summary>

Второй ждёт взаимодействия.

</details>

**9. Что происходит по Enter?**

<details><summary>Ответ</summary>

Неявная отправка первой кнопкой.

</details>

**10. Нужна ли серверная проверка?**

<details><summary>Ответ</summary>

Всегда.

</details>

**11. Что такое прогрессивное улучшение формы?**

<details><summary>Ответ</summary>

Работает без скрипта, со скриптом удобнее.

</details>

## Шпаргалка

- `form` + `name` + `label` + `button`.
- Поиск — GET, изменение — POST.

## Связанные материалы

- [Безопасность в браузере](../17-browser-security/overview.ru.md)

## Источники

- [HTML: constraints](https://html.spec.whatwg.org/multipage/form-control-infrastructure.html#constraints)
- [HTML: implicit submission](https://html.spec.whatwg.org/multipage/form-control-infrastructure.html#implicit-submission)
