---
title: "Архитектура приложения"
lang: ru
track: react
kind: module
doc: overview
slug: 16-architecture
part: 3
levels: [1, 2, 3, 4]
tags: [react, architecture, feature-folders, dependency-injection, error-boundary]
versions: "React 19.3"
status: draft
updated: 2026-12-29
---

# Архитектура приложения

🌐 **Русский** · [English](overview.en.md)

## Коротко

React не говорит, где лежать файлам и кому принадлежат данные. Пока приложение маленькое, это незаметно; потом любое изменение начинает задевать половину проекта. Архитектура здесь — несколько договорённостей: код сгруппирован по функциям, логика отделена от отображения, зависимости направлены в одну сторону.

## Ключевые идеи

- Группировать по функции приложения, а не по типу файла.
- Расчёты — обычные функции без React.
- У каждой функции есть публичный вход; внутрь не лезут.
- Состояние живёт как можно ближе к месту использования.
- Серверные данные, URL и локальное состояние — разные вещи.
- Ошибки и загрузку ограничивают границами по экранам.

## Минимальный пример

```text
src/
  app/          routes, providers
  features/
    cart/       CartPage.tsx, useCart.ts, total.ts, index.ts
    catalog/    CatalogPage.tsx, api.ts, index.ts
  shared/       ui/, lib/
```

## Когда применять, а когда нет

- ✅ Приложение с несколькими экранами и командой.
- ✅ Расчёты и правила, которые нужно тестировать.
- ❌ Прототип из трёх компонентов: папки только мешают.
- ❌ Слои «на будущее» без второго случая использования.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | структура по функциям, границы слоёв |
| [2. Продвинутая теория](advanced.ru.md) | виды состояния, DI, границы ошибок, разделение кода |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn react 16-architecture level 5` |
| 6. Тесты | ещё не создан — `/learn react 16-architecture level 6` |

## Связанные материалы

- Пререквизиты: [08 · Context и редьюсеры](../08-context-and-reducers/overview.ru.md), [09 · Пользовательские хуки](../09-custom-hooks/overview.ru.md)
- Библиотеки: [TanStack Query](../../libraries/tanstack-query/overview.ru.md), [Zustand](../../libraries/zustand/overview.ru.md), [React Router](../../libraries/react-router/overview.ru.md)
- В других треках: [архитектурные паттерны](../../../software-design/modules/10-architectural-patterns/overview.ru.md), [Angular: архитектура](../../../angular/modules/19-architecture/overview.ru.md), [Blazor: архитектура](../../../blazor/modules/20-architecture/overview.ru.md)
- [15 · Архитектура и безопасность (Vue)](../../../vue/modules/15-architecture-and-security/overview.ru.md)
