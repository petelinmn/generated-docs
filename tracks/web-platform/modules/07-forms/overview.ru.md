---
title: "Формы"
lang: ru
track: web-platform
kind: module
doc: overview
slug: 07-forms
part: 1
levels: [1, 2, 3, 4]
tags: [web-platform, html, forms, constraint-validation, form-data]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Формы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Форма — способ, которым страница передаёт данные на сервер. Браузер сам собирает значения полей, проверяет их, кодирует и отправляет; скрипт нужен лишь там, где этого мало.

## Ключевые идеи

- В отправку попадают только поля с `name`.
- `GET` кладёт данные в адрес, `POST` — в тело запроса.
- `required`, `type`, `min`, `pattern` дают проверку без скрипта.
- У каждого поля — `label`.
- Проверка в браузере удобна пользователю, но не защищает сервер.

## Минимальный пример

```html
<form action="/order" method="post">
  <label>Email <input name="email" type="email" required></label>
  <button>Order</button>
</form>
```

## Когда это нужно

- ✅ Любой ввод: поиск, вход, заказ.
- ❌ Действие без данных — достаточно кнопки или ссылки.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | поля и подписи, имена, отправка GET и POST, встроенная проверка |
| [2. Продвинутая теория](advanced.ru.md) | API проверки, FormData, submitter, отправка скриптом |
| [3. Экспертная теория](expert.ru.md) | алгоритм отправки, кодировки, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn web-platform 07-forms level 5` |
| 6. Тесты | ещё не создан — `/learn web-platform 07-forms level 6` |

## Связанные материалы

- Раньше: [06 · Адаптивная вёрстка](../06-responsive-design/overview.ru.md)
- Дальше: [08 · Доступность](../08-accessibility/overview.ru.md)
- [06 · Формы (Vue)](../../../vue/modules/06-forms/overview.ru.md)
