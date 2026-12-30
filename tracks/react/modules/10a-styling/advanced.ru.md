---
title: "Стилизация компонентов: продвинутая теория"
lang: ru
track: react
kind: module
doc: advanced
slug: 10a-styling
part: 2
tags: [react, css, css-modules, styling, design-tokens]
versions: "React 19.3, Vite 8"
status: draft
updated: 2026-12-29
---

# Стилизация компонентов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Варианты компонента

Когда у кнопки есть тон и размер, цепочки тернарных операторов быстро перестают читаться. Таблица «значение → класс» заставляет TypeScript проверить, что описаны все варианты:

```tsx
type Tone = 'primary' | 'danger';

const toneClass: Record<Tone, string> = {
  primary: styles.primary,
  danger: styles.danger,
};

function Button({ tone = 'primary', className, ...rest }: { tone?: Tone } & React.ComponentProps<'button'>) {
  return <button {...rest} className={cx(styles.button, toneClass[tone], className)} />;
}
```

Три решения в этом фрагменте:

1. `...rest` передаёт `type`, `onClick`, `aria-*` — компонент остаётся кнопкой.
2. `className` снаружи не теряется, а добавляется: родитель может задать отступы.
3. `tone` не попадает в DOM, потому что извлечён из props.

## Состояние без классов

Часто состояние уже выражено атрибутом, и отдельный класс не нужен. CSS читает его напрямую:

```css
.button:disabled { opacity: 0.5 }
.input[aria-invalid="true"] { border-color: firebrick }
.tab[aria-selected="true"] { font-weight: 700 }
```

Так вид и доступность не расходятся: забыли атрибут — не появится и оформление.

## Динамические значения через пользовательские свойства

`style` не умеет `:hover` и медиазапросы. Передайте значение свойством, а правила оставьте в CSS:

```tsx
<div className={styles.bar} style={{ '--progress': `${percent}%` } as React.CSSProperties} />
```

```css
.bar { width: var(--progress) }
@media (max-width: 600px) { .bar { width: 100% } }
```

## Темы

Цвета объявляются один раз, тема переключает их атрибутом на корне:

```css
:root { --surface: white; --text: #222 }
:root[data-theme="dark"] { --surface: #111; --text: #eee }
.card { background: var(--surface); color: var(--text) }
```

Переключение `document.documentElement.dataset.theme` не требует ни Context, ни перерисовки: значения меняет сам браузер. Context нужен, только если от темы зависит логика или набор элементов.

## Выбор подхода

| Критерий | CSS Modules | Utility (Tailwind) | CSS-in-JS в runtime |
|---|---|---|---|
| Изоляция | имена на файл | общие utility-классы | имена генерируются |
| Стоимость в браузере | только CSS | только CSS | вставка стилей во время рендера |
| Server Components | работают | работают | нужна отдельная поддержка библиотеки |
| Динамика | через свойства CSS | через свойства CSS | из props напрямую |

CSS-in-JS с генерацией стилей во время работы требует клиентского контекста и плохо сочетается с [Server Components](../14-server-rendering/advanced.ru.md). Варианты без runtime извлекают CSS при сборке.

## Лучшие практики

- Держать токены (цвета, шаг отступов) в одном файле.
- Не выносить отступы внешней раскладки внутрь компонента: их задаёт родитель через `className` или контейнер.
- Низкая специфичность: один класс на правило, без `#id` и длинных цепочек.

## Частые ошибки

- ❌ `className={'btn-' + tone}` с utility-классами → ✅ полные имена: сборщик ищет их в тексте и склеенных не увидит.
- ❌ Объявить компонент `styled` внутри другого компонента → ✅ на верхнем уровне: иначе при каждом рендере это новый тип.

## Сравнение с другими треками

Angular по умолчанию изолирует стили компонента сам ([модуль](../../../angular/modules/14-styling-and-animations/overview.ru.md)); в React изоляцию выбирают инструментом.

## Связанные материалы

- [Доступность](../10b-accessibility/advanced.ru.md)

## Источники

- [react.dev: common props](https://react.dev/reference/react-dom/components/common)
- [Vite: CSS features](https://vite.dev/guide/features#css)
- [Tailwind CSS: detecting classes](https://tailwindcss.com/docs/detecting-classes-in-source-files)
