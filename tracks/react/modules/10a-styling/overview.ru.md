---
title: "Стилизация компонентов"
lang: ru
track: react
kind: module
doc: overview
slug: 10a-styling
part: 2
levels: [1, 2, 3, 4]
tags: [react, css, css-modules, styling, design-tokens]
versions: "React 19.3, Vite 8"
status: draft
updated: 2026-12-29
---

# Стилизация компонентов

🌐 **Русский** · [English](overview.en.md)

## Коротко

React не навязывает способ писать стили: он только выставляет на элементах `className` и `style`. Всё остальное — обычный CSS и инструменты сборки. Вопрос стилизации — это вопрос о том, как не дать стилям одного компонента задеть другой и как менять вид в зависимости от props и состояния.

## Ключевые идеи

- `className` — основной способ: стили лежат в CSS, компонент выбирает классы.
- `style` принимает объект; его место — значения, известные только во время работы.
- CSS Modules делают имена классов локальными для файла.
- Варианты компонента задаются классами, а не сборкой строк CSS.
- Темы строятся на пользовательских свойствах CSS и не требуют перерисовки дерева.
- Utility-классы (Tailwind) и CSS-in-JS — альтернативы со своей ценой.

## Минимальный пример

```tsx
import styles from './Card.module.css';

function Card({ sale, discount }: { sale: boolean; discount: number }) {
  return (
    <article className={sale ? `${styles.card} ${styles.sale}` : styles.card}>
      <div className={styles.bar} style={{ width: `${discount}%` }} />
    </article>
  );
}
```

## Когда применять, а когда нет

- ✅ CSS Modules — разумный выбор по умолчанию для приложения на Vite.
- ✅ `style` — для ширины прогресс-бара, координат, цвета из данных.
- ❌ `style` для всего оформления: нет `:hover`, медиазапросов и переиспользования.
- ❌ Глобальные классы вроде `.title` в большом проекте: они сталкиваются.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | className и style, CSS Modules |
| [2. Продвинутая теория](advanced.ru.md) | варианты, темы, выбор подхода |
| [3. Экспертная теория](expert.ru.md) | справочник, стили и React 19, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn react 10a-styling level 5` |
| 6. Тесты | ещё не создан — `/learn react 10a-styling level 6` |

## Связанные материалы

- Пререквизиты: [01 · Компоненты и JSX](../01-components-and-jsx/overview.ru.md), [02 · Props и композиция](../02-props-and-composition/overview.ru.md)
- Дальше: [доступность](../10b-accessibility/overview.ru.md)
- То же в других треках: [Angular: стили и анимации](../../../angular/modules/14-styling-and-animations/overview.ru.md)
