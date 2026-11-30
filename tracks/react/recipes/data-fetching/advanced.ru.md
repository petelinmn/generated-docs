---
title: "Загрузка данных: для production"
lang: ru
track: react
kind: recipe
doc: advanced
slug: data-fetching
part: 2
tags: [data-fetching,abort-controller,race-condition,react]
versions: "React 19.3"
status: verified
updated: 2026-11-30
---

# Загрузка данных: для production

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Самописный хук не даёт кэша, дедупликации и повторов. В production берите готовое:

| Решение | Когда |
|---|---|
| [TanStack Query](../../libraries/tanstack-query/overview.ru.md) | серверные данные в любом приложении |
| [RTK Query](../../libraries/redux/overview.ru.md) | уже используется Redux |
| loader [React Router](../../libraries/react-router/overview.ru.md) | данные привязаны к маршруту |
| Server Components | фреймворк с серверным рендерингом |

## Что должно быть в любом решении

- Отмена и защита от гонок.
- Отдельные состояния загрузки, пустоты и ошибки; кнопка повтора.
- Проверка формы ответа на границе (например, Zod).
- Старые данные на экране во время обновления.

## Частые ошибки

- ❌ `async`-функция прямо в `useEffect` → ✅ она возвращает промис вместо функции очистки.
- ❌ Один флаг `loading` на несколько запросов.
- ❌ Глотать ошибки.

## Источники

- [useEffect](https://react.dev/reference/react/useEffect)
