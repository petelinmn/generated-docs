---
title: "Серверный рендеринг: базовая теория"
lang: ru
track: react
kind: module
doc: basics
slug: 14-server-rendering
part: 3
tags: [react, server-side-rendering, hydration, server-components, streaming]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Серверный рендеринг: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [эффекты](../06-effects/overview.ru.md), [Suspense](../12-concurrent-features/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Все предыдущие модули выполняли React в браузере: пустая страница, затем JavaScript строит интерфейс. Для интернет-магазина это значит, что пользователь и поисковик видят пустоту до загрузки скрипта. К концу модуля читатель умеет:

- получать HTML из компонента на сервере (`renderToString`);
- «оживлять» готовую разметку в браузере через `hydrateRoot`;
- избегать расхождений между сервером и браузером и обращения к браузерным API при отрисовке.

## Модель: открытка и оживление

**Отрисовка на сервере** (SSR) — React выполняет компоненты на сервере и отдаёт готовый HTML: страница видна сразу, как открытка. Но открытка не реагирует на нажатия. **Гидратация** (hydration) — «оживление»: браузер загружает JavaScript, React проходит по существующей разметке, сопоставляет её со своим деревом, вешает обработчики и запускает эффекты, **не создавая DOM заново**. Условие: первая отрисовка в браузере должна дать ту же разметку, что и сервер. Иначе React сообщает об ошибке и перестраивает дерево, а скорость и мерцание теряются.

```mermaid
sequenceDiagram
  participant B as Browser
  participant S as Server
  B->>S: request page
  S->>S: renderToString(component)
  S-->>B: HTML (visible at once)
  B->>B: load JavaScript
  B->>B: hydrateRoot: attach handlers, run effects
  Note over B: the page is interactive
```

## Рендер в HTML

```tsx
function Counter() {
  const [n, setN] = useState(0);
  useEffect(() => { console.log('effect ran'); }, []);
  return <button onClick={() => setN(n + 1)}>count {n}</button>;
}

renderToString(<Counter />);
// <button>count <!-- -->0</button>      — no handler, the effect did not run
```

На сервере нет DOM и событий. `renderToStaticMarkup` даёт то же без служебных комментариев React — для HTML, который не будут гидратировать. Текст экранируется:

```tsx
renderToString(<p>{'<script>x</script>'}</p>);
// <p>&lt;script&gt;x&lt;/script&gt;</p>
```

## Гидратация

```tsx
// browser; the container already holds the server HTML
hydrateRoot(document.getElementById('root')!, <Counter />);
// the same <button> node is kept, the effect runs now, clicks work
```

Для страниц с серверным рендером `hydrateRoot` заменяет `createRoot(...).render`. Дерево компонентов и данные должны совпадать с теми, что использовал сервер.

## Браузерные объекты

```tsx
function Width() { return <p>{window.innerWidth}</p>; }
renderToString(<Width />);   // ReferenceError: window is not defined
```

Обращайтесь к браузерным API в эффектах и обработчиках событий: на сервере они не выполняются.

## Сценарий: страница товара на сервере и в браузере

Сервер превращает компонент в HTML-строку, браузер «оживляет» её через `hydrateRoot`. Затем показаны две типичные поломки: расхождение текста между сервером и браузером и обращение к `window` при отрисовке на сервере. Браузер в примере — `jsdom` ([подготовка](../02-props-and-composition/basics.ru.md)).

```tsx
import './setup';                       // jsdom, see module 02
(globalThis as any).IS_REACT_ACT_ENVIRONMENT = false;
import { useEffect, useState } from 'react';
import { renderToString } from 'react-dom/server';
import { hydrateRoot } from 'react-dom/client';

const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));

function ProductPage({ product, renderedAt }: { product: { name: string; price: number }; renderedAt?: number }) {
  const [qty, setQty] = useState(1);
  useEffect(() => { console.log('  [effect] runs only in the browser'); }, []);
  return (
    <main>
      <h1>{product.name}</h1>
      <p>${(product.price * qty).toFixed(2)}</p>
      <button onClick={() => setQty(qty + 1)}>qty {qty}</button>
      {renderedAt !== undefined && <small>rendered at {renderedAt}</small>}
    </main>
  );
}

const product = { name: 'Notebook', price: 4.5 };

// --- Server: HTML as a string. No DOM, no events, no effects.
const html = renderToString(<ProductPage product={product} />);
console.log('server HTML:', html);

// --- Browser: the HTML is already on the page; React attaches to it
document.body.innerHTML = `<div id="root">${html}</div>`;
const before = document.querySelector('button');
const root = hydrateRoot(document.getElementById('root')!, <ProductPage product={product} />);
await sleep(30);
console.log('same <button> node kept:', document.querySelector('button') === before);
(document.querySelector('button') as HTMLButtonElement).click();
await sleep(30);
console.log('after a click:', document.querySelector('p')!.textContent, '|', document.querySelector('button')!.textContent);
root.unmount();

// --- A mismatch: the server and the browser render different text
const serverHtml = renderToString(<ProductPage product={product} renderedAt={1000} />);
document.body.innerHTML = `<div id="root">${serverHtml}</div>`;
hydrateRoot(document.getElementById('root')!, <ProductPage product={product} renderedAt={2000} />, {
  onRecoverableError: (error) => console.log('hydration problem:', (error as Error).message.split('\n')[0]),
});
await sleep(50);
console.log('text after the mismatch:', document.querySelector('small')?.textContent);

// --- Browser objects on the server
function Width() { return <p>{window.innerWidth}</p>; }
delete (globalThis as any).window;                           // the server has no window
try { renderToString(<Width />); } catch (e) { console.log('server render failed:', (e as Error).message); }
process.exit(0);
```

```text
server HTML: <main><h1>Notebook</h1><p>$<!-- -->4.50</p><button>qty <!-- -->1</button></main>
  [effect] runs only in the browser
same <button> node kept: true
after a click: $9.00 | qty 2
hydration problem: Hydration failed because the server rendered text didn't match the client. As a result this tree will be regenerated on the client. This can happen if a SSR-ed Client Component used:
  [effect] runs only in the browser
text after the mismatch: rendered at 2000
server render failed: window is not defined
```

### Разбор

- `renderToString` вернул готовую разметку: в ней есть заголовок, цена и кнопка, но нет обработчиков, а эффект не запускался. Комментарии `<!-- -->` разделяют соседние текстовые узлы: по ним `hydrateRoot` сопоставляет разметку. Пользователь видит страницу сразу, до загрузки JavaScript.
- `hydrateRoot` не создаёт DOM заново, а подключается к готовому: `<button>` остался тем же узлом (`true`), эффект выполнился только теперь, а клик работает (`$9.00`, `qty 2`). Дерево компонентов и данные в браузере должны совпадать с серверными.
- Расхождение: сервер отрисовал `rendered at 1000`, а браузер ожидал `2000`. React сообщил об ошибке гидратации и **перестроил** дерево на клиенте (в итоге на экране `2000`). Поэтому время, случайные числа и данные, зависящие от окружения, нельзя вычислять при отрисовке: их передают с сервера как данные или читают в эффекте.
- `window` на сервере нет: отрисовка падает с `window is not defined`. Браузерные API (`window`, `localStorage`, `document`) читают в эффектах и обработчиках, которые на сервере не выполняются.
- Серверные компоненты и серверные функции (React Server Components) идут дальше: часть дерева выполняется только на сервере и не попадает в браузер; их используют через фреймворк (Next.js и др.).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| публичный сайт с поисковым трафиком, быстрый первый показ | SSR через фреймворк (Next.js, React Router) | чисто клиентский React |
| закрытая панель за логином, SEO не важно | клиентский React (Vite) | SSR (лишняя сложность) |
| сайт из страниц, которые редко меняются | статическая генерация (SSG) | SSR на каждый запрос |
| данные только на сервере (БД, ключи) | серверные компоненты | клиентский `fetch` с секретом |
| значение зависит от браузера (`window`, часовой пояс) | эффект после гидратации | вычисление при отрисовке |

Сравнение с аналогами: Клиентский React проще и дешевле в хостинге, но показывает пустую страницу до загрузки JavaScript. SSR ускоряет первый показ и помогает поисковикам, но требует сервера и согласованности первой отрисовки. Статическая генерация (SSG) даёт те же плюсы без сервера на запрос, если данные редкоизменяемы. Серверные компоненты уменьшают объём JavaScript в браузере. Вручную настраивать SSR обычно не нужно: этим занимаются фреймворки; связанные понятия — в [сетях и HTTP](../../../networks/overview.ru.md). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что изменится в выводе, если в браузере вызвать `createRoot(...).render(...)` вместо `hydrateRoot`?
2. Почему `Date.now()` в теле компонента вызывает ошибку гидратации?
3. Где безопасно читать `localStorage` в компоненте с SSR?

<details>
<summary>Ответы</summary>

1. React построит DOM заново, а не подключится к существующему: узел `<button>` будет новым, серверная разметка заменена (мерцание и потеря плюсов SSR).
2. Сервер и браузер вызывают функцию в разное время и получают разные числа: разметка не совпадает. Время нужно передать с сервера пропсом или прочитать в эффекте.
3. В эффекте или обработчике события: они выполняются только в браузере, после гидратации.

</details>

## Ошибки новичка

- ❌ `window`, `localStorage`, `document` во время рендера → ✅ в эффекте.
- ❌ Случайные числа или текущее время в рендере → ✅ передавать с сервера как данные.
- ❌ `createRoot` поверх серверного HTML → ✅ `hydrateRoot`.

## Итоги

- `renderToString` возвращает HTML без обработчиков и эффектов; пользователь видит страницу до загрузки JavaScript.
- `hydrateRoot` подключает React к готовой разметке, не пересоздавая DOM; затем работают события и эффекты.
- Первая отрисовка в браузере должна совпасть с серверной: время, случайные числа и браузерные значения вычисляют в эффекте или передают данными.
- `window`, `document` и `localStorage` на сервере нет: их читают в эффектах и обработчиках.
- На практике SSR и серверные компоненты используют через фреймворк.

**Дальше:** следующий уровень — [продвинутая теория](advanced.ru.md): потоковая отрисовка, граница `Suspense` на сервере, серверные компоненты.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [React: hydrateRoot](https://react.dev/reference/react-dom/client/hydrateRoot)
- [React: renderToString](https://react.dev/reference/react-dom/server/renderToString)
- [React: renderToPipeableStream](https://react.dev/reference/react-dom/server/renderToPipeableStream)
- [React: renderToReadableStream](https://react.dev/reference/react-dom/server/renderToReadableStream)
- [React: prerender](https://react.dev/reference/react-dom/static/prerender)
- [React: Server Components](https://react.dev/reference/rsc/server-components)
- [React: Server Functions](https://react.dev/reference/rsc/server-functions)
- [React: 'use client'](https://react.dev/reference/rsc/use-client)
- [React: 'use server'](https://react.dev/reference/rsc/use-server)
