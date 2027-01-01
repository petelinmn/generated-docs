---
title: "Zustand"
lang: ru
track: react
kind: library
doc: overview
slug: zustand
part: 2
levels: [1, 2, 3, 4]
tags: [zustand,react,state-management,selectors]
versions: "Zustand 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# Zustand

🌐 **Русский** · [English](overview.en.md)

## Коротко

Zustand — компактное хранилище для React: хук из функции `create`, без провайдера и шаблонного кода.

## Ключевые идеи

- Селекторы определяют подписку.
- `set` объединяет поверхностно.
- Новые объекты из селектора — через `useShallow`.
- `persist` сохраняет выбранную часть.

## Минимальный пример

```ts
const useCount = create<{ n: number; inc: () => void }>()((set) => ({ n: 0, inc: () => set((s) => ({ n: s.n + 1 })) }));
```

## Когда применять, а когда нет

- ✅ Небольшое и среднее клиентское состояние.
- ❌ Нужен строгий журнал действий или серверный кэш.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `create`, селекторы |
| [2. Продвинутая теория](advanced.ru.md) | `useShallow`, `persist` |
| [3. Экспертная теория](expert.ru.md) | справочник, context, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn react zustand level 5` |
| 6. Тесты | ещё не созданы — `/learn react zustand level 6` |

## Связанные материалы

- Пререквизиты: [пользовательские хуки](../../modules/09-custom-hooks/overview.ru.md)
- Альтернативы: [Redux Toolkit](../redux/overview.ru.md), [MobX](../mobx/overview.ru.md)
- [08 · Общее состояние (Vue)](../../../vue/modules/08-state/overview.ru.md)
