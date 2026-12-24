---
title: "Компоненты и JSX: базовая теория"
lang: ru
track: react
kind: module
doc: basics
slug: 01-components-and-jsx
part: 1
tags: [react, jsx, components, rendering]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Компоненты и JSX: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** функции, массивы и модули JavaScript; основы HTML · **Время:** ~2 ч

## О чём этот модуль

Модуль открывает трек по React. Задача: описать интерфейс интернет-магазина как набор небольших частей, каждая из которых получает данные и возвращает разметку. К концу модуля читатель умеет:

- создать проект и написать компонент в синтаксисе JSX;
- применять правила JSX (один корень, `className`, выражения в фигурных скобках);
- выводить списки и условия и объяснять, чем отрисовка (render) отличается от фиксации изменений (commit).

## Модель: чертёж и сборка

Компонент — функция-чертёж: принимает данные, возвращает описание того, как должен выглядеть кусок страницы. React вызывает её, сравнивает новое описание с прежним и вносит в страницу только отличия. **JSX** — синтаксис, напоминающий HTML, внутри JavaScript; компилятор превращает теги в вызовы функций, создающих **элементы** — лёгкие объекты-описания. Две фазы: **render** (React вызывает ваши функции и получает описание) и **commit** (React применяет отличия к DOM). Поэтому в теле компонента нельзя менять страницу или внешние данные: функция должна быть **чистой** (одинаковые данные — одинаковая разметка).

```mermaid
flowchart LR
  D["data: props, state"] --> C["component function"]
  C --> E["elements: description"]
  E --> R["render: compare with the previous"]
  R --> M["commit: update the DOM"]
```

## Создание проекта

Документация React рекомендует начинать рабочие приложения с фреймворка. Для обучения хватает простого проекта Vite. Create React App объявлен устаревшим.

```bash
npm create vite@latest my-app -- --template react-ts
cd my-app
npm install
npm run dev
```

Примеры модуля выполнены на React 19.3.1. Чтобы показать получающийся HTML, в них используется `renderToStaticMarkup`.

## Компонент

```tsx
import { renderToStaticMarkup } from 'react-dom/server';

function Greeting() {
  const name = 'Ann';
  return <h1 className="title">Hello, {name}!</h1>;
}

console.log(renderToStaticMarkup(<Greeting />));
// <h1 class="title">Hello, Ann!</h1>
```

Компонент — это функция. Её имя начинается с заглавной буквы, и используют её как тег. В приложении корень выводит верхний компонент в узел DOM:

```tsx
import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <Greeting />
  </StrictMode>,
);
```

## Правила JSX

| HTML | JSX |
|---|---|
| несколько элементов верхнего уровня | один корень или фрагмент `<>...</>` |
| `<img>` можно не закрывать | все теги закрыты: `<img />` |
| `class`, `for` | `className`, `htmlFor` |
| `tabindex`, `maxlength` | `tabIndex`, `maxLength` |
| `style="color:red"` | `style={{ color: 'red' }}` |

`aria-*` и `data-*` сохраняют дефисы.

```tsx
// one root: a fragment adds no DOM node
<>
  <li>a</li>
  <li>b</li>
</>
// <li>a</li><li>b</li>

<a href="/x" aria-label="go" data-id="7" tabIndex={0}>go</a>
<label htmlFor="n">N<input id="n" disabled /></label>
<div style={{ color: 'red', fontSize: 12, lineHeight: 2 }} />
// <div style="color:red;font-size:12px;line-height:2"></div>
```

## Фигурные скобки

В скобках пишут любое **выражение**: переменную, вычисление, вызов функции. Инструкции вроде `if` и `for` там написать нельзя.

## Списки и условия

```tsx
const products = [
  { id: 1, name: 'Pen', inStock: true },
  { id: 2, name: 'Book', inStock: false },
];

function Product({ name, inStock }: { name: string; inStock: boolean }) {
  return <li className={inStock ? 'in' : 'out'}>{name}{!inStock && ' (sold out)'}</li>;
}

<ul>{products.map(p => <Product key={p.id} name={p.name} inStock={p.inStock} />)}</ul>
// <ul><li class="in">Pen</li><li class="out">Book (sold out)</li></ul>
```

`map` превращает данные в элементы, у каждого — устойчивый `key`. Для условий используют `? :` или `&&`.

## Ошибки новичка

- ❌ `function button()` с использованием `<button />` → ✅ имена компонентов с заглавной.
- ❌ `class=` → ✅ `className=`.
- ❌ Список без `key` → ✅ устойчивый идентификатор из данных.
- ❌ Вызывать компонент как `Greeting()` → ✅ использовать как `<Greeting />`.

## Сценарий: каталог товаров

Каталог интернет-магазина — сквозной пример трека: каталог состоит из строк товаров, каждая строка зависит от данных. Код выводит HTML, чтобы было видно результат работы компонентов.

```tsx
import { renderToStaticMarkup } from 'react-dom/server';

interface Product { id: number; name: string; price: number; stock: number }

const catalog: Product[] = [
  { id: 1, name: 'Notebook', price: 4.5, stock: 12 },
  { id: 2, name: 'Pen <b>gel</b>', price: 1.2, stock: 0 },   // text with markup characters
];

// A component is a function from data to a description of the screen
function ProductRow({ product }: { product: Product }) {
  const soldOut = product.stock === 0;
  return (
    <li className={soldOut ? 'row sold-out' : 'row'} data-id={product.id}>
      <strong>{product.name}</strong>
      <span style={{ marginLeft: 8 }}>${product.price.toFixed(2)}</span>
      {soldOut && <em> sold out</em>}
    </li>
  );
}

function Catalog({ items }: { items: Product[] }) {
  return (
    <>
      <h1>Catalog ({items.length})</h1>
      <ul>
        {items.map((p) => (
          <ProductRow key={p.id} product={p} />
        ))}
      </ul>
    </>
  );
}

console.log(renderToStaticMarkup(<Catalog items={catalog} />));

// The same component with no data renders an empty list, not an error
console.log(renderToStaticMarkup(<Catalog items={[]} />));

// JSX only creates a description of a call; React calls the function itself during rendering
const element = <ProductRow product={catalog[0]} />;
console.log(element.type === ProductRow, Object.keys(element.props));
```

```text
<h1>Catalog (2)</h1><ul><li class="row" data-id="1"><strong>Notebook</strong><span style="margin-left:8px">$4.50</span></li><li class="row sold-out" data-id="2"><strong>Pen &lt;b&gt;gel&lt;/b&gt;</strong><span style="margin-left:8px">$1.20</span><em> sold out</em></li></ul>
<h1>Catalog (0)</h1><ul></ul>
true [ 'product' ]
```

### Разбор

- `ProductRow` — функция: на вход данные (`product`), на выход описание экрана. Одни и те же данные всегда дают одну и ту же разметку: компонент должен быть чистой функцией.
- Условие `soldOut && <em>…</em>` добавляет элемент только для товара без остатка; класс `sold-out` выбирается выражением `? :`. Внутри фигурных скобок допустимы только выражения.
- Название второго товара содержит `<b>`, но в HTML оно превратилось в `&lt;b&gt;`: React экранирует текст, поэтому вставить в страницу чужую разметку обычным выводом нельзя. Это защита от XSS.
- `<>…</>` (фрагмент) даёт два соседних элемента (`h1` и `ul`) без лишнего узла DOM. `key={p.id}` помогает React различать строки при изменении списка ([модуль 04](../04-lists-and-keys/basics.ru.md)).
- Пустой список даёт `<ul></ul>`, а не ошибку.
- JSX только создаёт описание вызова: `element.type === ProductRow`. Функцию вызывает сам React при отрисовке; поэтому компонент записывают тегом, а не вызывают `ProductRow(...)`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| интерфейс, зависящий от меняющихся данных | React-компоненты | ручное изменение DOM |
| одна статичная страница без логики | HTML | React (избыточно) |
| сайт с упором на содержимое и SEO | фреймворк (Next.js, Astro) | клиентский React без отрисовки на сервере ([модуль 14](../14-server-rendering/basics.ru.md)) |
| нативное мобильное приложение | React Native, нативные средства | веб-React |
| небольшая интерактивность на готовой странице | Vanilla JS, Alpine | полноценный проект на React |

Сравнение с аналогами: React описывает интерфейс функциями и обновляет DOM по разнице описаний; Angular ([Angular](../../../angular/overview.ru.md)) — полноценный фреймворк с шаблонами и внедрением зависимостей; Vue и Svelte близки по идее, но отличаются шаблонами и реактивностью; без библиотеки интерфейс собирают вручную через DOM API ([JavaScript](../../../javascript/modules/17-browser-dom-and-events/basics.ru.md)). React чаще всего выбирают из-за экосистемы и большого числа готовых компонентов.

## Попробуйте сами

1. Что выведет сценарий, если в `ProductRow` заменить `className` на `class`?
2. Что произойдёт, если вернуть из компонента два соседних элемента без обёртки?
3. Как вывести название товара как разметку (без экранирования), и почему этого стоит избегать?

<details>
<summary>Ответы</summary>

1. TypeScript отметит ошибку (в JSX свойство называется `className`), а React 19 в браузере выдаст предупреждение; в HTML выйдет атрибут `class`, но так писать не нужно.
2. Ошибка синтаксиса: JSX-выражение должно иметь один корень. Решение: фрагмент `<>…</>` или общий родитель.
3. Свойством `dangerouslySetInnerHTML`; оно отключает экранирование и открывает путь к XSS, поэтому допустимо только с проверенным и очищенным текстом.

</details>

## Итоги

- Компонент — функция с именем на заглавную букву: данные на входе, описание экрана на выходе; её используют как тег.
- JSX: один корень или фрагмент, `className`, `htmlFor`, `style={{ … }}`, в скобках только выражения.
- Списки строят через `map` с `key`, условия — через `? :` и `&&`.
- Текст экранируется автоматически: это защита от XSS.
- Render описывает экран, commit применяет отличия к DOM; тело компонента должно быть чистым.

**Дальше:** как передавать данные в компонент и вкладывать компоненты друг в друга — в [модуле 02](../02-props-and-composition/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [React: разметка на JSX](https://react.dev/learn/writing-markup-with-jsx)
- [React: рендер и фиксация](https://react.dev/learn/render-and-commit)
- [React: StrictMode](https://react.dev/reference/react/StrictMode)
- [React: создание приложения](https://react.dev/learn/creating-a-react-app)
- [React: сборка с нуля](https://react.dev/learn/build-a-react-app-from-scratch)
