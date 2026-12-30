---
title: "Доступность в React"
lang: ru
track: react
kind: module
doc: overview
slug: 10b-accessibility
part: 2
levels: [1, 2, 3, 4]
tags: [react, accessibility, aria, focus-management, testing-library]
versions: "React 19.3, Testing Library"
status: draft
updated: 2026-12-29
---

# Доступность в React

🌐 **Русский** · [English](overview.en.md)

## Коротко

Доступность (accessibility, a11y) — возможность пользоваться интерфейсом с клавиатуры, с экранным диктором и при особенностях зрения или моторики. React выводит обычный HTML, поэтому большая часть работы — правильные элементы. Отдельная забота приложения на React — то, что происходит без перезагрузки страницы: фокус и сообщения об изменениях.

## Ключевые идеи

- Настоящие `<button>`, `<a>`, `<label>` дают клавиатуру и роли бесплатно.
- Атрибуты `aria-*` пишутся с дефисом, `htmlFor` заменяет `for`.
- `useId` связывает поле с подписью и ошибкой без коллизий.
- При исчезновении сфокусированного элемента фокус нужно перенести.
- Изменения без перезагрузки объявляют через живую область.
- Тесты по ролям и именам проверяют доступность заодно.

## Минимальный пример

```tsx
function Field({ label, error }: { label: string; error?: string }) {
  const id = useId();
  return (
    <div>
      <label htmlFor={id}>{label}</label>
      <input id={id} aria-invalid={error ? true : undefined} aria-describedby={error ? `${id}-error` : undefined} />
      {error && <p id={`${id}-error`}>{error}</p>}
    </div>
  );
}
```

## Когда применять, а когда нет

- ✅ Всегда: это свойство интерфейса, а не отдельная функция.
- ✅ Сложные виджеты (меню, combobox) — из проверенной библиотеки.
- ❌ ARIA поверх `<div>` вместо готового элемента.
- ❌ Считать автоматическую проверку достаточной: клавиатуру и диктора проверяют руками.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | семантика, подписи полей, `useId` |
| [2. Продвинутая теория](advanced.ru.md) | фокус, живые области, тесты по ролям |
| [3. Экспертная теория](expert.ru.md) | справочник, виджеты, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn react 10b-accessibility level 5` |
| 6. Тесты | ещё не создан — `/learn react 10b-accessibility level 6` |

## Связанные материалы

- Пререквизиты: [05 · Формы](../05-forms/overview.ru.md), [07 · Refs и DOM](../07-refs-and-dom/overview.ru.md), [10 · Тестирование](../10-testing/overview.ru.md)
- Дальше: [производительность](../11-performance/overview.ru.md)
