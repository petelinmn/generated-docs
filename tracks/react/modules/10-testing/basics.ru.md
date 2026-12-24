---
title: "Тестирование: базовая теория"
lang: ru
track: react
kind: module
doc: basics
slug: 10-testing
part: 2
tags: [react, testing, vitest, testing-library, unit-testing]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [формы](../05-forms/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Компоненты из модулей 01–09 проверялись вручную в браузере. С ростом приложения ручная проверка не успевает за изменениями. К концу модуля читатель умеет:

- настроить Vitest и Testing Library для компонентов;
- писать тест по схеме «отрисовать, подействовать, проверить» и искать элементы по роли, подписи и тексту;
- подменять зависимости заглушками и проверять асинхронное поведение (загрузка, ошибка).

## Модель: пользователь за стеклом

Тест на Testing Library ведёт себя как пользователь: видит экран, находит кнопку по названию, нажимает, читает результат. Он не знает ни о состоянии, ни об именах функций. Поэтому тест переживает рефакторинг: пока экран тот же, тест зелёный. **Vitest** — запуск тестов, **jsdom** — DOM в Node (браузер не нужен), **Testing Library** — запросы и действия, `userEvent` — имитация настоящего ввода, **jest-dom** — проверки вроде `toBeInTheDocument`. Внешние зависимости (сеть) заменяют заглушками, чтобы тест был быстрым и повторяемым.

```mermaid
flowchart LR
  R["render(<Component />)"] --> A["act: userEvent click, type"]
  A --> Q["query: getByRole, findBy..."]
  Q --> E["expect(...).toBeInTheDocument()"]
```

## Настройка

```bash
npm install -D vitest jsdom @testing-library/react @testing-library/dom \
  @testing-library/user-event @testing-library/jest-dom
```

`vitest.config.ts`:

```ts
import { defineConfig } from 'vitest/config';

export default defineConfig({
  test: {
    environment: 'jsdom',
    setupFiles: ['./vitest.setup.ts'],
  },
});
```

`vitest.setup.ts`:

```ts
import '@testing-library/jest-dom/vitest';
import { cleanup } from '@testing-library/react';
import { afterEach } from 'vitest';

afterEach(() => { cleanup(); });
```

Файл настройки добавляет проверки вроде `toBeInTheDocument` и очищает документ после каждого теста. Автоматической очистке нужен глобальный `afterEach`, а Vitest не добавляет его без включённой опции `globals`. jest-dom 8 требует Vitest 5 или новее. Запуск: `npx vitest run`.

## Первый тест

```tsx
function Counter() {
  const [n, setN] = useState(0);
  return (
    <>
      <p>Count: {n}</p>
      <button onClick={() => setN(n + 1)}>Add</button>
    </>
  );
}

test('increments on click', async () => {
  const user = userEvent.setup();
  render(<Counter />);

  await user.click(screen.getByRole('button', { name: 'Add' }));

  expect(screen.getByText('Count: 1')).toBeInTheDocument();
});
```

Три шага: отрендерить, подействовать, проверить.

## Поиск элементов

| Запрос | Применение |
|---|---|
| `getByRole` | первый выбор: кнопки, заголовки, поля по имени |
| `getByLabelText` | поля форм |
| `getByText` | неинтерактивное содержимое |
| `getByTestId` | крайняя мера |

## Форма

```tsx
function Login({ onSubmit }: { onSubmit: (email: string) => void }) {
  const [email, setEmail] = useState('');
  return (
    <form onSubmit={e => { e.preventDefault(); onSubmit(email); }}>
      <label>
        Email <input type="email" value={email} onChange={e => setEmail(e.target.value)} />
      </label>
      <button disabled={!email}>Sign in</button>
    </form>
  );
}
```

```tsx
test('submits the typed email', async () => {
  const user = userEvent.setup();
  const onSubmit = vi.fn();
  render(<Login onSubmit={onSubmit} />);
  const button = screen.getByRole('button', { name: 'Sign in' });
  expect(button).toBeDisabled();

  await user.type(screen.getByRole('textbox', { name: 'Email' }), 'a@b.co');
  await user.click(button);

  expect(onSubmit).toHaveBeenCalledExactlyOnceWith('a@b.co');
});
```

`userEvent.setup()` вызывают до рендера, а каждое действие ждут через `await`. `vi.fn()` запоминает, как его вызывали.

## Сценарий: тесты каталога товаров

Компонент `Catalog` загружает товары через переданную функцию `load`, показывает состояния «загрузка», «список», «ошибка» и считает сумму корзины. Конфигурация `vitest.config.ts` и `vitest.setup.ts` — из раздела «Настройка» выше. Компонент (`Catalog.tsx`):

```tsx
import { useEffect, useState } from 'react';

export type Product = { id: number; name: string; price: number };

export function Catalog({ load }: { load: () => Promise<Product[]> }) {
  const [products, setProducts] = useState<Product[] | null>(null);
  const [error, setError] = useState('');
  const [cart, setCart] = useState<number[]>([]);

  useEffect(() => {
    load().then(setProducts, () => setError('Could not load the catalog'));
  }, [load]);

  if (error) return <p role="alert">{error}</p>;
  if (!products) return <p>Loading...</p>;
  const total = cart.reduce((sum, id) => sum + (products.find((p) => p.id === id)?.price ?? 0), 0);
  return (
    <>
      <ul>
        {products.map((p) => (
          <li key={p.id}>
            {p.name} ${p.price}
            <button onClick={() => setCart([...cart, p.id])}>Add {p.name}</button>
          </li>
        ))}
      </ul>
      <p>Total: ${total.toFixed(2)}</p>
    </>
  );
}
```

Тесты (`Catalog.test.tsx`):

```tsx
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { expect, test, vi } from 'vitest';
import { Catalog, type Product } from './Catalog';

const products: Product[] = [
  { id: 1, name: 'Notebook', price: 4.5 },
  { id: 2, name: 'Pen', price: 1.2 },
];

test('shows a loading state, then the products', async () => {
  render(<Catalog load={() => Promise.resolve(products)} />);
  expect(screen.getByText('Loading...')).toBeInTheDocument();
  expect(await screen.findAllByRole('listitem')).toHaveLength(2);       // waits until the list appears
  expect(screen.queryByText('Loading...')).not.toBeInTheDocument();     // queryBy: asserting absence
});

test('adds products to the total', async () => {
  const user = userEvent.setup();                                       // before render, and await every action
  render(<Catalog load={() => Promise.resolve(products)} />);
  await user.click(await screen.findByRole('button', { name: 'Add Notebook' }));
  await user.click(screen.getByRole('button', { name: 'Add Pen' }));
  await user.click(screen.getByRole('button', { name: 'Add Pen' }));
  expect(screen.getByText('Total: $6.90')).toBeInTheDocument();
});

test('shows an error when loading fails', async () => {
  const load = vi.fn().mockRejectedValue(new Error('500'));
  render(<Catalog load={load} />);
  expect(await screen.findByRole('alert')).toHaveTextContent('Could not load the catalog');
  expect(load).toHaveBeenCalledTimes(1);
});
```

Запуск `npx vitest run --reporter=verbose`:

```text
 ✓ Catalog.test.tsx > shows a loading state, then the products
 ✓ Catalog.test.tsx > adds products to the total
 ✓ Catalog.test.tsx > shows an error when loading fails
 Test Files  1 passed (1)
      Tests  3 passed (3)
   Duration  <time>
```

### Разбор

- Каждый тест проходит три шага: отрисовать, подействовать, проверить. Проверяется то, что видит пользователь (текст «Total: $6.90», роль `alert`), а не внутреннее состояние.
- Загрузка асинхронна, поэтому первое состояние («Loading...») проверяется сразу через `getBy…`, а появление списка — через `findAllByRole`: `findBy…` ждёт, пока элемент появится. Отсутствие проверяют `queryBy…` (возвращает `null`, а не бросает ошибку).
- `userEvent.setup()` вызывается до отрисовки, а каждое действие ждёт `await`: иначе проверка выполнится раньше, чем обновится экран.
- `load` передан свойством, поэтому тест подставляет заглушку: `Promise.resolve(products)` или `vi.fn().mockRejectedValue(...)`. Сеть не нужна, тест детерминирован; `toHaveBeenCalledTimes(1)` проверяет вызов.
- В первой версии теста поиск был по тексту `findByText(/Notebook/)`; он упал с «Found multiple elements with the text: /Notebook/»: название есть и в строке списка, и на кнопке. Запрос по роли (`listitem`, `button` с именем) точнее и ближе к тому, как элемент воспринимает пользователь.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| поведение компонента с точки зрения пользователя | Testing Library + Vitest | проверка внутреннего состояния |
| чистая логика (редьюсер, форматирование) | обычный юнит-тест без отрисовки | тест через компонент |
| асинхронный компонент | `findBy…` / `waitFor` и заглушка зависимости | `setTimeout` в тесте |
| сквозной сценарий с несколькими страницами | Playwright, Cypress | jsdom (нет настоящего браузера) |
| внешний вид (стили, раскладка) | визуальные тесты, Storybook | jsdom (не рисует) |

Сравнение с аналогами: Testing Library поощряет запросы по роли и подписи: они работают как скринридер и заодно проверяют доступность. Снимки (snapshots) легко ломаются на несущественных правках и проверяют разметку, а не поведение. Enzyme устарел и привязан к внутренностям компонентов. Сквозные тесты в настоящем браузере медленнее, но находят проблемы, которых нет в jsdom. Тесты потоков RxJS — в [модуле 09 RxJS](../../../rxjs/modules/09-testing/basics.ru.md); общие приёмы — в [тестировании JavaScript](../../../javascript/modules/15-testing/basics.ru.md). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что произойдёт, если убрать `await` перед `user.click(...)`?
2. Чем `getByText` отличается от `queryByText` и `findByText`?
3. Почему заглушка `load` передаётся свойством, а не подменяется глобально?

<details>
<summary>Ответы</summary>

1. Следующая проверка выполнится раньше, чем обновится экран: тест будет падать или (хуже) случайно проходить.
2. `getBy` бросает ошибку, если элемента нет; `queryBy` возвращает `null` (для проверки отсутствия); `findBy` ждёт появления и возвращает промис.
3. Так зависимость явная: компонент можно проверить с любым источником данных, а тесты не влияют друг на друга; глобальные подмены нужно восстанавливать.

</details>

## Ошибки новичка

- ❌ Забыть `await` перед `user.click` → ✅ ждать.
- ❌ Искать по CSS-классу → ✅ по роли и имени.
- ❌ Проверять внутреннее состояние → ✅ проверять то, что на экране.

## Итоги

- Vitest запускает тесты, jsdom даёт DOM, Testing Library находит элементы и действует как пользователь.
- Тест состоит из трёх шагов: отрисовать, подействовать, проверить; проверяется то, что видно на экране.
- Запросы по порядку предпочтения: роль, подпись, текст, `data-testid` — в последнюю очередь.
- `userEvent.setup()` до отрисовки, каждое действие с `await`; для асинхронного появления — `findBy…`.
- Зависимости заменяют заглушками (`vi.fn()`); тест остаётся быстрым и детерминированным.

**Дальше:** как находить медленные места в приложении и ускорять отрисовку — в [модуле 11](../11-performance/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [Testing Library: о запросах](https://testing-library.com/docs/queries/about)
- [Testing Library: user-event](https://testing-library.com/docs/user-event/intro)
- [React Testing Library: API](https://testing-library.com/docs/react-testing-library/api)
- [Vitest: environment](https://vitest.dev/config/environment)
- [Vitest: vi](https://vitest.dev/api/vi)
- [jest-dom: с Vitest](https://github.com/testing-library/jest-dom#with-vitest)
