---
title: "Доступность в React: продвинутая теория"
lang: ru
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

# Доступность в React: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Фокус после изменения

Пользователь клавиатуры нажал «Remove», и кнопка исчезла. Фокус уходит в `body`:

```tsx
function NoFocus() {
  const [open, setOpen] = useState(true);
  return open ? <button onClick={() => setOpen(false)}>Close</button> : <p>closed</p>;
}
```

```text
focus after removal: body
```

Следующий Tab начнёт обход с начала страницы. Фокус переносят явно и объявляют результат:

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

`tabIndex={-1}` позволяет сфокусировать заголовок программно, не добавляя его в обход по Tab.

## Живые области

`role="status"` объявляет изменения вежливо, `role="alert"` — немедленно. Область должна существовать в DOM до того, как в ней появится текст: вставленную вместе с текстом диктор может пропустить. Поэтому `<p role="status">` рендерится всегда.

## Смена маршрута

Клиентская навигация не объявляется сама. Обычное решение: после перехода обновить `document.title` (в React 19 — элементом `<title>` в компоненте) и перевести фокус на заголовок новой страницы.

## Тесты по ролям

Порядок предпочтения запросов Testing Library: `getByRole` → `getByLabelText` → `getByText` → `getByTestId`. Если элемент не находится по роли и имени, его так же не найдёт диктор.

## Лучшие практики

- Проверять каждый сценарий только клавиатурой.
- Подключить `eslint-plugin-jsx-a11y` и проверку axe в тестах — они ловят часть ошибок, но не все.
- Уважать `prefers-reduced-motion`.

## Частые ошибки

- ❌ `autoFocus` на странице без причины → ✅ фокус переносить в ответ на действие.
- ❌ Ошибка только красной рамкой → ✅ текст и `aria-invalid`.
- ❌ `aria-hidden="true"` на контейнере с кнопками → ✅ скрывать только декоративное.

## Сравнение с другими треками

Angular CDK даёт готовые средства фокуса и объявлений; в React это библиотеки или код вроде приведённого.

## Связанные материалы

- [Refs и DOM](../07-refs-and-dom/advanced.ru.md)

## Источники

- [WAI: status messages](https://www.w3.org/WAI/WCAG22/Understanding/status-messages.html)
- [Testing Library: priority](https://testing-library.com/docs/queries/about#priority)
- [react.dev: title](https://react.dev/reference/react-dom/components/title)
