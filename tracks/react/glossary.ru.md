---
title: "Словарь терминов: React"
lang: ru
track: react
kind: track
doc: glossary
slug: react
tags: [react, glossary]
versions: "React 19.3"
status: draft
updated: 2026-12-09
---

# Словарь терминов: React

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Компонент

<!-- match: ~компонент, ~компонента, ~компоненты, ~компонентов, ~компоненту, ~компонентом, ~компоненте, ~component, ~components -->

Функция, возвращающая описание части интерфейса (JSX); имя начинается с заглавной буквы. [Подробнее](modules/01-components-and-jsx/basics.ru.md)

## JSX

<!-- match: =JSX -->

Синтаксис, похожий на HTML, внутри JavaScript; компилируется в вызовы функций. [Подробнее](modules/01-components-and-jsx/basics.ru.md)

## Props

<!-- match: props, `props`, пропсы, пропсов, пропсам, пропс -->

Входные данные компонента, передаваемые родителем; только для чтения. [Подробнее](modules/02-props-and-composition/basics.ru.md)

## children

<!-- match: `children`, composition, композиция -->

Специальный проп с содержимым, вложенным в компонент; основа композиции. [Подробнее](modules/02-props-and-composition/basics.ru.md)

## Состояние

<!-- match: ~состояние, ~состояния, ~состоянию, ~состоянием, ~состоянии, `usestate`, ~state -->

Данные, которые компонент помнит между рендерами; изменение вызывает повторный рендер. [Подробнее](modules/03-state-and-events/basics.ru.md)

## Рендер

<!-- match: ~рендер, ~рендера, ~рендеры, ~рендеров, ~рендеру, ~рендером, ~рендере, ~ререндер, ~render, ~renders, ~re-render, ~re-renders -->

Вызов функции компонента для получения нового JSX; не равен обновлению DOM. [Подробнее](modules/03-state-and-events/basics.ru.md)

## Хук

<!-- match: хук, хука, хуки, хуков, хуку, хуком, хуке, hook, hooks -->

Функция `useX`, позволяющая компоненту использовать состояние и другие возможности React; вызывается только на верхнем уровне. [Подробнее](modules/09-custom-hooks/basics.ru.md)

## Ключ

<!-- match: `key`, ключ списка, ключа списка, ключи списка, key prop -->

Стабильный идентификатор элемента списка, по которому React сопоставляет старые и новые элементы. [Подробнее](modules/04-lists-and-keys/basics.ru.md)

## Управляемый компонент

<!-- match: управляемый компонент, управляемого компонента, управляемые компоненты, controlled component, controlled components, controlled input -->

Поле формы, значение которого хранится в состоянии React. [Подробнее](modules/05-forms/basics.ru.md)

## Эффект

<!-- match: эффект, эффекта, эффекты, эффектов, эффекту, эффектом, эффекте, `useeffect`, effect, effects -->

Код, синхронизирующий компонент с внешней системой; запускается после рендера. [Подробнее](modules/06-effects/basics.ru.md)

## Зависимости

<!-- match: массив зависимостей, массива зависимостей, массиву зависимостей, dependency array, dependencies -->

Список значений, от изменения которых зависит повторный запуск эффекта или пересчёт мемоизации. [Подробнее](modules/06-effects/basics.ru.md)

## Реф

<!-- match: реф, рефа, рефы, рефов, рефу, рефом, ref, refs, `useref` -->

Изменяемое значение, которое переживает рендеры, но не вызывает их; часто — ссылка на DOM-узел. [Подробнее](modules/07-refs-and-dom/basics.ru.md)

## Контекст

<!-- match: =Context, `usecontext`, `createcontext`, context provider -->

Способ передать значение вглубь дерева без передачи через каждый уровень пропсов. [Подробнее](modules/08-context-and-reducers/basics.ru.md)

## Редьюсер

<!-- match: редьюсер, редьюсера, редьюсеры, редьюсеров, reducer, reducers, `usereducer` -->

Чистая функция `(state, action) → newState`. [Подробнее](modules/08-context-and-reducers/basics.ru.md)

## Мемоизация

<!-- match: мемоизация, мемоизации, мемоизацию, мемоизацией, `usememo`, `usecallback`, `memo`, memoization -->

Кеширование результата, чтобы не пересчитывать и не рендерить заново, если входы не изменились. [Подробнее](modules/11-performance/basics.ru.md)

## Реконсиляция

<!-- match: реконсиляция, реконсиляции, реконсиляцию, reconciliation, виртуальный dom, virtual dom -->

Сравнение нового и старого дерева элементов, чтобы изменить в DOM только необходимое. [Подробнее](modules/11-performance/basics.ru.md)

## Concurrent rendering

<!-- match: concurrent rendering, `usetransition`, `usedeferredvalue`, transition, конкурентный рендеринг -->

Рендер можно прервать ради более срочного обновления; переходы помечают несрочные обновления. [Подробнее](modules/12-concurrent-features/basics.ru.md)

## Suspense

<!-- match: suspense -->

Граница, показывающая запасной интерфейс, пока дочерние компоненты загружаются. [Подробнее](modules/12-concurrent-features/basics.ru.md)

## Границы ошибок

<!-- match: error boundary, error boundaries, граница ошибок, границы ошибок, границу ошибок -->

Компонент, перехватывающий ошибки рендера в поддереве и показывающий запасной интерфейс. [Подробнее](modules/12-concurrent-features/basics.ru.md)

## Action

<!-- match: `useactionstate`, `useformstatus`, `useoptimistic`, form action, server action, server actions -->

Функция, которую форма вызывает при отправке; React отслеживает её состояние и позволяет показать оптимистичный результат. [Подробнее](modules/13-actions/basics.ru.md)

## Серверные компоненты

<!-- match: серверные компоненты, серверных компонентов, server components, server component, rsc -->

Компоненты, которые выполняются только на сервере и не попадают в клиентский JavaScript. [Подробнее](modules/14-server-rendering/basics.ru.md)

## Гидратация

<!-- match: гидратация, гидратации, гидратацию, hydration, `hydrateroot` -->

Подключение обработчиков событий к HTML, отрисованному сервером. [Подробнее](modules/14-server-rendering/basics.ru.md)

## Strict Mode

<!-- match: strict mode, `strictmode` -->

Режим разработки, который дважды запускает рендеры и эффекты, чтобы выявить побочные эффекты. [Подробнее](modules/06-effects/basics.ru.md)

## Testing Library

<!-- match: testing library, react testing library, `userevent` -->

Набор инструментов для тестов, которые работают с интерфейсом так, как пользователь. [Подробнее](modules/10-testing/basics.ru.md)

## Портал

<!-- match: портал, портала, порталы, порталов, `createportal`, portal, portals -->

Отрисовка дочернего элемента в другом DOM-узле, например в `body`. [Подробнее](modules/07-refs-and-dom/basics.ru.md)

## CSS Modules

<!-- match: css modules, css module -->

CSS-файлы, имена классов в которых локальны для импортирующего их модуля. [Подробнее](modules/10a-styling/basics.ru.md)

## Дерево доступности

<!-- match: дерево доступности, дерева доступности, accessibility tree -->

Роли, имена и состояния элементов, которые читают вспомогательные технологии. [Подробнее](modules/10b-accessibility/basics.ru.md)

## XSS

<!-- match: =XSS -->

Выполнение чужого скрипта на странице сайта. [Подробнее](modules/15-security/basics.ru.md)

## Граница ошибок

<!-- match: граница ошибок, границы ошибок, границ ошибок, error boundary -->

Компонент, который ловит ошибки рендера потомков и показывает запасной вид. [Подробнее](modules/16-architecture/basics.ru.md)
