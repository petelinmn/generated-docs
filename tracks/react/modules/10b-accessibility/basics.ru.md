---
title: "Доступность в React: базовая теория"
lang: ru
track: react
kind: module
doc: basics
slug: 10b-accessibility
part: 2
tags: [react, accessibility, aria, focus-management, testing-library]
versions: "React 19.3, Testing Library"
status: draft
updated: 2026-12-29
---

# Доступность в React: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [формы](../05-forms/basics.ru.md), [refs](../07-refs-and-dom/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Интерфейс, которым удобно пользоваться мышью, может быть полностью закрыт для человека с клавиатурой или экранным диктором. К концу модуля читатель умеет выбирать элементы по смыслу, подписывать поля и проверять результат. Пример — форма и корзина магазина.

## Подготовка

Проект Vite из [модуля о стилизации](../10a-styling/basics.ru.md). Для проверок: `npm i -D vitest jsdom @testing-library/react @testing-library/dom`. Экранный диктор: Narrator в Windows (`Win+Ctrl+Enter`), VoiceOver в macOS.

## Модель: два читателя одной страницы

Браузер строит из DOM не только картинку, но и дерево доступности (accessibility tree): у каждого узла есть роль («кнопка»), имя («Удалить») и состояние. Диктор читает это дерево, а не пиксели.

```mermaid
flowchart LR
  J["JSX"] --> D["DOM"]
  D --> V["pixels: sighted user"]
  D --> T["accessibility tree: screen reader, voice control"]
```

## Правильный элемент

```tsx
function Bad() {
  return <div onClick={() => {}}>Add to cart</div>;
}
render(<Bad />);
console.log('buttons: ' + screen.queryAllByRole('button').length);
```

```text
buttons: 0
```

Для дерева доступности это просто текст: на него нельзя перейти клавишей Tab и нажать Enter. `<button type="button">` получает роль, фокус и нажатие с клавиатуры без единой строки кода.

## Имя элемента

У кнопки из одной иконки имени по смыслу нет. Его задаёт `aria-label`:

```tsx
render(<button aria-label="Close">✕ window</button>);
console.log('names: ' + screen.queryAllByRole('button', { name: 'Close' }).length);
```

```text
names: 1
```

`aria-label` заменяет видимый текст целиком. Если текст виден, имя должно его содержать — иначе голосовое управление «нажми …» не сработает.

## Подпись и ошибка поля

```tsx
function Field({ label, error }: { label: string; error?: string }) {
  const id = useId();
  const errorId = `${id}-error`;
  return (
    <div>
      <label htmlFor={id}>{label}</label>
      <input id={id} aria-invalid={error ? true : undefined} aria-describedby={error ? errorId : undefined} />
      {error && <p id={errorId}>{error}</p>}
    </div>
  );
}
renderToStaticMarkup(<><Field label="Email" error="Enter an email" /><Field label="City" /></>);
```

```text
<div><label for="_R_1_">Email</label><input id="_R_1_" aria-invalid="true" aria-describedby="_R_1_-error"/><p id="_R_1_-error">Enter an email</p></div><div><label for="_R_2_">City</label><input id="_R_2_"/></div>
```

Разбор: `useId` дал каждому полю свой идентификатор; `htmlFor` стал атрибутом `for`; атрибуты со значением `undefined` в разметку не попали. Тест находит поле так же, как его объявит диктор:

```tsx
render(<Field label="Email" error="Enter an email" />);
const input = screen.getByRole('textbox', { name: 'Email', description: 'Enter an email' });
console.log('found textbox, invalid=' + input.getAttribute('aria-invalid'));
```

```text
found textbox, invalid=true
```

## Когда использовать

| Задача | Подходит | Вместо чего |
|---|---|---|
| Действие на странице | `<button>` | `<div onClick>` |
| Переход по адресу | `<a href>` | `<button>` с `navigate` |
| Подпись поля | `<label htmlFor>` | `placeholder` |
| Модальное окно | `<dialog>` + `showModal()` | самодельный слой |
| Меню, combobox, вкладки | библиотека (React Aria, Radix) | своя реализация с нуля |

## Попробуйте сами

<details>
<summary>Уберите <code>htmlFor</code>. Что произойдёт?</summary>

Подпись останется видимой, но у поля не станет имени, а клик по подписи не переведёт фокус в поле.

</details>

<details>
<summary>Замените <code>useId</code> на строку <code>"email"</code> и выведите два поля.</summary>

Два одинаковых `id`: обе подписи будут указывать на первое поле.

</details>

## Ошибки новичка

- ❌ `placeholder` вместо подписи → ✅ `<label>`.
- ❌ `tabIndex={5}` → ✅ порядок элементов в разметке; только `0` и `-1`.
- ❌ `outline: none` без замены → ✅ видимый стиль `:focus-visible`.

## Итоги

- Элемент по смыслу решает большинство задач.
- У каждого управляющего элемента должно быть имя.
- `useId` связывает поле, подпись и ошибку.

**Дальше:** куда девать фокус, когда элемент исчезает, — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Формы](../05-forms/basics.ru.md)

## Источники

- [react.dev: useId](https://react.dev/reference/react/useId)
- [WAI-ARIA APG: Names and descriptions](https://www.w3.org/WAI/ARIA/apg/practices/names-and-descriptions/)
- [Testing Library: ByRole](https://testing-library.com/docs/queries/byrole)
