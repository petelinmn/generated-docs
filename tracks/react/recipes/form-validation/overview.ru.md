---
title: "Проверка форм"
lang: ru
track: react
kind: recipe
doc: overview
slug: form-validation
part: 2
levels: [1, 2, 3, 4]
tags: [forms,validation,zod,accessibility,react]
versions: "React 19.3, Zod 4.6"
status: verified
updated: 2026-11-30
---

# Проверка форм

🌐 **Русский** · [English](overview.en.md)

## Коротко

Правила описываются схемой, ошибки показываются у полей, а сервер проверяет всё повторно.

## Ключевые идеи

- `safeParse` и ошибки по полям.
- Клиентская проверка не защита.
- Доступность ошибок.

## Минимальный пример

```ts
z.object({ email: z.email() }).safeParse({ email: 'x' }).success; // false
```

## Когда применять, а когда нет

- ✅ Любая форма с правилами.
- ❌ Одно поле поиска без ограничений.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Минимальное решение](basics.ru.md) | схема |
| [2. Production](advanced.ru.md) | компонент и доступность |
| [3. Масштаб](expert.ru.md) | краевые случаи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn react form-validation level 5` |
| 6. Тесты | ещё не созданы — `/learn react form-validation level 6` |

## Связанные материалы

- Пререквизиты: [формы](../../modules/05-forms/overview.ru.md)
- Дальше: [actions](../../modules/13-actions/overview.ru.md)
