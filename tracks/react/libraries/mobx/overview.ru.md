---
title: "MobX"
lang: ru
track: react
kind: library
doc: overview
slug: mobx
part: 2
levels: [1, 2, 3, 4]
tags: [mobx,react,state-management,observable,reactivity]
versions: "MobX 7.1, mobx-react-lite 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# MobX

🌐 **Русский** · [English](overview.en.md)

## Коротко

MobX управляет состоянием через реактивность: компоненты-observer автоматически подписываются на прочитанные значения.

## Ключевые идеи

- `observable`, `computed`, `action`, реакции.
- Отслеживается чтение свойств во время выполнения.
- Изменения — в actions; после `await` нужен `runInAction`.
- `observer` обязателен для компонентов.
- В MobX 7 аннотации переименованы, декораторы только Stage 3.

## Минимальный пример

```ts
const counter = makeAutoObservable({ n: 0, inc() { this.n++; } });
autorun(() => console.log(counter.n));
counter.inc();
```

## Когда применять, а когда нет

- ✅ Богатая доменная модель, много производных значений.
- ❌ Команде нужен явный журнал изменений, или состояния почти нет.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | хранилище, реакции, observer |
| [2. Продвинутая теория](advanced.ru.md) | отслеживание, асинхронность, computed |
| [3. Экспертная теория](expert.ru.md) | MobX 7, аннотации, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn react mobx level 5` |
| 6. Тесты | ещё не созданы — `/learn react mobx level 6` |

## Связанные материалы

- Пререквизиты: [состояние и события](../../modules/03-state-and-events/overview.ru.md)
- Альтернативы: [Redux Toolkit](../redux/overview.ru.md), [Zustand](../zustand/overview.ru.md)
