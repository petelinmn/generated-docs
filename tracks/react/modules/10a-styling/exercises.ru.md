---
title: "Упражнения: Стилизация компонентов"
lang: ru
track: react
kind: module
doc: exercises
slug: 10a-styling
part: 2
tags: [react, css, css-modules, styling, design-tokens]
versions: "React 19.3, Vite 8"
status: draft
updated: 2026-12-29
---

# Упражнения: Стилизация компонентов

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Функция cx

**Задача:** напишите `cx`, объединяющую только непустые строки.

**Ожидаемый результат:** `cx('a', false, undefined, 'b')` → `'a b'`.

<details><summary>Подсказка</summary>

`filter(Boolean)`.

</details>

<details><summary>Решение</summary>

```ts
const cx = (...names: (string | false | undefined)[]) => names.filter(Boolean).join(' ');
```

`filter(Boolean)` убирает все ложные значения.

</details>

## 2. 🟡 Кнопка с вариантами

**Задача:** компонент `Button` с `tone: 'primary' | 'danger'`, принимающий все атрибуты кнопки и внешний `className`.

**Ожидаемый результат:** `<Button tone="danger" type="submit" className="wide">` даёт кнопку с тремя классами и `type="submit"`.

<details><summary>Подсказка</summary>

`React.ComponentProps<'button'>` и `Record<Tone, string>`.

</details>

<details><summary>Решение</summary>

```tsx
type Tone = 'primary' | 'danger';
const toneClass: Record<Tone, string> = { primary: 'btn--primary', danger: 'btn--danger' };

function Button({ tone = 'primary', className, ...rest }: { tone?: Tone } & React.ComponentProps<'button'>) {
  return <button {...rest} className={['btn', toneClass[tone], className].filter(Boolean).join(' ')} />;
}
```

`rest` сохраняет поведение обычной кнопки, `tone` не утекает в DOM.

</details>

## 3. 🔴 Тема без перерисовки

**Задача:** переключатель светлой и тёмной темы, не обновляющий состояние React.

**Ожидаемый результат:** клик меняет `data-theme` у `<html>`, цвета берутся из свойств.

<details><summary>Подсказка</summary>

`document.documentElement.dataset.theme`.

</details>

<details><summary>Решение</summary>

```tsx
function ThemeToggle() {
  return (
    <button
      type="button"
      onClick={() => {
        const root = document.documentElement;
        root.dataset.theme = root.dataset.theme === 'dark' ? 'light' : 'dark';
      }}
    >
      Toggle theme
    </button>
  );
}
```

Обработчик меняет DOM вне дерева React, поэтому перерисовки нет. Если тема должна читаться компонентами, нужно состояние.

</details>
