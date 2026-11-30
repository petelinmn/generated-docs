---
title: "Проект: доска задач"
lang: ru
track: react
kind: project
doc: overview
slug: task-board
part: 2
tags: [task-board,state-management,routing,forms,testing]
versions: "React 19.3"
status: verified
updated: 2026-11-30
---

# Проект: доска задач

🌐 **Русский** · [English](overview.en.md)

> Доска задач с колонками, формами, маршрутами и тестами. Одну и ту же логику состояния вы реализуете двумя способами и сравните.

**Закрепляет модули:** [05 · Формы](../../modules/05-forms/overview.ru.md), [08 · Context и редьюсеры](../../modules/08-context-and-reducers/overview.ru.md), [10 · Тестирование](../../modules/10-testing/overview.ru.md), [Redux Toolkit](../../libraries/redux/overview.ru.md), [MobX](../../libraries/mobx/overview.ru.md), [React Router](../../libraries/react-router/overview.ru.md)
**Время:** ~15 ч

## Требования

### Обязательные

- Колонки «сделать», «в работе», «готово»; создание, правка, перемещение, удаление задач.
- Форма с проверкой и доступными сообщениями об ошибках.
- Маршрут задачи `/tasks/:id`, фильтр в адресе.
- Загрузка и сохранение через имитацию API с задержкой и ошибками; состояния загрузки, пустоты и ошибки.
- Состояние на Redux Toolkit.
- Тесты поведения через Testing Library.

### Дополнительные

- Вторая реализация состояния на MobX за тем же интерфейсом компонентов.
- Оптимистичное перемещение с откатом.
- Сохранение в `localStorage` с версией формата.

## Архитектура

```mermaid
flowchart LR
  UI["components"] --> S["store (Redux or MobX)"]
  S --> API["fake API"]
  R["router"] --> UI
```

## Этапы

1. Разметка и локальное состояние.
2. Редьюсер и хранилище Redux.
3. Маршруты и фильтр в URL.
4. Имитация API, ошибки, повтор.
5. Тесты.
6. Версия на MobX и сравнение.

## Критерии готовности

- `npm test` и `npx tsc --noEmit` проходят.
- Доска управляется с клавиатуры.
- README с запуском и выводами о двух подходах.

## Подсказки

<details><summary>Застрял на этапе 2</summary>

Нормализуйте задачи через `createEntityAdapter`; колонка — поле задачи.

</details>

<details><summary>Застрял на этапе 4</summary>

Отделите API интерфейсом, чтобы подменять его в тестах.

</details>

<details><summary>Застрял на этапе 6</summary>

Компонентам дайте props и колбэки; адаптеры хранилищ пусть знают о библиотеке, а не сами компоненты.

</details>

## Решение

Твой код — в [src/](src/).
