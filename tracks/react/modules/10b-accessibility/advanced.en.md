---
title: "Accessibility in React: advanced"
lang: en
track: react
kind: module
doc: advanced
slug: 10b-accessibility
part: 2
tags: [react, accessibility, aria, focus-management, testing-library]
versions: "React 19.3, Testing Library"
status: draft
updated: 2026-12-29
---

# Accessibility in React: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Focus after a change

A keyboard user pressed "Remove", and the button disappeared. Focus goes to `body`:

```tsx
function NoFocus() {
  const [open, setOpen] = useState(true);
  return open ? <button onClick={() => setOpen(false)}>Close</button> : <p>closed</p>;
}
```

```text
focus after removal: body
```

The next Tab starts from the beginning of the page. Move focus explicitly and announce the result:

```tsx
function Cart() {
  const [items, setItems] = useState(['Green tea', 'Black tea']);
  const heading = useRef<HTMLHeadingElement>(null);
  const [message, setMessage] = useState('');
  return (
    <>
      <h2 ref={heading} tabIndex={-1}>Cart</h2>
      <p role="status">{message}</p>
      <ul>
        {items.map((item) => (
          <li key={item}>
            {item}
            <button onClick={() => {
              setItems(items.filter((i) => i !== item));
              setMessage(`${item} removed`);
              heading.current?.focus();
            }}>Remove {item}</button>
          </li>
        ))}
      </ul>
    </>
  );
}
```

```text
status: Green tea removed
focus: h2 Cart
```

`tabIndex={-1}` allows focusing the heading from code without adding it to the Tab order.

## Live regions

`role="status"` announces changes politely, `role="alert"` immediately. The region must exist in the DOM before text appears in it: a screen reader may miss one inserted together with its text. So `<p role="status">` is always rendered.

## Route changes

Client-side navigation is not announced by itself. The usual solution: after navigating, update `document.title` (in React 19, with a `<title>` element in a component) and move focus to the heading of the new page.

## Tests by role

Testing Library's order of preference for queries: `getByRole` → `getByLabelText` → `getByText` → `getByTestId`. If an element cannot be found by role and name, a screen reader will not find it either.

## Best practices

- Go through every scenario with the keyboard only.
- Add `eslint-plugin-jsx-a11y` and an axe check in tests: they catch part of the mistakes, not all.
- Respect `prefers-reduced-motion`.

## Common mistakes

- ❌ `autoFocus` on a page without a reason → ✅ move focus in response to an action.
- ❌ An error shown only by a red border → ✅ text and `aria-invalid`.
- ❌ `aria-hidden="true"` on a container with buttons → ✅ hide only decoration.

## Comparison with other tracks

Angular CDK ships tools for focus and announcements; in React it is libraries or code like the above.

## Related materials

- [Refs and the DOM](../07-refs-and-dom/advanced.en.md)

## Sources

- [WAI: status messages](https://www.w3.org/WAI/WCAG22/Understanding/status-messages.html)
- [Testing Library: priority](https://testing-library.com/docs/queries/about#priority)
- [react.dev: title](https://react.dev/reference/react-dom/components/title)
