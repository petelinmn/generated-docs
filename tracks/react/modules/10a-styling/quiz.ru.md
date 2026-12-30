---
title: "Квиз: Стилизация компонентов"
lang: ru
track: react
kind: module
doc: quiz
slug: 10a-styling
part: 2
tags: [react, css, css-modules, styling, design-tokens]
versions: "React 19.3, Vite 8"
status: draft
updated: 2026-12-29
---

# Квиз: Стилизация компонентов

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как правильно задать класс в JSX?

- A) `class="card"`
- B) `className="card"`
- C) `css="card"`
- D) `style="card"`

<details><summary>Ответ</summary>

**B.** Имя следует свойству DOM. `style` принимает объект, `css` в React нет.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет код?

```tsx
renderToStaticMarkup(<div className={`card ${false && 'sale'}`} />);
```

<details><summary>Ответ</summary>

```text
<div class="card false"></div>
```

`false && 'sale'` равно `false`, а шаблонная строка превращает его в текст.

</details>

## 3. 🟢 Что даёт импорт CSS Module?

- A) Строку CSS
- B) Объект «имя класса → сгенерированное имя»
- C) Компонент
- D) Ничего

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что получится из `style={{ lineHeight: 2, height: 2 }}`?

<details><summary>Ответ</summary>

`line-height:2;height:2px`: `lineHeight` безразмерное свойство.

</details>

## 5. 🟡 Выберите верные утверждения

- [ ] A) `'--gap': 8` превратится в `--gap:8px`.
- [ ] B) Внешний `className` стоит добавлять к своим.
- [ ] C) Атрибут `aria-invalid` можно использовать как селектор.
- [ ] D) Порядок имён в `className` задаёт приоритет.

<details><summary>Ответ</summary>

**B, C.** A: `px` к пользовательским свойствам не добавляется. D: приоритет задаёт CSS.

</details>

## 6. 🟡 Как передать процент в CSS и сохранить медиазапрос?

<details><summary>Ключевые пункты ответа</summary>

- `style={{ '--progress': '40%' }}`;
- в CSS `width: var(--progress)` и переопределение в `@media`.

</details>

## 7. 🟡 Найдите ошибку

```tsx
<button className={'bg-' + tone + '-600'}>Buy</button>
```

<details><summary>Ответ</summary>

С Tailwind такие классы не попадут в CSS: нужна таблица полных имён.

</details>

## 8. 🟡 Нужен ли Context для тёмной темы?

<details><summary>Ключевые пункты ответа</summary>

- для одних цветов — нет: хватает пользовательских свойств;
- да, если от темы зависит поведение или состав элементов.

</details>

## 9. 🔴 Сколько элементов `<style>` даст `<div><Badge /><Badge /></div>`, если у стиля `href="badge" precedence="default"`?

<details><summary>Ответ</summary>

Один: повторы убираются по `href`, и стиль поднимается.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему отступ пропал?

```tsx
<div style={{ '--gap': 8, margin: 'var(--gap)' } as React.CSSProperties} />
```

<details><summary>Ответ</summary>

`--gap` равно `8` без единицы, поэтому `margin: 8` недействителен. Нужно `'--gap': '8px'`.

</details>
