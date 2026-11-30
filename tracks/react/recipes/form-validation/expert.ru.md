---
title: "Проверка форм: масштаб и краевые случаи"
lang: ru
track: react
kind: recipe
doc: expert
slug: form-validation
part: 2
tags: [forms,validation,zod,accessibility,react]
versions: "React 19.3, Zod 4.6"
status: verified
updated: 2026-11-30
---

# Проверка форм: масштаб и краевые случаи

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Краевые случаи

- **Пустая строка и `coerce`:** отделяйте «не заполнено» до преобразования.
- **Асинхронная проверка** (занят ли email): отменяйте устаревшие ответы; окончательно решает уникальный индекс в базе.
- **Двойная отправка:** блокируйте кнопку и используйте ключ идемпотентности на сервере.
- **Связанные поля** (пароль и повтор): проверка на уровне объекта (`refine`).
- **Одна схема на клиенте и сервере:** общий модуль и вывод типа `z.infer`.

## Вопросы с собеседований

**1. Достаточно ли клиентской проверки?**

<details><summary>Ответ</summary>

Нет, её можно обойти.

</details>

**2. Управляемые или неуправляемые поля?**

<details><summary>Ответ</summary>

Управляемые — когда значение нужно при каждом вводе; иначе `FormData` проще.

</details>

**3. Как сделать ошибки доступными?**

<details><summary>Ответ</summary>

`aria-invalid`, `aria-describedby`, фокус на ошибке.

</details>

## Связанные материалы

- [Actions](../../modules/13-actions/overview.ru.md)
- [Дизайн API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [Zod API](https://zod.dev/api)
