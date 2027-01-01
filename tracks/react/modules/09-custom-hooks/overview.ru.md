---
title: "Пользовательские хуки"
lang: ru
track: react
kind: module
doc: overview
slug: 09-custom-hooks
part: 2
levels: [1, 2, 3, 4]
tags: [react, custom-hooks, hooks, use-sync-external-store, reuse]
versions: "React 19.3"
status: verified
updated: 2026-11-30
---

# Пользовательские хуки

🌐 **Русский** · [English](overview.en.md)

## Коротко

Пользовательский хук (custom hook) — это функция с именем на `use`, вызывающая другие хуки. Он позволяет компонентам переиспользовать логику с состоянием и эффектами: подписки, таймеры, хранилище, запросы. Каждый вызывающий компонент получает собственное состояние: хук делится логикой, а не данными.

## Ключевые идеи

- Имя начинается с `use` и заглавной буквы.
- Хуки вызывают только из компонентов и других хуков, на верхнем уровне.
- У каждого вызова свои состояние и эффекты.
- Тело выполняется при каждом рендере компонента.
- Возвращайте устойчивые значения, если от них могут зависеть.
- Действительно общие данные живут в хранилище, context или общем родителе.
- Функции, не вызывающей хуки, приставка не нужна.

## Минимальный пример

```tsx
export function useToggle(initial = false) {
  const [on, setOn] = useState(initial);
  const toggle = useCallback(() => setOn(v => !v), []);
  return [on, toggle] as const;
}
```

## Когда применять, а когда нет

- ✅ Одна и та же логика эффектов или состояния в нескольких компонентах.
- ✅ Скрыть детали API браузера или подписки.
- ❌ Обёртка над моментом жизненного цикла вроде «выполнить при монтировании».
- ❌ Чистые вычисления: достаточно обычной функции.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | как написать хук, правила, независимое состояние |
| [2. Продвинутая теория](advanced.ru.md) | хуки с эффектами, сохраняемые значения, внешние хранилища |
| [3. Экспертная теория](expert.ru.md) | `useSyncExternalStore`, `useDebugValue`, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn react 09-custom-hooks level 5` |
| 6. Тесты | ещё не создан — `/learn react 09-custom-hooks level 6` |

## Связанные материалы

- [Архитектура приложения](../16-architecture/overview.ru.md)
- Пререквизиты: [06 · Эффекты](../06-effects/overview.ru.md), [07 · Refs и DOM](../07-refs-and-dom/overview.ru.md), [08 · Context и редьюсеры](../08-context-and-reducers/overview.ru.md)
- Замыкания, на которых держатся хуки: [замыкания в JavaScript](../../../javascript/modules/10-closures-and-functional/overview.ru.md)
- Обобщённые типы для хуков: [трек TypeScript](../../../typescript/overview.ru.md)
- Дальше: следующий модуль по [дорожной карте React](../../overview.ru.md)
- [10 · Тестирование](../10-testing/overview.ru.md)
- [Zustand](../../libraries/zustand/overview.ru.md)
- [05 · Жизненный цикл и composables (Vue)](../../../vue/modules/05-lifecycle-and-composables/overview.ru.md)
