---
title: "Styling components: advanced"
lang: en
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

# Styling components: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Component variants

When a button has a tone and a size, chains of ternaries stop being readable fast. A "value → class" table makes TypeScript check that every variant is described:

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

Three decisions in this fragment:

1. `...rest` passes `type`, `onClick`, `aria-*` — the component stays a button.
2. An outer `className` is not lost but added: the parent can set margins.
3. `tone` does not reach the DOM because it is taken out of props.

## State without classes

Often the state is already expressed by an attribute, so no extra class is needed. CSS reads it directly:

```css
.button:disabled { opacity: 0.5 }
.input[aria-invalid="true"] { border-color: firebrick }
.tab[aria-selected="true"] { font-weight: 700 }
```

This keeps looks and accessibility in step: forget the attribute and the styling does not appear either.

## Dynamic values through custom properties

`style` cannot do `:hover` or media queries. Pass the value as a property and keep the rules in CSS:

```tsx
<div className={styles.bar} style={{ '--progress': `${percent}%` } as React.CSSProperties} />
```

```css
.bar { width: var(--progress) }
@media (max-width: 600px) { .bar { width: 100% } }
```

## Themes

Colours are declared once, and a theme switches them with an attribute on the root:

```css
:root { --surface: white; --text: #222 }
:root[data-theme="dark"] { --surface: #111; --text: #eee }
.card { background: var(--surface); color: var(--text) }
```

Switching `document.documentElement.dataset.theme` needs neither Context nor a re-render: the browser changes the values itself. Context is needed only if logic or the set of elements depends on the theme.

## Choosing an approach

| Criterion | CSS Modules | Utility (Tailwind) | Runtime CSS-in-JS |
|---|---|---|---|
| Isolation | names per file | shared utility classes | generated names |
| Cost in the browser | CSS only | CSS only | style insertion during render |
| Server Components | work | work | needs specific library support |
| Dynamics | via CSS properties | via CSS properties | directly from props |

CSS-in-JS that generates styles at run time needs a client context and fits [Server Components](../14-server-rendering/advanced.en.md) poorly. Zero-runtime variants extract CSS at build time.

## Best practices

- Keep tokens (colours, spacing step) in one file.
- Do not bake outer layout margins into a component: the parent sets them through `className` or a container.
- Low specificity: one class per rule, no `#id` and no long chains.

## Common mistakes

- ❌ `className={'btn-' + tone}` with utility classes → ✅ full names: the build tool searches the source text and will not see glued ones.
- ❌ Declaring a `styled` component inside another component → ✅ at the top level: otherwise it is a new type on every render.

## Comparison with other tracks

Angular isolates component styles by default ([module](../../../angular/modules/14-styling-and-animations/overview.en.md)); in React you choose the tool that isolates.

## Related materials

- [Accessibility](../10b-accessibility/advanced.en.md)

## Sources

- [react.dev: common props](https://react.dev/reference/react-dom/components/common)
- [Vite: CSS features](https://vite.dev/guide/features#css)
- [Tailwind CSS: detecting classes](https://tailwindcss.com/docs/detecting-classes-in-source-files)
