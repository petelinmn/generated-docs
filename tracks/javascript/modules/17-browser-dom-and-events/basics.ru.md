---
title: "Браузер: DOM и события: основы"
lang: ru
track: javascript
kind: module
doc: basics
slug: 17-browser-dom-and-events
part: 3
tags: [dom, query-selector, class-list, dataset, events, bubbling, capturing, event-delegation, fetch, local-storage]
versions: "WHATWG DOM и HTML Living Standard; проверено в Chrome 157 (headless)"
status: draft
updated: 2026-12-24
---

# Браузер: DOM и события: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [09 · Модули](../09-modules/overview.ru.md), [12 · Промисы и async/await](../12-promises-and-async-await/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Браузер — главная среда выполнения JavaScript для интерфейсов. Страница в нём представлена деревом объектов DOM, а действия пользователя приходят как события. Модуль объясняет, как найти и изменить элементы, обработать клик и отправку формы, загрузить данные через `fetch` и сохранить их в `localStorage`. Скрипт подключается как ES-модуль ([модуль 09](../09-modules/basics.ru.md)) и использует `await` верхнего уровня и `fetch` ([модуль 12](../12-promises-and-async-await/basics.ru.md)); обработчики событий — функции, которые вызываются через очередь задач ([модуль 13](../13-event-loop-and-concurrency/basics.ru.md)).

К концу модуля читатель умеет:

- находить элементы через `querySelector` и создавать их через `createElement`;
- обрабатывать события, понимать всплытие и использовать делегирование;
- отличать безопасный `textContent` от опасного `innerHTML` для чужих данных;
- загружать данные через `fetch` и хранить их в `localStorage`.

Все примеры запускались в Chrome 157 (headless): страницу отдавал локальный сервер Node.js, а скрипт собирал результаты и отправлял их обратно на сервер. Код — в `<script type="module">` ([модуль 09](../09-modules/overview.ru.md)); в консоли браузера он ведёт себя так же. Объекты и массивы в выводе показаны в формате JSON (так их собирал скрипт); консоль браузера оформляет их иначе.

## Зачем это нужно

Любой интерактивный сайт — это чтение и изменение DOM, реакция на события и обмен данными с сервером.

## DOM: дерево узлов

Браузер разбирает HTML в дерево **узлов** (nodes): элементы, текст, комментарии. Корень — `document`. У элемента есть родитель, дети, соседи:

```html
<ul id="list" class="items"><li class="item" data-id="1">One</li><li class="item active" data-id="2">Two</li></ul>
```

- `element.parentElement`, `children`, `nextElementSibling` — навигация по элементам.
- `element.tagName` (`'LI'`), `id`, `className`, `classList`, `dataset` — свойства.
- Атрибуты `data-*` доступны через `dataset` в camelCase: `data-new-key` ↔ `dataset.newKey`.

## Поиск элементов

```js
const items = document.querySelectorAll('.item'); const live = document.getElementsByClassName('item');
console.log('qsa', items.length, items.constructor.name, 'live', live.length, live.constructor.name);
document.getElementById('list').append(Object.assign(document.createElement('li'), { className: 'item', textContent: 'Three' }));
console.log('after append: qsa', items.length, 'live', live.length);
const li = document.querySelector('li.active');
console.log(li.dataset.id, li.dataset, li.classList.contains('active'), li.closest('ul').id, li.matches('.item'), li.parentElement.tagName, li.nextElementSibling?.textContent);
```

```text
qsa 2 NodeList live 2 HTMLCollection
after append: qsa 2 live 3
2 {"id":"2"} true list true UL Three
```

- `querySelector(css)` — первый подходящий элемент или `null`, `querySelectorAll(css)` — **статический** `NodeList`: после добавления элемента в нём по-прежнему `2`.
- `getElementsByClassName` и `getElementsByTagName` возвращают **живой** `HTMLCollection`: он обновился (`3`).
- `closest(css)` поднимается вверх по предкам до подходящего, `matches(css)` проверяет сам элемент.
- `getElementById('id')` быстрее, но ищет только по id.

## Изменение DOM

```js
li.classList.toggle('active'); li.classList.add('x', 'y'); li.dataset.newKey = 'v';
console.log(li.className, li.getAttribute('data-new-key'), li.outerHTML);
const first = document.querySelector('.item'); document.getElementById('list').append(first);
console.log('moved', [...document.querySelectorAll('.item')].map(x => x.textContent).join(','));
first.remove(); console.log('removed connected?', first.isConnected, document.querySelectorAll('.item').length);
```

```text
item x y v <li class="item x y" data-id="2" data-new-key="v">Two</li>
moved Two,Three,One
removed connected? false 2
```

- `classList.add/remove/toggle/contains` управляют классами без ручной работы со строкой.
- `append(node)` вставляет в конец; вставка уже существующего узла **перемещает** его (`One` ушёл в конец).
- `remove()` убирает узел из документа: `isConnected` — `false`, но объект остаётся и его можно вставить снова.
- `createElement` создаёт элемент, `createDocumentFragment` — лёгкий контейнер для пакетной вставки (после `append` фрагмент опустошается).

## textContent и innerHTML

```js
const d = document.createElement('div'); d.innerHTML = '<b>bold</b> & <i>it</i>';
console.log(d.textContent, d.innerHTML, d.children.length);
d.textContent = '<b>not bold</b>'; console.log(d.innerHTML, d.children.length);
```

```text
bold & it <b>bold</b> &amp; <i>it</i> 2
&lt;b&gt;not bold&lt;/b&gt; 0
```

- `innerHTML` **разбирает** строку как разметку: появились два элемента (`<b>`, `<i>`).
- `textContent` вставляет **текст**: `<b>` превратился в `&lt;b&gt;` и не стал элементом.
- Если в строке есть пользовательские данные, вставляйте их через `textContent`: `innerHTML` исполняет разметку и открывает путь к XSS.
- `insertAdjacentHTML('beforeend', html)` вставляет разметку без перезаписи существующих детей.

## События

Слушатель подписывают `addEventListener(тип, функция, параметры)`:

```js
const order = [];
const outer = document.getElementById('outer'), inner = document.getElementById('inner'), btn = document.getElementById('btn');
outer.addEventListener('click', () => order.push('outer-bubble'));
outer.addEventListener('click', () => order.push('outer-capture'), true);
inner.addEventListener('click', () => order.push('inner-bubble'));
btn.addEventListener('click', e => order.push('btn-target:' + (e.target === e.currentTarget)));
btn.click(); console.log('order', order);
```

```text
order ["outer-capture","btn-target:true","inner-bubble","outer-bubble"]
```

Разметка: `#outer > #inner > #btn`. Событие проходит три фазы:

1. **Перехват** (capture) — сверху вниз; слушатели с третьим аргументом `true` (`outer-capture`).
2. **Цель** (target) — сам элемент (`btn`).
3. **Всплытие** (bubble) — снизу вверх (`inner-bubble`, затем `outer-bubble`).

- `e.target` — элемент, где событие произошло; `e.currentTarget` (и `this` в обычной функции) — элемент, на котором висит текущий слушатель.
- Слушатели вызываются **синхронно**: порядок `before`, `handler`, `after` при `btn.click()` (в опыте).

## Управление событием

```js
let onceCount = 0; btn.addEventListener('click', () => onceCount++, { once: true }); btn.click(); btn.click(); console.log('once', onceCount);
const a = document.createElement('a'); a.href = '#x'; let prevented;
a.addEventListener('click', e => { e.preventDefault(); prevented = e.defaultPrevented; }); document.body.append(a); a.click();
console.log('preventDefault', prevented, JSON.stringify(location.hash));
```

```text
once 1
preventDefault true ""
```

- `{ once: true }` — слушатель срабатывает один раз и снимается.
- `e.preventDefault()` отменяет действие по умолчанию: переход по ссылке не произошёл (`location.hash` пуст).
- `e.stopPropagation()` останавливает дальнейший путь: слушатель `outer` не получил событие (в опыте `stopped true`, `outer-after` — `false`).
- Снять слушатель можно только той же функцией: `removeEventListener('click', () => …)` с новой стрелкой не сработает (в опыте счётчик продолжал расти). Удобная альтернатива — `{ signal }` от `AbortController`: после `abort()` слушатель снят.

## Делегирование событий

Вместо слушателя на каждом `<li>` вешают один на родителя и определяют цель по `closest`:

```js
const ul = document.getElementById('list'); const hits = [];
ul.addEventListener('click', e => { const el = e.target.closest('li.item'); if (el && ul.contains(el)) hits.push(el.textContent); });
for (const x of ul.querySelectorAll('li')) x.click(); console.log('delegation', hits);
```

```text
delegation ["Two","Three"]
```

Элементы, добавленные позже (как `Three`), обрабатываются без новых подписок; слушателей меньше, памяти — тоже.

## fetch

```js
const r404 = await fetch('/nope'); console.log('404', r404.ok, r404.status, await r404.text());
const rj = await fetch('/json'); console.log('json', rj.ok, rj.headers.get('content-type'), await rj.json());
const rp = await fetch('/echo', { method: 'POST', headers: { 'content-type': 'application/json' }, body: JSON.stringify({ a: 1 }) });
console.log('post', await rp.json());
```

```text
404 false 404 not found
json true application/json {"ok":true,"n":1}
post {"method":"POST","ct":"application/json","body":"{\"a\":1}"}
```

- `fetch` возвращает промис `Response`; **ответ 404 не отклоняет промис**: проверяйте `response.ok` и `status`.
- Тело читают `text()`, `json()`, `blob()`; прочитать **дважды** нельзя (в опыте повторный `text()` бросил `TypeError`).
- Отклонение — только при сетевой ошибке (`TypeError: Failed to fetch`).
- Метод, заголовки и тело задаются вторым аргументом; JSON нужно сериализовать вручную.

## Хранилища

```js
localStorage.clear(); localStorage.setItem('n', 5); localStorage.setItem('o', JSON.stringify({ a: 1 }));
console.log('storage', typeof localStorage.getItem('n'), JSON.parse(localStorage.getItem('o')), localStorage.getItem('missing'), localStorage.length);
```

```text
storage string {"a":1} null 2
```

- `localStorage` хранит **только строки** (число `5` вернулось строкой), несуществующий ключ даёт `null`; объекты — через `JSON.stringify`/`parse`.
- `localStorage` живёт между сессиями, `sessionStorage` — до закрытия вкладки; оба привязаны к источнику (протокол + хост + порт).
- Данные доступны любому скрипту страницы: **не храните секреты**.
- Куки (`document.cookie`) отправляются на сервер с запросами; куки с флагом `HttpOnly` из JavaScript не видны (в опыте после установки `sid` в `document.cookie` его не было).

## Аналогия: схема здания и кнопки на стенах

DOM — схема здания: этажи, комнаты, мебель, у каждой вещи есть место в иерархии. JavaScript — электрик, который по схеме находит нужную комнату (`querySelector`), переставляет мебель и вешает кнопки-обработчики. Нажатие кнопки поднимается снизу вверх: сначала реагирует сама кнопка, потом комната, потом этаж (всплытие), поэтому один дежурный на этаже слышит нажатия во всех комнатах (делегирование).

```mermaid
flowchart TB
    B["button.add (target)"] -->|"bubbles"| L["ul#products: delegated listener"]
    L -->|"bubbles"| BODY["body"]
    BODY --> D["document"]
```

## Сценарий: каталог товаров с корзиной

Сервер на Node.js отдаёт страницу и список товаров по `/api/products`. Скрипт на странице строит список, считает клики по кнопкам «Add» одним делегированным обработчиком, проверяет всплытие, отправку формы без перезагрузки, разницу между `textContent` и `innerHTML` и `localStorage`. Страница запускалась в Chrome (headless): скрипт записывает результаты в `<pre id="out">`, а браузер печатает получившийся DOM (`chrome --headless=new --virtual-time-budget=5000 --dump-dom http://localhost:8765/`). Файлы `page.html` и `serve.mjs`:

```html
<!-- page.html -->
<!doctype html>
<html>
<body>
  <h1 id="title">Shop</h1>
  <ul id="products"></ul>
  <form id="search"><input name="q" value="mug"><button>Find</button></form>
  <p id="cart-count">0</p>
  <pre id="out"></pre>
  <script type="module">
    const out = [];
    const log = (...a) => out.push(a.map((x) => (typeof x === 'string' ? x : JSON.stringify(x))).join(' '));

    // 1. load data with fetch and build the list safely
    const products = await (await fetch('/api/products')).json();
    const list = document.querySelector('#products');
    for (const p of products) {
      const li = document.createElement('li');
      li.dataset.sku = p.sku;
      li.textContent = `${p.name} - ${p.price / 100} EUR `;     // text, not HTML
      const btn = document.createElement('button');
      btn.textContent = 'Add';
      btn.className = 'add';
      li.append(btn);
      list.append(li);
    }
    log('items:', list.children.length, '| first:', list.firstElementChild.dataset.sku);

    // 2. one delegated listener instead of one per button
    const cart = [];
    list.addEventListener('click', (event) => {
      const btn = event.target.closest('button.add');
      if (!btn) return;
      cart.push(btn.closest('li').dataset.sku);
      document.querySelector('#cart-count').textContent = String(cart.length);
    });
    list.querySelectorAll('button.add')[1].click();
    list.querySelectorAll('button.add')[0].click();
    list.querySelectorAll('button.add')[1].click();
    log('cart:', cart, '| counter shows', document.querySelector('#cart-count').textContent);

    // 3. new elements need no new listeners
    const extra = document.createElement('li'); extra.dataset.sku = 'NEW';
    extra.innerHTML = '<button class="add">Add</button>'; list.append(extra);
    extra.querySelector('button').click();
    log('after dynamic item:', cart.length);

    // 4. bubbling and stopPropagation
    const order = [];
    document.body.addEventListener('click', () => order.push('body'));
    list.addEventListener('click', () => order.push('ul'));
    const first = list.querySelector('button');
    first.addEventListener('click', () => order.push('button'));
    first.click();
    log('bubbling order:', order);
    first.addEventListener('click', (e) => e.stopPropagation(), { once: true });
    order.length = 0; first.click(); log('after stopPropagation:', order);

    // 5. form: preventDefault stops navigation
    const form = document.querySelector('#search');
    form.addEventListener('submit', (e) => { e.preventDefault(); log('search for', new FormData(form).get('q'), '(page not reloaded)'); });
    form.requestSubmit();

    // 6. textContent vs innerHTML with untrusted input
    const evil = '<img src=x onerror="document.title=\'hacked\'">';
    const a = document.createElement('div'); a.textContent = evil;
    const b = document.createElement('div'); b.innerHTML = evil;
    log('textContent children:', a.children.length, '| innerHTML children:', b.children.length, '| element created from text:', b.firstElementChild?.tagName);
    await new Promise((r) => setTimeout(r, 300));        // give the broken image time to fail
    log('document.title after innerHTML with untrusted input:', document.title || '(empty)');

    // 7. storage
    localStorage.setItem('cart', JSON.stringify(cart));
    log('stored:', localStorage.getItem('cart'), '| parsed length:', JSON.parse(localStorage.getItem('cart')).length, '| missing key:', localStorage.getItem('nope'));
    log('typeof window:', typeof window);
    document.querySelector('#out').textContent = out.join('\n');
  </script>
</body>
</html>

// serve.mjs (node serve.mjs)
import { createServer } from 'node:http';
import { readFileSync } from 'node:fs';
createServer((req, res) => {
  if (req.url === '/api/products') {
    res.setHeader('content-type', 'application/json');
    return res.end(JSON.stringify([{ sku: 'M-1', name: 'Mug', price: 1200 }, { sku: 'T-2', name: 'Tea', price: 450 }]));
  }
  if (req.url === '/' ) { res.setHeader('content-type', 'text/html'); return res.end(readFileSync(new URL('./page.html', import.meta.url))); }
  res.statusCode = 404; res.end();
}).listen(8765);
```

```text
items: 2 | first: M-1
cart: ["T-2","M-1","T-2"] | counter shows 3
after dynamic item: 4
bubbling order: ["button","ul","body"]
after stopPropagation: ["button"]
search for mug (page not reloaded)
textContent children: 0 | innerHTML children: 1 | element created from text: IMG
document.title after innerHTML with untrusted input: hacked
stored: ["T-2","M-1","T-2","NEW","M-1"] | parsed length: 5 | missing key: null
typeof window: object
```

### Разбор

- Список строится из данных `fetch`: `createElement` создаёт узлы, `li.textContent = ...` записывает текст, `append` вставляет. `dataset.sku` связывает элемент с данными через атрибут `data-sku`. Так страница получает ровно два элемента списка (`items: 2`, первый `M-1`).
- Один обработчик на `ul` обслуживает все кнопки: `event.target.closest('button.add')` находит кнопку, по которой кликнули, а `closest('li')` — её строку. Три программных клика добавили `["T-2","M-1","T-2"]`, а счётчик показал `3`. Кнопка `NEW`, созданная позже, заработала без нового обработчика (`after dynamic item: 4`): это главное преимущество делегирования перед обработчиком на каждой кнопке.
- Событие всплывает от цели к корню: порядок `["button","ul","body"]`. `e.stopPropagation()` останавливает подъём, и после него сработала только сама кнопка. Останавливать всплытие стоит редко: оно ломает делегирование и аналитику, которые слушают выше.
- Форма по умолчанию перезагружает страницу; `e.preventDefault()` отменяет это действие, а `new FormData(form).get('q')` читает поле `q` (`mug`). `requestSubmit()` запускает событие `submit` так же, как нажатие кнопки, включая проверку полей.
- Самое важное для безопасности: строка `<img src=x onerror="...">` через `textContent` стала безобидным текстом (`children: 0`), а через `innerHTML` превратилась в живой элемент `IMG` (`children: 1`), и через 300 мс его обработчик `onerror` выполнил код: `document.title` стал `hacked`. Это межсайтовый скриптинг (XSS). Данные пользователя и сервера вставляют через `textContent` или `createElement`; `innerHTML` допустим только для доверенной разметки или после очистки.
- `localStorage` хранит только строки: объект сериализуют через `JSON.stringify`, а читают через `JSON.parse`; отсутствующий ключ даёт `null`. Данные остаются между перезагрузками, но доступны любому скрипту страницы, поэтому секреты (токены доступа) в нём не хранят ([модуль 20](../20-security/basics.ru.md)).

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| найти элемент | `querySelector`, `querySelectorAll` | CSS-селекторы |
| создать элемент | `createElement`, `append` | безопасно |
| вставить чужой текст | `textContent` | не разбирается как HTML |
| вставить доверенную разметку | `innerHTML` (после очистки) | иначе XSS |
| много одинаковых элементов | делегирование на родителе | работает для новых |
| не дать форме перезагрузить страницу | `preventDefault` | своя обработка |
| данные с сервера | `fetch` и `await response.json()` | промисы |
| данные между визитами | `localStorage` (строки) | не для секретов |
| сложный интерфейс | компонентный фреймворк | ([React](../../../react/overview.ru.md), [Angular](../../../angular/overview.ru.md)) |

Сравнение: прямая работа с DOM, как здесь, проста и подходит для небольших страниц; на больших интерфейсах состояние и разметка расходятся, и это решают фреймворки (React, Angular), которые строят DOM из описания состояния. Те же события есть и в клиентских приложениях на C# ([Blazor](../../../blazor/overview.ru.md)), но там нет прямого доступа к `window`. В Node.js DOM нет: эти API существуют только в браузере (или в эмуляциях вроде jsdom).

## Попробуйте сами

1. Что произойдёт, если в делегированном обработчике убрать `closest('button.add')` и использовать просто `event.target`?
2. Замените `textContent` на `innerHTML` при выводе названия товара из `/api/products`. Какая здесь опасность?
3. Что вернёт `JSON.parse(localStorage.getItem('nope'))` и почему это не ошибка?

<details>
<summary>Ответы</summary>

1. Клик по тексту внутри кнопки (или по самой строке `li`) даст другой `target`, и обработчик может сработать не на кнопке или не сработать вовсе; `closest` находит ближайшего предка-кнопку независимо от того, куда попал клик.
2. Если имя придёт с сервера с разметкой (например, из пользовательского ввода другого человека), оно станет живым HTML и выполнит скрипт — XSS. Название нужно вставлять как текст.
3. `getItem` возвращает `null`, а `JSON.parse(null)` приводит `null` к строке `"null"` и разбирает её как JSON-значение `null`, поэтому результат `null` без ошибки; для `undefined` разбор бы упал.

</details>

## Ошибки новичков

- ❌ Считать, что `fetch` отклоняется на `404` → ✅ проверять `response.ok`.
- ❌ `innerHTML` с пользовательским текстом → ✅ `textContent`.
- ❌ Читать тело ответа дважды → ✅ сохранить результат или `response.clone()`.
- ❌ Вешать слушатель на каждый элемент списка → ✅ делегирование.
- ❌ Ждать, что `removeEventListener` снимет анонимную функцию → ✅ сохранять ссылку или `{ signal }`.
- ❌ Хранить объекты в `localStorage` без JSON → ✅ `JSON.stringify`/`parse`.

## Итоги

- DOM — дерево объектов страницы; элементы находят `querySelector` и создают `createElement`.
- События всплывают от цели к корню; делегирование ставит один обработчик на родителя и работает для будущих элементов.
- Чужие данные вставляют через `textContent`; `innerHTML` с неочищенной строкой даёт XSS.
- `preventDefault` отменяет действие по умолчанию, `stopPropagation` — всплытие.
- `fetch` возвращает промис; `localStorage` хранит строки и не подходит для секретов.

**Дальше:** в сценарии объекты создавались прямыми вызовами, а язык позволяет перехватывать чтение и запись свойств и описывать собственное поведение объектов. Это метапрограммирование (`Proxy`, `Reflect`, символы) — тема [модуля 18](../18-metaprogramming/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — порядок загрузки, формы, Shadow DOM, CORS, воркеры
- Ранее: [13 · Цикл событий и параллелизм](../13-event-loop-and-concurrency/basics.ru.md#макрозадачи-и-микрозадачи)

## Источники

- [MDN: Document Object Model](https://developer.mozilla.org/en-US/docs/Web/API/Document_Object_Model)
- [MDN: Introduction to events](https://developer.mozilla.org/en-US/docs/Learn_web_development/Core/Scripting/Events)
- [MDN: Event bubbling](https://developer.mozilla.org/en-US/docs/Learn_web_development/Core/Scripting/Event_bubbling)
- [MDN: Fetch API](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API/Using_Fetch)
- [MDN: Web Storage API](https://developer.mozilla.org/en-US/docs/Web/API/Web_Storage_API)
- [WHATWG DOM: Events](https://dom.spec.whatwg.org/#events)
