---
title: "Упражнения: Доступность в React"
lang: ru
track: react
kind: module
doc: exercises
slug: 10b-accessibility
part: 2
tags: [react, accessibility, aria, focus-management, testing-library]
versions: "React 19.3, Testing Library"
status: draft
updated: 2026-12-29
---

# Упражнения: Доступность в React

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Кнопка-иконка

**Задача:** кнопка «✕», которую диктор объявляет как «Remove green tea».

**Ожидаемый результат:** `getByRole('button', { name: 'Remove green tea' })` находит её.

<details><summary>Подсказка</summary>

`aria-label`, а значок скрыть.

</details>

<details><summary>Решение</summary>

```tsx
<button type="button" aria-label="Remove green tea"><span aria-hidden="true">✕</span></button>
```

Имя задано атрибутом, декоративный знак не читается.

</details>

## 2. 🟡 Поле с подсказкой

**Задача:** поле с подписью, постоянной подсказкой и ошибкой; диктор читает оба описания.

**Ожидаемый результат:** `aria-describedby` содержит два `id`.

<details><summary>Подсказка</summary>

`aria-describedby` принимает список через пробел.

</details>

<details><summary>Решение</summary>

```tsx
function Field({ label, hint, error }: { label: string; hint: string; error?: string }) {
  const id = useId();
  const describedBy = [`${id}-hint`, error && `${id}-error`].filter(Boolean).join(' ');
  return (
    <div>
      <label htmlFor={id}>{label}</label>
      <input id={id} aria-describedby={describedBy} aria-invalid={error ? true : undefined} />
      <p id={`${id}-hint`}>{hint}</p>
      {error && <p id={`${id}-error`}>{error}</p>}
    </div>
  );
}
```

Ссылаться только на существующие элементы.

</details>

## 3. 🔴 Вкладки с клавиатуры

**Задача:** список вкладок, где стрелки переключают вкладку, а Tab уходит дальше.

**Ожидаемый результат:** у одной вкладки `tabIndex=0`.

<details><summary>Подсказка</summary>

Массив refs и обработчик `onKeyDown`.

</details>

<details><summary>Решение</summary>

```tsx
function Tabs({ names }: { names: string[] }) {
  const [active, setActive] = useState(0);
  const tabs = useRef<(HTMLButtonElement | null)[]>([]);
  return (
    <div role="tablist" onKeyDown={(e) => {
      const step = e.key === 'ArrowRight' ? 1 : e.key === 'ArrowLeft' ? -1 : 0;
      if (!step) return;
      const next = (active + step + names.length) % names.length;
      setActive(next);
      tabs.current[next]?.focus();
    }}>
      {names.map((name, i) => (
        <button key={name} type="button" role="tab" aria-selected={i === active} tabIndex={i === active ? 0 : -1}
          ref={(node) => { tabs.current[i] = node; }} onClick={() => setActive(i)}>
          {name}
        </button>
      ))}
    </div>
  );
}
```

Полный паттерн вкладок включает также `tabpanel` с `aria-controls`.

</details>
