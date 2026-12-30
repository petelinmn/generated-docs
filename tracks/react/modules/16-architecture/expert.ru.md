---
title: "Архитектура приложения: экспертная теория"
lang: ru
track: react
kind: module
doc: expert
slug: 16-architecture
part: 3
tags: [react, architecture, feature-folders, dependency-injection, error-boundary]
versions: "React 19.3"
status: draft
updated: 2026-12-29
---

# Архитектура приложения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Архитектурные решения упираются в то, как React обновляет дерево: изменение состояния перерисовывает компонент и его потомков, а изменение значения context — всех потребителей. Поэтому место состояния влияет и на читаемость, и на [производительность](../11-performance/overview.ru.md).

## Справочник

| Инструмент | Назначение |
|---|---|
| props, `children` | явные зависимости и композиция |
| context + `use` | зависимости и редко меняющееся |
| `useReducer` | переходы состояния как данные |
| `useSyncExternalStore` | подписка на внешнее хранилище |
| Error boundary | ошибки рендера |
| `Suspense`, `lazy` | ожидание и разделение кода |
| `'use client'` | граница серверных и клиентских компонентов |

## Подвохи

### Barrel-файл тянет лишнее

`index.ts`, реэкспортирующий всё, создаёт циклы и мешает разделению кода. Экспортируйте только нужное снаружи.

### Context с объектом-литералом

`value={{ api }}` создаётся заново при каждом рендере провайдера, и все потребители перерисовываются. React Compiler или `useMemo` это убирают.

### Граница не ловит саму себя

Ошибка в `fallback` или в самом компоненте границы уходит к следующей границе выше.

## Пример code review

```tsx
function Cart() {
  const [lines, setLines] = useState<Line[]>([]);
  const [total, setTotal] = useState(0);
  useEffect(() => setTotal(cartTotal(lines)), [lines]);
  return <p>{total}</p>;
}
```

Замечания: производное значение в состоянии; лишний эффект и лишний рендер со старой суммой.

```tsx
function Cart() {
  const [lines] = useState<Line[]>([]);
  return <p>{cartTotal(lines)}</p>;
}
```

## Чек-лист code review

- [ ] Нет импортов из внутренностей другой функции.
- [ ] Расчёты вынесены из JSX.
- [ ] Производное не хранится в состоянии.
- [ ] Серверные данные не копируются в глобальное хранилище.
- [ ] Есть границы ошибок вокруг независимых блоков.
- [ ] `lazy` объявлен на верхнем уровне.

## Компромиссы и альтернативы

Фреймворк (Next.js, React Router) навязывает структуру маршрутов и загрузки — это экономит решения и ограничивает свободу. Монорепозиторий с пакетами держит границы строже папок, но усложняет сборку. Микрофронтенды решают организационную задачу и стоят дорого.

## Вопросы с собеседований

**1. Почему группировать по функциям?**

<details><summary>Ответ</summary>

Изменение остаётся в одном месте.

</details>

**2. Где хранить фильтр каталога?**

<details><summary>Ответ</summary>

В URL.

</details>

**3. Что ловит error boundary?**

<details><summary>Ответ</summary>

Ошибки рендера и жизненного цикла потомков.

</details>

**4. Чего не ловит?**

<details><summary>Ответ</summary>

Обработчики событий, асинхронный код, собственные ошибки.

</details>

**5. Зачем context для API?**

<details><summary>Ответ</summary>

Подмена реализации в тестах.

</details>

**6. Context — это хранилище состояния?**

<details><summary>Ответ</summary>

Нет, способ доставить значение.

</details>

**7. Почему не `useEffect` для производного?**

<details><summary>Ответ</summary>

Лишний рендер и рассинхронизация.

</details>

**8. Чем плох barrel-файл?**

<details><summary>Ответ</summary>

Циклы и лишний код в бандле.

</details>

**9. Как не дать `shared` зависеть от функций?**

<details><summary>Ответ</summary>

Правилом линтера или отдельным пакетом.

</details>

**10. Когда нужна глобальная библиотека состояния?**

<details><summary>Ответ</summary>

Когда клиентское состояние нужно многим далёким компонентам и часто меняется.

</details>

## Шпаргалка

- Функции → слои → публичный вход.
- Состояние близко к использованию.
- Производное вычислять.

## Связанные материалы

- [Производительность](../11-performance/expert.ru.md)

## Источники

- [react.dev: createContext](https://react.dev/reference/react/createContext)
- [react.dev: useSyncExternalStore](https://react.dev/reference/react/useSyncExternalStore)
- [react.dev: You might not need an effect](https://react.dev/learn/you-might-not-need-an-effect)
