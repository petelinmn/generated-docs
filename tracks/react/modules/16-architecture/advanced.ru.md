---
title: "Архитектура приложения: продвинутая теория"
lang: ru
track: react
kind: module
doc: advanced
slug: 16-architecture
part: 3
tags: [react, architecture, feature-folders, dependency-injection, error-boundary]
versions: "React 19.3"
status: draft
updated: 2026-12-29
---

# Архитектура приложения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Виды состояния

| Вид | Пример | Где держать |
|---|---|---|
| локальное UI | открыт ли список | `useState` в компоненте |
| общее UI | тема, пользователь | context или небольшое хранилище |
| в адресе | фильтр, страница | URL ([React Router](../../libraries/react-router/overview.ru.md)) |
| серверное | товары, заказы | [TanStack Query](../../libraries/tanstack-query/overview.ru.md) или загрузчики фреймворка |
| форма | введённое | поля или библиотека форм |
| производное | сумма корзины | вычислять, не хранить |

Серверные данные — это копия чужого состояния: у неё есть устаревание, повторы и ошибки. Складывать её в обычное хранилище значит писать кэш вручную.

## Подмена зависимостей

```tsx
type Api = { productName(id: number): string };
const ApiContext = createContext<Api | null>(null);

function useApi() {
  const api = use(ApiContext);
  if (!api) throw new Error('ApiContext is missing');
  return api;
}

function Title({ id }: { id: number }) {
  return <h1>{useApi().productName(id)}</h1>;
}

console.log(renderToStaticMarkup(
  <ApiContext value={{ productName: (id) => `Fake tea #${id}` }}><Title id={7} /></ApiContext>,
));
```

```text
<h1>Fake tea #7</h1>
```

Компонент получает реализацию из дерева: в приложении — настоящую, в тесте — поддельную. Хук с проверкой превращает забытый провайдер в понятную ошибку `ApiContext is missing`.

## Границы ошибок и загрузки

Error boundary перехватывает ошибки рендера ниже себя и показывает запасной вид; `Suspense` делает то же для ожидания. Их ставят по смысловым блокам: сломанные рекомендации не должны убирать корзину.

```tsx
<ErrorBoundary fallback={<p>Recommendations are unavailable</p>}>
  <Suspense fallback={<p>Loading…</p>}>
    <Recommendations />
  </Suspense>
</ErrorBoundary>
```

Встроенного компонента `ErrorBoundary` нет: пишут классовый компонент с `static getDerivedStateFromError` или берут `react-error-boundary`. Ошибки в обработчиках событий и асинхронном коде граница не ловит.

## Разделение кода

```tsx
const AdminPage = lazy(() => import('./features/admin/AdminPage'));
```

Код экрана загружается при первом показе. Делят по маршрутам; `lazy` объявляют на верхнем уровне модуля.

## Лучшие практики

- Проверять границы импортов линтером (`import/no-restricted-paths`).
- Преобразовывать ответ сервера в свою модель на входе.
- Записывать архитектурные решения.

## Частые ошибки

- ❌ Копировать props в state → ✅ вычислять или поднимать состояние.
- ❌ Один огромный context → ✅ несколько по частоте изменений.
- ❌ «Контейнер» и «представление» на каждый компонент → ✅ хук там, где есть логика.

## Сравнение с другими треками

[Angular](../../../angular/modules/19-architecture/overview.ru.md) даёт DI и структуру из коробки; в React это договорённости команды.

## Связанные материалы

- [Тестирование](../10-testing/advanced.ru.md)

## Источники

- [react.dev: Catching rendering errors](https://react.dev/reference/react/Component#catching-rendering-errors-with-an-error-boundary)
- [react.dev: lazy](https://react.dev/reference/react/lazy)
- [react.dev: Passing data deeply with context](https://react.dev/learn/passing-data-deeply-with-context)
