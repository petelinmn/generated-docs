---
title: "Эффекты"
lang: ru
track: react
kind: module
doc: overview
slug: 06-effects
part: 2
levels: [1, 2, 3, 4]
tags: [react, effects, use-effect, hooks, cleanup]
versions: "React 19.3"
status: verified
updated: 2026-11-30
---

# Эффекты

🌐 **Русский** · [English](overview.en.md)

## Коротко

Эффект (effect) синхронизирует компонент с тем, что находится вне React: соединением, таймером, API браузера, запросом. Он выполняется после того, как React зафиксировал изменения на экране, и может вернуть функцию очистки, отменяющую сделанное. Многое из того, что кажется требующим эффекта, его не требует: значения, вычислимые из данных, и реакции на действия пользователя.

## Ключевые идеи

- Рендер должен оставаться чистым; побочные действия — в эффектах.
- Массив зависимостей говорит, на какие значения реагирует эффект.
- Очистка выполняется перед следующим запуском и при размонтировании.
- В разработке `StrictMode` выполняет установку и очистку лишний раз.
- Эффект видит значения того рендера, который его создал.
- Ответы могут приходить не по порядку: старые игнорируйте или отменяйте.
- Если значение вычислимо при рендере, эффект не нужен.

## Минимальный пример

```tsx
useEffect(() => {
  const connection = createConnection(room);
  connection.connect();
  return () => connection.disconnect();      // cleanup
}, [room]);                                   // run again when room changes
```

## Когда применять, а когда нет

- ✅ Подписки, таймеры, соединения, виджеты не на React.
- ✅ Загрузка данных, когда для этого нет фреймворка или библиотеки данных.
- ❌ Преобразование props или состояния для показа.
- ❌ Реакция на клик: делайте это в обработчике.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | установка, очистка, зависимости |
| [2. Продвинутая теория](advanced.ru.md) | порядок вызовов, устаревшие значения, гонки, когда эффект не нужен |
| [3. Экспертная теория](expert.ru.md) | `useEffectEvent`, `useLayoutEffect`, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn react 06-effects level 5` |
| 6. Тесты | ещё не создан — `/learn react 06-effects level 6` |

## Связанные материалы

- Пререквизиты: [03 · Состояние и события](../03-state-and-events/overview.ru.md)
- Промисы и отмена: [асинхронность в JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.ru.md)
- Замыкания, стоящие за устаревшими значениями: [замыкания в JavaScript](../../../javascript/modules/10-closures-and-functional/overview.ru.md)
- Таймауты и повторы на стороне сервера: [паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)
- Дальше: следующий модуль по [дорожной карте React](../../overview.ru.md)
- [07 · Refs и DOM](../07-refs-and-dom/overview.ru.md)
- [09 · Пользовательские хуки](../09-custom-hooks/overview.ru.md)
- [12 · Конкурентные возможности](../12-concurrent-features/overview.ru.md)
- [14 · Серверный рендеринг](../14-server-rendering/overview.ru.md)
- [TanStack Query](../../libraries/tanstack-query/overview.ru.md)
- [Рецепт: загрузка данных](../../recipes/data-fetching/overview.ru.md)
